namespace CityFuture.Simulation
{
	public abstract class SimulationSystem : ISimulationSystem
	{
		protected CitySimulation Simulation { get; private set; }

		public virtual void Initialize(CitySimulation simulation)
		{
			Simulation = simulation;
		}

		public abstract void Tick(SimulationTime time);
	}
}
