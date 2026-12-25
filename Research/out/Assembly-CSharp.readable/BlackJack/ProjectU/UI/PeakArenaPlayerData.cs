using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaPlayerData
{
	public string playerId;

	public PeakArenaPlayerType playerType;

	public float spareTime;

	public int winNum;

	public bool isChangeHerosDone;

	public Dictionary<long, PeakArenaHeroData> allHeroDic = new Dictionary<long, PeakArenaHeroData>();

	public List<PeakArenaHeroData> presentHeros = new List<PeakArenaHeroData>();

	public List<long> changeInHeros = new List<long>();

	public List<long> changeOutHeros = new List<long>();

	public List<int> banOpponent = new List<int>();

	public List<int> chooseHeros = new List<int>();

	public FormationPlayerInfo playerInfo;

	public void Clear()
	{
		allHeroDic.Clear();
		presentHeros.Clear();
		banOpponent.Clear();
		changeInHeros.Clear();
		changeOutHeros.Clear();
		chooseHeros.Clear();
		winNum = 0;
		spareTime = 0f;
		isChangeHerosDone = false;
		playerInfo = null;
	}
}
