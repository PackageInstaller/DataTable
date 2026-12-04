using System.Collections.Generic;

namespace CustomGamePlay;

public class IOccupyBelongChangeData
{
	public float time;

	public List<uint> totalPeople = new List<uint>();

	public List<uint> totalBot = new List<uint>();

	public int occupyBelong;

	public bool inOverTime;

	public float competeTime;

	public float victoryValue;
}
