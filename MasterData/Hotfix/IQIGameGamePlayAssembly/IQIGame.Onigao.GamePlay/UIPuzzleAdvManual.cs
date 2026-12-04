using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIPuzzleAdvManual : UIEntityWindow
{
	protected class UIB_UIPuzzleAdvManual
	{
		public RectTransform prefabParent { get; protected set; }

		public ExHrefText desc { get; protected set; }

		public ExButton rawImage_BG { get; protected set; }

		public ExLoopVerticalScrollRect submitClueList { get; protected set; }

		public ExRawImage blurBackground { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("prefabParent", out var value);
			prefabParent = value;
			__binding.TryGetVariableValue<ExHrefText>("desc", out var value2);
			desc = value2;
			__binding.TryGetVariableValue<ExButton>("rawImage_BG", out var value3);
			rawImage_BG = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("submitClueList", out var value4);
			submitClueList = value4;
			__binding.TryGetVariableValue<ExRawImage>("blurBackground", out var value5);
			blurBackground = value5;
		}
	}

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPuzzleAdvManual",
		parentPath = "PuzzleAdv/Common",
		layer = EUILayer.Normal,
		blurType = UIBlurType.None
	};

	private int cid;

	private string _curPrefab;

	public PuzzleAdvEntity entity;

	private Action<int, PuzzlePartsBehaviorController> _onPartsClicked;

	private LoopScrollAdapter<UIN_ClueItem> _loopSubmitClues;

	private readonly List<int> _submitClues = new List<int>();

	private PuzzleAdvParts _curParts;

	private PuzzleAdvContext _curContext;

	private PuzzleAdvParts_Submit _submitParts;

	private UIEntityViewHelper entityHelper;

	private int _showVersion;

	private int _loadingVersion;

	private bool _isReady;

	public override IUICreateConfig createConfig => _createConfig;

	public int showVersion => _showVersion;

	protected UIB_UIPuzzleAdvManual ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPuzzleAdvManual();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.rawImage_BG.AddClickEvent(OnBtnClose);
		_loopSubmitClues = InitLoopScroll<UIN_ClueItem>(ui.submitClueList, OnSubmitClueChanged);
		_loopSubmitClues.InitSelectDispatcher(OnSubmitClueSelected);
	}

	protected override void OnShow(UIBaseData data)
	{
		Singleton<PuzzleAdvModule>.Instance.RetainBlurRT();
		_isReady = false;
		ui.blurBackground.texture = null;
		ui.prefabParent.gameObject.SetActive(value: false);
		ui.desc.gameObject.SetActive(value: false);
		ClearSubmitList();
	}

	protected override void OnHide()
	{
		_isReady = false;
		ui.blurBackground.texture = null;
		Singleton<PuzzleAdvModule>.Instance.ReleaseBlurRT();
		_showVersion++;
		ReleaseLoading();
		ClearSubmitList();
		PuzzleAdvEntity puzzleAdvEntity = entity;
		UIEntityViewHelper uIEntityViewHelper = entityHelper;
		bool flag = _curContext != null;
		entity = null;
		entityHelper = null;
		_curContext = null;
		_curParts = null;
		_onPartsClicked = null;
		_curPrefab = null;
		cid = 0;
		try
		{
			if (flag)
			{
				Singleton<PuzzleAdvModule>.Instance.OnManualHide();
			}
		}
		finally
		{
			try
			{
				if (puzzleAdvEntity != null)
				{
					ManagerCenter.Entity.HideEntity(puzzleAdvEntity);
				}
			}
			finally
			{
				uIEntityViewHelper?.Put2Pool();
			}
		}
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void CloseIfUnbound(int version)
	{
		if (version == _showVersion && _curContext == null && ManagerCenter.UI.GetEntityUI<UIPuzzleAdvManual>() == this)
		{
			Close();
		}
	}

	public async UniTask Show(PuzzleAdvContext context, string prefab, int cid, PuzzleAdvParts parts, RenderTexture blurRt)
	{
		int version = ++_showVersion;
		_isReady = false;
		ui.blurBackground.texture = blurRt;
		ReleaseLoading();
		ClearSubmitList();
		this.cid = cid;
		_curParts = parts;
		_curContext = context;
		if (prefab == _curPrefab && entity != null && entity.isLoaded)
		{
			return;
		}
		PuzzleAdvEntity rOldEntity = entity;
		int oldEntityId = rOldEntity?.Id ?? 0;
		entity = null;
		PuzzleAdvEntity rEntity = null;
		try
		{
			_loadingVersion = Singleton<LoadingModule>.Instance.TryStartLoading(LoadingModule.LoadingType.Puzzle, null);
			_curPrefab = prefab;
			rEntity = (entity = ManagerCenter.Entity.Get(_curPrefab, 18) as PuzzleAdvEntity);
			EntityLoadState entityLoadState = await rEntity.Load();
			if (version != _showVersion || entity != rEntity)
			{
				throw new OperationCanceledException();
			}
			if (entityLoadState == EntityLoadState.Error)
			{
				throw new InvalidOperationException("解谜机关加载失败: " + prefab);
			}
			entity.transform.SetParent(ui.prefabParent, worldPositionStays: false);
			entity.controller.RegisterOnPartClicked(OnPartsClicked);
			entity.transform.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
			entity.SetSortingOrder(canvasEx);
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
			try
			{
				if (rOldEntity != null && rOldEntity.Id == oldEntityId)
				{
					ManagerCenter.Entity.HideEntity(rOldEntity);
				}
			}
			finally
			{
				if (version == _showVersion)
				{
					ReleaseLoading();
				}
			}
		}
	}

	public void ShowContent()
	{
		ui.prefabParent.gameObject.SetActive(value: true);
		ui.desc.gameObject.SetActive(value: true);
		_isReady = true;
	}

	private void OnBtnClose()
	{
		if (_isReady)
		{
			Close();
		}
	}

	public void RefreshSubmitList()
	{
		ClearSubmitList();
		if (!(_curParts is PuzzleAdvParts_Submit puzzleAdvParts_Submit))
		{
			return;
		}
		foreach (int clue in _curContext.clues)
		{
			if (puzzleAdvParts_Submit.submits.ContainsKey(clue))
			{
				_submitClues.Add(clue);
			}
		}
		_submitParts = puzzleAdvParts_Submit;
		_loopSubmitClues.RefillCells(_submitClues.Count, -1);
		ui.submitClueList.gameObject.SetActive(value: true);
	}

	private void OnSubmitClueChanged(UIN_ClueItem item, int index)
	{
		int num = _submitClues.get_Item(index);
		item.Refresh(num);
		bool value = default;
		item.SetSelected((_submitParts != null && _submitParts.submits.TryGetValue(num, out value)) & value);
	}

	private void ClearSubmitList()
	{
		_submitParts = null;
		_submitClues.Clear();
		_loopSubmitClues?.RefillCells(0);
		ui.submitClueList.gameObject.SetActive(value: false);
	}

	private void ReleaseLoading()
	{
		int loadingVersion = _loadingVersion;
		_loadingVersion = 0;
		Singleton<LoadingModule>.Instance.EndLoading(loadingVersion);
	}

	private void OnSubmitClueSelected(int index, UIN_ClueItem item, bool isOn)
	{
		if (_isReady && _submitParts != null)
		{
			if (item.isSelected)
			{
				item.SetSelected(_submitParts.RemoveSubmitClue(_submitClues.get_Item(index)));
			}
			else
			{
				item.SetSelected(_submitParts.SubmitClue(_submitClues.get_Item(index)));
			}
		}
	}

	public void SetRawImage(ExRawImage rawImage, string path)
	{
		SetRawImageTexture(rawImage, path);
	}

	public void SetSprite(ExImage image, string path)
	{
		SetImageSprite(image, path);
	}

	public void ShowModel(string assetPath, Transform parent)
	{
		if (entityHelper == null)
		{
			entityHelper = UIEntityViewHelper.NewFromPool();
		}
		entityHelper.ShowModel(assetPath, parent);
	}

	public void HideModel()
	{
		entityHelper?.Put2Pool();
		entityHelper = null;
	}

	public void ShowDesc(string desc)
	{
		ui.desc.text = desc;
	}

	private void OnPartsClicked(int partCid, PuzzlePartsBehaviorController item)
	{
		if (_isReady)
		{
			_onPartsClicked?.Invoke(partCid, item);
		}
	}

	public void RegisterPartClicked(Action<int, PuzzlePartsBehaviorController> onPartClicked)
	{
		_onPartsClicked = onPartClicked;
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
