using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenCardLibraryUITask(string _1) : UITask(typeof(SouShenCardLibraryUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshCardList,
		ContainCardListPos
	}

	private static string ParamKey_CardType = "CardType";

	private static string ParamKey_CardId = "CardId";

	private SouShenCardType m_cardType;

	private ENSouShenCardGroupViewType m_viewType;

	private int m_selectCardId;

	private SouShenCardLibraryUIController m_mainCtrl;

	private Dictionary<SouShenCardType, List<int>> m_cardIdDic = new Dictionary<SouShenCardType, List<int>>();

	private List<int> m_panelCostTypes = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenCardLibraryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodCardSynthesisUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenCardLibraryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenCardLibraryUIController"),
			m_ctrlName = "SouShenCardLibraryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SouShenCardLibraryUITask StartUITask(UIIntent _1, SouShenCardType _1, int _1 = 0)
	{
		if (_1 != SouShenCardType.SouShenCardType_Monster && _1 != SouShenCardType.SouShenCardType_Spell)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenCardLibraryUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_CardType, _1);
		uIIntentReturnable.SetParam(ParamKey_CardId, _1);
		SouShenCardLibraryUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as SouShenCardLibraryUITask;
		if (obj == null)
		{
			Debug.LogError("start SouShenCardLibraryUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_composeButton", null);
			m_mainCtrl.SetButtonClickListener("m_viewTypeBtn", null);
			m_mainCtrl.SetButtonClickListener("m_composeItemButton", null);
			m_mainCtrl.SetButtonClickListener("m_cardGroupButton", null);
			m_mainCtrl.EventOnCardItemClick -= OnCardItemClick;
			m_mainCtrl.EventOnCardTypeTabClick -= OnCardTypeButtonClick;
			m_mainCtrl.EventOnChangePanelCost -= OnChgPanelToCostBtnClick;
			m_mainCtrl.EventOnClearPanelCost -= OnClearPanelCostBtnClick;
			SouShenCardLibraryUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Remove(mainCtrl.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillItemClick));
			m_mainCtrl.EventOnContentLinkTextClick -= OnSkillDetailLinkClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenCardLibraryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_composeButton", OnComposeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_viewTypeBtn", OnChgViewTypeBtnClick);
			m_mainCtrl.SetButtonClickListener("m_composeItemButton", OnComposeItemClick);
			m_mainCtrl.SetButtonClickListener("m_cardGroupButton", OnCardGroupButtonClick);
			m_mainCtrl.EventOnCardItemClick += OnCardItemClick;
			m_mainCtrl.EventOnCardTypeTabClick += OnCardTypeButtonClick;
			m_mainCtrl.EventOnChangePanelCost += OnChgPanelToCostBtnClick;
			m_mainCtrl.EventOnClearPanelCost += OnClearPanelCostBtnClick;
			SouShenCardLibraryUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Combine(mainCtrl.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillItemClick));
			m_mainCtrl.EventOnContentLinkTextClick += OnSkillDetailLinkClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_panelCostTypes.Clear();
			m_viewType = ENSouShenCardGroupViewType.Have;
			m_cardIdDic.Clear();
			m_cardIdDic.set_Item(SouShenCardType.SouShenCardType_Monster, new List<int>());
			m_cardIdDic.set_Item(SouShenCardType.SouShenCardType_Spell, new List<int>());
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCardList))
		{
			foreach (SouShenCardType key in m_cardIdDic.Keys)
			{
				GetCardList(key, m_cardIdDic.get_Item(key));
			}
		}
		if (!m_cardIdDic.get_Item(m_cardType).Contains(m_selectCardId))
		{
			m_currPipeLineCtx.ClearUpdateMask(1);
			m_selectCardId = ((m_cardIdDic.get_Item(m_cardType).Count > 0) ? m_cardIdDic.get_Item(m_cardType).get_Item(0) : 0);
		}
	}

	private void GetCardList(SouShenCardType _1, List<int> _1)
	{
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		List<int> _2 = new List<int>();
		ENSouShenCardGroupViewType viewType = m_viewType;
		ENSouShenCardGroupCardType cardType = SouShenUIUtility.GetENCardType(_1);
		SouShenCardGroupEditUtil.GetCardIdList(cardType, ref _2, viewType);
		foreach (int item in _2)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			int cardCost = SouShenCardGroupEditUtil.GetCardCost(item, cardType);
			cardCost = Mathf.Clamp(cardCost, 1, 7);
			if (configDataSouShenCardInfo != null && !configDataSouShenCardInfo.IsDisabled && (m_panelCostTypes == null || m_panelCostTypes.Count == 0 || m_panelCostTypes.Contains(cardCost)))
			{
				_1.Add(item);
			}
		}
		_1.Sort((int num, int num2) =>
		{
			bool flag = SouShenCardGroupEditUtil.HaveCard(num, cardType);
			bool flag2 = SouShenCardGroupEditUtil.HaveCard(num2, cardType);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			int cardCost2 = SouShenCardGroupEditUtil.GetCardCost(num, cardType);
			int cardCost3 = SouShenCardGroupEditUtil.GetCardCost(num2, cardType);
			if (cardCost2 != cardCost3)
			{
				return cardCost2 - cardCost3;
			}
			Rarity cardRarity = SouShenCardGroupEditUtil.GetCardRarity(num, cardType);
			Rarity cardRarity2 = SouShenCardGroupEditUtil.GetCardRarity(num2, cardType);
			return (cardRarity != cardRarity2) ? (cardRarity2 - cardRarity) : (num - num2);
		});
	}

	protected override void UpdateView()
	{
		bool flag = IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCardList) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ContainCardListPos);
		m_mainCtrl.UpdateCardDetail(m_selectCardId);
		m_mainCtrl.UpdateCardList(m_cardType, m_cardIdDic.get_Item(m_cardType), m_panelCostTypes, m_viewType, flag);
		m_mainCtrl.UpdateCardTabList(m_cardType, m_cardIdDic);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnSkillItemClick(int _1, SkillTypeEnum _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnSkillItemClick");
		if (_1 > 0)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_selectCardId);
			m_mainCtrl.ShowSkillDesc(_1, _1, configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character);
		}
	}

	private void OnSkillDetailLinkClick(string _1, string _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnSkillDetailLinkClick");
		if (_1.Equals("skill"))
		{
			int num = int.Parse(_1);
			SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_selectCardId);
			m_mainCtrl.ShowSkillDesc(num, skillTypeEnum, configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character);
		}
		else if (_1.Equals("buff"))
		{
			int num2 = int.Parse(_1);
			m_mainCtrl.ShowBufDesc(num2);
		}
	}

	private void OnChgPanelToCostBtnClick(int _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnChgPanelToCostBtnClick");
		if (m_panelCostTypes.Contains(_1))
		{
			m_panelCostTypes.Remove(_1);
		}
		else
		{
			m_panelCostTypes.Add(_1);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshCardList);
		StartUpdatePipeLine();
	}

	private void OnClearPanelCostBtnClick()
	{
		Debug.Log("SouShenCardLibraryUITask.OnClearPanelCostBtnClick");
		m_panelCostTypes.Clear();
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshCardList);
		StartUpdatePipeLine();
	}

	private void OnCardTypeButtonClick(SouShenCardType _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnCardTypeButtonClick");
		if (m_cardType != _1)
		{
			m_cardType = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCardList);
			StartUpdatePipeLine();
		}
	}

	private void OnCardGroupButtonClick(UIControllerBase _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnCardGroupButtonClick");
		if (!GameStaticVar.gamePlayer._0024wYD(out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else
		{
			SouShenCardGroupSelectUITask.StartUITask(m_currIntent, ENSouShenCardGroupSelectSourceType.Edit);
		}
	}

	private void OnCardItemClick(int _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnCardItemClick");
		if (m_selectCardId != _1)
		{
			m_selectCardId = _1;
			StartUpdatePipeLine();
		}
	}

	private void OnComposeButtonClick(UIControllerBase _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnComposeButtonClick");
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024rzD(m_selectCardId, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		SouShenComposeCardNetTask souShenComposeCardNetTask = new SouShenComposeCardNetTask(m_selectCardId);
		souShenComposeCardNetTask.EventOnStop += (Task task) =>
		{
			SouShenComposeCardNetTask souShenComposeCardNetTask2 = task as SouShenComposeCardNetTask;
			if (souShenComposeCardNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(souShenComposeCardNetTask2.Result, TipWindowUITask.TipType.Normal);
				Debug.LogError("CommonActivityRankUITask.SendRankingListReq fail");
			}
			else
			{
				List<int> list = new List<int> { m_selectCardId };
				SouShenLotteryUITask.StartTask(list, list, false);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshCardList);
				StartUpdatePipeLine();
			}
		};
		souShenComposeCardNetTask.Start();
	}

	private void OnChgViewTypeBtnClick(UIControllerBase _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnChgViewTypeBtnClick");
		if (m_viewType == ENSouShenCardGroupViewType.All)
		{
			m_viewType = ENSouShenCardGroupViewType.Have;
		}
		else
		{
			m_viewType = ENSouShenCardGroupViewType.All;
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshCardList);
		EnablePipelineStateMask(PipeLineStateMaskType.ContainCardListPos);
		StartUpdatePipeLine();
	}

	private void OnComposeItemClick(UIControllerBase _1)
	{
		Debug.Log("SouShenCardLibraryUITask.OnComposeItemClick");
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_selectCardId);
		if (configDataSouShenCardInfo != null && configDataSouShenCardInfo.CanComposed && configDataSouShenCardInfo.ComposeNeedItemNum.Count != 0)
		{
			ComposeItemInfo composeItemInfo = configDataSouShenCardInfo.ComposeNeedItemNum.get_Item(0);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(composeItemInfo.ItemId);
			CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, m_mainCtrl.m_composeItemButton.gameObject);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_cardType = uIIntentCustom.GetStructParam<SouShenCardType>(ParamKey_CardType);
			m_selectCardId = uIIntentCustom.GetStructParam<int>(ParamKey_CardId);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshCardList);
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
