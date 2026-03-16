using Moq;
using Moq.Protected;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MeetingAlert;
using Xunit;

namespace MeetingAlert.Tests;

public class MeetingAlertClientTests
{
    [Fact]
    public async Task Constructor_SetsDefaultUrl()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
            });

        using var httpClient = new HttpClient(handlerMock.Object);
        // Act - Use constructor with HttpClient but default baseUrl
        using var client = new MeetingAlertClient(httpClient);
        await client.SetColorAsync("green");

        // Assert
        handlerMock.Protected().Verify(
            "SendAsync",
            Times.Exactly(1),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.RequestUri == new Uri("http://meetings-alert.local:8080/color")),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    public async Task SetColorAsync_SendsRequest()
    {
        // Arrange
        var testUrl = "http://test-api.local/color";
        var handlerMock = new Mock<HttpMessageHandler>();
        string? capturedContent = null;
        
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => 
                    req.Method == HttpMethod.Post && 
                    req.RequestUri == new Uri(testUrl)),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>((req, token) =>
            {
                capturedContent = req.Content?.ReadAsStringAsync().Result;
            })
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
            });

        using var httpClient = new HttpClient(handlerMock.Object);
        using var client = new MeetingAlertClient(httpClient, testUrl);
        
        // Act
        await client.SetColorAsync("red");

        // Assert
        handlerMock.Protected().Verify(
            "SendAsync",
            Times.Exactly(1),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri == new Uri(testUrl)),
            ItExpr.IsAny<CancellationToken>()
        );
        Assert.NotNull(capturedContent);
        Assert.Contains("\"color\":\"red\"", capturedContent);
    }
}
