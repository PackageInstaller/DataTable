using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorMultiForm : BattleSceneActor
{
	private class FormInfo
	{
		public GameObject rootObj;

		public int showId;

		public DramaContainer dramaContainer;

		public AnimController animCtrl;

		public CharacterBoneBinder boneBinder;

		public CharacterMotionsSetting motionsSetting;

		public BattleSceneActorChangeMaterialContainer materialContainer;

		public StaticWeaponContainer staticWeaponContainer;

		public GameObject primaryWeaponObject;

		public GameObject secondaryWeaponObject;

		public bool canNotHitBack;

		public bool have3CAnimationClip;
	}

	private Dictionary<int, FormInfo> m_formMap = new Dictionary<int, FormInfo>();

	private Dictionary<int, List<Transform>> m_socketParticleMap = new Dictionary<int, List<Transform>>();

	private FormInfo m_curForm;

	private FormInfo m_defaultForm;

	private BattleSceneActorMultiFormConfig m_config;

	private static string SkillAnnounce_3C = "SkillAnnounce_3C";

	public override AnimController AnimCtrl
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.animCtrl;
		}
	}

	public override CharacterMotionsSetting CharacterMotionParams
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.motionsSetting;
		}
	}

	public override DramaContainer DramaContainer
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.dramaContainer;
		}
	}

	public override CharacterBoneBinder BoneBinder
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.boneBinder;
		}
	}

	public override BattleSceneActorChangeMaterialContainer ActorMaterialContainer
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.materialContainer;
		}
	}

	public override StaticWeaponContainer StaticWeaponContainer
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.staticWeaponContainer;
		}
	}

	public override GameObject PrimaryWeaponObject
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.primaryWeaponObject;
		}
	}

	public override GameObject SecondaryWeaponObject
	{
		get
		{
			if (m_curForm == null)
			{
				return null;
			}
			return m_curForm.secondaryWeaponObject;
		}
	}

	public override bool canPushBack
	{
		get
		{
			if (m_curForm.canNotHitBack)
			{
				return false;
			}
			return base.canPushBack;
		}
	}

	protected override bool needCacheHudRootTrans => false;

	protected override bool needCacheLookAtTrans => false;

	public override void Initialize(BattleActorInfo p1, bool p2 = true)
	{
		InitializeConfig();
		base.Initialize(p1, p2);
		InitActorDivineWeapon();
	}

	public void InitializeSimple()
	{
		InitializeConfig();
	}

	private void InitializeConfig()
	{
		m_config = GetComponent<BattleSceneActorMultiFormConfig>();
		FormInfo formInfo = null;
		foreach (BattleSceneActorMultiFormConfig.FormConfig form in m_config.formList)
		{
			if (form.root != null && !m_formMap.ContainsKey(form.id))
			{
				FormInfo formInfo2 = new FormInfo();
				formInfo2.rootObj = form.root;
				formInfo2.showId = form.showId;
				formInfo2.canNotHitBack = form.canNotHitBack;
				formInfo2.have3CAnimationClip = IsClipExist(form.motionsSetting, SkillAnnounce_3C);
				formInfo2.rootObj.GetOrAddComponent<AnimMoveHandler>().actionOnAnimatorMove = OnRootAnimatorMove;
				formInfo2.rootObj.GetOrAddComponent<SceneActorAnimEventHandler>().Init(this);
				formInfo2.motionsSetting = form.motionsSetting;
				m_formMap.Add(form.id, formInfo2);
				if (formInfo == null)
				{
					formInfo = formInfo2;
				}
			}
		}
		m_formMap.TryGetValue(0, out m_defaultForm);
		if (m_defaultForm == null)
		{
			m_defaultForm = formInfo;
		}
	}

	private bool IsClipExist(CharacterMotionsSetting p1, string p2)
	{
		foreach (AnimationClip animationClip in p1.m_animationClips)
		{
			if (!(animationClip == null) && animationClip.name == p2)
			{
				return true;
			}
		}
		return false;
	}

	public override void UnInitialize()
	{
		base.UnInitialize();
		m_socketParticleMap.Clear();
		m_curForm = null;
		m_defaultForm = null;
	}

	protected override void PostInitBattleSceneActor()
	{
		base.PostInitBattleSceneActor();
		ChangeForm(BattleActorInfo.BattleActor._0024jGC());
	}

	private void OnRootAnimatorMove(GameObject p1)
	{
		FormInfo formInfo = null;
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.rootObj == p1)
			{
				formInfo = value;
				break;
			}
		}
		if (formInfo != null)
		{
			AnimatorMove(formInfo.animCtrl, gameObject);
		}
	}

	protected override void InitActorAnimator()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			AnimController animController = value.animCtrl;
			if (animController == null || animController is AnimControllerEmpty)
			{
				Animator component = value.rootObj.GetComponent<Animator>();
				animController = ((!(component != null)) ? CreateAnimController() : new AnimControllerOverride(component));
				animController?.Init();
			}
			value.animCtrl = animController;
		}
	}

	protected override void UnInitActorAnimator()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.animCtrl != null)
			{
				value.animCtrl.UnInit();
				value.animCtrl = ActorBase.m_emptyAnimCtrl;
			}
		}
	}

	protected override void InitCharacterMotions()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			InitAnimationClipList(value.animCtrl, value.motionsSetting, p3: false);
		}
	}

	protected override void UnInitCharacterMotions()
	{
	}

	protected override void InitDramaContainer()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			value.dramaContainer = InitDramaContainer(value.rootObj, value.rootObj);
		}
	}

	protected override void UnInitDramaContainer()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.dramaContainer != null)
			{
				value.dramaContainer._0024vUb();
				value.dramaContainer = null;
			}
		}
	}

	protected override void InitActorBoneBinder()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			value.boneBinder = InitActorBoneBinder(value.rootObj);
		}
	}

	protected override void UnInitActorBoneBinder()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.boneBinder != null)
			{
				value.boneBinder._0024qUb();
				value.boneBinder = null;
			}
		}
	}

	protected override void InitMaterialContainer()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.materialContainer == null)
			{
				value.materialContainer = value.rootObj.GetOrAddComponent<BattleSceneActorChangeMaterialContainer>();
				value.materialContainer.Init(this);
			}
		}
	}

	protected override void UnInitMaterialContainer()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.materialContainer != null)
			{
				value.materialContainer.UnInit();
				value.materialContainer = null;
			}
		}
	}

	protected override void InitWeaponWithEffect()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (CharacterShowInfo.WeaponShowType == 1)
			{
				value.staticWeaponContainer = InitStaticWeaponContainer((value.rootObj == null) ? gameObject : value.rootObj);
			}
			else if (CharacterShowInfo.WeaponShowType == 2)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(item.Value.showId);
				if (configDataCharacterShowInfo == null)
				{
					configDataCharacterShowInfo = CharacterShowInfo;
				}
				InitDynamicWeaponContainer(configDataCharacterShowInfo, item.Value.boneBinder, out value.primaryWeaponObject, out value.secondaryWeaponObject, value.primaryWeaponObject, value.secondaryWeaponObject);
			}
		}
	}

	protected override void UnInitStaticWeaponContainer()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.staticWeaponContainer != null)
			{
				value.staticWeaponContainer.ShowDefaultWeapon();
				value.staticWeaponContainer = null;
			}
		}
	}

	protected override void UnInitPrimaryWeaponObject()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.primaryWeaponObject != null)
			{
				value.primaryWeaponObject.transform.parent = null;
				Object.Destroy(value.primaryWeaponObject.gameObject);
				value.primaryWeaponObject = null;
			}
		}
	}

	protected override void UnInitSecondaryWeaponObject()
	{
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			FormInfo value = item.Value;
			if (value.secondaryWeaponObject != null)
			{
				value.secondaryWeaponObject.transform.parent = null;
				Object.Destroy(value.secondaryWeaponObject.gameObject);
				value.secondaryWeaponObject = null;
			}
		}
	}

	protected override Transform FindHudRootTrans()
	{
		Transform transform = m_curForm.rootObj.transform.Find("HudRoot");
		if (transform == null)
		{
			GameObject gameObject = GameObjectUtility.FindChildGameObject_R(m_curForm.rootObj, "HudRoot");
			if (gameObject != null)
			{
				transform = gameObject.transform;
			}
		}
		if (transform == null)
		{
			transform = m_curForm.rootObj.transform;
		}
		return transform;
	}

	public override float PlayDummyAnimation(string p1, bool p2 = false, float p3 = 0f, EDummyReturnType p4 = EDummyReturnType.None)
	{
		if (p1 == SkillAnnounce_3C && !m_curForm.have3CAnimationClip && m_curForm != m_defaultForm)
		{
			m_defaultForm.rootObj.SetActive(value: true);
			return m_defaultForm.animCtrl.PlayDummyClip(p1, p2, p3, p4);
		}
		return base.PlayDummyAnimation(p1, p2, p3, p4);
	}

	public void Play3CEnd()
	{
		if (!m_curForm.have3CAnimationClip && m_curForm != m_defaultForm)
		{
			m_defaultForm.rootObj.SetActive(value: false);
		}
	}

	protected override void InitAndShowActor()
	{
		if (BattleActorInfo == null)
		{
			SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyShow;
		}
		else
		{
			base.InitAndShowActor();
		}
	}

	public void ChangeForm(int p1)
	{
		if (m_formMap.TryGetValue(p1, out var value))
		{
			ChangeForm(value);
		}
	}

	private void ChangeForm(FormInfo p1)
	{
		FormInfo curForm = m_curForm;
		m_curForm = p1;
		foreach (KeyValuePair<int, FormInfo> item in m_formMap)
		{
			item.Value.rootObj.SetActiveSafely(item.Value == m_curForm);
		}
		if (BattleActorInfo != null)
		{
			BattleActorInfo._0024XTb(p1.showId);
		}
		if (m_curForm == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<Transform>> item2 in m_socketParticleMap)
		{
			CharacterSocketType key = (CharacterSocketType)item2.Key;
			Transform transform = curForm?.boneBinder._0024rUb(key);
			Transform transform2 = m_curForm.boneBinder._0024rUb(key);
			if (!(transform2 != null))
			{
				continue;
			}
			foreach (Transform item3 in item2.Value)
			{
				if (!(transform == null) && !(item3.parent != transform))
				{
					item3.SetParent(transform2);
					item3.localPosition = Vector3.zero;
					item3.localEulerAngles = Vector3.zero;
					item3.localScale = Vector3.one;
				}
			}
		}
	}

	public override void AddSocketParticle(CharacterSocketType p1, Transform p2)
	{
		if (!m_socketParticleMap.TryGetValue((int)p1, out var value))
		{
			value = new List<Transform>();
			m_socketParticleMap.Add((int)p1, value);
		}
		if (!value.Contains(p2))
		{
			value.Add(p2);
		}
	}

	public override void RemoveSocketParticle(Transform p1)
	{
		foreach (KeyValuePair<int, List<Transform>> item in m_socketParticleMap)
		{
			if (item.Value.Contains(p1))
			{
				item.Value.Remove(p1);
			}
		}
	}
}
