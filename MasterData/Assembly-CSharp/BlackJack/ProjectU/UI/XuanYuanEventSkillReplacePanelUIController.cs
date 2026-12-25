using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventSkillReplacePanelUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./SkillGroup/SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./SkillGroup/ScrollView/Viewport/Content/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDesc;

	[AutoBind("./SkillGroup/PropertyGroup/CDGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdText;

	[AutoBind("./SkillGroup/PropertyGroup/TypeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeText;

	[AutoBind("./SkillGroup/PropertyGroup/RangeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeText;

	[AutoBind("./SkillGroup/PropertyGroup/ReachGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillSelectRangeText;

	[AutoBind("./SkillGroup1/SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTextR;

	[AutoBind("./SkillGroup1/ScrollView/Viewport/Content/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDescR;

	[AutoBind("./SkillGroup1/PropertyGroup/CDGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdTextR;

	[AutoBind("./SkillGroup1/PropertyGroup/TypeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeTextR;

	[AutoBind("./SkillGroup1/PropertyGroup/RangeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeTextR;

	[AutoBind("./SkillGroup1/PropertyGroup/ReachGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillSelectRangeTextR;

	public int m_treasureId { get; private set; }

	public void Show(int p1, int p2, int p3)
	{
		m_treasureId = p3;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
		SkillTypeEnum p4 = ((configDataSkillInfo != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
		ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
		ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p2);
		SkillTypeEnum p5 = ((configDataSkillInfo2 != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
		SkillUIInfo p6 = new SkillUIInfo(p1, p4);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p6, null, m_nameText, m_skillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p6, m_cdText, m_typeText, m_skillRangeText, m_skillSelectRangeText);
		SkillUIInfo p7 = new SkillUIInfo(p2, p5);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p7, null, m_nameTextR, m_skillDescR);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(p7, m_cdTextR, m_typeTextR, m_skillRangeTextR, m_skillSelectRangeTextR);
	}
}
