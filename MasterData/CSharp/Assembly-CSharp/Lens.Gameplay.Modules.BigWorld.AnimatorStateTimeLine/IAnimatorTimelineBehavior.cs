using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public interface IAnimatorTimelineBehavior : IClass
{
	AnimatorTimelineBehaviorData data { get; }

	int startFrame { get; set; }

	int endFrame { get; set; }

	bool isStart { get; set; }

	bool isLoop { get; }

	void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data);

	void Start();

	void Update(int frame);

	void End();

	void Evaluate(int frame);

	void Stop();

	void PreStop();
}
