using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageActorCharacterController : WorldMapStageActorBaseController, IPointerClickHandler, IEventSystemHandler
{
	protected WorldMapTaskBase m_mapTaskBase;

	public float m_newDirection;

	public int m_charId;

	public bool m_isFirst;

	private bool m_isDir;

	private float m_addvalue;

	private float m_neDir;

	public const float m_directionTime = 0.2f;

	private CharacterBoneBinder m_boneBinder;

	protected NormalSceneActor m_normalSceneActor;

	public int CharId => m_charId;

	public static WorldMapStageActorCharacterController CreateStageActor(int p1, Transform p2, WorldMapTaskBase p3, int p4 = 0, bool p5 = true)
	{
		int p6 = GameStaticVar.playerContext.GetSkinId(p1);
		if (!p5)
		{
			p6 = p4;
		}
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(p1, p6, p2, p4: false);
		transform.name = transform.name.Replace("(Clone)", "");
		WorldMapStageActorCharacterController worldMapStageActorCharacterController = GameObjectUtility.AddControllerToGameObject<WorldMapStageActorCharacterController>(transform.gameObject);
		worldMapStageActorCharacterController.Initialize();
		worldMapStageActorCharacterController.InitInfo(p1, p2, p3, p4, p5);
		return worldMapStageActorCharacterController;
	}

	public static WorldMapStageActorCharacterController CreatePetActor(ConfigDataPetInfo p1, Transform p2, WorldMapTaskBase p3)
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(p1.Mode);
		if (resource == null)
		{
			return null;
		}
		WorldMapStageActorCharacterController worldMapStageActorCharacterController = GameObjectUtility.AddControllerToGameObject<WorldMapStageActorCharacterController>(GameObjectInstanteUtil.Instantiate(resource));
		worldMapStageActorCharacterController.transform.SetParent(p2, worldPositionStays: false);
		worldMapStageActorCharacterController.transform.localPosition = Vector3.zero;
		worldMapStageActorCharacterController.transform.localScale = Vector3.one;
		worldMapStageActorCharacterController.Initialize();
		worldMapStageActorCharacterController.InitPetInfo(p1);
		return worldMapStageActorCharacterController;
	}

	protected override void Initialize()
	{
		base.Initialize();
		m_boneBinder = gameObject.GetComponent<CharacterBoneBinder>();
		WorldStageType = WorldStageObjType.Character;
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

	public void InitPetInfo(ConfigDataPetInfo p1)
	{
		if (p1.ModelScale > 0)
		{
			transform.localScale = Vector3.one * p1.ModelScale / 100f;
		}
		if (p1.StageShowShadow)
		{
			CreateShadow();
		}
		gameObject.SetLayer(LayerMask.NameToLayer("WorldMapStage"));
	}

	public void InitInfo(int p1, Transform p2, WorldMapTaskBase p3, int p4, bool p5 = true)
	{
		m_charId = p1;
		m_mapTaskBase = p3;
		m_normalSceneActor = gameObject.GetOrAddComponent<NormalSceneActor>();
		StaticActor staticActor = m_playerContext.GamePlayer._0024snD(m_charId) as StaticActor;
		if ((staticActor != null) & p5)
		{
			m_normalSceneActor.Initialize(m_charId, staticActor._0024NjC(), staticActor._0024JJC());
		}
		else
		{
			m_normalSceneActor.Initialize(m_charId, 0, p4);
		}
		CreateShadow();
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		UpdateSkin(staticActor, p4, p5);
		gameObject.SetLayer(LayerMask.NameToLayer("WorldMapStage"));
	}

	private void UpdateSkin(StaticActor p1, int p2, bool p3 = true)
	{
		int num = 0;
		if ((p1 != null) & p3)
		{
			num = p1._0024JJC();
		}
		else
		{
			num = p2;
			if (num == 0 && ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId) != null)
			{
				num = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId).CharacterShowId;
			}
		}
		gameObject.transform.localScale = Vector3.one;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num) != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num);
			if (configDataCharacterShowInfo.WorldMapSclae != 0)
			{
				float num2 = (float)configDataCharacterShowInfo.WorldMapSclae / 100f;
				gameObject.transform.localScale = Vector3.one * num2;
			}
		}
	}

	private GameObject CreateShadow()
	{
		Transform transform = base.transform.parent.Find("WorldMapChartacterShadow(Clone)");
		if (transform != null)
		{
			return transform.gameObject;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/WorldMapScene/Prefabs/WorldMapChartacterShadow.prefab"));
		gameObject.transform.SetParent(base.gameObject.transform.parent, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		return gameObject;
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (m_mapTaskBase != null)
		{
			m_mapTaskBase.ResetCamera();
		}
	}

	public void SetScale(float p1)
	{
		gameObject.transform.localScale = new Vector3(p1, p1, p1);
	}

	private void FixedUpdate()
	{
		if (m_isDir && m_animator != null && m_animator.gameObject.activeInHierarchy)
		{
			float num = m_animator.GetFloat("Direction");
			m_newDirection = num + m_addvalue;
			if (m_addvalue > 0f && num >= 1f)
			{
				m_newDirection = 1f;
				m_isDir = false;
			}
			else if (m_addvalue <= 0f && num <= 0f)
			{
				m_newDirection = 0f;
				m_isDir = false;
			}
			m_animator.SetFloat("Direction", m_newDirection);
		}
	}

	public void SetCombatIdleAnim(bool p1)
	{
		if ((bool)m_animator && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.ResetTrigger("RunTrigger");
			if (p1)
			{
				m_animator.SetTrigger("NormalIdleTrigger");
			}
			else
			{
				m_animator.SetTrigger("CombatIdleTrigger");
			}
		}
	}

	public void SetRunAnim()
	{
		if ((bool)m_animator && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.ResetTrigger("WalkTrigger");
			m_animator.ResetTrigger("WalkMapTrigger");
			if (m_isFirst)
			{
				m_animator.SetTrigger("RunMapTrigger");
			}
			else
			{
				m_animator.SetTrigger("RunTrigger");
			}
			SetDirection(1f);
		}
	}

	public void SetWalkAnim()
	{
		if ((bool)m_animator && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.ResetTrigger("CombatIdleTrigger");
			m_animator.ResetTrigger("RunTrigger");
			m_animator.ResetTrigger("RunMapTrigger");
			if (m_isFirst)
			{
				m_animator.SetTrigger("WalkMapTrigger");
			}
			else
			{
				m_animator.SetTrigger("WalkTrigger");
			}
			SetDirection(0f);
		}
	}

	private void SetDirection(float p1)
	{
		if (!(m_animator == null) && m_animator.gameObject.activeInHierarchy)
		{
			float num = m_animator.GetFloat("Direction");
			StopAllCoroutines();
			if (!(Mathf.Abs(p1 - num) < 0.0001f))
			{
				float num2 = 0.2f;
				m_addvalue = (p1 - num) / (num2 / Time.deltaTime);
				m_animator.SetFloat("Direction", num + m_addvalue);
				m_isDir = true;
			}
		}
	}

	public void PlayStepSound(AnimationEvent p1)
	{
	}
}
