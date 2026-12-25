using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenRoundResultUIController : UIControllerBase
{
	private FengshenTrainAttributesUIController m_attributeCtrl;

	private GameObjectPoolIns m_charPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/ZhouMuGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundNameTxt;

	[AutoBind("./Detail/LevelText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Detail/HeroGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_chiefParent;

	[AutoBind("./Detail/HeroGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_assistParent;

	[AutoBind("./Prefab/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_charPrefab;

	[AutoBind("./Detail/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyParent;

	[AutoBind("./Detail/PropertyGroup/Leadership/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_commandTxt;

	[AutoBind("./Detail/PropertyGroup/Force/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceTxt;

	[AutoBind("./Detail/PropertyGroup/Charm/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charmTxt;

	[AutoBind("./Detail/PropertyGroup/Intelligence/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_intelligenceTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_charPool.Setup(m_charPrefab.gameObject, m_assistParent.gameObject);
		m_attributeCtrl = GameObjectUtility.AddControllerToGameObject<FengshenTrainAttributesUIController>(m_propertyParent.gameObject);
	}

	public UIProcess GetShowUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "ShowSuccess" : "ShowDefeat"));
	}

	public UIProcess GetCloseUIProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close"));
	}

	public void UpdatePanel(FengShenFinalStatisticsInfo p1)
	{
		if (p1 != null)
		{
			m_levelTxt.text = p1.TeamLevel.ToString();
			ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p1.RoundId);
			m_roundNameTxt.text = ConfigDataUtils._0024Shb(configDataFengShenRoundInfo.TitleStrKey);
			m_attributeCtrl.UpdatePanel(p1.TrainingProperties);
			m_commandTxt.text = CharacterUtil.GetCharQualityStr(GetPropertyQuality(p1.RoundId, p1.TrainingProperties, FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command));
			m_forceTxt.text = CharacterUtil.GetCharQualityStr(GetPropertyQuality(p1.RoundId, p1.TrainingProperties, FengShenTrainingPropertyType.FengShenTrainingPropertyType_Intellect));
			m_charmTxt.text = CharacterUtil.GetCharQualityStr(GetPropertyQuality(p1.RoundId, p1.TrainingProperties, FengShenTrainingPropertyType.FengShenTrainingPropertyType_Force));
			m_intelligenceTxt.text = CharacterUtil.GetCharQualityStr(GetPropertyQuality(p1.RoundId, p1.TrainingProperties, FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm));
			GameObject gameObject = m_charPool.Refresh(0, out var p2, m_chiefParent.gameObject);
			UIUtility.SetSmallHeadIcon(gameObject.transform.Find("CharImage").GetComponent<Image>(), gameObject.transform.Find("RarityImage").GetComponent<Image>(), p1.ChiefId, p4: false);
			for (int i = 0; i < p1.SelectedAssists.Count; i++)
			{
				int p3 = p1.SelectedAssists.get_Item(i);
				gameObject = m_charPool.Refresh(i + 1, out p2, m_assistParent.gameObject);
				UIUtility.SetSmallHeadIcon(gameObject.transform.Find("CharImage").GetComponent<Image>(), gameObject.transform.Find("RarityImage").GetComponent<Image>(), p3, p4: false);
			}
			m_charPool.DeactiveFrom(p1.SelectedAssists.Count + 1);
		}
	}

	private CharPropertyQuality GetPropertyQuality(int p1, Dictionary<FengShenTrainingPropertyType, int> p2, FengShenTrainingPropertyType p3)
	{
		if (p2 == null || !p2.ContainsKey(p3))
		{
			return CharPropertyQuality.CharPropertyQuality_D;
		}
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p1);
		if (configDataFengShenRoundInfo == null)
		{
			return CharPropertyQuality.CharPropertyQuality_D;
		}
		int count = configDataFengShenRoundInfo.PropertyGrade.Count;
		if (count > 0 && p2.get_Item(p3) > configDataFengShenRoundInfo.PropertyGrade.get_Item(0))
		{
			return CharPropertyQuality.CharPropertyQuality_A;
		}
		if (count > 1 && p2.get_Item(p3) > configDataFengShenRoundInfo.PropertyGrade.get_Item(1))
		{
			return CharPropertyQuality.CharPropertyQuality_B;
		}
		if (count > 2 && p2.get_Item(p3) > configDataFengShenRoundInfo.PropertyGrade.get_Item(2))
		{
			return CharPropertyQuality.CharPropertyQuality_C;
		}
		return CharPropertyQuality.CharPropertyQuality_D;
	}
}
