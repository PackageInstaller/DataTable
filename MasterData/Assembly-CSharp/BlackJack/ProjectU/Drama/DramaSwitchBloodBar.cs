using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Drama;

public class DramaSwitchBloodBar : DramaBase
{
	private bool m_isOn;

	public const string IsOnString = "IsOn";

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
		Singleton<EventManager>.Instance._0024cOb(EventID.Battle_ShowOrHideSceneBloodUI, m_isOn, BloodShowBit.Drama);
		base.OnStart();
		mbCheckEnd = true;
	}
}
