using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidPrayUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./WishPanel/WishButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_prayBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./WishPanel/BuffGroup/BuffRoot/HeroImageDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_heroImage;

	[AutoBind("./WishPanel/BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buffObj;

	[AutoBind("./WishPanel/BuffGroup/BuffRoot/BuffText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buffText;

	[AutoBind("./Margin/HeroListPanel/HeroListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private EasyObjectPool m_pool;

	public Action actionOnCloseBtnClicked;

	public Action<int> actionOnPrayBtnClicked;

	public Action actionOnExplainBtnClicked;

	private int m_selectActorId = -1;

	private List<int> m_actorIdList = new List<int>();

	private List<int> m_normalActorIdList = new List<int>();

	private List<int> m_deadActorIdList = new List<int>();

	private List<int> m_doneActorIdList = new List<int>();

	private CaveRaidActorUIController m_selectedCtrl;

	private bool isActorSelected => m_selectActorId >= 0;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_prayBtn.onClick.AddListener(OnPrayBtnClicked);
		m_explainBtn.onClick.AddListener(OnExplainBtnClicked);
		m_pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_pool.CreatePools();
	}

	public void UpdateView(MountainEventInfo p1)
	{
		m_heroImage.enabled = false;
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.PrayBuffId);
		m_buffText.text = ((configDataActorBufInfo != null) ? ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey) : string.Empty);
		CollectActors();
		m_scrollRect.totalCount = m_actorIdList.Count;
		m_scrollRect.RefillCells();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void SelectActor(int p1)
	{
		m_selectActorId = p1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			m_heroImage.enabled = true;
			m_heroImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo().CircleHead);
		}
		else
		{
			m_heroImage.enabled = false;
		}
		m_prayBtn.interactable = isActorSelected;
	}

	public void SelectFirst()
	{
		m_scrollRect.normalizedPosition = Vector2.one;
		int valueSafely = m_normalActorIdList.GetValueSafely(0, -1);
		SelectActor(valueSafely);
		m_scrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		CaveRaidActorUIController caveRaidActorUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidActorUIController>(p2);
		caveRaidActorUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(caveRaidActorUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
		caveRaidActorUIController.actionOnClicked = (Action<CaveRaidActorUIController>)Delegate.Combine(caveRaidActorUIController.actionOnClicked, new Action<CaveRaidActorUIController>(OnItemClicked));
		caveRaidActorUIController.Init(caveRaidActorUIController);
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		CaveRaidActorUIController caveRaidActorUIController = p1 as CaveRaidActorUIController;
		int num = m_actorIdList.get_Item(caveRaidActorUIController.ItemIndex);
		caveRaidActorUIController.UpdateView(num);
		if (m_deadActorIdList.Contains(num))
		{
			caveRaidActorUIController.SetState(CaveRaidActorUIController.EState.Dead);
		}
		else if (m_doneActorIdList.Contains(num))
		{
			caveRaidActorUIController.SetState(CaveRaidActorUIController.EState.Done);
		}
		else
		{
			caveRaidActorUIController.SetState(CaveRaidActorUIController.EState.Normal);
		}
		bool flag = m_selectActorId == num;
		if (flag)
		{
			m_selectedCtrl = caveRaidActorUIController;
		}
		caveRaidActorUIController.SetSelect(flag);
	}

	private void OnItemClicked(CaveRaidActorUIController p1)
	{
		if (m_deadActorIdList.Contains(p1.actorId))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidEnhanceErrorDead));
			return;
		}
		if (m_selectedCtrl != null)
		{
			m_selectedCtrl.SetSelect(p1: false);
		}
		m_selectedCtrl = p1;
		SelectActor(p1.actorId);
		p1.SetSelect(p1: true);
	}

	private void OnPrayBtnClicked()
	{
		if (isActorSelected && actionOnPrayBtnClicked != null)
		{
			actionOnPrayBtnClicked(m_selectActorId);
		}
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void OnExplainBtnClicked()
	{
		if (actionOnExplainBtnClicked != null)
		{
			actionOnExplainBtnClicked();
		}
	}

	private void CollectActors()
	{
		m_normalActorIdList.Clear();
		m_doneActorIdList.Clear();
		m_deadActorIdList.Clear();
		m_actorIdList.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SnD())
		{
			int num = item._0024IJC();
			if (GameStaticVar.gamePlayer._0024mZD().Contains(num))
			{
				m_deadActorIdList.Add(num);
				continue;
			}
			if (GameStaticVar.gamePlayer._0024nzd().ContainsKey(num))
			{
				m_doneActorIdList.Add(num);
			}
			m_normalActorIdList.Add(num);
		}
		m_normalActorIdList.Sort(SortByBattlePower);
		m_deadActorIdList.Sort(SortByBattlePower);
		m_actorIdList.AddRange(m_normalActorIdList);
		m_actorIdList.AddRange(m_deadActorIdList);
	}

	private int SortByBattlePower(int p1, int p2)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		return GameStaticVar.gamePlayer._0024snD(p2)._0024AKC().CompareTo(staticActor._0024AKC());
	}
}
