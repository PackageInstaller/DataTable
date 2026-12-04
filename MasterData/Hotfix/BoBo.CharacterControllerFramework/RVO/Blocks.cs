using System;
using System.Collections.Generic;

namespace RVO;

internal class Blocks
{
	private IList<Vector2> goals;

	private Random random;

	private Blocks()
	{
		goals = new List<Vector2>();
		random = new Random();
	}

	private void setupScenario()
	{
		Simulator.Instance.setTimeStep(0.25f);
		Simulator.Instance.setAgentDefaults(15f, 10, 5f, 5f, 2f, 2f, new Vector2(0f, 0f));
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				Simulator.Instance.addAgent(new Vector2(55f + (float)i * 10f, 55f + (float)j * 10f));
				goals.Add(new Vector2(-75f, -75f));
				Simulator.Instance.addAgent(new Vector2(-55f - (float)i * 10f, 55f + (float)j * 10f));
				goals.Add(new Vector2(75f, -75f));
				Simulator.Instance.addAgent(new Vector2(55f + (float)i * 10f, -55f - (float)j * 10f));
				goals.Add(new Vector2(-75f, 75f));
				Simulator.Instance.addAgent(new Vector2(-55f - (float)i * 10f, -55f - (float)j * 10f));
				goals.Add(new Vector2(75f, 75f));
			}
		}
		IList<Vector2> list = new List<Vector2>();
		list.Add(new Vector2(-10f, 40f));
		list.Add(new Vector2(-40f, 40f));
		list.Add(new Vector2(-40f, 10f));
		list.Add(new Vector2(-10f, 10f));
		Simulator.Instance.addObstacle(list);
		IList<Vector2> list2 = new List<Vector2>();
		list2.Add(new Vector2(10f, 40f));
		list2.Add(new Vector2(10f, 10f));
		list2.Add(new Vector2(40f, 10f));
		list2.Add(new Vector2(40f, 40f));
		Simulator.Instance.addObstacle(list2);
		IList<Vector2> list3 = new List<Vector2>();
		list3.Add(new Vector2(10f, -40f));
		list3.Add(new Vector2(40f, -40f));
		list3.Add(new Vector2(40f, -10f));
		list3.Add(new Vector2(10f, -10f));
		Simulator.Instance.addObstacle(list3);
		IList<Vector2> list4 = new List<Vector2>();
		list4.Add(new Vector2(-10f, -40f));
		list4.Add(new Vector2(-10f, -10f));
		list4.Add(new Vector2(-40f, -10f));
		list4.Add(new Vector2(-40f, -40f));
		Simulator.Instance.addObstacle(list4);
		Simulator.Instance.processObstacles();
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
			float num = (float)random.NextDouble() * 2f * MathF.PI;
			float num2 = (float)random.NextDouble() * 0.0001f;
			Simulator.Instance.setAgentPrefVelocity(i, Simulator.Instance.getAgentPrefVelocity(i) + num2 * new Vector2((float)Math.Cos(num), (float)Math.Sin(num)));
		}
	}

	private bool reachedGoal()
	{
		for (int i = 0; i < Simulator.Instance.getNumAgents(); i++)
		{
			if (RVOMath.absSq(Simulator.Instance.getAgentPosition(i) - goals.get_Item(i)) > 400f)
			{
				return false;
			}
		}
		return true;
	}

	public static void Main(string[] args)
	{
		Blocks blocks = new Blocks();
		blocks.setupScenario();
		do
		{
			blocks.updateVisualization();
			blocks.setPreferredVelocities();
			Simulator.Instance.doStep();
		}
		while (!blocks.reachedGoal());
	}
}
