using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPuzzleAdvEnd : UIBaseWindow
{
	protected class UIB_UIPuzzleAdvEnd
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public ExImage clueIcon { get; protected set; }

		public ExText clueName { get; protected set; }

		public ExButtonBack rawImage_BG { get; protected set; }

		public ExRawImage blurBackground { get; protected set; }

		public GameObject roleRoot { get; protected set; }

		public GameObject rewardRoot { get; protected set; }

		public GameObject tipsRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
			__binding.TryGetVariableValue<ExImage>("clueIcon", out var value3);
			clueIcon = value3;
			__binding.TryGetVariableValue<ExText>("clueName", out var value4);
			clueName = value4;
			__binding.TryGetVariableValue<ExButtonBack>("rawImage_BG", out var value5);
			rawImage_BG = value5;
			__binding.TryGetVariableValue<ExRawImage>("blurBackground", out var value6);
			blurBackground = value6;
			__binding.TryGetVariableValue<GameObject>("roleRoot", out var value7);
			roleRoot = value7;
			__binding.TryGetVariableValue<GameObject>("rewardRoot", out var value8);
			rewardRoot = value8;
			__binding.TryGetVariableValue<GameObject>("tipsRoot", out var value9);
			tipsRoot = value9;
		}
	}

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPuzzleAdvEnd",
		parentPath = "PuzzleAdv/Common",
		layer = EUILayer.Normal,
		blurType = UIBlurType.None
	};

	private UIItemPool<UIN_OneItem> _itemPool;

	private UD_PuzzleAdvEndResult _ud;

	private bool _isReady;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPuzzleAdvEnd ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPuzzleAdvEnd();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_itemPool = new UIItemPool<UIN_OneItem>(ui.commonItem, this);
		ui.rawImage_BG.AddClickEvent(OnBtnClose);
	}

	protected override void OnShow(UIBaseData data)
	{
		Singleton<PuzzleAdvModule>.Instance.RetainBlurRT();
		_isReady = false;
		ui.roleRoot.SetActive(value: false);
		ui.rewardRoot.SetActive(value: false);
		ui.tipsRoot.SetActive(value: false);
		ui.blurBackground.texture = null;
		_ud = data as UD_PuzzleAdvEndResult;
		if (_ud != null)
		{
			_ud.MarkWindowOwned();
			Refresh(_ud);
		}
	}

	private void Refresh(UD_PuzzleAdvEndResult data)
	{
		ui.blurBackground.texture = data.blurRt;
		CfgPuzzleAdvClue cfgPuzzleAdvClue = TableCenter.puzzleAdvClue.Get(data.clueCid);
		SetImageSprite(ui.clueIcon, cfgPuzzleAdvClue.icon_fullPath);
		ui.clueName.text = cfgPuzzleAdvClue.Name;
		_itemPool.HideAll();
		foreach (KeyValuePair<int, int> item in data.itemAward)
		{
			_itemPool.GetOne().Show(item.Key, item.Value);
		}
		ui.roleRoot.SetActive(value: true);
		ui.rewardRoot.SetActive(value: true);
		ui.tipsRoot.SetActive(value: true);
		_isReady = true;
	}

	protected override void OnHide()
	{
		_isReady = false;
		ui.blurBackground.texture = null;
		UD_PuzzleAdvEndResult ud = _ud;
		_ud = null;
		UniTaskCompletionSource uniTaskCompletionSource = ud?.tcs;
		if (ud != null)
		{
			ud.tcs = null;
			ud.blurRt = null;
		}
		Singleton<PuzzleAdvModule>.Instance.ReleaseBlurRT();
		uniTaskCompletionSource?.TrySetCanceled();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_itemPool.Dispose();
		_itemPool = null;
	}

	private void OnBtnClose()
	{
		if (!_isReady)
		{
			return;
		}
		UniTaskCompletionSource uniTaskCompletionSource = _ud?.tcs;
		if (_ud != null)
		{
			_ud.tcs = null;
		}
		try
		{
			Close();
		}
		finally
		{
			uniTaskCompletionSource?.TrySetResult();
		}
	}
}
