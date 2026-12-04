using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Main2DBgmPlaylistItem : UIBaseNode
{
	protected class UIB_UIN_Main2DBgmPlaylistItem
	{
		public ExText textDuration { get; protected set; }

		public ExText textName { get; protected set; }

		public ExButton btnUp { get; protected set; }

		public ExButton btnDown { get; protected set; }

		public ExButton btnRemove { get; protected set; }

		public GameObject viewPlaying { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDuration", out var value);
			textDuration = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<ExButton>("btnUp", out var value3);
			btnUp = value3;
			__binding.TryGetVariableValue<ExButton>("btnDown", out var value4);
			btnDown = value4;
			__binding.TryGetVariableValue<ExButton>("btnRemove", out var value5);
			btnRemove = value5;
			__binding.TryGetVariableValue<GameObject>("viewPlaying", out var value6);
			viewPlaying = value6;
		}
	}

	protected UIB_UIN_Main2DBgmPlaylistItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int musicCid { get; private set; }

	public int index { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Main2DBgmPlaylistItem();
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
		ui.btnUp.AddClickEvent(OnClickBtnUp);
		ui.btnDown.AddClickEvent(OnClickBtnDown);
		ui.btnRemove.AddClickEvent(OnClickBtnRemove);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<bool>(MsgEventType.PlayingLibMusicChanged, OnPlayMusic);
	}

	protected override void OnDispose()
	{
	}

	public void Show(int musicCid, int index)
	{
		this.musicCid = musicCid;
		this.index = index;
		CfgMusic cfgMusic = TableCenter.music.Get(musicCid);
		ui.textName.text = cfgMusic.Name;
		ui.textDuration.text = APICommon.SecondsToMS2(cfgMusic.Duration);
		ui.btnUp.interactable = index > 0;
		ui.btnDown.interactable = index < GameDataCenter.PlayerData.favorMusics.Count - 1;
		RefreshPlayingView();
	}

	private void OnClickBtnUp()
	{
		Singleton<MusicLibraryModule>.Instance.SendSetFavorMusicSort(musicCid, index - 1).Forget();
	}

	private void OnClickBtnDown()
	{
		Singleton<MusicLibraryModule>.Instance.SendSetFavorMusicSort(musicCid, index + 1).Forget();
	}

	private void OnClickBtnRemove()
	{
		Singleton<MusicLibraryModule>.Instance.SendSetFavorMusic(musicCid, isFavour: false).Forget();
	}

	private void OnPlayMusic(bool isFavorListMusic)
	{
		RefreshPlayingView();
	}

	private void RefreshPlayingView()
	{
		ui.viewPlaying.SetActive(musicCid == Singleton<MusicLibraryModule>.Instance.playingMusic);
	}
}
