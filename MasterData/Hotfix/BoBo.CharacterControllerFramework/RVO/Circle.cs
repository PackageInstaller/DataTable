using System;
using System.Collections.Generic;

namespace RVO;

internal class Circle
{
	private IList<Vector2> goals;

	private Circle()
	{
		goals = new List<Vector2>();
	}

	private void setupScenario()
	{
		Simulator.Instance.setTimeStep(0.25f);
		Simulator.Instance.setAgentDefaults(15f, 10, 10f, 10f, 1.5f, 2f, new Vector2(0f, 0f));
		for (int i = 0; i < 250; i++)
		{
			Simulator.Instance.addAgent(200f * new Vector2((float)Math.Cos((double)((float)i * 2f) * Math.PI / 250.0), (float)Math.Sin((double)((float)i * 2f) * Math.PI / 250.0)));
			goals.Add(-Simulator.Instance.getAgentPosition(i));
		}
	}

	private void updateVisualization()
	{
		Console.Write(Simulator.Instance.getGlobalTime());
		for (int i = 0; i < Simulator.Instance.getNumAgents(); i++)
		{
			Console.Write(" {0}", Simulator.Instance.getAgentPosition(i));
		}
		Console.WriteLine();
	}

	private void setPreferredVelocities()
	{
		for (int i = 0; i < Simulator.Instance.getNumAgents(); i++)
		{
			Vector2 vector = goals.get_Item(i) - Simulator.Instance.getAgentPosition(i);
			if (RVOMath.absSq(vector) > 1f)
			{
				vector = RVOMath.normalize(vector);
			}
			Simulator.Instance.setAgentPrefVelocity(i, vector);
		}
	}

	private bool reachedGoal()
	{
		for (int i = 0; i < Simulator.Instance.getNumAgents(); i++)
		{
			if (RVOMath.absSq(Simulator.Instance.getAgentPosition(i) - goals.get_Item(i)) > Simulator.Instance.getAgentRadius(i) * Simulator.Instance.getAgentRadius(i))
			{
				return false;
			}
		}
		return true;
	}

	public static void Main(string[] args)
	{
		Circle circle = new Circle();
		circle.setupScenario();
		do
		{
			circle.updateVisualization();
			circle.setPreferredVelocities();
			Simulator.Instance.doStep();
		}
		while (!circle.reachedGoal());
	}
}
