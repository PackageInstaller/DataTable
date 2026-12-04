using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapWorldPanel : UIBaseNode
{
	protected class UIB_UIN_MapWorldPanel
	{
		public ExLoopVerticalScrollRect scrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("scrollRect", out var value);
			scrollRect = value;
		}
	}

	public class RegionWorld : IReusableClass
	{
		public int worldGroupId;

		public CfgRegionCategory sampleCategory;

		public uint MaxStore => 20u;

		public void OnReset()
		{
			worldGroupId = 0;
			sampleCategory = null;
		}
	}

	private LoopScrollAdapter<UIN_MapWorldItem> _worldScrollList;

	private List<RegionWorld> _worldDataList = new List<RegionWorld>();

	private Comparison<RegionWorld> _sortComparasion = (RegionWorld x1, RegionWorld x2) => x1.worldGroupId - x2.worldGroupId;

	private int _playerWorld;

	protected UIB_UIN_MapWorldPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action<int> onClickWorld;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapWorldPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_worldScrollList = InitLoopScroll<UIN_MapWorldItem>(ui.scrollRect, OnUpdateWorldScrollList);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		onClickWorld = null;
	}

	public void Show(IReadOnlyDictionary<int, List<RegionCategory>> regionCategories)
	{
		Show();
		ClearData();
		int curRegionCid = Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid;
		foreach (KeyValuePair<int, List<RegionCategory>> item in (Dictionary<int, List<RegionCategory>>)regionCategories)
		{
			int key = item.Key;
			List<RegionCategory> value = item.Value;
			if (value.Count == 0)
			{
				continue;
			}
			RegionWorld regionWorld = ClassPool<RegionWorld>.Get();
			regionWorld.worldGroupId = key;
			RegionCategory regionCategory = value.get_Item(0);
			CfgRegionCategory sampleCategory = TableCenter.regionCategory.Get(regionCategory.categoryCid);
			regionWorld.sampleCategory = sampleCategory;
			_worldDataList.Add(regionWorld);
			if (_playerWorld != 0)
			{
				continue;
			}
			foreach (RegionCategory item2 in value)
			{
				foreach (CfgRegionInstance region in item2.regions)
				{
					if (region.Id == curRegionCid)
					{
						_playerWorld = key;
						break;
					}
				}
				if (_playerWorld != 0)
				{
					break;
				}
			}
		}
		_worldDataList.Sort(_sortComparasion);
		_worldScrollList.RefillCells(_worldDataList.Count);
	}

	private void ClearData()
	{
		foreach (RegionWorld worldData in _worldDataList)
		{
			ClassPool<RegionWorld>.Put(worldData);
		}
		_worldDataList.Clear();
		_playerWorld = 0;
	}

	private void OnUpdateWorldScrollList(UIN_MapWorldItem cell, int index)
	{
		RegionWorld regionWorld = _worldDataList.get_Item(index);
		cell.Show(regionWorld.worldGroupId, regionWorld.sampleCategory, _playerWorld == regionWorld.worldGroupId, OnClickWorld);
	}

	private void OnClickWorld(int worldCategory)
	{
		onClickWorld?.Invoke(worldCategory);
	}
}
