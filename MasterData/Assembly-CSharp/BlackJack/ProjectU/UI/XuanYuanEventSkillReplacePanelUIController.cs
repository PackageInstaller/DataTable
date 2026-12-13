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

	public void Show(int _1, int _1, int _1)
	{
		m_treasureId = _1;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		SkillTypeEnum skillTypeEnum = ((configDataSkillInfo != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
		ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		SkillTypeEnum skillTypeEnum2 = ((configDataSkillInfo2 != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
		SkillUIInfo skillUIInfo = new SkillUIInfo(_1, skillTypeEnum);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, null, m_nameText, m_skillDesc);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo, m_cdText, m_typeText, m_skillRangeText, m_skillSelectRangeText);
		SkillUIInfo skillUIInfo2 = new SkillUIInfo(_1, skillTypeEnum2);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo2, null, m_nameTextR, m_skillDescR);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(skillUIInfo2, m_cdTextR, m_typeTextR, m_skillRangeTextR, m_skillSelectRangeTextR);
	}
}
