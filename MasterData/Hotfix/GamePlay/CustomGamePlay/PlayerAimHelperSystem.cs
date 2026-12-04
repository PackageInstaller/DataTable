using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class PlayerAimHelperSystem : ExecuteSystemBase<Game>, IMonoUpdateSystem, ISystem, IInitializeSystem
{
	protected World CachedWorld;

	protected Camera MainCamera;

	protected Camera UICamera;

	protected IMatcher TargetMatcher
	{
		get
		{
			AimHelperDataComponent singletonComponent = GetWorld().GetSingletonComponent<AimHelperDataComponent>();
			if (singletonComponent == null)
			{
				return Matcher.AllOfTags(1003).AnyOfTags(63);
			}
			return singletonComponent.AimHelperSystemMatcher;
		}
	}

	protected override uint ExecuteFrameInterval => GameExportDefine.ExecuteFrameIntervalArray[(int)GameExportDefine.CurrentQuality];

	public PlayerAimHelperSystem()
		: base((IMatcher)Matcher.AllOfTags(1002))
	{
	}

	public virtual void Initialize()
	{
		CachedWorld = GetWorld();
	}

	public virtual void MonoUpdate(float deltaTime)
	{
	}
}
