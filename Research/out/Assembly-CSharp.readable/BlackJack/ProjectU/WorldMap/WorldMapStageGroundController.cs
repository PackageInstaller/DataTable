using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageGroundController : PrefabControllerBase
{
	public WorldMapStageGroundSpeed m_speedScript;

	private List<Material> m_materials = new List<Material>();

	private float m_duration = 0.45f;

	private float m_ticks;

	private bool m_isShowAni;

	private bool m_isAlphaPlus;

	private ConfigDataWayPointInfo m_wayPointInfo;

	private ConfigDataWorldMapStageInfo m_stageInfo;

	private List<Animator> m_animatorLst = new List<Animator>();

	[AutoBind("./GroundPoint_Front", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_frontAnimator;

	[AutoBind("./GroundPoint", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_pointAnimator;

	[AutoBind("./GroundPoint_Back", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_backAnimator;

	public ConfigDataWorldMapStageInfo WorldMapStageInfo => m_stageInfo;

	private void Update()
	{
		if (m_isShowAni)
		{
			m_ticks += Time.deltaTime;
			float p = ((m_duration > 0f) ? Mathf.Clamp01(m_ticks / m_duration) : 1f);
			SetMatAlpha((!m_isAlphaPlus) ? 1 : 0, m_isAlphaPlus ? 1 : 0, p);
		}
	}

	public static WorldMapStageGroundController CreateGroundController(int p1, GameObject p2)
	{
		WorldMapStageGroundController worldMapStageGroundController = null;
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		if (configDataWayPointInfo == null)
		{
			Debug.LogError("in CreateGroundController , wayPoint Info is Null");
			return null;
		}
		ConfigDataWorldMapStageInfo configDataWorldMapStageInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapStageInfo(configDataWayPointInfo.StageId);
		if (configDataWorldMapStageInfo != null)
		{
			GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataWorldMapStageInfo.GroundRes);
			if ((bool)resource)
			{
				worldMapStageGroundController = GameObjectUtility.AddControllerToGameObject<WorldMapStageGroundController>(GameObjectInstanteUtil.Instantiate(resource));
				worldMapStageGroundController.transform.SetParent(p2.transform, worldPositionStays: false);
				worldMapStageGroundController.transform.localPosition = Vector3.zero;
				worldMapStageGroundController.transform.localScale = Vector3.one;
				worldMapStageGroundController.Initialize(configDataWayPointInfo, configDataWorldMapStageInfo);
			}
		}
		return worldMapStageGroundController;
	}

	public void SetShowAniAndAlpha(bool p1, bool p2)
	{
		m_isShowAni = p1;
		m_isAlphaPlus = p2;
		m_ticks = 0f;
	}

	private void Initialize(ConfigDataWayPointInfo p1, ConfigDataWorldMapStageInfo p2)
	{
		m_wayPointInfo = p1;
		m_stageInfo = p2;
		m_speedScript = gameObject.GetOrAddComponent<WorldMapStageGroundSpeed>();
		m_animatorLst = gameObject.GetComponentsInChildren<Animator>().ToList();
		m_isShowAni = false;
		m_isAlphaPlus = false;
		foreach (Renderer item in GetComponentsInChildren<Renderer>().ToList())
		{
			List<Material> collection = item.materials.ToList();
			m_materials.AddRange(collection);
		}
		m_duration = 1f;
		m_ticks = 0f;
	}

	public void SetMatAlpha(float p1, float p2, float p3)
	{
		foreach (Material material in m_materials)
		{
			if (material.HasProperty("_Color"))
			{
				Color color = material.color;
				float a = Mathf.Lerp(p1, p2, p3);
				material.color = new Color(color.r, color.g, color.b, a);
			}
		}
	}

	public void SetGourndAniSpeed(float p1)
	{
		if (m_animatorLst == null || m_animatorLst.Count <= 0)
		{
			return;
		}
		foreach (Animator item in m_animatorLst)
		{
			item.speed = p1;
		}
	}

	public void SetGroundSpeed(bool p1, bool p2 = false)
	{
		if (p2)
		{
			SetFontAnimator(0f);
			SetPointAnimator(0f);
			SetBackAnimator(0f);
		}
		else if (p1)
		{
			SetFontAnimator(m_speedScript.m_point_front_max_speed);
			SetPointAnimator(m_speedScript.m_point_max_speed);
			SetBackAnimator(m_speedScript.m_point_back_max_speed);
		}
		else
		{
			SetFontAnimator(m_speedScript.m_point_front_nor_speed);
			SetPointAnimator(m_speedScript.m_point_nor_speed);
			SetBackAnimator(m_speedScript.m_point_nor_speed);
		}
	}

	private void SetFontAnimator(float p1)
	{
		if (m_frontAnimator != null)
		{
			m_frontAnimator.speed = p1;
		}
	}

	private void SetPointAnimator(float p1)
	{
		if (m_pointAnimator != null)
		{
			m_pointAnimator.speed = p1;
		}
	}

	private void SetBackAnimator(float p1)
	{
		if (m_backAnimator != null)
		{
			m_backAnimator.speed = p1;
		}
	}
}
