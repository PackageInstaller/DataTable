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

	public void UpdateView(ConfigDataXiyouChooseEffectInfo _1, ConfigDataSouShenMonsterRefinerInfo _1)
	{
		EffectInfo = _1;
		RefinerInfo = _1;
		if (_1 != null && _1 != null)
		{
			m_titleText.SetTextSafely(_1.Name);
			m_gradeUpText.SetTextSafely(_1.NormalDesc);
			m_skillNameText.SetTextSafely(_1.Name);
			bool flag = !_1.SpellEffects.IsNullOrEmpty();
			m_costGroup.SetActiveSafely(flag);
			m_passiveTag.SetActiveSafely(!flag);
			m_skillImage.SetSpriteSafely(_1.SepllIcon);
			m_skillDesc.SetTextSafely(_1.SpellEffectDesc);
			m_costNumText.SetTextSafely(_1.MonsterRefinerSpellCost);
			m_remindText.SetTextSafely(_1.SpellEffectDescOutOfBattle);
		}
	}

	public void SetSelected(bool _1, bool _1)
	{
		m_selectObj.SetActiveSafely(_1);
	}
}
