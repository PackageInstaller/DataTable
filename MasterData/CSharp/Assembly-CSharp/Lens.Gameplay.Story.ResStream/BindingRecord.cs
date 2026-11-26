using System;
using Lens.Gameplay.Story.Identity;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct BindingRecord
{
	public BindKind kind;

	public StoryObjectRef director;

	public StoryObjectRef target;

	public TargetComp targetComp;

	public PropertyName exposedName;

	public PathSeg[] trackPath;

	public bool isUnderBPlus;
}
