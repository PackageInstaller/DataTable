using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapEntrustTaskNode : MapNode
{
	public GameObject bubble;

	public GameObject goLimited;

	private LuaTable m_gameEventStore = LuaShitManager.GetTable("L_GameEventStore");

	public MapEntrustTaskNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapEntrustTaskNode.prefab";
		m_gameEventStore.DoStoreListenCallFunc("gameEventDelete", EndActivity);
	}

	public MapEntrustTaskNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapEntrustTaskNode.prefab";
		m_gameEventStore.DoStoreListenCallFunc("gameEventDelete", EndActivity);
	}

	public override void OnDestroy()
	{
		m_gameEventStore.DoStoreUnListenCallFunc("gameEventDelete", EndActivity);
		base.OnDestroy();
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNode = trans.Find("aniRoot/nodeIcon").gameObject.GetComponent<LImage>();
		imgNodeGo = trans.Find("aniRoot/nodeIconBg").gameObject;
		imgNodeBg = imgNodeGo.GetComponent<LImage>();
		btnNode = go.GetComponent<LButton>();
		choose = trans.Find("aniRoot/IsChoose").gameObject;
		chooseParent = choose.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffect = go.GetComponent<UIEffectControl>();
		location = trans.Find("aniRoot/nodeIcon/location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		bubble = trans.Find("aniRoot/nodeIcon/bubble").gameObject;
		goLimited = trans.Find("aniRoot/cellImgLimited").gameObject;
		goLimited.SetActive(value: true);
		trans.Reset(parent);
		ResetBigMip();
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		if (!(go == null))
		{
			base.RefreshState(mapData);
			if (IsMiniMap)
			{
				goLimited.SetActive(value: false);
			}
			else
			{
				RefreshActivityIcon();
			}
		}
	}

	private void RefreshActivityIcon()
	{
		int num = 20001;
		bool flag = false;
		LuaTable luaTable = m_gameEventStore.DoFunc<int, LuaTable>("getGameEventData", num);
		flag = luaTable != null && luaTable.DoFunc<bool>("isValid");
		if (1 == 1)
		{
			if (goLimited != null)
			{
				goLimited.ActiveTrans(flag);
			}
		}
		else if (bubble != null)
		{
			bubble.ActiveTrans(flag);
		}
		if (flag)
		{
			string iconByActivityId = GetIconByActivityId(num);
			RefreshBubble(iconByActivityId);
		}
	}

	private void RefreshBubble(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			bubble?.GetComponent<LImage>()?.LoadSprite(icon);
		}
	}

	private string GetIconByActivityId(int tabId)
	{
		return TDBaseTable<TDGameEventsKiboDuelMapTable, TDGameEventsKiboDuelMap, int>.GetData(tabId).icon[0];
	}

	private void EndActivity()
	{
		RefreshActivityIcon();
	}

	public override void OnReset()
	{
		base.OnReset();
		bubble = null;
		goLimited = null;
	}

	public void SetIconBgActive(bool bgactive)
	{
		imgNodeGo.SetActive(bgactive);
	}
}
