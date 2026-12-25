using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuUnrealSeaMapLayer : TaiWuMapLayerBase
{
	public Action<TaiWuUnrealSeaNodeViewData> EventOnBattleNodeClick;

	public Action<TaiWuUnrealSeaNodeViewData> EventOnDialogNodeClick;

	private ConfigDataTaiWuUnrealSeaClientInfo m_clientConfig;

	private TaiWuMoveConfig m_defaultMoveConfig;

	private readonly Dictionary<int, TaiWuMoveConfig> m_moveConfigDict = new Dictionary<int, TaiWuMoveConfig>();

	[AutoBind("./Root/Map", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./Root/Map", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_mapScrollRect;

	[AutoBind("./Root/Map/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_mapScrollContent;

	[AutoBind("./Root/Map/Viewport/Content/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_mapDummyRoot;

	[AutoBind("./Root/Map/Viewport/Content/MapItems", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_mapItemsRoot;

	[AutoBind("./Root/Map/Viewport/Content/Roles", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rolesRoot;

	[AutoBind("./Root/ChapterItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_chapterItem;

	[AutoBind("./Root/Dialogtem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_dialogItem;

	public GameObject ChapterItemTemplate => m_chapterItem;

	public GameObject DialogItemTemplate => m_dialogItem;

	public TaiWuMoveConfig MoveConfig => GetMoveConfig(CurrentMapId);

	public override ScrollRect MapScrollRect => m_mapScrollRect;

	public override RectTransform MapMountRoot => m_mapDummyRoot;

	public override RectTransform MapObjectRoot => m_mapItemsRoot;

	public override RectTransform RolesRoot => m_rolesRoot;

	public void SetViewData(TaiWuUnrealSeaViewData p1)
	{
		if (m_clientConfig != p1?.ClientConfig)
		{
			m_clientConfig = p1?.ClientConfig;
			m_moveConfigDict.Clear();
		}
		GetUnrealSeaMapObjectComponent()?.UpdateInfo(p1);
	}

	public bool SelectBattleNode(TaiWuUnrealSeaNodeViewData p1)
	{
		return GetUnrealSeaMapObjectComponent()?.SelectBattleNode(p1) ?? false;
	}

	public bool SelectDialogNode(TaiWuUnrealSeaNodeViewData p1)
	{
		return GetUnrealSeaMapObjectComponent()?.SelectDialogNode(p1) ?? false;
	}

	public bool FocusNode(TaiWuUnrealSeaNodeViewData p1)
	{
		return GetUnrealSeaMapObjectComponent()?.FocusNode(p1) ?? false;
	}

	public bool TryGetBattleNodeContext(TaiWuUnrealSeaNodeViewData p1, out TaiWuBattleChapterItemUIController p2)
	{
		p2 = null;
		return GetUnrealSeaMapObjectComponent()?.TryGetBattleNodeContext(p1, out p2) ?? false;
	}

	public void PlaceRolesToNode(TaiWuUnrealSeaNodeViewData p1)
	{
		GetUnrealSeaMapObjectComponent()?.PlaceRolesToNode(p1);
	}

	public bool PlayRoleMove(TaiWuUnrealSeaNodeViewData p1, TaiWuUnrealSeaNodeViewData p2, Action p3)
	{
		return GetUnrealSeaMapObjectComponent()?.PlayRoleMove(p1, p2, p3) ?? false;
	}

	public bool DebugPlayRoleMove(int p1, Vector2Int p2, Vector2Int p3)
	{
		return GetUnrealSeaMapObjectComponent()?.DebugPlayRoleMove(p1, p2, p3) ?? false;
	}

	public TaiWuMoveConfig GetMoveConfig(int p1)
	{
		if (p1 > 0 && m_moveConfigDict.TryGetValue(p1, out var value) && value != null)
		{
			return value;
		}
		value = FindMoveConfig(p1);
		if (value != null)
		{
			m_moveConfigDict.set_Item(p1, value);
			return value;
		}
		if (m_defaultMoveConfig == null && m_mapRoot != null)
		{
			m_defaultMoveConfig = m_mapRoot.GetComponent<TaiWuMoveConfig>();
		}
		if (m_defaultMoveConfig == null && gameObject != null)
		{
			m_defaultMoveConfig = gameObject.GetComponent<TaiWuMoveConfig>();
		}
		return m_defaultMoveConfig;
	}

	internal Transform FindMoveConfigNode(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		Transform transform = FindMoveConfigNode((gameObject != null) ? gameObject.transform : null, p1);
		if (transform != null)
		{
			return transform;
		}
		transform = FindMoveConfigNode((m_mapRoot != null && m_mapRoot.transform.parent != null) ? m_mapRoot.transform.parent : null, p1);
		if (transform != null)
		{
			return transform;
		}
		return FindMoveConfigNode((m_mapRoot != null) ? m_mapRoot.transform : null, p1);
	}

	internal void RaiseBattleNodeClick(TaiWuUnrealSeaNodeViewData p1)
	{
		EventOnBattleNodeClick?.Invoke(p1);
	}

	internal void RaiseDialogNodeClick(TaiWuUnrealSeaNodeViewData p1)
	{
		EventOnDialogNodeClick?.Invoke(p1);
	}

	protected override void RegisterMapComponents()
	{
		RegisterMapComponent(new TaiWuMapLoaderComponent());
		RegisterMapComponent(new TaiWuMapGridComponent());
		RegisterMapComponent(new TaiWuMapViewportComponent());
		RegisterMapComponent(new TaiWuMapEffectComponent());
		RegisterMapComponent(new TaiWuMapRoleComponent());
		RegisterMapComponent(new TaiWuMapRoleMoveLineComponent());
		RegisterMapComponent(new TaiWuMapRoleMoveComponent());
		RegisterMapComponent(new TaiWuUnrealSeaMapObjectComponent());
		RegisterMapComponent(new TaiWuMapDebugComponent());
	}

	protected override void OnCurrentMapChanged(int p1)
	{
		base.OnCurrentMapChanged(p1);
		GetMapComponent<TaiWuMapRoleMoveComponent>()?.StopMove();
		GetUnrealSeaMapObjectComponent()?.HideAllNodes();
		GetMapComponent<TaiWuMapRoleComponent>()?.HideAllRoles();
	}

	public override void ClearMap()
	{
		base.ClearMap();
		m_moveConfigDict.Clear();
		m_defaultMoveConfig = null;
		m_clientConfig = null;
	}

	private TaiWuUnrealSeaMapObjectComponent GetUnrealSeaMapObjectComponent()
	{
		return GetMapComponent<TaiWuUnrealSeaMapObjectComponent>();
	}

	private TaiWuMoveConfig FindMoveConfig(int p1)
	{
		int mapIndex = GetMapIndex(p1);
		string moveConfigNodePath = GetMoveConfigNodePath(mapIndex);
		if (!string.IsNullOrEmpty(moveConfigNodePath))
		{
			Transform transform = FindMoveConfigNode(moveConfigNodePath);
			TaiWuMoveConfig taiWuMoveConfig = ((transform != null) ? transform.GetComponent<TaiWuMoveConfig>() : null);
			if (taiWuMoveConfig != null)
			{
				return taiWuMoveConfig;
			}
		}
		return null;
	}

	private int GetMapIndex(int p1)
	{
		if (m_clientConfig == null || m_clientConfig.MapIds == null)
		{
			return -1;
		}
		for (int i = 0; i < m_clientConfig.MapIds.Count; i++)
		{
			if (m_clientConfig.MapIds.get_Item(i) == p1)
			{
				return i;
			}
		}
		return -1;
	}

	private string GetMoveConfigNodePath(int p1)
	{
		if (m_clientConfig == null || m_clientConfig.MapNodePaths == null || p1 < 0 || p1 >= m_clientConfig.MapNodePaths.Count)
		{
			return string.Empty;
		}
		return m_clientConfig.MapNodePaths.get_Item(p1);
	}

	private static Transform FindMoveConfigNode(Transform p1, string p2)
	{
		if (!(p1 != null))
		{
			return null;
		}
		return TaiWuUnrealSeaUIUtility.FindChildByPath(p1, p2);
	}
}
