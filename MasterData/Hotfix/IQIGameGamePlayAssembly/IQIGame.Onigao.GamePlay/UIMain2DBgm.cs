using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMain2DBgm : UIBaseWindow
{
	protected class UIB_UIMain2DBgm
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject libraryPanel { get; protected set; }

		public GameObject playlistPabel { get; protected set; }

		public GameObject musicPlayer { get; protected set; }

		public GameObject toggleGroups { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("libraryPanel", out var value2);
			libraryPanel = value2;
			__binding.TryGetVariableValue<GameObject>("playlistPabel", out var value3);
			playlistPabel = value3;
			__binding.TryGetVariableValue<GameObject>("musicPlayer", out var value4);
			musicPlayer = value4;
			__binding.TryGetVariableValue<GameObject>("toggleGroups", out var value5);
			toggleGroups = value5;
		}
	}

	public delegate void OnSelectMusic(int musicCid);

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMain2DBgm",
		layer = EUILayer.Normal
	};

	private UIN_Main2DBgmLibrary _libPanel;

	private UIN_Main2DBgmPlaylist _playlistPanel;

	private UIN_Main2DBgmMusicPlayer _musicPlayer;

	private PrearrangedListAdapter<UIN_CommonToggleOn> _toggleTabs;

	private int _currentIndex;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_Main2DBgm _udMan2DBgm => _data as UD_Main2DBgm;

	protected UIB_UIMain2DBgm ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMain2DBgm();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_toggleTabs = InitPrearrangedList<UIN_CommonToggleOn>(ui.toggleGroups, OnTabChanges);
		_toggleTabs.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
		_libPanel = InitChildNode<UIN_Main2DBgmLibrary>(ui.libraryPanel);
		_playlistPanel = InitChildNode<UIN_Main2DBgmPlaylist>(ui.playlistPabel);
		_musicPlayer = InitChildNode<UIN_Main2DBgmMusicPlayer>(ui.musicPlayer, showFollowParent: true);
		_libPanel.onSelect += OnSelectLibMusic;
		_playlistPanel.onSelect += OnSelectPlaylistMusic;
		isUpdate = true;
	}

	protected override void OnShow(UIBaseData data)
	{
		_currentIndex = 0;
		if (_udMan2DBgm != null)
		{
			_currentIndex = _udMan2DBgm.index - 1;
		}
		_toggleTabs.RefillCells(2, _currentIndex);
	}

	protected override void OnHide()
	{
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
		uiMsgDispatcher.AddListener<bool>(MsgEventType.PlayingLibMusicChanged, OnPlayingListMusicChanged);
	}

	protected override void OnDispose()
	{
	}

	private void OnTabSelected(int index, UIN_CommonToggleOn node, bool isOn)
	{
		if (isOn)
		{
			_currentIndex = index;
			ShowPanel(_currentIndex == 0);
		}
	}

	private void OnTabChanges(UIN_CommonToggleOn cell, int index)
	{
		cell.Show(index);
	}

	private void OnPlayingListMusicChanged(bool isPlaylist)
	{
		OnMusicPlayerTargetChanged(Singleton<MusicLibraryModule>.Instance.playingMusic);
	}

	private void ShowPanel(bool isLib)
	{
		if (isLib)
		{
			_libPanel.Show();
			_playlistPanel.Hide();
		}
		else
		{
			_libPanel.Hide();
			_playlistPanel.Show();
		}
	}

	private void OnSelectLibMusic(int musicCid)
	{
		_musicPlayer.SetMusic(musicCid, isListMusic: false);
	}

	private void OnSelectPlaylistMusic(int musicCid)
	{
		_musicPlayer.SetMusic(musicCid, isListMusic: true);
	}

	private void OnMusicPlayerTargetChanged(int musicCid)
	{
		if (_currentIndex == 0)
		{
			_libPanel.SelectMusic(musicCid);
		}
		else
		{
			_playlistPanel.SelectMusic(musicCid);
		}
	}
}
