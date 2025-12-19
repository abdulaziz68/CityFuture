using CityFuture.Buildings;
using UnityEngine;

namespace CityFuture.Agents
{
	public abstract class Agent : MonoBehaviour
	{
		[SerializeField]
		private int id;
		private Renderer cachedRenderer;

		protected virtual void Awake()
		{
			cachedRenderer = GetComponent<Renderer>();
		}

		// Show the agent on the map
		public void ShowAgent()
		{
			if (cachedRenderer != null)
			{
				cachedRenderer.enabled = true;
			}
		}

		// Hide the agent from the map
		public void HideAgent()
		{
			if (cachedRenderer != null)
			{
				cachedRenderer.enabled = false;
			}
		}

		public void showAgent()
		{
			ShowAgent();
		}

		public void hideAgent()
		{
			HideAgent();
		}

		// Move a given agent to a given Building
		public abstract bool moveAgent(Building origin, Building dest);

		// Move a given agent to a given Building
		public abstract void moveAgent(Vector3 dest);

		#region setter/getter methods
		public int getID()
		{
			return id;
		}

		public void setID(int value)
		{
			id = value;
		}

		public int Id
		{
			get => id;
			set => id = value;
		}
		#endregion

	}
}
