using System.Collections.Generic;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaSwitchCharacter : DramaBase
{
	private bool m_isOn;

	private List<int> m_actIds = new List<int>();

	public const string IsOnString = "IsOn";

	public void SetActorIds(List<int> _1)
	{
		m_actIds = _1;
	}

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "IsOn")
		{
			_1 = m_isOn;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "IsOn")
		{
			m_isOn = _1;
		}
		base.Set(_1, _1);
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
