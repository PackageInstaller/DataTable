using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterSkin3DController : UIControllerBase
{
	public float m_deltRotation = 0.5f;

	private NormalSceneActor m_actorIns;

	private float m_dajPos;

	private NewCharacterManager m_newCharacterManager;

	private const string m_showAnimName = "Camp_Idle_Show";

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	protected Camera m_camera;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	protected BattleSceneOverlay m_sceneOverlay;

	[AutoBind("./PlatformRoot/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_camera);
	}

	public void UpdateChracters(ConfigDataCharacterSkinInfo p1, StaticActor p2)
	{
		ClearActor();
		int p3 = 0;
		if (p2 != null)
		{
			p3 = p2._0024NjC();
		}
		m_actorIns = AddActor(p1.OwnCharShowInfo.OwnerCharId, p1.ID, p3, m_actorDummy);
		m_sceneOverlay.UpdateSceneGlobalParam();
		Shader.SetGlobalFloat("gAmbientRatio", 0.2f);
		Animator animator = ((m_actorIns != null) ? m_actorIns.GetComponent<Animator>() : null);
		if (!(animator != null) || !(animator.runtimeAnimatorController != null))
		{
			return;
		}
		AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
		for (int num = animationClips.Length - 1; num >= 0; num--)
		{
			AnimationClip animationClip = animationClips[num];
			if (!(animationClip == null) && animationClip.name.Equals("Camp_Idle_Show"))
			{
				animator.Play("Camp_Idle_Show");
				break;
			}
		}
	}

	private void ClearActor()
	{
		if (m_actorIns != null)
		{
			m_actorIns.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			m_actorIns.UnInitialize();
			m_newCharacterManager.RemoveActor(m_actorIns.CharacterId);
			SceneActorUtility.DespawnTransform(m_actorIns.transform);
			m_actorIns = null;
		}
	}

	private void Update()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	public override void Clear()
	{
		base.Clear();
		m_newCharacterManager.Clear();
		ClearActor();
	}

	private NormalSceneActor AddActor(int p1, int p2, int p3, Transform p4)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(p1, p3, p2, p4);
		normalSceneActor.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.SetStandByEnable(p1: true);
		UIUtility.SetColliderEnable(normalSceneActor.gameObject, p2: false);
		m_newCharacterManager.AddActor(p1, normalSceneActor);
		return normalSceneActor;
	}

	public void AdjustActorPos(GameObject p1)
	{
		if (!(m_actorIns == null))
		{
			Camera componentInParent = p1.GetComponentInParent<Camera>();
			if (componentInParent == null)
			{
				Debug.LogError("in the AdjustActorPos , get camera error !");
				return;
			}
			Vector3 position = componentInParent.WorldToScreenPoint(p1.transform.position);
			Vector3 vector = m_camera.ScreenToWorldPoint(position);
			m_actorIns.transform.position = new Vector3(vector.x + m_dajPos, m_actorIns.transform.position.y, m_actorIns.transform.position.z);
		}
	}

	public void UpdateRaoation(Vector3 p1)
	{
		Quaternion localRotation = Quaternion.Euler(0f, m_actorIns.transform.localEulerAngles.y - p1.x * m_deltRotation, 0f);
		m_actorIns.transform.localRotation = localRotation;
	}
}
