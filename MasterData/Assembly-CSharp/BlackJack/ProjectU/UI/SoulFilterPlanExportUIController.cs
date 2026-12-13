using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterPlanExportUIController : UIControllerBase
{
	private List<int> m_selectIdxs = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/LeftGroup/ContentGroup/ToggleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggleAll;

	[AutoBind("./Detail/LeftGroup/ContentGroup/PlanManagement/PlanScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_planItemPool;

	[AutoBind("./Detail/LeftGroup/ContentGroup/PlanManagement/PlanScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_planScrollView;

	[AutoBind("./Detail/LeftGroup/ContentGroup/PlanManagement/PlanScrollView/PlanGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_planItemPrefab;

	[AutoBind("./Detail/RightGroup/MiddleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./Detail/RightGroup/NoneGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	[AutoBind("./exportGroup", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_exportGroupStateCtrl;

	[AutoBind("./exportGroup/BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeExportBtn;

	[AutoBind("./exportGroup/Detail/ImportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_copyBtn;

	[AutoBind("./exportGroup/Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_keyCodeTxt;

	private int MaxCount => ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxExportCount);

	public List<int> SelectIdxs => m_selectIdxs;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_planItemPool.CreatePools();
		m_planItemPool.EventOnPoolObjectCreated += OnPlanItemPoolObjectCreate;
		m_toggleAll.onValueChanged.AddListener((bool flag) =>
		{
			OnToggleAllStateChange(flag);
		});
		m_closeExportBtn.OnClick.AddListener(CloseShareGroup);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(bool _1)
	{
		m_exportGroupStateCtrl.SetActiveSafely(_1: false);
		if (_1)
		{
			m_selectIdxs.Clear();
			m_toggleAll.isOn = false;
		}
		UpdateSelectInfo();
		UpdateLeftScrollView(_1);
	}

	public void ShowExportKey(string _1)
	{
		m_exportGroupStateCtrl.SetToUIStateExtra("Show");
		m_keyCodeTxt.text = _1;
	}

	private void CloseShareGroup()
	{
		m_exportGroupStateCtrl.SetToUIStateExtra("Close");
	}

	private void UpdateLeftScrollView(bool _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int totalCount = projectUPlayerContext.GamePlayer._0024jXd().Count();
			m_planScrollView.totalCount = totalCount;
			if (_1)
			{
				m_planScrollView.RefillCells();
				m_planScrollView.normalizedPosition = Vector2.one;
				return;
			}
			Vector2 normalizedPosition = m_planScrollView.normalizedPosition;
			int num = ((m_planScrollView.StartItemIndex < m_planScrollView.totalCount) ? m_planScrollView.StartItemIndex : 0);
			m_planScrollView.RefillCells(num, _1: false);
			m_planScrollView.normalizedPosition = normalizedPosition;
		}
	}

	private void OnPlanItemPoolObjectCreate(string _1, GameObject _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = GameObjectUtility.AddControllerToGameObject<SoulFilterPlanSimpleItemUIController>(_1);
		soulFilterPlanSimpleItemUIController.Init(soulFilterPlanSimpleItemUIController);
		soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(soulFilterPlanSimpleItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnPlanSimpleItemFill));
		soulFilterPlanSimpleItemUIController.EventOnToggleClick += OnPlanSimpleToggleClick;
	}

	private void OnPlanSimpleToggleClick(bool _1, UIControllerBase _1)
	{
		OnPlanSimpleItemClick(_1);
	}

	private void OnPlanSimpleItemClick(UIControllerBase _1)
	{
		SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = _1 as SoulFilterPlanSimpleItemUIController;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null })
		{
			if (m_selectIdxs.Contains(soulFilterPlanSimpleItemUIController.ItemIndex))
			{
				m_selectIdxs.Remove(soulFilterPlanSimpleItemUIController.ItemIndex);
			}
			else if (m_selectIdxs.Count < MaxCount)
			{
				m_selectIdxs.Add(soulFilterPlanSimpleItemUIController.ItemIndex);
			}
			UpdateSelectInfo();
		}
	}

	private void OnPlanSimpleItemFill(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			IEnumerable<SoulFilterPlanInfo> source = projectUPlayerContext.GamePlayer._0024jXd();
			SoulFilterPlanSimpleItemUIController soulFilterPlanSimpleItemUIController = _1 as SoulFilterPlanSimpleItemUIController;
			soulFilterPlanSimpleItemUIController.UpdateView(source.ElementAt(soulFilterPlanSimpleItemUIController.ItemIndex));
			soulFilterPlanSimpleItemUIController.UpdateToggleState(m_selectIdxs.Contains(soulFilterPlanSimpleItemUIController.ItemIndex), _1: true);
		}
	}

	private void UpdateSelectInfo()
	{
		UpdateText();
		for (int i = 0; i < m_planScrollView.content.childCount; i++)
		{
			SoulFilterPlanSimpleItemUIController component = m_planScrollView.content.GetChild(i).GetComponent<SoulFilterPlanSimpleItemUIController>();
			component.UpdateToggleState(m_selectIdxs.Contains(component.ItemIndex), _1: true);
		}
	}

	private void OnToggleAllStateChange(bool _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int num = projectUPlayerContext.GamePlayer._0024jXd()?.Count() ?? 0;
		if ((_1 && m_selectIdxs.Count >= num) || (!_1 && m_selectIdxs.Count == 0))
		{
			return;
		}
		if (!_1)
		{
			m_selectIdxs.Clear();
		}
		else
		{
			m_selectIdxs.Clear();
			num = Mathf.Min(num, MaxCount);
			for (int i = 0; i < num; i++)
			{
				m_selectIdxs.Add(i);
			}
		}
		UpdateSelectInfo();
	}

	private void UpdateText()
	{
		string text = "<color=#FF0000FF>{0}</color>";
		string text2 = "<color=#FFFFFFFF>{0}</color>";
		string arg = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulFilterPlanTip9), m_selectIdxs.Count, MaxCount);
		m_valueTxt.text = string.Format((m_selectIdxs.Count >= MaxCount) ? text : text2, arg);
	}
}
