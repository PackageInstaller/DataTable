using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouSkillPanelUIController : SBSectSkillPanelUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./ConsumeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./ConsumeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./MiddleGroup/DescView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_descText;

	protected override UnderscoreLinkText DescText => m_descText;

	public void UpdateCostInfo(int _1, SkillTypeEnum _1, bool _1)
	{
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, _1);
		m_titleStateCtrl.SetToUIStateExtra((!_1) ? "Consume" : "Tianfu", true);
		if (!_1)
		{
			m_costText.text = skillUIInfo.m_skillCost.ToString();
			m_costGroup.SetActiveSafely(skillUIInfo.m_skillCost > 0);
		}
	}

	public override void UpdateBuffPanel(int _1)
	{
		base.UpdateBuffPanel(_1);
		m_titleStateCtrl.SetToUIStateExtra("None");
	}
}
