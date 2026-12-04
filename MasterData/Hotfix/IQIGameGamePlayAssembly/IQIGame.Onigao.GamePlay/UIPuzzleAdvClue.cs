using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;

namespace IQIGame.Onigao.GamePlay;

public class UIPuzzleAdvClue : UIBaseWindow
{
	protected class UIB_UIPuzzleAdvClue
	{
		public ExButtonBack button_Close { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Info { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value3);
			text_Name = value3;
			__binding.TryGetVariableValue<ExText>("text_Info", out var value4);
			text_Info = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPuzzleAdvClue",
		parentPath = "PuzzleAdv/Common",
		layer = EUILayer.Pop
	};

	private UD_PuzzleAdvClue _ud;

	private int _showVersion;

	private int _loadingVersion;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPuzzleAdvClue ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPuzzleAdvClue();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.button_Close.AddClickEvent(OnBtnClose);
	}

	protected override void OnShow(UIBaseData data)
	{
		_ud = data as UD_PuzzleAdvClue;
		PuzzleAdvModule instance = Singleton<PuzzleAdvModule>.Instance;
		if (instance.context == null || !instance.context.isActive || _ud == null || _ud.tcs == null || _ud.tcs.Task.Status != UniTaskStatus.Pending || instance.clueCount == 0)
		{
			Close();
			return;
		}
		_ud.cid = instance.currentClue;
		Refresh().Forget();
	}

	private void OnBtnClose()
	{
		if (_ud == null || !Singleton<PuzzleAdvModule>.Instance.CompleteShownClue())
		{
			return;
		}
		int nextClue = Singleton<PuzzleAdvModule>.Instance.GetNextClue();
		if (_ud == null)
		{
			return;
		}
		if (nextClue > 0)
		{
			_ud.cid = nextClue;
			Refresh().Forget();
			return;
		}
		UniTaskCompletionSource tcs = _ud.tcs;
		_ud.tcs = null;
		try
		{
			Close();
		}
		finally
		{
			tcs?.TrySetResult();
		}
	}

	private async UniTaskVoid Refresh()
	{
		int version = ++_showVersion;
		ReleaseLoading();
		if (version != _showVersion || _ud == null)
		{
			return;
		}
		try
		{
			int num = Singleton<LoadingModule>.Instance.TryStartLoading(LoadingModule.LoadingType.Puzzle, null);
			if (version != _showVersion)
			{
				Singleton<LoadingModule>.Instance.EndLoading(num);
				return;
			}
			_loadingVersion = num;
			CfgPuzzleAdvClue cfgPuzzleAdvClue = TableCenter.puzzleAdvClue.Get(_ud.cid);
			ui.text_Name.text = cfgPuzzleAdvClue.Name;
			ui.text_Info.text = cfgPuzzleAdvClue.Desc;
			await SetImageSpriteAsync(ui.image_Icon, cfgPuzzleAdvClue.IconBig_fullPath);
		}
		finally
		{
			if (version == _showVersion)
			{
				ReleaseLoading();
			}
		}
	}

	protected override void OnHide()
	{
		_showVersion++;
		UD_PuzzleAdvClue ud = _ud;
		_ud = null;
		UniTaskCompletionSource uniTaskCompletionSource = ud?.tcs;
		if (ud != null)
		{
			ud.tcs = null;
		}
		try
		{
			ReleaseLoading();
		}
		finally
		{
			uniTaskCompletionSource?.TrySetCanceled();
		}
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
		_showVersion++;
		_ud = null;
		ReleaseLoading();
	}

	private void ReleaseLoading()
	{
		int loadingVersion = _loadingVersion;
		_loadingVersion = 0;
		Singleton<LoadingModule>.Instance.EndLoading(loadingVersion);
	}
}
