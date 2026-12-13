using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class ActorBase : MonoBehaviour
{
	private AnimController m_animCtrl;

	private Vector3 m_initScale;

	private Transform m_lookAt;

	private Transform m_hudRoot;

	private List<TrailEffectHelper> m_trailEffectHelperList = new List<TrailEffectHelper>();

	protected static readonly AnimControllerEmpty m_emptyAnimCtrl = new AnimControllerEmpty();

	public int CharacterId { get; protected set; }

	public int ActorId { get; protected set; }

	public int WeaponGrade { get; protected set; }

	public int SkinGrade { get; protected set; }

	public ConfigDataCharacterInfo CharacterInfo { get; private set; }

	public ConfigDataCharacterShowInfo CharacterShowInfo { get; private set; }

	public virtual AnimController AnimCtrl => m_animCtrl;

	public float AnimSpeed
	{
		get
		{
			if (AnimCtrl == null)
			{
				return 1f;
			}
			return AnimCtrl.speed;
		}
	}

	public virtual CharacterBoneBinder BoneBinder { get; protected set; }

	public virtual StaticWeaponContainer StaticWeaponContainer { get; private set; }

	public virtual GameObject PrimaryWeaponObject { get; protected set; }

	public WeaponBoneBinder PrimaryWeaponBinder => PrimaryWeaponObject.GetComponent<WeaponBoneBinder>();

	public virtual GameObject SecondaryWeaponObject { get; protected set; }

	public WeaponBoneBinder SecondaryWeaponBinder
	{
		get
		{
			if (SecondaryWeaponObject == null)
			{
				return null;
			}
			return SecondaryWeaponObject.GetComponent<WeaponBoneBinder>();
		}
	}

	public virtual SceneActorMaterialHandle SceneActorMaterialHandle { get; protected set; }

	public virtual BattleSceneActorChangeMaterialContainer ActorMaterialContainer { get; protected set; }

	public BattleSceneActorParticleContainer ActorParticleContainer { get; protected set; }

	public Transform LookAt
	{
		get
		{
			if (m_lookAt != null)
			{
				return m_lookAt;
			}
			if (needCacheLookAtTrans)
			{
				m_lookAt = FindLookAtTrans();
				return m_lookAt;
			}
			return FindLookAtTrans();
		}
	}

	protected virtual bool needCacheLookAtTrans => true;

	public Transform HudRoot
	{
		get
		{
			if (m_hudRoot != null)
			{
				return m_hudRoot;
			}
			if (needCacheHudRootTrans)
			{
				m_hudRoot = FindHudRootTrans();
				return m_hudRoot;
			}
			return FindHudRootTrans();
		}
	}

	protected virtual bool needCacheHudRootTrans => true;

	public virtual GameObject soundRoot => gameObject;

	protected virtual void Update()
	{
		if (AnimCtrl != null)
		{
			AnimCtrl.Tick(Time.deltaTime);
		}
	}

	protected void OnDestroy()
	{
		UnInitialize();
	}

	public void Initialize(int _1, int _1, int _1, int _1 = 0)
	{
		CharacterId = _1;
		WeaponGrade = _1;
		SkinGrade = _1;
		m_initScale = gameObject.transform.localScale;
		CharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
		if (SkinGrade == 0)
		{
			SkinGrade = _1;
		}
		if (SkinGrade == 0)
		{
			SkinGrade = CharacterInfo.CharacterShowId;
		}
		CharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(SkinGrade);
		InitActorBoneBinder();
		InitWeaponWithEffect();
		InitMaterialHandle();
		InitMaterialContainer();
		InitParticleContainer();
		InitActorAnimator();
		InitDynamicBoneCtrl();
		InitAndShowActor();
		AddTrailEffectHelper(GetComponent<TrailEffectHelper>());
	}

	public void Initialize(int _1, int _1)
	{
		WeaponGrade = _1;
		m_initScale = gameObject.transform.localScale;
		CharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
		InitActorBoneBinder();
		InitWeaponWithEffect();
		InitMaterialHandle();
		InitMaterialContainer();
		InitParticleContainer();
		InitActorAnimator();
		InitDynamicBoneCtrl();
		InitAndShowActor();
		AddTrailEffectHelper(GetComponent<TrailEffectHelper>());
	}

	public virtual void UnInitialize()
	{
		UnInitDynamicWeaponSupport();
		m_trailEffectHelperList.Clear();
		CharacterInfo = null;
		CharacterShowInfo = null;
		if (SceneActorMaterialHandle != null)
		{
			SceneActorMaterialHandle.TransparentValue = 1f;
		}
		UnInitMaterialContainer();
		if (ActorParticleContainer != null)
		{
			ActorParticleContainer.UnInit();
			ActorParticleContainer = null;
		}
		UnInitMaterialHandle();
		UnInitActorBoneBinder();
		UnInitActorAnimator();
	}

	public void SetActorPosition(Vector3 _1, bool _1 = true, bool _1 = false)
	{
		if (_1)
		{
			transform.position = _1;
		}
		else
		{
			transform.localPosition = _1;
		}
		if (_1)
		{
			for (int i = 0; i < m_trailEffectHelperList.Count; i++)
			{
				m_trailEffectHelperList.get_Item(i)._0024TSb();
			}
		}
	}

	public virtual void SetActorDirection(Vector3 _1)
	{
		transform.forward = _1;
	}

	public float PlayAnimation(string _1, bool _1 = false, float _1 = 0f, float _1 = 0f)
	{
		return AnimCtrl.PlayState(_1, _1, _1, _1);
	}

	protected virtual AnimController CreateAnimController()
	{
		return new AnimControllerEmpty();
	}

	protected virtual void InitActorAnimator()
	{
		if (m_animCtrl == null || m_animCtrl is AnimControllerEmpty)
		{
			m_animCtrl = CreateAnimController();
			m_animCtrl.Init();
		}
	}

	protected virtual void UnInitActorAnimator()
	{
		if (m_animCtrl != null)
		{
			m_animCtrl.UnInit();
		}
	}

	protected virtual void InitActorBoneBinder()
	{
		BoneBinder = InitActorBoneBinder(gameObject);
	}

	protected virtual void UnInitActorBoneBinder()
	{
		if (BoneBinder != null)
		{
			BoneBinder._0024eub();
			BoneBinder = null;
		}
	}

	protected CharacterBoneBinder InitActorBoneBinder(GameObject _1)
	{
		CharacterBoneBinder component = _1.GetComponent<CharacterBoneBinder>();
		if (component != null)
		{
			component._0024Dub(this);
		}
		return component;
	}

	protected void UnInitActorBoneBinder(ref CharacterBoneBinder _1)
	{
		if (_1 != null)
		{
			_1._0024eub();
			_1 = null;
		}
	}

	protected virtual void InitMaterialHandle()
	{
		SceneActorMaterialHandle = new SceneActorMaterialHandle();
	}

	protected virtual void UnInitMaterialHandle()
	{
		if (SceneActorMaterialHandle != null)
		{
			SceneActorMaterialHandle.UnInitialize();
			SceneActorMaterialHandle = null;
		}
	}

	protected virtual void InitMaterialContainer()
	{
		if (ActorMaterialContainer == null)
		{
			ActorMaterialContainer = gameObject.GetOrAddComponent<BattleSceneActorChangeMaterialContainer>();
			ActorMaterialContainer.Init(this);
		}
	}

	protected virtual void UnInitMaterialContainer()
	{
		if (ActorMaterialContainer != null)
		{
			ActorMaterialContainer.UnInit();
			ActorMaterialContainer = null;
		}
	}

	private void InitParticleContainer()
	{
		ActorParticleContainer = gameObject.GetOrAddComponent<BattleSceneActorParticleContainer>();
		ActorParticleContainer.Init(this);
		ParticleActor[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleActor>(includeInactive: true);
		foreach (ParticleActor particleActor in componentsInChildren)
		{
			particleActor.SetActiveSafely(_1: true);
			particleActor._0024Qob(this);
			ActorParticleContainer.AddParticle(particleActor);
		}
	}

	protected virtual void InitWeaponWithEffect()
	{
		if (CharacterShowInfo.WeaponShowType == 1)
		{
			StaticWeaponContainer = InitStaticWeaponContainer(gameObject);
		}
		else if (CharacterShowInfo.WeaponShowType == 2)
		{
			InitDynamicWeaponContainer(CharacterShowInfo, BoneBinder, out var , out var _2, PrimaryWeaponObject, SecondaryWeaponObject);
			PrimaryWeaponObject = ;
			SecondaryWeaponObject = _2;
		}
	}

	protected virtual void UnInitPrimaryWeaponObject()
	{
		if (PrimaryWeaponObject != null)
		{
			PrimaryWeaponObject.transform.parent = null;
			Object.Destroy(PrimaryWeaponObject.gameObject);
			PrimaryWeaponObject = null;
		}
	}

	protected virtual void UnInitSecondaryWeaponObject()
	{
		if (SecondaryWeaponObject != null)
		{
			SecondaryWeaponObject.transform.parent = null;
			Object.Destroy(SecondaryWeaponObject.gameObject);
			SecondaryWeaponObject = null;
		}
	}

	protected virtual void UnInitStaticWeaponContainer()
	{
		if (StaticWeaponContainer != null)
		{
			StaticWeaponContainer.ShowDefaultWeapon();
			StaticWeaponContainer = null;
		}
	}

	protected virtual void UnInitDynamicWeaponSupport()
	{
		if (PrimaryWeaponObject != null && PrimaryWeaponObject.GetComponent<WeaponDynamicSpineSupport>() != null)
		{
			PrimaryWeaponObject.GetComponent<WeaponDynamicSpineSupport>().UnInit();
		}
		if (SecondaryWeaponObject != null && SecondaryWeaponObject.GetComponent<WeaponDynamicSpineSupport>() != null)
		{
			SecondaryWeaponObject.GetComponent<WeaponDynamicSpineSupport>().UnInit();
		}
	}

	protected virtual void InitDynamicWeaponContainer(ConfigDataCharacterShowInfo _1, CharacterBoneBinder _1, out GameObject _1, out GameObject _1, GameObject _1, GameObject _1)
	{
		_1 = null;
		_1 = null;
		ConfigDataWeaponInfo configDataWeaponInfo = ConfigDataLoader.Instance.GetConfigDataWeaponInfo(_1.GetCharWeaponInfoId(WeaponGrade));
		if (configDataWeaponInfo != null)
		{
			InitDynamicWeaponContainer(configDataWeaponInfo.ResPath1, configDataWeaponInfo.SocketType1, _1, out _1, _1);
			InitDynamicWeaponContainer(configDataWeaponInfo.ResPath2, configDataWeaponInfo.SocketType2, _1, out _1, _1);
		}
	}

	protected void InitDynamicWeaponContainer(string _1, CharacterSocketType _1, CharacterBoneBinder _1, out GameObject _1, GameObject _1)
	{
		_1 = _1;
		if (!string.IsNullOrEmpty(_1) && null == _1)
		{
			GameObject gameObject = Singleton<LoaderManager>.Instance.GetResource(_1) as GameObject;
			if (gameObject != null)
			{
				_1 = GameObjectInstanteUtil.Instantiate(gameObject);
			}
			else
			{
				Debug.LogError("加载武器Prefab失败，path：" + _1);
			}
			if (null == _1)
			{
				Debug.LogError($"GameObjectInstanteUtil.Instantiate武器失败，path：{_1}");
			}
		}
		if (_1 != null)
		{
			AddTrailEffectHelper(_1.GetComponent<TrailEffectHelper>());
			if (_1 != null)
			{
				_1._0024Eub(_1, _1);
			}
			WeaponDynamicSpineSupport component = _1.GetComponent<WeaponDynamicSpineSupport>();
			if (component != null)
			{
				component.OnAttach();
				base.gameObject.SetActiveSafely(_1: false);
				base.gameObject.SetActiveSafely(_1: true);
			}
		}
	}

	protected StaticWeaponContainer InitStaticWeaponContainer(GameObject _1)
	{
		StaticWeaponContainer component = _1.GetComponent<StaticWeaponContainer>();
		if (component == null)
		{
			if (CharacterInfo != null)
			{
				Debug.LogError($"[Weapon] 角色{ConfigDataUtils._0024kGb(CharacterInfo.NameStrKey)}没有绑定静态武器库StaticWeaponContainer, 角色id: {CharacterId}");
			}
			else
			{
				Debug.LogError($"[Weapon] 角色{CharacterShowInfo.ResPath}没有绑定静态武器库StaticWeaponContainer, 角色id: {CharacterShowInfo.ID}");
			}
			return null;
		}
		component.ShowWeapon((CharacterShowInfo.StaticWeaponOverrideGrade > 0) ? (CharacterShowInfo.StaticWeaponOverrideGrade - 1) : WeaponGrade);
		return component;
	}

	protected void AddTrailEffectHelper(TrailEffectHelper _1)
	{
		if (_1 != null && !m_trailEffectHelperList.Contains(_1))
		{
			m_trailEffectHelperList.Add(_1);
		}
	}

	public virtual void AddSocketParticle(CharacterSocketType _1, Transform _1)
	{
	}

	public virtual void RemoveSocketParticle(Transform _1)
	{
	}

	protected Transform FindLookAtTrans()
	{
		Transform transform = null;
		if (BoneBinder.Chest != null)
		{
			transform = BoneBinder.Chest.Find("LookAt");
			if (transform == null)
			{
				transform = BoneBinder.Chest.parent.Find("LookAt");
			}
		}
		if (transform == null)
		{
			GameObject gameObject = GameObjectUtility.FindChildGameObject_R(BoneBinder.gameObject, "LookAt");
			if (gameObject != null)
			{
				transform = gameObject.transform;
			}
		}
		if (transform == null)
		{
			transform = BoneBinder.transform;
		}
		return transform;
	}

	protected virtual Transform FindHudRootTrans()
	{
		Transform transform = base.transform.Find("HudRoot");
		if (transform == null)
		{
			GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "HudRoot");
			if (gameObject != null)
			{
				transform = gameObject.transform;
			}
		}
		if (transform == null)
		{
			transform = base.transform;
		}
		return transform;
	}

	public virtual void InitDynamicBoneCtrl()
	{
	}

	protected virtual void InitAndShowActor()
	{
		SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyShow;
	}

	public void ResetScale()
	{
		transform.localScale = m_initScale;
	}
}
