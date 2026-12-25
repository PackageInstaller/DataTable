using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LianYaoFurnaceItemUI : UIControllerBase
{
	public bool m_isSelect;

	public CommonUIStateController m_mainState;

	public ButtonEx m_mainBtn;

	public DemonRefiningFurnace m_furnace;

	public LianYaoOrderItemUI m_orderItemUI;

	public float m_percent;

	[AutoBind("./SlotState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomState;

	[AutoBind("./TopPart", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topState;

	[AutoBind("./UnderPart/FireLevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fireLevelState;

	[AutoBind("./ItemState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./ItemState/OderItemDumy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_orderItemDummy;

	[AutoBind("./CompleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_completeButton;

	[AutoBind("./TopPart/CompleteOrCancelGroup/GiveUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./TopPart/DifficultyState/ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyTipShowUIState;

	[AutoBind("./TopPart/QualityState/ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreTipShowUIState;

	[AutoBind("./TopPart/DifficultyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyState;

	[AutoBind("./TopPart/QualityState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreQualityState;

	[AutoBind("./TopPart/QualityState/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addScoreText;

	[AutoBind("./UnderPart/FireLevelGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_progressBarUIState;

	[AutoBind("./UnderPart/FireLevelGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBarImage;

	[AutoBind("./UnderPart/FireLevelGroup/BorderGroup/LineImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fireLine1;

	[AutoBind("./UnderPart/FireLevelGroup/BorderGroup/LineImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fireLine2;

	[AutoBind("./UnderPart/FireLevelGroup/BorderGroup/LineImage3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fireLine3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainState = GetComponent<CommonUIStateController>();
		m_mainBtn = GetComponent<ButtonEx>();
		m_difficultyTipShowUIState.SetToUIStateExtra("Show", p2: true);
	}

	public void BindOrderItemUI(GameObject p1)
	{
		GameObject gameObject = Object.Instantiate(p1, m_orderItemDummy.transform);
		gameObject.transform.localPosition = Vector3.zero;
		m_orderItemUI = GameObjectUtility.AddControllerToGameObject<LianYaoOrderItemUI>(gameObject);
	}

	public void SetData(DemonRefiningFurnace p1)
	{
		m_furnace = p1;
		m_furnace.EventOnFurnaceStateUpdate += FurnaceStateUpdate;
		m_orderItemUI.SetFurnaceItemData(m_furnace);
	}

	public void SetSelect(bool p1)
	{
		if (p1 != m_isSelect)
		{
			m_mainState.SetToUIStateExtra(p1 ? "Select" : "Normal");
			m_isSelect = p1;
		}
	}

	public void FurnaceStateUpdate(DemonRefiningFurnace p1, DemonRefiningFurnace.State p2)
	{
		switch (p1.m_state)
		{
		case DemonRefiningFurnace.State.Idle:
			m_bottomState.SetToUIStateExtra("Empty", p2: true, p3: false);
			m_itemState.SetToUIStateExtra("EmptyOrDoing", p2: true, p3: false);
			m_completeButton.SetActiveSafely(p2: false);
			break;
		case DemonRefiningFurnace.State.Refining:
			m_bottomState.SetToUIStateExtra("NormalCompleteOrDoing", p2: true, p3: false);
			m_itemState.SetToUIStateExtra("EmptyOrDoing", p2: true, p3: false);
			m_completeButton.SetActiveSafely(p2: false);
			break;
		case DemonRefiningFurnace.State.Complete:
			m_bottomState.SetToUIStateExtra("NormalCompleteOrDoing", p2: true, p3: false);
			m_itemState.SetToUIStateExtra("NormalComplete", p2: true, p3: false);
			m_completeButton.SetActiveSafely(p2: true);
			break;
		case DemonRefiningFurnace.State.Failure:
			m_bottomState.SetToUIStateExtra("FireComplete", p2: true, p3: false);
			m_itemState.SetToUIStateExtra("FireComplete", p2: true, p3: false);
			m_completeButton.SetActiveSafely(p2: false);
			break;
		}
		RefreshFireLevelUI();
	}

	public void ShowChangeFireLevelUI(bool p1)
	{
		m_difficultyState.SetToUIStateExtra(p1 ? "Up" : "Down");
		m_difficultyTipShowUIState.SetToUIStateExtra("Show");
	}

	public void RefreshFireLevelUI()
	{
		if (m_furnace.m_state == DemonRefiningFurnace.State.Idle)
		{
			m_fireLevelState.SetActiveSafely(p2: false);
			return;
		}
		m_fireLevelState.SetActiveSafely(p2: true);
		switch (m_furnace.m_fireLevel)
		{
		case RefineDemonFireLevel.RefineDemonFireLevel_LowFire:
			m_fireLevelState.SetToUIStateExtra("Easy", p2: true);
			break;
		case RefineDemonFireLevel.RefineDemonFireLevel_MediumFire:
			m_fireLevelState.SetToUIStateExtra("Normal", p2: true);
			break;
		case RefineDemonFireLevel.RefineDemonFireLevel_HighFire:
			m_fireLevelState.SetToUIStateExtra("Difficult", p2: true);
			break;
		}
		SetProgressStageUI();
	}

	public void ShowAddScoreUI(Rarity p1, int p2)
	{
		switch (p1)
		{
		case Rarity.Rarity_SSR:
			m_scoreQualityState.SetToUIStateExtra("SSR");
			break;
		case Rarity.Rarity_SR:
			m_scoreQualityState.SetToUIStateExtra("SR");
			break;
		case Rarity.Rarity_R:
			m_scoreQualityState.SetToUIStateExtra("R");
			break;
		case Rarity.Rarity_N:
			m_scoreQualityState.SetToUIStateExtra("N");
			break;
		}
		m_addScoreText.text = $"+{p2.ToString()}";
		m_scoreTipShowUIState.SetToUIStateExtra("Show");
	}

	public void SetProgressStageUI()
	{
		if (m_furnace.m_state == DemonRefiningFurnace.State.Idle)
		{
			m_fireLine1.SetActiveSafely(p2: false);
			m_fireLine2.SetActiveSafely(p2: false);
			m_fireLine3.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataRefineDemonOrderRecipeFireInfo configDataRefineDemonOrderRecipeFireInfo = m_furnace._0024tSc();
		m_fireLine1.SetActiveSafely(p2: true);
		m_fireLine1.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		int num = 0;
		switch (m_furnace.m_fireLevel)
		{
		case RefineDemonFireLevel.RefineDemonFireLevel_LowFire:
			m_fireLine2.SetActiveSafely(p2: true);
			m_fireLine3.SetActiveSafely(p2: false);
			m_fireLine2.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
			break;
		case RefineDemonFireLevel.RefineDemonFireLevel_MediumFire:
			m_fireLine2.SetActiveSafely(p2: true);
			m_fireLine3.SetActiveSafely(p2: true);
			num = LianYaoHelper.GetOverFireSeconds() + configDataRefineDemonOrderRecipeFireInfo.MediumFireRefineTime.get_Item(1);
			m_fireLine2.transform.localRotation = Quaternion.Euler(0f, 0f, 360f * (float)configDataRefineDemonOrderRecipeFireInfo.MediumFireRefineTime.get_Item(0) / (float)num);
			m_fireLine3.transform.localRotation = Quaternion.Euler(0f, 0f, 360f * (float)configDataRefineDemonOrderRecipeFireInfo.MediumFireRefineTime.get_Item(1) / (float)num);
			break;
		case RefineDemonFireLevel.RefineDemonFireLevel_HighFire:
			m_fireLine2.SetActiveSafely(p2: true);
			m_fireLine3.SetActiveSafely(p2: true);
			num = LianYaoHelper.GetOverFireSeconds() + configDataRefineDemonOrderRecipeFireInfo.HighFireRefineTime.get_Item(1);
			m_fireLine2.transform.localRotation = Quaternion.Euler(0f, 0f, 360f * (float)configDataRefineDemonOrderRecipeFireInfo.HighFireRefineTime.get_Item(0) / (float)num);
			m_fireLine3.transform.localRotation = Quaternion.Euler(0f, 0f, 360f * (float)configDataRefineDemonOrderRecipeFireInfo.HighFireRefineTime.get_Item(1) / (float)num);
			break;
		}
	}

	public void RefreshFurnaceProgressUI()
	{
		switch (m_furnace.m_state)
		{
		case DemonRefiningFurnace.State.Idle:
			m_percent = 0f;
			m_progressBarImage.fillAmount = 0f;
			break;
		case DemonRefiningFurnace.State.Refining:
			m_progressBarUIState.SetToUIStateExtra("Doing", p2: false, p3: false);
			m_progressBarImage.fillAmount = (m_percent = m_furnace._0024sSc());
			break;
		case DemonRefiningFurnace.State.Complete:
			m_progressBarUIState.SetToUIStateExtra("Complete", p2: false, p3: false);
			m_progressBarImage.fillAmount = (m_percent = m_furnace._0024sSc());
			m_completeButton.SetActiveSafely(m_furnace._0024PSc() != null);
			break;
		case DemonRefiningFurnace.State.Failure:
			m_progressBarUIState.SetToUIStateExtra("Over", p2: false, p3: false);
			m_progressBarImage.fillAmount = (m_percent = m_furnace._0024sSc());
			break;
		}
		RefreshTopUI();
	}

	public void RefreshTopUI()
	{
		if (m_furnace.m_state == DemonRefiningFurnace.State.Idle)
		{
			m_topState.SetToUIStateExtra("Empty");
			return;
		}
		if (m_furnace._0024PSc() == null)
		{
			m_topState.SetToUIStateExtra("Cancel");
			return;
		}
		switch (m_furnace.m_state)
		{
		case DemonRefiningFurnace.State.Refining:
			m_topState.SetToUIStateExtra("Empty");
			break;
		case DemonRefiningFurnace.State.Complete:
			m_topState.SetToUIStateExtra("NormalComplete");
			break;
		case DemonRefiningFurnace.State.Failure:
			m_topState.SetToUIStateExtra("FireComplete");
			break;
		}
	}
}
