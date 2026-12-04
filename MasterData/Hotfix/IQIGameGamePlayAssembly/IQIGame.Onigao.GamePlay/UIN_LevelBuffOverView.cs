using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LevelBuffOverView : UIBaseNode
{
	protected class UIB_UIN_LevelBuffOverView
	{
		public GameObject commonBuffUI { get; protected set; }

		public GameObject root { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonBuffUI", out var value);
			commonBuffUI = value;
			__binding.TryGetVariableValue<GameObject>("root", out var value2);
			root = value2;
		}
	}

	private const int MaxShowCount = 5;

	private readonly List<LevelBuffData> _levelBuff = new List<LevelBuffData>();

	private ListScrollAdapter<UIN_LevelBuffItem> _buffList;

	protected UIB_UIN_LevelBuffOverView ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LevelBuffOverView();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffList = InitListScroll<UIN_LevelBuffItem>(ui.commonBuffUI, OnRefreshBuffItem);
		isUpdate = true;
	}

	protected override void OnShow()
	{
		Refresh();
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener<LevelBuffData, bool, LevelBuffHostType, long>(MsgEventType.Level_UpdateBuff, OnLevelBuffUpdate);
		currMsgDispatcher.AddListener<LevelBuffData, LevelBuffHostType, long>(MsgEventType.Level_RemoveBuff, OnLevelBuffRemove);
		currMsgDispatcher.AddListener<long, long, bool>(MsgEventType.Level_ClearBuff, OnLevelBuffClear);
	}

	private void Refresh()
	{
		_levelBuff.Clear();
		BetterList<int, LevelBuffData> buffs = LevelPlayUtil.GetDynLevelPlayer().buffs;
		int num = 0;
		foreach (LevelBuffData item in buffs)
		{
			if (item.IsVisibleInUI)
			{
				_levelBuff.Add(item);
				num++;
				if (num >= 5)
				{
					break;
				}
			}
		}
		ui.root.SetActive(_levelBuff.Count > 0);
		if (_levelBuff.Count != 0)
		{
			_buffList.RefillCells(Math.Min(_levelBuff.Count, 5));
		}
	}

	private void OnRefreshBuffItem(UIN_LevelBuffItem cell, int index)
	{
		cell.ShowByData(_levelBuff.get_Item(index));
	}

	private void OnLevelBuffUpdate(LevelBuffData buffData, bool isNew, LevelBuffHostType hostType, long hostId)
	{
		Refresh();
	}

	private void OnLevelBuffRemove(LevelBuffData buffData, LevelBuffHostType hostType, long hostId)
	{
		Refresh();
	}

	private void OnLevelBuffClear(long pid, long heroId, bool isForceClearAll)
	{
		Refresh();
	}
}
