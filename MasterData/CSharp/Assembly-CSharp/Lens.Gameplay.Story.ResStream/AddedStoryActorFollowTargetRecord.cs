using System;
using Lens.Gameplay.Story.Identity;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct AddedStoryActorFollowTargetRecord
{
	public PathSeg[] nodePath;

	public string targetPath;

	public bool positionFollow;

	public Vector3 positionOffset;

	public bool rotationFollow;

	public Vector3 rotationOffset;

	public int updateMode;
}
