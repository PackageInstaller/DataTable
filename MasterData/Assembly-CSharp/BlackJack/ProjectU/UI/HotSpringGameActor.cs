using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameActor : PrefabControllerBase
{
	private Transform m_heartUiRoot;

	public Animator m_animator;

	[FormerlySerializedAs("m_charId")]
	public int m_charIdInHotSpringRoleInfo;

	public int m_skinId;

	public int m_charId;

	public int m_roleInfoId;

	public NormalSceneActor m_normalSceneActor;

	public string DrinkTeaStartAnimName => "";

	public string IdleAnim => "Story_Sit02";

	public string CompleteWishAnim => "Story_Talk";

	public Transform HeatUIRoot
	{
		get
		{
			if (!m_heartUiRoot)
			{
				m_heartUiRoot = transform.parent.Find("AixinUI");
			}
			return m_heartUiRoot;
		}
	}

	public static HotSpringGameActor Create(int p1, Transform p2)
	{
		ConfigDataHotSpringRoleInfo configDataHotSpringRoleInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringRoleInfo(p1);
		int roleShowInfoID = configDataHotSpringRoleInfo.RoleShowInfoID;
		int ownerCharId = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(roleShowInfoID).OwnerCharId;
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(ownerCharId, roleShowInfoID, p2, p4: false);
		transform.name = transform.name.Replace("(Clone)", "");
		HotSpringGameActor hotSpringGameActor = GameObjectUtility.AddControllerToGameObject<HotSpringGameActor>(transform.gameObject);
		hotSpringGameActor.m_skinId = roleShowInfoID;
		hotSpringGameActor.m_charId = ownerCharId;
		hotSpringGameActor.m_roleInfoId = configDataHotSpringRoleInfo.ID;
		hotSpringGameActor.m_charIdInHotSpringRoleInfo = p1;
		hotSpringGameActor.Init(p1, p2);
		return hotSpringGameActor;
	}

	public void Init(int p1, Transform p2)
	{
		m_animator = GetComponent<Animator>();
		m_normalSceneActor = gameObject.GetOrAddComponent<NormalSceneActor>();
		m_normalSceneActor.Initialize(p1, GameStaticVar.playerContext.GetWeaponGrade(p1), m_skinId);
		gameObject.transform.localPosition = Vector3.zero;
	}

	public float PlayAnimation(string p1, bool p2 = true)
	{
		if (m_animator == null)
		{
			return 0f;
		}
		if (string.IsNullOrEmpty(p1))
		{
			return 0f;
		}
		if (p2)
		{
			m_animator.CrossFade(p1, 0.2f);
			m_animator.Update(0f);
			return m_animator.GetNextAnimatorStateInfo(0).length + 1f;
		}
		m_animator.Play(p1);
		return m_animator.GetCurrentAnimatorStateInfo(0).length + 0.8f;
	}
}
