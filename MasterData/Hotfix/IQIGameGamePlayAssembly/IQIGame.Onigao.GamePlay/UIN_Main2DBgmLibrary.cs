using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Main2DBgmLibrary : UIBaseNode
{
	protected class UIB_UIN_Main2DBgmLibrary
	{
		public ExLoopVerticalScrollRect loopScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopScrollRect", out var value);
			loopScrollRect = value;
		}
	}

	private LoopScrollAdapter<UIN_Main2DBgmLibItem> _musicList;

	private List<int> _lib;

	protected UIB_UIN_Main2DBgmLibrary ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event UIMain2DBgm.OnSelectMusic onSelect;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Main2DBgmLibrary();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_musicList = InitLoopScroll<UIN_Main2DBgmLibItem>(ui.loopScrollRect, OnMusicItemRefresh);
		_musicList.InitSelector(UnitSelectType.ByExToggle, OnSelectMusic);
	}

	protected override void OnShow()
	{
		_lib = Singleton<MusicLibraryModule>.Instance.GetAllUnlockMusics();
		int num = _lib.IndexOf(Singleton<MusicLibraryModule>.Instance.playingMusic);
		num = ((num != -1) ? num : 0);
		_musicList.RefillCells(_lib.Count, num);
	}

	protected override void OnHide()
	{
		_lib = null;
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

	public void SelectMusic(int musicCid)
	{
		int num = _lib.IndexOf(musicCid);
		if (num == -1)
		{
			num = 0;
		}
		_musicList.SetSelected(num, isOn: true);
	}

	private void OnMusicItemRefresh(UIN_Main2DBgmLibItem cell, int index)
	{
		cell.Show(_lib.get_Item(index));
	}

	private void OnSelectMusic(int index, UIN_Main2DBgmLibItem node, bool isOn)
	{
		if (isOn)
		{
			onSelect?.Invoke(_lib.get_Item(index));
		}
	}
}
