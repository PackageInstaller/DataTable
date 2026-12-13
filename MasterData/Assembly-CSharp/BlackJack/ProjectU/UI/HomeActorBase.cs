using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class HomeActorBase : PrefabControllerBase
{
	public Animator m_animator;

	public static T Create<T>(int _1, GameObject _1, int _1 = 0) where T : class
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, 0, _1, _1.transform);
		normalSceneActor.name = normalSceneActor.name.Replace("(Clone)", "");
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		return GameObjectUtility.AddControllerToGameObject<T>(normalSceneActor.gameObject);
	}

	public virtual void Stop()
	{
		OnUnIt();
	}

	public void Tick()
	{
		OnTick();
	}

	protected virtual void OnInit()
	{
		m_animator = gameObject.GetComponent<Animator>();
	}

	protected virtual void OnUnIt()
	{
		m_animator = null;
	}

	protected virtual void OnTick()
	{
	}

	public float PlayAnimation(string _1, bool _1 = true, float _1 = 0f)
	{
		if (m_animator == null)
		{
			return 0f;
		}
		if (string.IsNullOrEmpty(_1))
		{
			return 0f;
		}
		if (_1)
		{
			m_animator.CrossFade(_1, 0.2f);
			m_animator.Update(0f);
			return m_animator.GetNextAnimatorStateInfo(0).length + 1f;
		}
		m_animator.Play(_1, 0, _1);
		return m_animator.GetCurrentAnimatorStateInfo(0).length + 0.8f;
	}
}
