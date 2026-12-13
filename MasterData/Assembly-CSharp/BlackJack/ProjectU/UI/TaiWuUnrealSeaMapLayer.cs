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

	public void SetViewData(TaiWuUnrealSeaViewData _1)
	{
		if (m_clientConfig != _1?.ClientConfig)
		{
			m_clientConfig = _1?.ClientConfig;
			m_moveConfigDict.Clear();
		}
		GetUnrealSeaMapObjectComponent()?.UpdateInfo(_1);
	}

	public bool SelectBattleNode(TaiWuUnrealSeaNodeViewData _1)
	{
		return GetUnrealSeaMapObjectComponent()?.SelectBattleNode(_1) ?? false;
	}

	public bool SelectDialogNode(TaiWuUnrealSeaNodeViewData _1)
	{
		return GetUnrealSeaMapObjectComponent()?.SelectDialogNode(_1) ?? false;
	}

	public bool FocusNode(TaiWuUnrealSeaNodeViewData _1)
	{
		return GetUnrealSeaMapObjectComponent()?.FocusNode(_1) ?? false;
	}

	public bool TryGetBattleNodeContext(TaiWuUnrealSeaNodeViewData _1, out TaiWuBattleChapterItemUIController _1)
	{
		_1 = null;
		return GetUnrealSeaMapObjectComponent()?.TryGetBattleNodeContext(_1, out _1) ?? false;
	}

	public void PlaceRolesToNode(TaiWuUnrealSeaNodeViewData _1)
	{
		GetUnrealSeaMapObjectComponent()?.PlaceRolesToNode(_1);
	}

	public bool PlayRoleMove(TaiWuUnrealSeaNodeViewData _1, TaiWuUnrealSeaNodeViewData _1, Action _1)
	{
		return GetUnrealSeaMapObjectComponent()?.PlayRoleMove(_1, _1, _1) ?? false;
	}

	public bool DebugPlayRoleMove(int _1, Vector2Int _1, Vector2Int _1)
	{
		return GetUnrealSeaMapObjectComponent()?.DebugPlayRoleMove(_1, _1, _1) ?? false;
	}

	public TaiWuMoveConfig GetMoveConfig(int _1)
	{
		if (_1 > 0 && m_moveConfigDict.TryGetValue(_1, out var value) && value != null)
		{
			return value;
		}
		value = FindMoveConfig(_1);
		if (value != null)
		{
			m_moveConfigDict.set_Item(_1, value);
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

	internal Transform FindMoveConfigNode(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		Transform transform = FindMoveConfigNode((gameObject != null) ? gameObject.transform : null, _1);
		if (transform != null)
		{
			return transform;
		}
		transform = FindMoveConfigNode((m_mapRoot != null && m_mapRoot.transform.parent != null) ? m_mapRoot.transform.parent : null, _1);
		if (transform != null)
		{
			return transform;
		}
		return FindMoveConfigNode((m_mapRoot != null) ? m_mapRoot.transform : null, _1);
	}

	internal void RaiseBattleNodeClick(TaiWuUnrealSeaNodeViewData _1)
	{
		EventOnBattleNodeClick?.Invoke(_1);
	}

	internal void RaiseDialogNodeClick(TaiWuUnrealSeaNodeViewData _1)
	{
		EventOnDialogNodeClick?.Invoke(_1);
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

	protected override void OnCurrentMapChanged(int _1)
	{
		base.OnCurrentMapChanged(_1);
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

	private TaiWuMoveConfig FindMoveConfig(int _1)
	{
		int mapIndex = GetMapIndex(_1);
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

	private int GetMapIndex(int _1)
	{
		if (m_clientConfig == null || m_clientConfig.MapIds == null)
		{
			return -1;
		}
		for (int i = 0; i < m_clientConfig.MapIds.Count; i++)
		{
			if (m_clientConfig.MapIds.get_Item(i) == _1)
			{
				return i;
			}
		}
		return -1;
	}

	private string GetMoveConfigNodePath(int _1)
	{
		if (m_clientConfig == null || m_clientConfig.MapNodePaths == null || _1 < 0 || _1 >= m_clientConfig.MapNodePaths.Count)
		{
			return string.Empty;
		}
		return m_clientConfig.MapNodePaths.get_Item(_1);
	}

	private static Transform FindMoveConfigNode(Transform _1, string _1)
	{
		if (!(_1 != null))
		{
			return null;
		}
		return TaiWuUnrealSeaUIUtility.FindChildByPath(_1, _1);
	}
}
