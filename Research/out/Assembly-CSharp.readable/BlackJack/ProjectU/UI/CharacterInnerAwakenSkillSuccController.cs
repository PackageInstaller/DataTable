using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterInnerAwakenSkillSuccController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/DescText ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Detail/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Detail/SkillDummy/SkillItemUIPrefab/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillIcon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(() =>
		{
			m_stateCtrl.SetToUIStateExtra("Close");
		});
	}

	public void UpdateView(int p1, int p2, int p3, SkillTypeEnum p4)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p1, p2);
		if (configDataInnerForceArcaneSkillInfo != null)
		{
			SkillUIInfo skillUIInfo = new SkillUIInfo(p3, p4);
			IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(p1);
			m_skillIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(staticActor, skillUIInfo.m_icon));
			m_nameTxt.text = skillUIInfo.m_name;
			m_levelTxt.text = ((p3 == configDataInnerForceArcaneSkillInfo.Skill2) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill2) : ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerForceSkill1));
		}
	}
}
