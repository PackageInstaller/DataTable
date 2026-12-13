using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistMainSceneController : MonoBehaviour
{
	private float m_deltRotation = 0.5f;

	private NormalSceneActor m_charActor;

	private GameObject m_uiPosObj;

	private float m_lastWidth;

	private float m_lastHeight;

	private Camera m_camera;

	protected BattleSceneOverlay m_sceneOverlay;

	private NewCharacterManager m_newCharacterManager;

	private GameObject m_charDummy;

	private GameObject m_charRoot;

	private const string m_showAnimName = "Camp_Idle_Show";

	public void Init(List<GameObject> _1, GameObject _1)
	{
		m_camera = null;
		m_sceneOverlay = null;
		m_uiPosObj = _1;
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_camera);
		foreach (GameObject item in _1)
		{
			if (m_camera == null)
			{
				Camera component = item.GetComponent<Camera>();
				if (component != null)
				{
					m_camera = component;
				}
			}
			if (m_sceneOverlay == null)
			{
				BattleSceneOverlay component2 = item.GetComponent<BattleSceneOverlay>();
				if (component2 != null)
				{
					m_sceneOverlay = component2;
				}
			}
			if (item.transform.name == "Root")
			{
				m_charRoot = item;
				m_charDummy = item;
			}
		}
		if (m_charDummy != null)
		{
			foreach (GameObject child in m_charDummy.GetChildren())
			{
				child.SetActiveSafely(_1: false);
			}
		}
		InitPos(_1);
	}

	public void UpdateSceneOverlay()
	{
		if (m_sceneOverlay != null)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}

	public void InitPos(GameObject _1)
	{
		if (!(_1 == null) && !(m_charRoot == null) && !(m_camera == null))
		{
			Camera componentInParent = _1.GetComponentInParent<Camera>();
			if (!(componentInParent == null))
			{
				Vector3 position = componentInParent.WorldToScreenPointByScreenSize(_1.transform.position);
				position.z = m_camera.WorldToScreenPointByScreenSize(m_charRoot.transform.position).z;
				Vector3 position2 = m_camera.ScreenToWorldPoint(position);
				m_charRoot.transform.position = position2;
				m_lastWidth = Screen.width;
				m_lastHeight = Screen.height;
			}
		}
	}

	public void ChangeCharacter(CharSimplestInfo _1)
	{
		if (_1 != null)
		{
			DespawnChar();
			m_charActor = AddActor(_1.CharId, _1.SkinId, _1.WeaponGrade, m_charDummy.transform);
			StopAllCoroutines();
			StartCoroutine(ResetDynamicBone());
		}
	}

	public void Tick()
	{
		if (Math.Abs(m_lastHeight - (float)Screen.height) > float.Epsilon || Math.Abs(m_lastWidth - (float)Screen.width) > float.Epsilon)
		{
			InitPos(m_uiPosObj);
		}
	}

	private NormalSceneActor AddActor(int _1, int _1, int _1, Transform _1)
	{
		Transform transform = SceneActorUtility.CreateNormalSceneActorGameObject(_1, _1, _1, _1: false);
		NormalSceneActor orAddComponent = transform.gameObject.GetOrAddComponent<NormalSceneActor>();
		orAddComponent.Initialize(_1, _1, _1);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.Euler(Vector3.zero);
		UIUtility.SetColliderEnable(orAddComponent.gameObject, _1: false);
		orAddComponent.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		m_newCharacterManager.AddActor(_1, orAddComponent);
		Animator animator = ((orAddComponent != null) ? orAddComponent.GetComponent<Animator>() : null);
		if (animator != null && animator.runtimeAnimatorController != null)
		{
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
			animator.Update(0f);
		}
		return orAddComponent;
	}

	private IEnumerator ResetDynamicBone()
	{
		DynamicBone[] componentsInChildren;
		if (m_charActor != null)
		{
			componentsInChildren = m_charActor.GetComponentsInChildren<DynamicBone>();
			foreach (DynamicBone dynamicBone in componentsInChildren)
			{
				if (dynamicBone != null)
				{
					dynamicBone.enabled = false;
				}
			}
		}
		yield return new WaitForFixedUpdate();
		yield return new WaitForSeconds(0.05f);
		if (!(m_charActor != null))
		{
			yield break;
		}
		componentsInChildren = m_charActor.GetComponentsInChildren<DynamicBone>();
		foreach (DynamicBone dynamicBone2 in componentsInChildren)
		{
			if (dynamicBone2 != null)
			{
				dynamicBone2.enabled = true;
			}
		}
	}

	public void DespawnChar()
	{
		if (!(m_charActor == null))
		{
			m_charActor.UnInitialize();
			Collider componentInChildren = m_charActor.GetComponentInChildren<Collider>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
			}
			SceneActorUtility.DespawnTransform(m_charActor.transform);
			m_charActor = null;
		}
	}

	public void UpdateRaoation(Vector3 _1)
	{
		Quaternion localRotation = Quaternion.Euler(0f, m_charActor.transform.localEulerAngles.y - _1.x * m_deltRotation, 0f);
		m_charActor.transform.localRotation = localRotation;
	}
}
