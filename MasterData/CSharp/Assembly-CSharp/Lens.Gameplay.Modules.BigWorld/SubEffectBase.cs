using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class SubEffectBase : MonoBehaviour, ISubEffect
{
	protected virtual void OnEnable()
	{
	}

	protected virtual void Bind(IModel model)
	{
	}

	protected virtual void UnBind()
	{
	}

	public void SetModel(IModel model)
	{
		Bind(model);
	}

	public void SetEffectModify(IEffectModify modify)
	{
	}

	public virtual void SetTarget(Transform target)
	{
	}

	public void OnTargetParentChanged(Transform parent)
	{
	}

	public void SetTime(float time)
	{
	}

	public void OnCreate()
	{
	}

	public virtual void ToFree()
	{
	}

	public void OnFree()
	{
		UnBind();
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
	}

	public virtual void Play()
	{
	}

	public void Pause()
	{
	}

	public void Resume()
	{
	}

	public void Stop()
	{
	}

	public void StarLinkFxShow()
	{
	}

	public void StarLinkFxHidden()
	{
	}

	public virtual void ChangePlaySpeed(float speed)
	{
	}
}
