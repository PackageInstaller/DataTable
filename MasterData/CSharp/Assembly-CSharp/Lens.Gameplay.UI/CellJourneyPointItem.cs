using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellJourneyPointItem : UIModule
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

	public float tiggerRange;

	public int guid = -1;

	public bool bInit;

	public GameObject charObjSkin;

	public bool needCheckTarget;

	public int m_currentTraceJourneyTaskId = -1;

	public TaskMapTriggerData triggerData;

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
		m_currentTraceJourneyTaskId = -1;
		m_longPressFlag = false;
		m_rotateCam = false;
		m_revertFov = false;
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.RefreshScreenUIEffect, OnRefreshEffect);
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
		m_currentTraceJourneyTaskId = -1;
		triggerData = null;
		tiggerRange = 0f;
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.RefreshScreenUIEffect, OnRefreshEffect);
	}

	public void RefreshTargetPoint(RectTransform guidePointViewPort)
	{
		Vector3 entityPos = Vector3.zero;
		bool flag = false;
		if (m_currentTraceJourneyTaskId > 0)
		{
			StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(m_currentTraceJourneyTaskId);
			flag = AzurWorld.JourneyMgr.TryGetTraceInfo(m_currentTraceJourneyTaskId, out var traceInfo) && traceInfo.isCurrentScene && traceInfo.canTrace;
			if (flag)
			{
				entityPos = traceInfo.position;
			}
		}
		if (!flag)
		{
			if (bind.Get<GameObject>(Const.guidePoint) != null && bind.Get<GameObject>(Const.guidePoint).activeSelf)
			{
				bind.SetBool(Const.guidePoint, val: false);
			}
			m_showEffect = false;
			return;
		}
		CommonLogicProcess(entityPos, guidePointViewPort);
		if (!m_showEffect)
		{
			AudioManager.Play("Play_SFX_System_UI_Quest_Guidance_Ping");
			m_effect.Play();
			m_showEffect = true;
		}
		if (IsHidden())
		{
			bind.SetBool(Const.guidePoint, val: false);
		}
	}

	private bool IsHidden()
	{
		if (charObjSkin != null)
		{
			int num = LayerMask.NameToLayer("Hidden");
			return charObjSkin.layer == num;
		}
		return false;
	}

	public void CommonLogicProcess(Vector3 entityPos, RectTransform guidePointViewPort)
	{
		if (m_guidePoint.RefreshTargetPos(entityPos.x, entityPos.y, entityPos.z, guidePointViewPort, tiggerRange) && bind.Get<GameObject>(Const.guidePoint).activeSelf && m_effect != null)
		{
			AudioManager.Play("Play_SFX_System_UI_Quest_Guidance_Ping");
			m_effect.Play();
		}
	}

	public void SetNeedBg()
	{
		bind.GetComponent<RectTransform>("guidePointTransfrom").gameObject.GetComponent<LImage>().enabled = true;
	}

	private void OnRefreshEffect(EJourneyEvent id, VarList args)
	{
		if (args != null)
		{
			int num = args.GetInt(0);
			if (m_currentTraceJourneyTaskId == num && !m_effect.IsParticleSystemsPlaying())
			{
				AudioManager.Play("Play_SFX_System_UI_Quest_Guidance_Ping");
				m_effect.Play();
			}
		}
	}
}
