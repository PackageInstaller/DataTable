using System.Collections.Generic;

namespace CustomGamePlay;

public class IOccupyCompeteData
{
	public float time;

	public bool isStart;

	public int totalPeople;

	public int realPeople;

	public float victoryValue;

	public int occupyBelong;

	public int competeBelong;

	public bool inOverTime;

	public Dictionary<uint, int> playerMemberCount = new Dictionary<uint, int>();

	public Dictionary<uint, int> botMemberCount = new Dictionary<uint, int>();

	public Dictionary<uint, int> playerDeadTotalCount = new Dictionary<uint, int>();

	public Dictionary<uint, int> botDeadTotalCount = new Dictionary<uint, int>();
}
