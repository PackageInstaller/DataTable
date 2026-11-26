using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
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

public class GuidePointItem : UIModule
{
	public class Const
	{
		public static string imgIcon = "imgIcon";

		public static string imgIconBg = "imgIconBg";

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

	public ModelControl modelControl;

	public TraceInfoBase traceInfoBase;

	public float tiggerRange;

	public int guid = -1;

	public bool bInit;

	public GameObject charObjSkin;

	public int taskId = -1;

	public int nodeId = -1;

	public int index = -1;

	public int mapDataIndex = -1;

	public TaskMapTriggerData triggerData;

	public int bindEntityId = -1;

	public override void Created()
	{
		bind.SetString(Const.imgIcon, "UI/Atlas/MapNode/tex_icon_mapnode_zhuxian.png");
		bind.SetBool(Const.guidePoint, val: false);
		bind.SetBool(Const.targetDirection, val: false);
		bind.SetString(Const.distance_label, "");
		bind.SetFloat(Const.longPressAmount, 0f);
		bind.GetComponent<RectTransform>("guidePointTransfrom").gameObject.GetComponent<LImage>().enabled = false;
		m_targetDirection = bind.GetComponent<RectTransform>("targetDirection");
		m_imgSelf = bind.GetComponent<LImage>("imgSelf");
		m_guidePointTransfrom = bind.GetComponent<RectTransform>("guidePointTransfrom");
		m_guidePointTransfrom.pivot = new Vector2(0.5f, 0f);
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
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshScreenUIEffect, OnRefreshEffect);
		m_guidePoint.Init();
	}

	public override void OnShow()
	{
		base.OnShow();
		m_showEffect = false;
		if (m_effect != null)
		{
			m_effect.gameObject.SetActive(value: true);
		}
	}

	public override void OnHide()
	{
		traceInfoBase?.SetScreenGuideVisible(visible: false);
		m_showEffect = false;
		if (m_effect != null)
		{
			m_effect.Stop();
			m_effect.gameObject.SetActive(value: false);
		}
	}

	public override void OnClose()
	{
		m_totalTime = 0f;
		m_rotateCam = false;
		traceInfoBase?.SetScreenGuideVisible(visible: false);
		taskId = -1;
		nodeId = -1;
		index = -1;
		mapDataIndex = -1;
		traceInfoBase = null;
		triggerData = null;
		tiggerRange = 0f;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshScreenUIEffect, OnRefreshEffect);
	}

	public void RefreshTargetPoint(RectTransform guidePointViewPort)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		Vector3 entityPos = Vector3.zero;
		bool flag = false;
		if (traceInfoBase != null)
		{
			if (traceInfoBase.TaskId != taskId || traceInfoBase.NodeId != nodeId || traceInfoBase.Index != index || traceInfoBase.multiTraceDataIndex != mapDataIndex)
			{
				TraceInfoBase taskSpecifiedTraceInfo = AzurWorld.TaskMgr.GetTaskSpecifiedTraceInfo(taskId, nodeId, index, -1, mapDataIndex);
				traceInfoBase.SetScreenGuideVisible(visible: false);
				if (taskSpecifiedTraceInfo != null)
				{
					traceInfoBase = taskSpecifiedTraceInfo;
				}
				else
				{
					traceInfoBase = null;
				}
			}
			if (traceInfoBase != null)
			{
				entityPos = traceInfoBase.GetPosition(out var res, addHeight: true);
				flag = res && AzurWorld.TaskMgr.IsTaskShouldShow(traceInfoBase, addHeight: true) && traceInfoBase.CheckInteractTimeRange();
			}
		}
		if (controllingEntity == null || traceInfoBase == null || !flag)
		{
			traceInfoBase?.SetScreenGuideVisible(visible: false);
			if (bind.Get<GameObject>(Const.guidePoint) != null && bind.Get<GameObject>(Const.guidePoint).activeSelf)
			{
				bind.SetBool(Const.guidePoint, val: false);
			}
			m_showEffect = false;
			return;
		}
		CommonLogicProcess(entityPos, guidePointViewPort);
		traceInfoBase.SetScreenGuideVisible(bind.Get<GameObject>(Const.guidePoint)?.activeSelf ?? false);
		if (!m_showEffect && !m_effect.IsParticleSystemsPlaying() && m_effect.gameObject.activeInHierarchy)
		{
			AudioManager.Play("Play_SFX_System_UI_Quest_Guidance_Ping");
			m_effect.Play();
			m_showEffect = true;
		}
		if (IsHidden())
		{
			bind.SetBool(Const.guidePoint, val: false);
			traceInfoBase.SetScreenGuideVisible(visible: false);
		}
	}

	private bool IsHidden()
	{
		WorldEntity worldEntity = null;
		if (triggerData != null)
		{
			worldEntity = AzurWorld.TaskMgr.GetTaskNpcInfo(taskId, triggerData.targetId, triggerData.sceneId, triggerData.isClientCreate)?.unit?.GetInstance<WorldEntity>();
		}
		if (worldEntity == null || !worldEntity.IsValid())
		{
			modelControl = null;
			charObjSkin = null;
			bindEntityId = -1;
			return false;
		}
		ModelControl component = worldEntity.transform.gameObject.GetComponent<ModelControl>();
		if (component == null)
		{
			modelControl = null;
			charObjSkin = null;
			bindEntityId = -1;
			return false;
		}
		if (modelControl != component || bindEntityId != worldEntity.data.entityId || charObjSkin == null)
		{
			modelControl = component;
			bindEntityId = worldEntity.data.entityId;
			Component componentByType = modelControl.GetComponentByType(typeof(SkinnedMeshRenderer));
			charObjSkin = ((componentByType != null) ? componentByType.gameObject : null);
		}
		if (charObjSkin != null)
		{
			return charObjSkin.layer == LayerMask.NameToLayer("Hidden");
		}
		return false;
	}

	public void CommonLogicProcess(Vector3 entityPos, RectTransform guidePointViewPort)
	{
		if (m_guidePoint.RefreshTargetPos(entityPos.x, entityPos.y, entityPos.z, guidePointViewPort, tiggerRange) && bind.Get<GameObject>(Const.guidePoint).activeSelf && m_effect != null && !m_effect.IsParticleSystemsPlaying() && m_effect.gameObject.activeInHierarchy)
		{
			AudioManager.Play("Play_SFX_System_UI_Quest_Guidance_Ping");
			m_effect.Play();
			m_showEffect = true;
		}
	}

	public void SetNeedBg()
	{
		bind.GetComponent<RectTransform>("guidePointTransfrom").gameObject.GetComponent<LImage>().enabled = true;
	}

	private void OnRefreshEffect(ETaskEvent id, VarList args)
	{
		if (args != null)
		{
			int num = args.GetInt(0);
			if (m_effect != null && taskId == num && !m_effect.IsParticleSystemsPlaying() && m_effect.gameObject.activeInHierarchy)
			{
				AudioManager.Play("Play_SFX_System_UI_Quest_Guidance_Ping");
				m_effect.Play();
			}
		}
	}
}
