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

	public static WorldMapStageActorCharacterController CreateStageActor(int _1, Transform _1, WorldMapTaskBase _1, int _1 = 0, bool _1 = true)
	{
		int num = GameStaticVar.playerContext.GetSkinId(_1);
		if (!_1)
		{
			num = _1;
		}
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(_1, num, _1, _1: false);
		transform.name = transform.name.Replace("(Clone)", "");
		WorldMapStageActorCharacterController worldMapStageActorCharacterController = GameObjectUtility.AddControllerToGameObject<WorldMapStageActorCharacterController>(transform.gameObject);
		worldMapStageActorCharacterController.Initialize();
		worldMapStageActorCharacterController.InitInfo(_1, _1, _1, _1, _1);
		return worldMapStageActorCharacterController;
	}

	public static WorldMapStageActorCharacterController CreatePetActor(ConfigDataPetInfo _1, Transform _1, WorldMapTaskBase _1)
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(_1.Mode);
		if (resource == null)
		{
			return null;
		}
		WorldMapStageActorCharacterController worldMapStageActorCharacterController = GameObjectUtility.AddControllerToGameObject<WorldMapStageActorCharacterController>(GameObjectInstanteUtil.Instantiate(resource));
		worldMapStageActorCharacterController.transform.SetParent(_1, worldPositionStays: false);
		worldMapStageActorCharacterController.transform.localPosition = Vector3.zero;
		worldMapStageActorCharacterController.transform.localScale = Vector3.one;
		worldMapStageActorCharacterController.Initialize();
		worldMapStageActorCharacterController.InitPetInfo(_1);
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

	public void InitPetInfo(ConfigDataPetInfo _1)
	{
		if (_1.ModelScale > 0)
		{
			transform.localScale = Vector3.one * _1.ModelScale / 100f;
		}
		if (_1.StageShowShadow)
		{
			CreateShadow();
		}
		gameObject.SetLayer(LayerMask.NameToLayer("WorldMapStage"));
	}

	public void InitInfo(int _1, Transform _1, WorldMapTaskBase _1, int _1, bool _1 = true)
	{
		m_charId = _1;
		m_mapTaskBase = _1;
		m_normalSceneActor = gameObject.GetOrAddComponent<NormalSceneActor>();
		StaticActor staticActor = m_playerContext.GamePlayer._0024ahD(m_charId) as StaticActor;
		if ((staticActor != null) & _1)
		{
			m_normalSceneActor.Initialize(m_charId, staticActor._0024wDC(), staticActor._0024ReC());
		}
		else
		{
			m_normalSceneActor.Initialize(m_charId, 0, _1);
		}
		CreateShadow();
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		UpdateSkin(staticActor, _1, _1);
		gameObject.SetLayer(LayerMask.NameToLayer("WorldMapStage"));
	}

	private void UpdateSkin(StaticActor _1, int _1, bool _1 = true)
	{
		int num = 0;
		if ((_1 != null) & _1)
		{
			num = _1._0024ReC();
		}
		else
		{
			num = _1;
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

	public void OnPointerClick(PointerEventData _1)
	{
		if (m_mapTaskBase != null)
		{
			m_mapTaskBase.ResetCamera();
		}
	}

	public void SetScale(float _1)
	{
		gameObject.transform.localScale = new Vector3(_1, _1, _1);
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

	public void SetCombatIdleAnim(bool _1)
	{
		if ((bool)m_animator && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.ResetTrigger("RunTrigger");
			if (_1)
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

	private void SetDirection(float _1)
	{
		if (!(m_animator == null) && m_animator.gameObject.activeInHierarchy)
		{
			float num = m_animator.GetFloat("Direction");
			StopAllCoroutines();
			if (!(Mathf.Abs(_1 - num) < 0.0001f))
			{
				float num2 = 0.2f;
				m_addvalue = (_1 - num) / (num2 / Time.deltaTime);
				m_animator.SetFloat("Direction", num + m_addvalue);
				m_isDir = true;
			}
		}
	}

	public void PlayStepSound(AnimationEvent _1)
	{
	}
}
