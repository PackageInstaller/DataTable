using CSnap.Core;

namespace CustomGamePlay;

public interface IPassiveSkill
{
	void Init(uint unitIDFrom, uint unitIDAttach, uint currentFrame, BDSource BDSource = default(BDSource), bool isServerPawnSetup = false);

	void OnTick(World world, uint currentFrame);

	void TryTrigger(World world, PassiveTriggerParams triggerParams);

	void OnActive(uint currentFrame);

	void OnRemove(uint currentFrame);

	void OnFinished(uint currentFrame);

	void OnRefresh(uint currentFrame);
}
