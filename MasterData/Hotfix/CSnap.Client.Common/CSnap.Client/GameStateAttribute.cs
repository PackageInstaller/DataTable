using System;

namespace CSnap.Client;

[AttributeUsage(AttributeTargets.Class)]
public class GameStateAttribute : Attribute
{
	public int State { get; set; }

	public GameStateAttribute(int state)
	{
		State = state;
	}
}
