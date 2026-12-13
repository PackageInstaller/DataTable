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

	public void UpdateChracters(ConfigDataCharacterSkinInfo _1, StaticActor _1)
	{
		ClearActor();
		int num = 0;
		if (_1 != null)
		{
			num = _1._0024wDC();
		}
		m_actorIns = AddActor(_1.OwnCharShowInfo.OwnerCharId, _1.ID, num, m_actorDummy);
		m_sceneOverlay.UpdateSceneGlobalParam();
		Shader.SetGlobalFloat("gAmbientRatio", 0.2f);
		Animator animator = ((m_actorIns != null) ? m_actorIns.GetComponent<Animator>() : null);
		if (!(animator != null) || !(animator.runtimeAnimatorController != null))
		{
			return;
		}
		AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
		for (int num2 = animationClips.Length - 1; num2 >= 0; num2--)
		{
			AnimationClip animationClip = animationClips[num2];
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

	private NormalSceneActor AddActor(int _1, int _1, int _1, Transform _1)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, _1, _1, _1);
		normalSceneActor.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.SetStandByEnable(_1: true);
		UIUtility.SetColliderEnable(normalSceneActor.gameObject, _1: false);
		m_newCharacterManager.AddActor(_1, normalSceneActor);
		return normalSceneActor;
	}

	public void AdjustActorPos(GameObject _1)
	{
		if (!(m_actorIns == null))
		{
			Camera componentInParent = _1.GetComponentInParent<Camera>();
			if (componentInParent == null)
			{
				Debug.LogError("in the AdjustActorPos , get camera error !");
				return;
			}
			Vector3 position = componentInParent.WorldToScreenPoint(_1.transform.position);
			Vector3 vector = m_camera.ScreenToWorldPoint(position);
			m_actorIns.transform.position = new Vector3(vector.x + m_dajPos, m_actorIns.transform.position.y, m_actorIns.transform.position.z);
		}
	}

	public void UpdateRaoation(Vector3 _1)
	{
		Quaternion localRotation = Quaternion.Euler(0f, m_actorIns.transform.localEulerAngles.y - _1.x * m_deltRotation, 0f);
		m_actorIns.transform.localRotation = localRotation;
	}
}
