using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class RogueLikeDungeon : UIOptions
{
	public int m_Dungeon_Type;

	public int m_Dungeon_Succ;

	public int m_Dungeon_Integral;

	public Rewards m_Dungeon_Rewards;

	public List<int> m_Dungeon_Carps;

	public List<int> m_Dungeon_Dragons;

	public Action beforeInsideRestart;

	public Action<int, object> onInsideRestartRespondReceived;

	public override void OnReset()
	{
		base.OnReset();
		m_Dungeon_Type = 0;
		m_Dungeon_Succ = 0;
		m_Dungeon_Integral = 0;
		m_Dungeon_Rewards = new Rewards();
		m_Dungeon_Carps = new List<int>();
		m_Dungeon_Dragons = new List<int>();
	}
}
