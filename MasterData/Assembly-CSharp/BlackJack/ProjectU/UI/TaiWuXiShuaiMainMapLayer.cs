using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainMapLayer : TaiWuMapLayerBase
{
	public Action<TaiWuXiShuaiMainNodeViewData> EventOnNodeClick;

	private readonly HashSet<int> m_registeredLinkageMapIds = new HashSet<int>();

	[AutoBind("./Root/Map", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_mapScrollRect;

	[AutoBind("./Root/Map/Viewport/Content/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_mapDummyRoot;

	[AutoBind("./Root/Map/Viewport/Content/MapItems", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_mapItemsRoot;

	[AutoBind("./Root/Map/Viewport/Content/Roles", AutoBindAttribute.InitState.Inactive, true)]
	public RectTransform m_rolesRoot;

	[AutoBind("./Root/XiShuai", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_catchNodeTemplate;

	[AutoBind("./Root/QiZi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_masterNodeTemplate;

	[AutoBind("./Root/Chest", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureNodeTemplate;

	public TaiWuMapGridComponent GridComponent => GetMapComponent<TaiWuMapGridComponent>();

	public RectTransform MapItemsRoot => m_mapItemsRoot;

	public GameObject CatchNodeTemplate => m_catchNodeTemplate;

	public GameObject MasterNodeTemplate => m_masterNodeTemplate;

	public GameObject TreasureNodeTemplate => m_treasureNodeTemplate;

	public override ScrollRect MapScrollRect => m_mapScrollRect;

	public override RectTransform MapMountRoot => m_mapDummyRoot;

	public override RectTransform MapObjectRoot => m_mapItemsRoot;

	public override RectTransform RolesRoot => m_rolesRoot;

	public bool SwitchXiShuaiMap(int _1)
	{
		if (!TryPrepareLinkageMap(_1, out var _2) || !base.SwitchMap(_2))
		{
			ClearObjectComponentData();
			return false;
		}
		SyncScrollContentSize();
		return true;
	}

	public void RefreshMapObjects(int _1, IReadOnlyList<TaiWuXiShuaiMainNodeViewData> _1, int _1)
	{
		GetXiShuaiMapObjectComponent()?.UpdateInfo(_1, _1, _1);
		GetPositionComponent()?.UpdateInfo(_1);
		UpdateMapObject();
	}

	public bool TryGetMapAnchoredPosition(out Vector2 _1)
	{
		_1 = Vector2.zero;
		return GetPositionComponent()?.TryGetMapAnchoredPosition(out _1) ?? false;
	}

	public bool RestoreMapAnchoredPosition(Vector2 _1)
	{
		return GetPositionComponent()?.RestoreMapAnchoredPosition(_1) ?? false;
	}

	public bool FocusFirstUnlockedNode()
	{
		return GetPositionComponent()?.FocusFirstUnlockedNode() ?? false;
	}

	internal void RaiseNodeClick(TaiWuXiShuaiMainNodeViewData _1)
	{
		EventOnNodeClick?.Invoke(_1);
	}

	public override void ClearMap()
	{
		base.ClearMap();
		m_registeredLinkageMapIds.Clear();
	}

	protected override void RegisterMapComponents()
	{
		RegisterMapComponent(new TaiWuMapLoaderComponent());
		RegisterMapComponent(new TaiWuMapGridComponent());
		RegisterMapComponent(new TaiWuMapViewportComponent());
		RegisterMapComponent(new TaiWuXiShuaiMainMapPositionComponent());
		RegisterMapComponent(new TaiWuMapEffectComponent());
		RegisterMapComponent(new TaiWuXiShuaiMainMapObjectComponent());
		RegisterMapComponent(new TaiWuMapDebugComponent());
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private bool TryPrepareLinkageMap(int _1, out int _1)
	{
		_1 = 0;
		if (m_mapDummyRoot == null)
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(_1);
		if (configDataTaiWuXiShuaiMapInfo == null || configDataTaiWuXiShuaiMapInfo.LinkageMapClientId <= 0)
		{
			return false;
		}
		_1 = configDataTaiWuXiShuaiMapInfo.LinkageMapClientId;
		if (!m_registeredLinkageMapIds.Contains(_1))
		{
			GetMapComponent<TaiWuMapLoaderComponent>()?.RegisterMap(_1, m_mapDummyRoot);
			m_registeredLinkageMapIds.Add(_1);
		}
		return true;
	}

	private void ClearObjectComponentData()
	{
		GetXiShuaiMapObjectComponent()?.Clear();
	}

	private TaiWuXiShuaiMainMapObjectComponent GetXiShuaiMapObjectComponent()
	{
		return GetMapComponent<TaiWuXiShuaiMainMapObjectComponent>();
	}

	private TaiWuXiShuaiMainMapPositionComponent GetPositionComponent()
	{
		return GetMapComponent<TaiWuXiShuaiMainMapPositionComponent>();
	}
}
