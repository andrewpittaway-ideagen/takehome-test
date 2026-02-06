using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MachineApi.Api.Models;
using Xunit;

namespace MachineApi.Tests;

public class MachineApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public MachineApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    #region GET /api/machines Tests

    [Fact]
    public async Task GetMachineList_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/api/machines");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetMachineList_ReturnsListOfMachines()
    {
        var response = await _client.GetAsync("/api/machines");
        var machines = await response.Content.ReadFromJsonAsync<List<Machine>>();
        Assert.NotNull(machines);
        Assert.NotEmpty(machines);
    }

    [Fact]
    public async Task GetMachineList_ReturnsMachinesWithRequiredProperties()
    {
        var response = await _client.GetAsync("/api/machines");
        var machines = await response.Content.ReadFromJsonAsync<List<Machine>>();
        Assert.NotNull(machines);

        var first = machines.First();
        Assert.True(first.Id > 0);
        Assert.False(string.IsNullOrEmpty(first.Name));
        Assert.False(string.IsNullOrEmpty(first.SerialNumber));
        Assert.False(string.IsNullOrEmpty(first.Manufacturer));
    }

    [Fact]
    public async Task GetMachineList_ReturnsExpectedNumberOfSeededMachines()
    {
        var response = await _client.GetAsync("/api/machines");
        var machines = await response.Content.ReadFromJsonAsync<List<Machine>>();
        Assert.Equal(5, machines.Count);
    }

    [Fact]
    public async Task GetMachineList_ReturnsJsonContentType()
    {
        var response = await _client.GetAsync("/api/machines");
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    #endregion

    #region PATCH /api/machines/{id}/location Tests

    [Fact]
    public async Task UpdateMachineLocation_Returns204NoContent_OnSuccess()
    {
        var request = new { location = "Construction Site Z - Test Yard" };

        var response = await _client.PatchAsJsonAsync("/api/machines/1/location", request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Optional: verify database updated
        var machineResponse = await _client.GetFromJsonAsync<List<Machine>>("/api/machines");
        var machine = machineResponse.First(m => m.Id == 1);
        Assert.Equal("Construction Site Z - Test Yard", machine.Location);
    }

    [Fact]
    public async Task UpdateMachineLocation_Returns404_WhenMachineDoesNotExist()
    {
        var request = new { location = "Nowhere" };
        var response = await _client.PatchAsJsonAsync("/api/machines/999/location", request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    public static IEnumerable<object[]> InvalidLocations =>
    new List<object[]>
    {
        new object[] { "" },                   // empty
        new object[] { "   " },                // whitespace only
        new object[] { new string('o', 201) } // >200 chars
    };


    [Theory]
    [MemberData(nameof(InvalidLocations))]
    public async Task UpdateMachineLocation_Returns422_ForInvalidLocation(string invalidLocation)
    {
        var request = new { location = invalidLocation };
        var response = await _client.PatchAsJsonAsync("/api/machines/1/location", request);
        Assert.Equal((HttpStatusCode)422, response.StatusCode);
    }

    #endregion
}
