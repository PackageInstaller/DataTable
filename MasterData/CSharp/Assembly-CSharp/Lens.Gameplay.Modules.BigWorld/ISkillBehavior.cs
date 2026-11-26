using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ISkillBehavior : IClass
{
	int skillId { get; set; }

	int skillTrackId { get; set; }

	int skillIndex { get; set; }

	int behaviorIndex { get; set; }

	int timelineGroupIndex { get; set; }

	bool isMainControlBehavior { get; set; }

	TrackTargetExecutionEnvironment targetExecutionEnvironment { get; set; }

	BehaviorUpdateMode behaviorUpdateMode { get; }

	int startFrame { get; set; }

	int tempIndex { get; set; }

	int endFrame { get; set; }

	bool isStart { get; set; }

	int activeListIndex { get; set; }

	float updateTime { get; set; }

	ISubSkillPlayer subSkillPlayer { get; set; }

	string behaviorName { get; set; }

	void Start();

	void Update(int frame);

	void UpdateTime(float deltaTime, int frame);

	void LateUpdate(int frame);

	void End();

	void Initialize(EntityHandle entity, ConfigObject data);
}
