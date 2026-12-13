using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectAssistItemUIController : UIControllerBase
{
	private FengShenHeroDetailHeadUIController m_headCtrl;

	public CharacterShowInfo ShowInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charInfoObject;

	[AutoBind("./DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailBtn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameTxt;

	[AutoBind("./ScrollView/Viewport/Content/SkillDescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDescTxt;

	public event Action<CharacterShowInfo> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_headCtrl = GameObjectUtility.AddControllerToGameObject<FengShenHeroDetailHeadUIController>(m_charInfoObject);
		m_selectBtn.onClick.AddListener(OnSelectBtnClick);
		m_detailBtn.onClick.AddListener(OnDetailButtonClick);
	}

	public void SetHeroInfo(CharacterShowInfo _1)
	{
		ShowInfo = _1;
		m_headCtrl.SetHeroInfo(_1);
		m_nameTxt.text = ConfigDataUtils._0024MGb(_1.m_confInfo.NameStrKey);
		ConfigDataFengShenAssistInfo configDataFengShenAssistInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistInfo(_1.m_confInfo.ID);
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ((configDataFengShenAssistInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(configDataFengShenAssistInfo.TrainingSkill));
		if (configDataFengShenEffectGroupInfo != null)
		{
			m_skillNameTxt.text = ConfigDataUtils._0024MGb(configDataFengShenEffectGroupInfo.EffectNameStrKey);
			m_skillDescTxt.text = ConfigDataUtils._0024MGb(configDataFengShenEffectGroupInfo.EffectDescStrKey);
		}
	}

	public void SelectHeroInfo(CharacterShowInfo _1)
	{
		if (null != m_mainStateController && gameObject.activeSelf)
		{
			m_mainStateController.SetToUIStateExtra((ShowInfo == _1) ? "Select" : "Normal");
		}
	}

	private void OnDetailButtonClick()
	{
		FengShenHeroDetailUITask.StartUITask(null, ShowInfo.m_info);
	}

	private void OnSelectBtnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(ShowInfo);
		}
	}
}
