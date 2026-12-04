using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Main2DBgmLibItem : UIBaseNode
{
	protected class UIB_UIN_Main2DBgmLibItem
	{
		public ExText textDuration { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject lockView { get; protected set; }

		public ExToggle toggleFavour { get; protected set; }

		public GameObject viewPlaying { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDuration", out var value);
			textDuration = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<GameObject>("lockView", out var value3);
			lockView = value3;
			__binding.TryGetVariableValue<ExToggle>("toggleFavour", out var value4);
			toggleFavour = value4;
			__binding.TryGetVariableValue<GameObject>("viewPlaying", out var value5);
			viewPlaying = value5;
		}
	}

	protected UIB_UIN_Main2DBgmLibItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int musicCid { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Main2DBgmLibItem();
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
		ui.toggleFavour.onValueChanged.AddListener(OnToggleFavourValueChanged);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<bool>(MsgEventType.PlayingLibMusicChanged, OnPlayMusic);
	}

	protected override void OnDispose()
	{
	}

	public void Show(int musicCid)
	{
		this.musicCid = musicCid;
		CfgMusic cfgMusic = TableCenter.music.Get(musicCid);
		ui.textName.text = cfgMusic.Name;
		ui.textDuration.text = APICommon.SecondsToMS2(cfgMusic.Duration);
		bool flag = Singleton<MusicLibraryModule>.Instance.IsMusicUnlock(musicCid);
		ui.lockView.SetActive(!flag);
		ui.toggleFavour.SetActive(flag);
		if (flag)
		{
			ui.toggleFavour.SetIsOnWithoutNotify(Singleton<MusicLibraryModule>.Instance.IsFavour(musicCid));
		}
		RefreshPlayingView();
	}

	private void OnToggleFavourValueChanged(bool isOn)
	{
		SendFavour(isOn).Forget();
	}

	private async UniTaskVoid SendFavour(bool isFavor)
	{
		if (await Singleton<MusicLibraryModule>.Instance.SendSetFavorMusic(musicCid, isFavor))
		{
			NoticeModule.ShowNoticeNoCall(isFavor ? 20136 : 20137);
		}
		else
		{
			ui.toggleFavour.SetIsOnWithoutNotify(!isFavor);
		}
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
