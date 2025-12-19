namespace CityFuture.Simulation
{
	public interface ISimulationSystem
	{
		void Initialize(CitySimulation simulation);
		void Tick(SimulationTime time);
	}
}
