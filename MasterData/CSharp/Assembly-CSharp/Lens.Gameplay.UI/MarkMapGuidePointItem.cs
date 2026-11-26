using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MarkMapGuidePointItem : UIModule
{
	public class Const
	{
		public static string imgIcon = "imgIcon";

		public static string guidePoint = "guidePoint";

		public static string targetDirection = "targetDirection";

		public static string distance_label = "distance_label";

		public static string longPressAmount = "longPressAmount";
	}

	private bool m_showEffect;

	private float m_totalTime;

	private float m_rotateTime;

	private bool m_longPressFlag;

	private bool m_rotateCam;

	private bool m_revertFov;

	private LuaTable L_UI;

	public RectTransform m_targetDirection;

	public LImage m_imgSelf;

	public RectTransform m_guidePointTransfrom;

	public UIEffectControl m_effect;

	public MainCityGuidePoint m_guidePoint;

	public Func<Tuple<bool, Vector3>> getTargetPosFunc;

	public ModelControl modelControl;

	public float tiggerRange;

	public int guid = -1;

	public bool bInit;

	public GameObject charObjSkin;

	public bool needCheckTarget;

	public int taskId = -1;

	public TaskMapTriggerData triggerData;

	public override void Created()
	{
		bind.SetString(Const.imgIcon, "UI/Atlas/MapNode/tex_icon_mapnode_zhuxian.png");
		bind.SetBool(Const.guidePoint, val: false);
		bind.SetBool(Const.targetDirection, val: false);
		bind.SetString(Const.distance_label, "");
		bind.SetFloat(Const.longPressAmount, 0f);
		m_targetDirection = bind.GetComponent<RectTransform>("targetDirection");
		m_imgSelf = bind.GetComponent<LImage>("imgSelf");
		m_guidePointTransfrom = bind.GetComponent<RectTransform>("guidePointTransfrom");
		m_effect = bind.GetComponent<UIEffectControl>("effect");
		m_guidePoint = bind.GetComponent<MainCityGuidePoint>("guidePoint");
		m_guidePoint.Init();
		L_UI = LuaShitManager.GetTable("L_UI");
	}

	public override void OnOpen()
	{
		m_showEffect = false;
		m_totalTime = 0f;
		m_rotateTime = 0f;
		m_longPressFlag = false;
		m_rotateCam = false;
		m_revertFov = false;
		L_UI.DoMgrAddListenerFunc("startPathGuide", ShowPointEffect);
		m_guidePoint.Init();
	}

	public override void OnHide()
	{
		m_showEffect = false;
		m_effect.Stop();
	}

	public override void OnClose()
	{
		m_totalTime = 0f;
		m_rotateCam = false;
		L_UI.DoMgrRemoveListenerFunc("startPathGuide", ShowPointEffect);
	}

	public void CommonLogicProcess(Vector3 entityPos, RectTransform guidePointViewPort)
	{
		m_guidePoint.RefreshTargetPos(entityPos.x, entityPos.y, entityPos.z, guidePointViewPort, tiggerRange);
	}

	public void ShowPointEffect()
	{
		if (!m_guidePoint)
		{
			m_effect.Play();
		}
	}

	public void RefreshTargetPointMapMark(Canvas limitCanvas, RectTransform guidePointViewPort)
	{
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		if (mapAreaId <= 0)
		{
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		MapPointItem mapPointItem = store?.GetMarkByMapAreaInfo(mapAreaId, (uint)guid);
		if (mapPointItem == null || !store.GetTracing((uint)guid) || !TryGetMarkGuideEntityPos(mapPointItem, out var worldPos))
		{
			return;
		}
		if (!bInit)
		{
			string path = TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetData((int)mapPointItem.markId).icon[0];
			m_imgSelf.LoadSprite(path);
			m_imgSelf.SetNativeSize();
			bInit = true;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			bind.SetBool(Const.guidePoint, val: false);
			return;
		}
		bind.SetBool(Const.guidePoint, val: true);
		CommonLogicProcess(worldPos, guidePointViewPort);
		if (Math.Floor(Vector3.Distance(controllingEntity.entity.transform.position, worldPos)) <= 10.0)
		{
			AzurWorld.MapMgr.Req_worldMapMarkTraceDel((uint)guid);
			LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_mapGuideNodeItem");
		}
	}

	public static bool TryGetMarkGuideEntityPos(MapPointItem info, out Vector3 worldPos)
	{
		worldPos = default;
		if (info == null)
		{
			return false;
		}
		TDWorldArea areaData = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData((int)info.mapId);
		if (areaData == null)
		{
			return false;
		}
		if (areaData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			if (!info.isSetPosY)
			{
				return false;
			}
			worldPos = new Vector3(info.posX, info.posY, info.posZ);
			return true;
		}
		float areaHeight = TDWorldAreaTable.GetAreaHeight(in areaData);
		if (NavMeshManager.VerticalSamplePositionNavmesh(new Vector3(info.posX, 0f, info.posZ), areaHeight, out var hitPosition))
		{
			worldPos = new Vector3(info.posX, hitPosition.y, info.posZ);
			return true;
		}
		if (!info.isSetPosY)
		{
			return false;
		}
		worldPos = new Vector3(info.posX, info.posY, info.posZ);
		return true;
	}
}
