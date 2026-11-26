using System;
using Lens.Gameplay.Story.Identity;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct AddedFollowTargetRecord
{
	public PathSeg[] nodePath;

	public bool followMainCamera;

	public string targetName;

	public string pathToTargetRoot;

	public string targetRootIdentify;

	public bool positionFollow;

	public Vector3 positionOffset;

	public bool rotationFollow;

	public Vector3 rotationOffset;

	public int updateMode;
}
