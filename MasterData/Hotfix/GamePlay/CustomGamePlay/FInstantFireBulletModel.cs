using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public struct FInstantFireBulletModel
{
	public List<InstantFireOnCreateBehaviorBase>? OnCreateBehaviors = CollectionPool<List<InstantFireOnCreateBehaviorBase>, InstantFireOnCreateBehaviorBase>.Get();

	public List<InstantFireOnHitBehaviorBase>? OnHitBehaviors = CollectionPool<List<InstantFireOnHitBehaviorBase>, InstantFireOnHitBehaviorBase>.Get();

	public List<InstantFireOnRemoveBehaviorBase>? OnRemoveBehaviors = CollectionPool<List<InstantFireOnRemoveBehaviorBase>, InstantFireOnRemoveBehaviorBase>.Get();

	public FInstantFireBulletModel()
	{
	}
}
