using FluentAssertions;
using Moq;
using ResilientOrders.Api.Models;
using ResilientOrders.Api.Services;
using Xunit;

namespace ResilientOrders.UnitTests;

// =====================================================================
//  ETAPA 1 — Testes Unitários (xUnit + Moq + FluentAssertions, padrão AAA)
//  Você deve completar 3 testes para o OrderService:
//    1) Cálculo correto do total com desconto válido
//    2) Desconto inválido (negativo) deve lançar ArgumentException
//    3) Pedido vazio deve lançar InvalidOperationException
//
//  Use o padrão AAA:
//    // Arrange  -> preparar dependências, mocks e dados de entrada
//    // Act      -> executar o método sob teste
//    // Assert   -> verificar resultado/comportamento com FluentAssertions
//
//  Dica: para PlaceOrder, mocke IOrderRepository.Save para devolver o
//        próprio Order recebido (use Returns<Order>(o => o)).
// =====================================================================

public class OrderServiceTests
{
    [Fact(DisplayName = "CalculateTotal: aplica desconto corretamente sobre o subtotal")]
    public void CalculateTotal_WithValidDiscount_ReturnsExpectedValue()
    {
        var mockRepo = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepo.Object);

        var result = service.CalculateTotal(100m, 0.10m);

        result.Should().Be(90m);

        Assert.Fail("Implementar teste — remover quando concluir.");
    }

    [Fact(DisplayName = "CalculateTotal: desconto negativo lança ArgumentException")]
    public void CalculateTotal_WithNegativeDiscount_ThrowsArgumentException()
    {
        var mockRepo = new Mock<IOrderRepository>();
        var service= new OrderService(mockRepo.Object);

        var result = service.CalculateTotal(100m, -0.10m);

        Action act = () => service.CalculateTotal(100m, -0.5m);
        
        act.Should().Throw<ArgumentException>()
        .WithMessage("*entre 0 e 1*");

        Assert.Fail("Implementar teste — remover quando concluir.");
    }

    [Fact(DisplayName = "PlaceOrder: pedido sem itens lança InvalidOperationException")]
    public void PlaceOrder_WithEmptyItems_ThrowsInvalidOperationException()
    {
        var mockRepo = new Mock<IOrderRepository>();
        var service = new OrderService(mockRepo.Object);

        var request = new CreateOrderRequest{
            
            Items = new List<OrderItem>()

        };

        Action action = () => service.PlaceOrder(request);

        action.Should()
            .Throw<InvalidOperationEception>();

        mockRepo.Verify(
            r => r.Save(It.IsAny<Order>()),
            Times.Never
        );

    }

    // -------------------------------------------------------------------
    //  DESAFIO BÔNUS (opcional) — escreva mais um teste cobrindo:
    //  PlaceOrder com itens válidos chama IOrderRepository.Save uma única
    //  vez e retorna um Order com Total calculado. Use Times.Once.
    // -------------------------------------------------------------------
}
