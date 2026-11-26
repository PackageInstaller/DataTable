using System;
using Lens.Framework.Managers;
using UnityEngine.Events;

namespace Lens.Gameplay.QTE;

public interface IQTEPresentationView
{
	void Init(float initialProgressNormalized, string pcKeyDisplayStr, EInputKeyType keyType);

	void Tick(float timeRemainingNormalized, float inputProgressNormalized);

	void SetProgressFillVisible(bool visible);

	void RegisterClick(UnityAction handler);

	void UnregisterClick(UnityAction handler);

	void PlayInputFeedback();

	void Cleanup();

	void PlayCompleteEffectThen(Action onFinished);

	void PlayTimeoutEffectThen(Action onFinished);
}
