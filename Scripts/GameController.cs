using UnityEngine;
using CityFuture.Agents.Enums;
using CityFuture.Agents.Helpers;
using CityFuture.Agents;
using CityFuture.Buildings.Helpers;
using CityFuture.Buildings.Enums;
using CityFuture.Simulation;

public class GameController : MonoBehaviour
{
	[SerializeField]
	private CitySimulation simulation;

	private void Start()
	{
		if (simulation == null)
		{
			simulation = GetComponent<CitySimulation>();
			if (simulation == null)
			{
				simulation = gameObject.AddComponent<CitySimulation>();
			}
		}

		var agent = (Citizen)AgentFactory.CreateAgent(AgentClass.Adult);
		agent.setAgent_name("Joe Smith");

		AgentFactory.CreateAgent(AgentClass.Adult);

		BuildingFactory.createBuilding(BuildingClass.Residential);
	}
}
