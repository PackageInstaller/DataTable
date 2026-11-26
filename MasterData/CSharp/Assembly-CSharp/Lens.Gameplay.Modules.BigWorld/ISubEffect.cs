using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ISubEffect
{
	void SetModel(IModel model);

	void SetTarget(Transform target);

	void SetTime(float time);

	void OnCreate();

	void ToFree();

	void OnFree();

	void OnUpdate(float deltaTime);

	void OnLateUpdate();

	void Play();

	void Pause();

	void Resume();

	void Stop();

	void StarLinkFxShow();

	void StarLinkFxHidden();

	void ChangePlaySpeed(float speed);
}
