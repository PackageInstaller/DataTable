using System;
using Lens.Gameplay.Story.Identity;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct AddedFollowTargetListRecord
{
	public PathSeg[] nodePath;

	public bool positionFollow;

	public bool xFollow;

	public bool yFollow;

	public bool zFollow;

	public Vector3 positionOffset;

	public bool rotationFollow;

	public Vector3 rotationOffset;

	public int index;

	public int targetCount;

	public string[] targetsPathToRoot;

	public string[] targetsRootIdentify;
}
