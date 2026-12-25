using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouMonsterRefinerGradeUpItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./TopTitleBG/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gradeUpText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameText;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesc;

	[AutoBind("./RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remindText;

	[AutoBind("./XiYouJiRefinerSkillItemPrefab/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./XiYouJiRefinerSkillItemPrefab/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveTag;

	[AutoBind("./XiYouJiRefinerSkillItemPrefab/FireGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./XiYouJiRefinerSkillItemPrefab/FireGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costNumText;

	public ConfigDataXiyouChooseEffectInfo EffectInfo { get; private set; }

	public ConfigDataSouShenMonsterRefinerInfo RefinerInfo { get; private set; }

	public void UpdateView(ConfigDataXiyouChooseEffectInfo p1, ConfigDataSouShenMonsterRefinerInfo p2)
	{
		EffectInfo = p1;
		RefinerInfo = p2;
		if (p1 != null && p2 != null)
		{
			m_titleText.SetTextSafely(p1.Name);
			m_gradeUpText.SetTextSafely(p1.NormalDesc);
			m_skillNameText.SetTextSafely(p2.Name);
			bool flag = !p2.SpellEffects.IsNullOrEmpty();
			m_costGroup.SetActiveSafely(flag);
			m_passiveTag.SetActiveSafely(!flag);
			m_skillImage.SetSpriteSafely(p2.SepllIcon);
			m_skillDesc.SetTextSafely(p2.SpellEffectDesc);
			m_costNumText.SetTextSafely(p2.MonsterRefinerSpellCost);
			m_remindText.SetTextSafely(p2.SpellEffectDescOutOfBattle);
		}
	}

	public void SetSelected(bool p1, bool p2)
	{
		m_selectObj.SetActiveSafely(p1);
	}
}
