using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelRechargeAnnounceUIController : OPATPanelBaseUIController
{
	public Text m_text;

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			ActivityParam activityParam = _1._0024QIe().OperationalActivityParms.get_Item(0);
			m_text.text = activityParam.P1 + "%";
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_text = transform.Find("Text7").GetComponent<Text>();
	}
}
