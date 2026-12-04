using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPuzzleAdv : UIEntityWindow
{
	protected class UIB_UIPuzzleAdv
	{
		public RectTransform prefabParent { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject uITransition { get; protected set; }

		public ExButton btnRight { get; protected set; }

		public ExButton btnLeft { get; protected set; }

		public ExButton btnClues { get; protected set; }

		public GameObject control { get; protected set; }

		public GameObject switchDesc { get; protected set; }

		public GameObject next { get; protected set; }

		public ExText switchTxt { get; protected set; }

		public ExButton descBGBtn { get; protected set; }

		public ExText locationText { get; protected set; }

		public GameObject location { get; protected set; }

		public GameObject complete_Tips { get; protected set; }

		public ExButton tipBg { get; protected set; }

		public ExImage tips_Icon { get; protected set; }

		public ExText tips_Text { get; protected set; }

		public ExText targetTips_Text { get; protected set; }

		public GameObject target_Tips { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("prefabParent", out var value);
			prefabParent = value;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value2);
			topLeftBack = value2;
			__binding.TryGetVariableValue<GameObject>("uITransition", out var value3);
			uITransition = value3;
			__binding.TryGetVariableValue<ExButton>("btnRight", out var value4);
			btnRight = value4;
			__binding.TryGetVariableValue<ExButton>("btnLeft", out var value5);
			btnLeft = value5;
			__binding.TryGetVariableValue<ExButton>("btnClues", out var value6);
			btnClues = value6;
			__binding.TryGetVariableValue<GameObject>("control", out var value7);
			control = value7;
			__binding.TryGetVariableValue<GameObject>("switchDesc", out var value8);
			switchDesc = value8;
			__binding.TryGetVariableValue<GameObject>("next", out var value9);
			next = value9;
			__binding.TryGetVariableValue<ExText>("switchTxt", out var value10);
			switchTxt = value10;
			__binding.TryGetVariableValue<ExButton>("descBGBtn", out var value11);
			descBGBtn = value11;
			__binding.TryGetVariableValue<ExText>("locationText", out var value12);
			locationText = value12;
			__binding.TryGetVariableValue<GameObject>("location", out var value13);
			location = value13;
			__binding.TryGetVariableValue<GameObject>("complete_Tips", out var value14);
			complete_Tips = value14;
			__binding.TryGetVariableValue<ExButton>("tipBg", out var value15);
			tipBg = value15;
			__binding.TryGetVariableValue<ExImage>("tips_Icon", out var value16);
			tips_Icon = value16;
			__binding.TryGetVariableValue<ExText>("tips_Text", out var value17);
			tips_Text = value17;
			__binding.TryGetVariableValue<ExText>("targetTips_Text", out var value18);
			targetTips_Text = value18;
			__binding.TryGetVariableValue<GameObject>("target_Tips", out var value19);
			target_Tips = value19;
		}
	}

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPuzzleAdv",
		parentPath = "PuzzleAdv/Common",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private PuzzleAdvContext _context;

	private string _curPrefab;

	public PuzzleAdvEntity entity;

	private Action<int> _onSwitchRoom;

	private Action<int, PuzzlePartsBehaviorController> _onPartsClicked;

	private UITransition _uiTransition;

	private UIN_TopLeftBack _leftBack;

	private AutoResetUniTaskCompletionSource _showDescBeforeChangeRoomTcs;

	private float _descShowTime;

	private float _locationShowTime;

	private int _showVersion;

	public override IUICreateConfig createConfig => _createConfig;

	public bool isTransitioning
	{
		get
		{
			if (_uiTransition != null)
			{
				return _uiTransition.phase >= 0;
			}
			return false;
		}
	}

	protected UIB_UIPuzzleAdv ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPuzzleAdv();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_uiTransition = new UITransition(ui.uITransition);
		_leftBack = InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_leftBack.customCloseAction = OnClickLeftBackClose;
		_leftBack.customHomeAction = OnClickLeftBackHome;
		isUpdate = true;
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
		_showVersion++;
		TryHideFadeInEfx();
		ReleaseContext();
		CancelSwitchDesc();
		FreeEntity();
		Singleton<PuzzleAdvModule>.Instance.Complete(complete: false).Forget();
	}

	protected override void AddUGUIListener()
	{
		ui.btnRight.onClick.AddListener(OnBtnRightClick);
		ui.btnLeft.onClick.AddListener(OnBtnLeftClick);
		ui.btnClues.onClick.AddListener(OnBtnCluesClick);
		ui.descBGBtn.onClick.AddListener(OnSwitchBgBtnClick);
		ui.tipBg.onClick.AddListener(CloseTips);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_showVersion++;
		ReleaseContext();
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		if (_showDescBeforeChangeRoomTcs != null)
		{
			_descShowTime += dt;
			if (_descShowTime >= 1f)
			{
				ui.next.SetActive(value: true);
			}
		}
		if (_locationShowTime >= 0f)
		{
			_locationShowTime += dt;
			if (_locationShowTime > 2f)
			{
				_locationShowTime = -1f;
				ui.location.SetActive(value: false);
			}
		}
	}

	private void OnClickLeftBackClose()
	{
		AlertBeforeClose(isHome: false).Forget();
	}

	private void OnClickLeftBackHome()
	{
		AlertBeforeClose(isHome: true).Forget();
	}

	private async UniTaskVoid AlertBeforeClose(bool isHome)
	{
		if (isTransitioning)
		{
			return;
		}
		int version = _showVersion;
		NoticeResultType noticeResultType = await NoticeModule.ShowNotice(20112);
		if (version == _showVersion && noticeResultType == NoticeResultType.Confirm)
		{
			if (isHome)
			{
				_leftBack.Home();
			}
			else
			{
				_leftBack.CloseUI();
			}
		}
	}

	private void OnBtnLeftClick()
	{
		_onSwitchRoom?.Invoke(1);
	}

	private void OnBtnRightClick()
	{
		_onSwitchRoom?.Invoke(-1);
	}

	public void RegisterSwitchRoomBtn(Action<int> onSwitchRoom)
	{
		_onSwitchRoom = onSwitchRoom;
	}

	public async UniTask Show(PuzzleAdvContext context)
	{
		int version = ++_showVersion;
		if (_context != context)
		{
			ReleaseContext();
			_context = context;
			_context.RegisterOnClueGet(CheckAndShowTargetTips);
			_context.RegisterOnPartComplete(CheckAndShowTargetTips);
			CheckAndShowTargetTips(0);
		}
		ui.switchDesc.SetActive(value: false);
		ui.complete_Tips.SetActive(value: false);
		string rPrefab = context.GetPrefab();
		if (rPrefab == _curPrefab && entity != null && entity.isLoaded)
		{
			return;
		}
		PuzzleAdvEntity rOldEntity = entity;
		int oldEntityId = rOldEntity?.Id ?? 0;
		entity = null;
		PuzzleAdvEntity rEntity = null;
		try
		{
			_curPrefab = rPrefab;
			ShowFadeInEfx(skipStartPhase: true);
			rEntity = (entity = ManagerCenter.Entity.Get(rPrefab, 18) as PuzzleAdvEntity);
			EntityLoadState entityLoadState = await rEntity.Load();
			if (version == _showVersion && entity == rEntity)
			{
				if (entityLoadState == EntityLoadState.Error)
				{
					throw new InvalidOperationException("解谜房间加载失败: " + rPrefab);
				}
				entity.transform.SetParent(ui.prefabParent, worldPositionStays: false);
				entity.transform.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				entity.SetSortingOrder(canvasEx);
				entity.controller.RegisterOnPartClicked(OnPartsClicked);
				RefreshPartHide();
				CfgPuzzleAdvRoom cfgPuzzleAdvRoom = TableCenter.puzzleAdvRoom.Get(context.curRoom);
				ui.locationText.text = cfgPuzzleAdvRoom.Name;
				_locationShowTime = 0f;
				ui.location.SetActive(value: true);
				ui.btnLeft.SetActive(context.roomVisualCount > 1);
				ui.btnRight.SetActive(context.roomVisualCount > 1);
				Singleton<PuzzleAdvModule>.Instance.InvalidateBlurRT();
			}
		}
		catch
		{
			if (version == _showVersion && entity == rEntity)
			{
				_curPrefab = null;
				FreeEntity();
			}
			throw;
		}
		finally
		{
			if (rOldEntity != null && rOldEntity.Id == oldEntityId)
			{
				ManagerCenter.Entity.HideEntity(rOldEntity);
			}
			if (version == _showVersion)
			{
				TryHideFadeInEfx();
			}
		}
	}

	public async UniTask ShowSwitchDesc(string desc)
	{
		CancelSwitchDesc();
		UniTask task = (_showDescBeforeChangeRoomTcs = AutoResetUniTaskCompletionSource.Create()).Task;
		ui.switchDesc.SetActive(value: true);
		ui.switchTxt.text = desc;
		_descShowTime = 0f;
		ui.next.SetActive(value: false);
		await task;
	}

	public void CancelSwitchDesc()
	{
		AutoResetUniTaskCompletionSource showDescBeforeChangeRoomTcs = _showDescBeforeChangeRoomTcs;
		_showDescBeforeChangeRoomTcs = null;
		showDescBeforeChangeRoomTcs?.TrySetCanceled();
	}

	private void OnSwitchBgBtnClick()
	{
		if (!isTransitioning && _showDescBeforeChangeRoomTcs != null)
		{
			AutoResetUniTaskCompletionSource showDescBeforeChangeRoomTcs = _showDescBeforeChangeRoomTcs;
			_showDescBeforeChangeRoomTcs = null;
			showDescBeforeChangeRoomTcs.TrySetResult();
		}
	}

	private void OnPartsClicked(int partCid, PuzzlePartsBehaviorController item)
	{
		_onPartsClicked?.Invoke(partCid, item);
	}

	public void RegisterPartClicked(Action<int, PuzzlePartsBehaviorController> onPartClicked)
	{
		_onPartsClicked = onPartClicked;
	}

	public void ShowTips(int tips)
	{
		CfgPuzzleAdvTip cfgPuzzleAdvTip = TableCenter.puzzleAdvTip.Get(tips);
		ui.tips_Text.text = cfgPuzzleAdvTip.Desc;
		bool flag = !string.IsNullOrEmpty(cfgPuzzleAdvTip.Icon);
		ui.tips_Icon.SetActive(flag);
		if (flag)
		{
			SetImageSprite(ui.tips_Icon, cfgPuzzleAdvTip.Icon_fullPath);
		}
		ui.complete_Tips.SetActive(value: true);
	}

	private void CloseTips()
	{
		if (!isTransitioning)
		{
			ui.complete_Tips.SetActive(value: false);
		}
	}

	private void CheckAndShowTargetTips(int _)
	{
		int num = _context?.GetTargetTip() ?? 0;
		if (num > 0)
		{
			ui.target_Tips.SetActive(value: true);
			CfgPuzzleAdvTargetTips cfgPuzzleAdvTargetTips = TableCenter.puzzleAdvTargetTips.Get(num);
			ui.targetTips_Text.text = cfgPuzzleAdvTargetTips.Desc;
		}
		else
		{
			HideTargetTips();
		}
		RefreshPartHide();
	}

	private void RefreshPartHide()
	{
		if (entity == null)
		{
			return;
		}
		for (int i = 0; i < entity.controller.parts.Count; i++)
		{
			PuzzlePartsBehaviorController puzzlePartsBehaviorController = entity.controller.parts.get_Item(i);
			int cid = puzzlePartsBehaviorController.cid;
			CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
			bool flag = true;
			foreach (int prePart in cfgPuzzleAdvParts.PreParts)
			{
				if (!_context.IsPartsComplete(prePart))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				for (int j = 0; j < cfgPuzzleAdvParts.PreClue.Count; j++)
				{
					if (!_context.clues.Contains(cfgPuzzleAdvParts.PreClue.get_Item(j)))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				for (int k = 0; k < cfgPuzzleAdvParts.HiddenClues.Count; k++)
				{
					if (_context.clues.Contains(cfgPuzzleAdvParts.HiddenClues.get_Item(k)))
					{
						flag = false;
						break;
					}
				}
			}
			puzzlePartsBehaviorController.gameObject.SetActive(flag);
		}
	}

	private void HideTargetTips()
	{
		ui.target_Tips.SetActive(value: false);
	}

	private void ShowFadeInEfx(bool skipStartPhase)
	{
		int phase = _uiTransition.phase;
		if ((phase != 1) & skipStartPhase)
		{
			_uiTransition.Loop();
		}
		else if (phase != 0 && phase != 1 && !skipStartPhase)
		{
			_uiTransition.Start();
		}
	}

	private void TryHideFadeInEfx()
	{
		if (_uiTransition.phase != -1)
		{
			_uiTransition.End();
		}
	}

	private void OnBtnCluesClick()
	{
		if (!Singleton<PuzzleAdvModule>.Instance.isInputBlocked)
		{
			ManagerCenter.UI.ShowWindow<UIPuzzleAdvClueList>();
		}
	}

	private void ReleaseContext()
	{
		PuzzleAdvContext context = _context;
		_context = null;
		context?.UnregisterOnClueGet(CheckAndShowTargetTips);
		context?.UnregisterOnPartComplete(CheckAndShowTargetTips);
	}

	private void FreeEntity()
	{
		PuzzleAdvEntity puzzleAdvEntity = entity;
		entity = null;
		if (puzzleAdvEntity != null)
		{
			ManagerCenter.Entity.HideEntity(puzzleAdvEntity);
		}
	}
}
