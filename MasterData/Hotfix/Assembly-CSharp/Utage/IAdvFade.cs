using System;

namespace Utage;

public interface IAdvFade
{
	void FadeIn(float time, float delay, Action onStart, Action onComplete, EaseType easeType);

	void FadeOut(float time, float delay, Action onStart, Action onComplete, EaseType easeType);

	void RuleFadeIn(AdvEngine engine, AdvTransitionArgs data, Action onComplete);

	void RuleFadeOut(AdvEngine engine, AdvTransitionArgs data, Action onComplete);
}
