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

	public override void UpdateSkillPanel(int _1, SkillTypeEnum _1)
	{
		base.UpdateSkillPanel(_1, _1);
		UpdateLockTip(_1: true, 0);
	}

	public override void UpdateBuffPanel(int _1)
	{
		base.UpdateBuffPanel(_1);
		m_unlockTipRoot.SetActiveSafely(_1: false);
	}

	public void UpdateLockTip(bool _1, int _1)
	{
		m_unlockTipRoot.SetActiveSafely(!_1);
		if (!_1)
		{
			m_unlockTip.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SBSectOrganSkillDetailLockTip), _1);
		}
	}
}
