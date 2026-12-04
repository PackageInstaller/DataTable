using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Main2DBgmPlaylist : UIBaseNode
{
	protected class UIB_UIN_Main2DBgmPlaylist
	{
		public ExLoopVerticalScrollRect loopScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopScrollRect", out var value);
			loopScrollRect = value;
		}
	}

	private LoopScrollAdapter<UIN_Main2DBgmPlaylistItem> _musicList;

	private List<int> _lib;

	protected UIB_UIN_Main2DBgmPlaylist ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event UIMain2DBgm.OnSelectMusic onSelect;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Main2DBgmPlaylist();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_musicList = InitLoopScroll<UIN_Main2DBgmPlaylistItem>(ui.loopScrollRect, OnMusicItemRefresh);
		_musicList.InitSelector(UnitSelectType.ByExToggle, OnSelectMusic);
	}

	protected override void OnShow()
	{
		RefreshList();
		if (Singleton<MusicLibraryModule>.Instance.playingMusic != 0 && !Singleton<MusicLibraryModule>.Instance.isPlaylistMode)
		{
			Singleton<MusicLibraryModule>.Instance.PlayFromLib2List();
		}
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.FavourMusicChanged, OnFavourMusicChanged);
	}

	protected override void OnDispose()
	{
	}

	public void SelectMusic(int musicCid)
	{
		int num = _lib.IndexOf(musicCid);
		if (num == -1)
		{
			num = 0;
		}
		_musicList.SetSelected(num, isOn: true);
	}

	private void RefreshList()
	{
		_lib = GameDataCenter.PlayerData.favorMusics;
		_musicList.RefillCells(_lib.Count, _lib.IndexOf(Singleton<MusicLibraryModule>.Instance.playingMusic));
	}

	private void OnMusicItemRefresh(UIN_Main2DBgmPlaylistItem cell, int index)
	{
		cell.Show(_lib.get_Item(index), index);
	}

	private void OnSelectMusic(int index, UIN_Main2DBgmPlaylistItem node, bool isOn)
	{
		if (isOn)
		{
			onSelect?.Invoke(_lib.get_Item(index));
		}
	}

	private void OnFavourMusicChanged()
	{
		RefreshList();
	}
}
