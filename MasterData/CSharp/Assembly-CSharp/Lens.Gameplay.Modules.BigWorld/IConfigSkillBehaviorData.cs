using System;
using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IConfigSkillBehaviorData : IAzurConfig
{
	Type runtimeType => ElementRuntimeTypeMap.GetSkillRuntimeType(GetType());

	Type runtimeRemoteType => ElementRuntimeTypeMap.GetSkillRemoteRuntimeType(GetType());

	bool runOnRemote { get; }

	int behaviorGroupId { get; }

	int timelineGroupIndex { get; }

	int behaviorIndex { get; }

	string behaviorIndexStr { get; }

	int startFrame { get; }

	int frameCount { get; }

	bool isMainControlBehavior { get; }

	TrackTargetExecutionEnvironment targetExecutionEnvironment { get; }

	bool isFormationControlBehavior { get; }

	ConfigArray<int> elementList { get; }

	bool independentUse { get; }

	int independentSkillGroup { get; }
}
