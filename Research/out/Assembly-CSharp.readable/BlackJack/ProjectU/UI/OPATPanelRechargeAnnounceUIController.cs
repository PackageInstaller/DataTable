using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelRechargeAnnounceUIController : OPATPanelBaseUIController
{
	public Text m_text;

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		if (p1 != null)
		{
			ActivityParam activityParam = p1._0024Fke().OperationalActivityParms.get_Item(0);
			m_text.text = activityParam.P1 + "%";
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_text = transform.Find("Text7").GetComponent<Text>();
	}
}
