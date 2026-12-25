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

	public void UpdateCostInfo(int p1, SkillTypeEnum p2, bool p3)
	{
		SkillUIInfo skillUIInfo = new SkillUIInfo(p1, p2);
		m_titleStateCtrl.SetToUIStateExtra((!p3) ? "Consume" : "Tianfu", p2: true);
		if (!p3)
		{
			m_costText.text = skillUIInfo.m_skillCost.ToString();
			m_costGroup.SetActiveSafely(skillUIInfo.m_skillCost > 0);
		}
	}

	public override void UpdateBuffPanel(int p1)
	{
		base.UpdateBuffPanel(p1);
		m_titleStateCtrl.SetToUIStateExtra("None");
	}
}
