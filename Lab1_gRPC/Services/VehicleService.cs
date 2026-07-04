using Grpc.Core;
using ITI.FleetPulse.VehicleService.Protos;
using System.Collections.Concurrent;

namespace FleetPulse.VehicleService.Services;

public class VehicleService : VehicleOperationsService.VehicleOperationsServiceBase
{
    private static readonly ConcurrentDictionary<string, Vehicle> _vehicles = new();

    public override Task<VehicleReply> RegisterVehicle(RegisterVehicleRequest request, ServerCallContext context)
    {
        var vehicle = new Vehicle
        {
            VehicleId = Guid.NewGuid().ToString(),
            PlateNumber = request.PlateNumber,
            VehicleType = request.VehicleType,
            CapacityKg = request.CapacityKg,
            IsActive = true
        };

        _vehicles[vehicle.VehicleId] = vehicle;

        return Task.FromResult(new VehicleReply { Vehicle = vehicle });
    }

    public override Task<VehicleReply> GetVehicle(GetVehicleRequest request, ServerCallContext context)
    {
        if (!_vehicles.TryGetValue(request.VehicleId, out var vehicle))
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Vehicle with id {request.VehicleId} not found."));
        }

        return Task.FromResult(new VehicleReply { Vehicle = vehicle });
    }
}
