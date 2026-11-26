using System;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IAnimator
{
	float offset { get; }

	void AddAnimatorMoveHandler(Action callback);

	void RemoveAnimatorMoveHandler(Action callback);
}
