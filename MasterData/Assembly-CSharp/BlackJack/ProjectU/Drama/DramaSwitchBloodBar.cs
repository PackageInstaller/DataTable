using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Drama;

public class DramaSwitchBloodBar : DramaBase
{
	private bool m_isOn;

	public const string IsOnString = "IsOn";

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
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_ShowOrHideSceneBloodUI, m_isOn, BloodShowBit.Drama);
		base.OnStart();
		mbCheckEnd = true;
	}
}
