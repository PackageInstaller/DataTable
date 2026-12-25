using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageMonsterActorController : WorldMapStageActorBaseController
{
	public int m_id;

	private WorldStageActorSignController m_signController;

	protected NormalSceneActor m_normalSceneActor;

	private ConfigDataWayPointEventInfo m_eventInfo;

	private List<ParticleSystem> m_particleList;

	public static WorldMapStageMonsterActorController CreateStageActor(ConfigDataWayPointEventInfo p1, Transform p2)
	{
		WorldMapStageMonsterActorController worldMapStageMonsterActorController = null;
		if (p1.CharId != 0)
		{
			worldMapStageMonsterActorController = GameObjectUtility.AddControllerToGameObject<WorldMapStageMonsterActorController>(SceneActorUtility.CreateNormalSceneActorGameObject(p1.CharId, 0, p2, p4: false).gameObject);
			worldMapStageMonsterActorController.m_eventInfo = p1;
			worldMapStageMonsterActorController.Initialize();
		}
		else
		{
			worldMapStageMonsterActorController = CreateCtrlByModel(p1, p2);
			if (worldMapStageMonsterActorController == null)
			{
				return null;
			}
			worldMapStageMonsterActorController.Initialize();
		}
		return worldMapStageMonsterActorController;
	}

	private static WorldMapStageMonsterActorController CreateCtrlByModel(ConfigDataWayPointEventInfo p1, Transform p2)
	{
		string model = p1.Model;
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(model);
		if (resource == null)
		{
			return null;
		}
		WorldMapStageMonsterActorController worldMapStageMonsterActorController = GameObjectUtility.AddControllerToGameObject<WorldMapStageMonsterActorController>(GameObjectInstanteUtil.Instantiate(resource));
		worldMapStageMonsterActorController.transform.SetParent(p2, worldPositionStays: false);
		worldMapStageMonsterActorController.m_eventInfo = p1;
		return worldMapStageMonsterActorController;
	}

	protected override void Initialize()
	{
		base.Initialize();
		m_animator = GetComponentInChildren<Animator>();
		WorldStageType = WorldStageObjType.Monster;
		m_normalSceneActor = gameObject.GetOrAddComponent<NormalSceneActor>();
		if (m_normalSceneActor != null && m_eventInfo != null && m_eventInfo.CharId != 0)
		{
			m_normalSceneActor.Initialize(m_eventInfo.CharId, 0, 0);
		}
		transform.transform.localPosition = Vector3.zero;
		m_signController = WorldStageActorSignController.CreatEventSign(this, m_eventInfo);
		SetIdleAnim();
		gameObject.SetLayer(LayerMask.NameToLayer("WorldMapStage"));
		m_particleList = gameObject.GetComponentsInChildren<ParticleSystem>().ToList();
		if (m_eventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox)
		{
			ShowEff(p1: false);
		}
		InitModelPos();
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		if (m_normalSceneActor != null)
		{
			m_normalSceneActor.UnInitialize();
		}
	}

	public override NormalSceneActor SceneActor()
	{
		return m_normalSceneActor;
	}

	private void InitModelPos()
	{
		float num = 1f;
		Quaternion localRotation = Quaternion.Euler(0f, -40f, 0f);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_eventInfo.CharId);
		if (configDataCharacterInfo != null && ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId) != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (configDataCharacterShowInfo.WorldMapSclae != 0)
			{
				num = (float)configDataCharacterShowInfo.WorldMapSclae / 100f;
			}
			localRotation = ((configDataCharacterShowInfo.WorldMapAngle == 0) ? Quaternion.Euler(0f, -40f, 0f) : Quaternion.Euler(0f, configDataCharacterShowInfo.WorldMapAngle, 0f));
		}
		else
		{
			transform.localPosition = Vector3.zero;
		}
		transform.localScale = num * Vector3.one;
		transform.localRotation = localRotation;
	}

	public void PlayOpenAni()
	{
		if (m_eventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox)
		{
			if ((bool)m_animator && m_animator.gameObject.activeInHierarchy)
			{
				m_animator.SetTrigger("Open");
			}
			ShowEff(p1: true);
		}
	}

	public void ShowEff(bool p1)
	{
		if (m_particleList == null)
		{
			return;
		}
		foreach (ParticleSystem particle in m_particleList)
		{
			particle.SetActiveSafely(p1);
			if (p1)
			{
				particle.Play();
			}
		}
	}
}
