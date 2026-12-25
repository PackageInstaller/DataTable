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

	public void Initialize(int p1, int p2, int p3, int p4 = 0)
	{
		CharacterId = p1;
		WeaponGrade = p2;
		SkinGrade = p4;
		m_initScale = gameObject.transform.localScale;
		CharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
		if (SkinGrade == 0)
		{
			SkinGrade = p3;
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

	public void Initialize(int p1, int p2)
	{
		WeaponGrade = p2;
		m_initScale = gameObject.transform.localScale;
		CharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1);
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

	public void SetActorPosition(Vector3 p1, bool p2 = true, bool p3 = false)
	{
		if (p2)
		{
			transform.position = p1;
		}
		else
		{
			transform.localPosition = p1;
		}
		if (p3)
		{
			for (int i = 0; i < m_trailEffectHelperList.Count; i++)
			{
				m_trailEffectHelperList.get_Item(i)._0024FTb();
			}
		}
	}

	public virtual void SetActorDirection(Vector3 p1)
	{
		transform.forward = p1;
	}

	public float PlayAnimation(string p1, bool p2 = false, float p3 = 0f, float p4 = 0f)
	{
		return AnimCtrl.PlayState(p1, p2, p3, p4);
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
			BoneBinder._0024qUb();
			BoneBinder = null;
		}
	}

	protected CharacterBoneBinder InitActorBoneBinder(GameObject p1)
	{
		CharacterBoneBinder component = p1.GetComponent<CharacterBoneBinder>();
		if (component != null)
		{
			component._0024PUb(this);
		}
		return component;
	}

	protected void UnInitActorBoneBinder(ref CharacterBoneBinder p1)
	{
		if (p1 != null)
		{
			p1._0024qUb();
			p1 = null;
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
			particleActor.SetActiveSafely(p2: true);
			particleActor._0024apb(this);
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
			InitDynamicWeaponContainer(CharacterShowInfo, BoneBinder, out var p, out var p2, PrimaryWeaponObject, SecondaryWeaponObject);
			PrimaryWeaponObject = p;
			SecondaryWeaponObject = p2;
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

	protected virtual void InitDynamicWeaponContainer(ConfigDataCharacterShowInfo p1, CharacterBoneBinder p2, out GameObject p3, out GameObject p4, GameObject p5, GameObject p6)
	{
		p3 = null;
		p4 = null;
		ConfigDataWeaponInfo configDataWeaponInfo = ConfigDataLoader.Instance.GetConfigDataWeaponInfo(p1.GetCharWeaponInfoId(WeaponGrade));
		if (configDataWeaponInfo != null)
		{
			InitDynamicWeaponContainer(configDataWeaponInfo.ResPath1, configDataWeaponInfo.SocketType1, p2, out p3, p5);
			InitDynamicWeaponContainer(configDataWeaponInfo.ResPath2, configDataWeaponInfo.SocketType2, p2, out p4, p6);
		}
	}

	protected void InitDynamicWeaponContainer(string p1, CharacterSocketType p2, CharacterBoneBinder p3, out GameObject p4, GameObject p5)
	{
		p4 = p5;
		if (!string.IsNullOrEmpty(p1) && null == p4)
		{
			GameObject gameObject = Singleton<LoaderManager>.Instance.GetResource(p1) as GameObject;
			if (gameObject != null)
			{
				p4 = GameObjectInstanteUtil.Instantiate(gameObject);
			}
			else
			{
				Debug.LogError("加载武器Prefab失败，path：" + p1);
			}
			if (null == p4)
			{
				Debug.LogError($"GameObjectInstanteUtil.Instantiate武器失败，path：{p1}");
			}
		}
		if (p4 != null)
		{
			AddTrailEffectHelper(p4.GetComponent<TrailEffectHelper>());
			if (p3 != null)
			{
				p3._0024QUb(p2, p4);
			}
			WeaponDynamicSpineSupport component = p4.GetComponent<WeaponDynamicSpineSupport>();
			if (component != null)
			{
				component.OnAttach();
				base.gameObject.SetActiveSafely(p2: false);
				base.gameObject.SetActiveSafely(p2: true);
			}
		}
	}

	protected StaticWeaponContainer InitStaticWeaponContainer(GameObject p1)
	{
		StaticWeaponContainer component = p1.GetComponent<StaticWeaponContainer>();
		if (component == null)
		{
			if (CharacterInfo != null)
			{
				Debug.LogError($"[Weapon] 角色{ConfigDataUtils._0024Shb(CharacterInfo.NameStrKey)}没有绑定静态武器库StaticWeaponContainer, 角色id: {CharacterId}");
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

	protected void AddTrailEffectHelper(TrailEffectHelper p1)
	{
		if (p1 != null && !m_trailEffectHelperList.Contains(p1))
		{
			m_trailEffectHelperList.Add(p1);
		}
	}

	public virtual void AddSocketParticle(CharacterSocketType p1, Transform p2)
	{
	}

	public virtual void RemoveSocketParticle(Transform p1)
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
