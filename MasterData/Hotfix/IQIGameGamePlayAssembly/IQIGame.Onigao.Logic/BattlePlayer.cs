using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class BattlePlayer : IReusableClass
{
	public long id;

	public ISession session;

	public Battle battle { get; private set; }

	public LogicPlayer logicPlayer { get; private set; }

	public string name { get; private set; }

	public bool isReadyToStart { get; set; }

	public uint MaxStore => 2u;

	public void InitId(long pid, Battle battle)
	{
		id = pid;
		this.battle = battle;
	}

	public void SetLogicPlayer(LogicPlayer logicPlayer)
	{
		this.logicPlayer = logicPlayer;
		logicPlayer.battlePlayer = this;
		name = logicPlayer.name;
	}

	public void OnReset()
	{
		id = 0L;
		session = null;
		battle = null;
		if (logicPlayer != null)
		{
			logicPlayer.battlePlayer = null;
		}
		logicPlayer = null;
		name = null;
		isReadyToStart = false;
	}
}
