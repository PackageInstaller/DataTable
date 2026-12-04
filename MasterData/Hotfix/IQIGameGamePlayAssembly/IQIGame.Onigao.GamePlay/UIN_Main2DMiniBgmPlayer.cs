using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Main2DMiniBgmPlayer : UIBaseNode
{
	protected class UIB_UIN_Main2DMiniBgmPlayer
	{
		public ExText textMusicName { get; protected set; }

		public ExButton btnMain { get; protected set; }

		public ExButton btnPrev { get; protected set; }

		public ExButton btnNext { get; protected set; }

		public ExButton button_Loop { get; protected set; }

		public ExButton button_Sequence { get; protected set; }

		public ExButton button_Random { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textMusicName", out var value);
			textMusicName = value;
			__binding.TryGetVariableValue<ExButton>("btnMain", out var value2);
			btnMain = value2;
			__binding.TryGetVariableValue<ExButton>("btnPrev", out var value3);
			btnPrev = value3;
			__binding.TryGetVariableValue<ExButton>("btnNext", out var value4);
			btnNext = value4;
			__binding.TryGetVariableValue<ExButton>("button_Loop", out var value5);
			button_Loop = value5;
			__binding.TryGetVariableValue<ExButton>("button_Sequence", out var value6);
			button_Sequence = value6;
			__binding.TryGetVariableValue<ExButton>("button_Random", out var value7);
			button_Random = value7;
		}
	}

	protected UIB_UIN_Main2DMiniBgmPlayer ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Main2DMiniBgmPlayer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnPrev.AddClickEvent(OnClickBtnPrev);
		ui.btnNext.AddClickEvent(OnClickBtnNext);
		ui.btnMain.AddClickEvent(OnClickBtnMain);
		ui.button_Sequence.AddClickEvent(OnClickBtnLoopMode);
		ui.button_Loop.AddClickEvent(OnClickBtnLoopMode);
		ui.button_Random.AddClickEvent(OnClickBtnLoopMode);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<bool>(MsgEventType.PlayingLibMusicChanged, OnPlayingLibMusicChanged);
		uiMsgDispatcher.AddListener<MusicPlaylistNextMode>(MsgEventType.MusicPlaylistNextModeChanged, OnPlaylistNextModeChanged);
	}

	protected override void OnDispose()
	{
	}

	public void Start(int bgmCid, float bgmProgressSec)
	{
		if (bgmCid == 0)
		{
			Singleton<MusicLibraryModule>.Instance.ToNextPlaylistMusic();
		}
		else
		{
			Singleton<MusicLibraryModule>.Instance.PlayMusicInPlaylist(bgmCid, bgmProgressSec.SecToMillisec());
		}
		RefreshPlayingMusicName();
		RefreshLoopMode(Singleton<MusicLibraryModule>.Instance.playlistLoopMode);
	}

	private void RefreshPlayingMusicName()
	{
		if (Singleton<MusicLibraryModule>.Instance.playingMusic != 0)
		{
			CfgMusic cfgMusic = TableCenter.music.Get(Singleton<MusicLibraryModule>.Instance.playingMusic);
			ui.textMusicName.text = cfgMusic.Name;
		}
		else
		{
			ui.textMusicName.text = string.Empty;
		}
	}

	private void OnPlayingLibMusicChanged(bool isListMode)
	{
		if (isListMode)
		{
			RefreshPlayingMusicName();
		}
	}

	private void OnPlaylistNextModeChanged(MusicPlaylistNextMode loopMode)
	{
		RefreshLoopMode(loopMode);
	}

	public void Stop()
	{
	}

	private void OnClickBtnPrev()
	{
		Singleton<MusicLibraryModule>.Instance.ToPrevPlaylistMusic();
	}

	private void OnClickBtnNext()
	{
		Singleton<MusicLibraryModule>.Instance.ToNextPlaylistMusic();
	}

	private void OnClickBtnMain()
	{
		OpenUI<UIMain2DBgm>();
	}

	private void OnClickBtnLoopMode()
	{
		Singleton<MusicLibraryModule>.Instance.SwitchNextMode();
	}

	private void RefreshLoopMode(MusicPlaylistNextMode loopMode)
	{
		ui.button_Sequence.gameObject.SetActive(loopMode == MusicPlaylistNextMode.Sequence);
		ui.button_Loop.gameObject.SetActive(loopMode == MusicPlaylistNextMode.SingleLoop);
		ui.button_Random.gameObject.SetActive(loopMode == MusicPlaylistNextMode.Random);
	}
}
