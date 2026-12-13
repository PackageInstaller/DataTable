using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicSystemItemUIController : GuildDynamicItemBaseUIController
{
	public Text m_dialogText;

	protected override void Init()
	{
		base.Init();
		m_dialogText = transform.Find("Info/DetailGroup/DialogText").GetComponent<Text>();
	}

	public override void UpdateInfo(GuildMomentInfo _1, bool _1)
	{
		base.UpdateInfo(_1, _1);
		if (_1 is MomentOfSystemLog momentOfSystemLog)
		{
			UpdateSystemTimeTxt();
			m_dialogText.text = momentOfSystemLog.LogInfo._0024fIb();
		}
	}
}
