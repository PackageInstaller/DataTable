using System.Collections.Generic;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaSwitchCharacter : DramaBase
{
	private bool m_isOn;

	private List<int> m_actIds = new List<int>();

	public const string IsOnString = "IsOn";

	public void SetActorIds(List<int> p1)
	{
		m_actIds = p1;
	}

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "IsOn")
		{
			p2 = m_isOn;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "IsOn")
		{
			m_isOn = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		if (m_isOn)
		{
			BattleSceneActorManager.Instance.ShowBattleSceneActorExcept(m_actIds);
		}
		else
		{
			BattleSceneActorManager.Instance.HideBattleSceneActorExcept(m_actIds);
		}
		base.OnStart();
		mbCheckEnd = true;
	}
}
