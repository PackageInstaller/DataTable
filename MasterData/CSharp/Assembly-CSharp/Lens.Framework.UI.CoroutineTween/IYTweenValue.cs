namespace Lens.Framework.UI.CoroutineTween;

public interface IYTweenValue
{
	bool ignoreTimeScale { get; }

	float duration { get; }

	void TweenValue(float floatPercentage, bool finish);

	bool ValidTarget();
}
