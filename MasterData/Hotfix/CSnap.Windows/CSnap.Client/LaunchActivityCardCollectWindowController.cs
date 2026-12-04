using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityCardCollectWindowController : ActivityWindowBase
{
	private MonoLaunchActivityCardCollectWindowController monoData;

	private ModelCardCollect _modelCollect;

	[SerializeField]
	private Animation _anima;

	private string fadeinAnimName = "Ani_LaunchActivityCardCollectWindowController_In";

	private string fadeoutAnimName = "Ani_LaunchActivityCardCollectWindowController_Out";

	private int _actID;

	private int _curRunningActID;

	private List<int> collectStageActList = new List<int>();

	private LaunchActivityCardCollectStage01View showView;

	private GameObject bgView;

	private int defsel;

	private int _curViewIndex = -1;

	private List<LaunchActivityCardCollectButtonItem> downTabList = new List<LaunchActivityCardCollectButtonItem>();

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelCollect == null)
		{
			_modelCollect = ModelFacade4Lobby.GetModel<ModelCardCollect>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actID = activityParamData.actId;
		}
		collectStageActList = _modelCollect.GetAllStageList(_actID);
		_modelCollect.Req_GetPresendRecord();
		AddListener();
		InitUIItem();
		RefreshUI();
		PlayAnim(-1, -1);
		monoData.ComTitleBar.SetTitle(8540);
		monoData.ComTitleBar.SetFuncDesId(95);
	}

	private void InitUIItem()
	{
		downTabList.Add(monoData.btnTab01.GetComponent<LaunchActivityCardCollectButtonItem>());
		downTabList.Add(monoData.btnTab02.GetComponent<LaunchActivityCardCollectButtonItem>());
		downTabList.Add(monoData.btnTab03.GetComponent<LaunchActivityCardCollectButtonItem>());
		for (int i = 0; i < collectStageActList.Count; i++)
		{
			downTabList.get_Item(i).SetIndex(i);
			int stageState = _modelCollect.GetStageState(collectStageActList.get_Item(i));
			if (stageState == 1)
			{
				defsel = i;
			}
			downTabList.get_Item(i).SetState(stageState);
		}
		RefreshRecordDot();
	}

	private void AddListener()
	{
		Signals.Get<CardCollectRefreshUISignal>().AddListener(RefreshUI);
		Signals.Get<CardCollectChangeDownTabSignal>().AddListener(RefreshDownTab);
		Signals.Get<CardCollectShowRecordSignal>().AddListener(PlayAnim);
		Signals.Get<ReciveRecordRefrshRedDot>().AddListener(RefreshRecordDot);
		Signals.Get<TimeEndRefreshCollectCard>().AddListener(TimeRefresh);
		monoData.btnSimpleclose.onClick.AddListener(ClickSimpleClose);
	}

	private void RemoverListener()
	{
		Signals.Get<CardCollectRefreshUISignal>().RemoveListener(RefreshUI);
		Signals.Get<CardCollectChangeDownTabSignal>().RemoveListener(RefreshDownTab);
		Signals.Get<CardCollectShowRecordSignal>().RemoveListener(PlayAnim);
		Signals.Get<ReciveRecordRefrshRedDot>().RemoveListener(RefreshRecordDot);
		Signals.Get<TimeEndRefreshCollectCard>().RemoveListener(TimeRefresh);
		monoData.btnSimpleclose.onClick.RemoveListener(ClickSimpleClose);
	}

	private void TimeRefresh()
	{
		InitUIItem();
		RefreshUI();
	}

	private void RefreshRecordDot()
	{
		int recordRedDot = _modelCollect.GetRecordRedDot();
		monoData.goRecordRedDot.SetActive(recordRedDot > 0);
	}

	protected override void OnClose()
	{
		_curViewIndex = -1;
		RemoverListener();
		ClearCardView();
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenShow("LaunchActivityCardCollectUnFoldPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("LaunchActivityCardCollectUnFoldPanelController");
			PlayAnim(0, 0);
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void PlayAnim(int param1, int param2, GameObject obj = null)
	{
		if (param1 == -1 || param2 == -1)
		{
			_anima.Play(fadeinAnimName);
		}
		else
		{
			_anima.Play(fadeoutAnimName);
		}
	}

	private void RefreshUI(List<int> animList = null)
	{
		SetSelectDownTab(defsel);
		CreateCardView(collectStageActList.get_Item(defsel), defsel + 1, animList);
		long itemCount = ModelFacade4All.GetModel<ModelItem>().GetItemCount(90152);
		monoData.goMasterCard.SetActive(itemCount > 0);
		monoData.txtNum.SetText($"×{itemCount}");
	}

	private void CreateCardView(int actid, int index = 1, List<int> showlist = null)
	{
		if (_curViewIndex == index)
		{
			showView.RefreshUI(showlist);
			return;
		}
		_curViewIndex = index;
		ClearCardView();
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject($"LaunchActivityCardCollectStage0{index}View", monoData.transContent);
		gameObject.SetActive(value: true);
		showView = gameObject.GetComponent<LaunchActivityCardCollectStage01View>();
		showView.SetData(actid);
		OpenServerCelebration openServerCelebration = PbConfigManager.GetTables().TbOpenServerCelebration.Get(actid);
		if (openServerCelebration != null && openServerCelebration.TimeType == 2)
		{
			monoData.btnGiveRecord.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.btnGiveRecord.gameObject.SetActive(value: true);
		}
		CreateBgView(index);
	}

	private void ClearCardView()
	{
		if (showView != null)
		{
			AssetFacade4Lobby.DestroyGameObject(showView.gameObject);
			showView = null;
		}
		if (bgView != null)
		{
			AssetFacade4Lobby.DestroyGameObject(bgView.gameObject);
			bgView = null;
		}
	}

	private void CreateBgView(int index)
	{
		string assetPath = $"LaunchActivityCardCollectBg0{index}";
		bgView = AssetFacade4Lobby.InstantiateGameObject(assetPath, monoData.transBg);
	}

	private void RefreshDownTab(int index)
	{
		if (defsel != index)
		{
			defsel = index;
			CreateCardView(collectStageActList.get_Item(defsel), index + 1);
			SetSelectDownTab(index);
		}
	}

	private void SetSelectDownTab(int index)
	{
		for (int i = 0; i < 3; i++)
		{
			downTabList.get_Item(i).SetSelectState(index == i);
		}
		switch (index)
		{
		case 0:
			monoData.imgDecoBg.color = new Color(246f / 255f, 225f / 255f, 56f / 255f);
			break;
		case 1:
			monoData.imgDecoBg.color = new Color(13f / 15f, 1f, 0f);
			break;
		case 2:
			monoData.imgDecoBg.color = new Color(1f, 161f / 255f, 252f / 255f);
			break;
		}
		monoData.goScrollDeco.transform.SetParent(downTabList.get_Item(index).transform);
		downTabList.get_Item(index).transform.SetAsFirstSibling();
	}

	private void ClickRecord()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityCardCollectUnFoldPanelController");
		Signals.Get<CardCollectShowRecordSignal>().Dispatch(collectStageActList.get_Item(defsel), 0, showView.gameObject);
	}

	private void ClickUseMasterCard()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityExchangeCardPanelController", new ActivityParamData(_curRunningActID));
	}

	private void ClickSimpleClose()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenShow("LaunchActivityCardCollectUnFoldPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("LaunchActivityCardCollectUnFoldPanelController");
			Signals.Get<CardCollectShowRecordSignal>().Dispatch(-1, -1, null);
			AudioManager.Instance.PostVFXEvent("play_ui_openingceremony_collect_back");
		}
	}

	protected override void __RefreshId(int id, int param)
	{
		if (_actID == id)
		{
			RefreshUI();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityCardCollectWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGiveRecord.onClick.AddListener(ClickRecord);
		monoData.btnMasterCard.onClick.AddListener(ClickUseMasterCard);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGiveRecord.onClick.RemoveListener(ClickRecord);
		monoData.btnMasterCard.onClick.RemoveListener(ClickUseMasterCard);
	}
}
