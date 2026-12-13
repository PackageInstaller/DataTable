using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceTreasureUIController : UIControllerBase
{
	private XuanYuanEventSkillReplacePanelUIController m_replaceCtrl;

	private CommonSkillSimpleDescUIController m_skillDetailCtrl;

	private List<XuanYuanEventChoiceTreasureItemUIController> m_treasureCtrls = new List<XuanYuanEventChoiceTreasureItemUIController>(3);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/TeamDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamDetailBtn;

	[AutoBind("./Detail/RefreshButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_refreshBtn;

	[AutoBind("./Detail/RefreshButton/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_refreshCurrTxt;

	[AutoBind("./Detail/RefreshButton/RemainText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_refreshCountTxt;

	[AutoBind("./Detail/SkillReplacePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillReplacePanel;

	[AutoBind("./Detail/TreasureGroup/Treasure2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasure1;

	[AutoBind("./Detail/TreasureGroup/Treasure1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasure2;

	[AutoBind("./Detail/TreasureGroup/Treasure3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasure3;

	public event Action<int> EventOnSelectTreasure;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_replaceCtrl = GameObjectUtility.AddControllerToGameObject<XuanYuanEventSkillReplacePanelUIController>(m_skillReplacePanel);
		m_replaceCtrl.SetButtonClickListener("m_confirmBtn", OnChangeSkillConfirmBtnClick);
		m_replaceCtrl.SetButtonClickListener("m_closeBtn", OnCloseReplacePanelClick);
		m_replaceCtrl.SetButtonClickListener("m_backBtn", OnCloseReplacePanelClick);
		m_treasureCtrls.Add(GameObjectUtility.AddControllerToGameObject<XuanYuanEventChoiceTreasureItemUIController>(m_treasure1));
		m_treasureCtrls.Add(GameObjectUtility.AddControllerToGameObject<XuanYuanEventChoiceTreasureItemUIController>(m_treasure2));
		m_treasureCtrls.Add(GameObjectUtility.AddControllerToGameObject<XuanYuanEventChoiceTreasureItemUIController>(m_treasure3));
		foreach (XuanYuanEventChoiceTreasureItemUIController treasureCtrl in m_treasureCtrls)
		{
			treasureCtrl.SetButtonClickListener("m_confirmBtn", OnTreasureConfirmBtnClick);
			treasureCtrl.SetButtonClickListener("m_clickBtn", OnTreasureSelectBtnClick);
			treasureCtrl.SetButtonClickListener("m_skillDetailBtn", OnSkillDetailBtnClick);
		}
	}

	public void UpdateTreasure(int _1, List<int> _1)
	{
		int count = m_treasureCtrls.Count;
		int num = _1?.Count ?? 0;
		for (int i = 0; i < count; i++)
		{
			XuanYuanEventChoiceTreasureItemUIController xuanYuanEventChoiceTreasureItemUIController = m_treasureCtrls.get_Item(i);
			xuanYuanEventChoiceTreasureItemUIController.SetActiveSafely(i < num);
			if (i < num)
			{
				xuanYuanEventChoiceTreasureItemUIController.m_stateCtrl.SetToUIStateExtra("Normal");
				xuanYuanEventChoiceTreasureItemUIController.UpdateTreasure(_1, (i < num) ? _1.get_Item(i) : 0);
			}
		}
		UpdateRefreshInfo(_1);
	}

	private void UpdateRefreshInfo(int _1)
	{
		if (null == m_refreshCurrTxt && null == m_refreshCountTxt)
		{
			return;
		}
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (climbTowerGame != null && configDataClimbTowerGameInfo != null)
		{
			int treasureCardDropRefreshCount = climbTowerGame.GetTreasureCardDropRefreshCount();
			CurrencyCost currencyCost = ((configDataClimbTowerGameInfo.TreasureCardDropRefreshCost.Count > 0) ? configDataClimbTowerGameInfo.TreasureCardDropRefreshCost.get_Item(0) : null);
			int num = ((currencyCost != null) ? climbTowerGame.GetGameCurrencyCount(currencyCost.CurrencyType) : 0);
			int num2 = currencyCost?.Count ?? 0;
			if (null != m_refreshCountTxt)
			{
				m_refreshCountTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanSwordCardRefreshTimes), " : " + treasureCardDropRefreshCount);
			}
			if (null != m_refreshCurrTxt)
			{
				m_refreshCurrTxt.text = $"{num2}/{num}";
			}
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnChangeSkillConfirmBtnClick(UIControllerBase _1)
	{
		m_replaceCtrl.m_stateCtrl.SetToUIStateExtra("Close");
		m_replaceCtrl.SetActiveSafely(_1: false);
		if (EventOnSelectTreasure != null)
		{
			EventOnSelectTreasure(m_replaceCtrl.m_treasureId);
		}
	}

	private void OnCloseReplacePanelClick(UIControllerBase _1)
	{
		m_replaceCtrl.m_stateCtrl.SetToUIStateExtra("Close");
		m_replaceCtrl.SetActiveSafely(_1: false);
	}

	private void OnTreasureConfirmBtnClick(UIControllerBase _1)
	{
		XuanYuanEventChoiceTreasureItemUIController xuanYuanEventChoiceTreasureItemUIController = _1 as XuanYuanEventChoiceTreasureItemUIController;
		if (!(null == xuanYuanEventChoiceTreasureItemUIController))
		{
			if (xuanYuanEventChoiceTreasureItemUIController.m_replaceSkillId > 0 && xuanYuanEventChoiceTreasureItemUIController.m_skillId > 0)
			{
				m_replaceCtrl.m_stateCtrl.SetToUIStateExtra("Show");
				m_replaceCtrl.SetActiveSafely(_1: true);
				m_replaceCtrl.Show(xuanYuanEventChoiceTreasureItemUIController.m_replaceSkillId, xuanYuanEventChoiceTreasureItemUIController.m_skillId, xuanYuanEventChoiceTreasureItemUIController.m_treasureId);
			}
			else if (EventOnSelectTreasure != null)
			{
				EventOnSelectTreasure(xuanYuanEventChoiceTreasureItemUIController.m_treasureId);
			}
		}
	}

	private void OnTreasureSelectBtnClick(UIControllerBase _1)
	{
		foreach (XuanYuanEventChoiceTreasureItemUIController treasureCtrl in m_treasureCtrls)
		{
			if (treasureCtrl.gameObject.activeSelf)
			{
				treasureCtrl.m_stateCtrl.SetToUIStateExtra((_1 == treasureCtrl) ? "Selected" : "Normal");
			}
		}
	}

	private void OnSkillDetailBtnClick(UIControllerBase _1)
	{
		XuanYuanEventChoiceTreasureItemUIController xuanYuanEventChoiceTreasureItemUIController = _1 as XuanYuanEventChoiceTreasureItemUIController;
		if (!(null == xuanYuanEventChoiceTreasureItemUIController) && xuanYuanEventChoiceTreasureItemUIController.m_skillId > 0)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(xuanYuanEventChoiceTreasureItemUIController.m_skillId);
			ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(xuanYuanEventChoiceTreasureItemUIController.m_skillId);
			SkillTypeEnum skillTypeEnum = ((configDataSkillInfo != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			ShowSkillDetail(xuanYuanEventChoiceTreasureItemUIController.m_skillId, skillTypeEnum, _1.transform);
		}
	}

	private void ShowSkillDetail(int _1, SkillTypeEnum _1, Transform _1)
	{
		if (null == m_skillDetailCtrl)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SkillDescUIPrefab.prefab"));
			m_skillDetailCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillSimpleDescUIController>(gameObject);
			m_skillDetailCtrl.m_skillDescPanelRight.transform.Find("MidSkillNameText").SetActiveSafely(_1: true);
		}
		Vector2 anchoredPosition = Vector2.zero;
		if (m_treasureCtrls.get_Item(0).transform == _1)
		{
			anchoredPosition = new Vector2(-500f, 0f);
		}
		m_skillDetailCtrl.transform.SetParent(_1.parent.parent, worldPositionStays: false);
		m_skillDetailCtrl.SetActiveSafely(_1: true);
		m_skillDetailCtrl.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
		m_skillDetailCtrl.ShowDesc(_1, _1);
		m_skillDetailCtrl.m_skillDescPanelRight.transform.Find("MidSkillNameText").GetComponent<Text>().text = m_skillDetailCtrl.m_skillDescPanelRight.transform.Find("SkillNameText").GetComponent<Text>().text;
		SkillDescInternalUIControllder component = m_skillDetailCtrl.m_skillDescPanelRight.GetComponent<SkillDescInternalUIControllder>();
		component.m_costGroup.SetActiveSafely(_1: false);
		component.m_costSpendText.SetActiveSafely(_1: false);
		component.m_nameText.SetActiveSafely(_1: false);
	}
}
