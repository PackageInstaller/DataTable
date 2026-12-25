using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganPanelUIController : SBSectSkillPanelUIController
{
	[AutoBind("./UnLock", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockTipRoot;

	[AutoBind("./UnLock/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTip;

	[AutoBind("./DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_descText;

	protected override UnderscoreLinkText DescText => m_descText;

	public override void UpdateSkillPanel(int p1, SkillTypeEnum p2)
	{
		base.UpdateSkillPanel(p1, p2);
		UpdateLockTip(p1: true, 0);
	}

	public override void UpdateBuffPanel(int p1)
	{
		base.UpdateBuffPanel(p1);
		m_unlockTipRoot.SetActiveSafely(p2: false);
	}

	public void UpdateLockTip(bool p1, int p2)
	{
		m_unlockTipRoot.SetActiveSafely(!p1);
		if (!p1)
		{
			m_unlockTip.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectOrganSkillDetailLockTip), p2);
		}
	}
}
