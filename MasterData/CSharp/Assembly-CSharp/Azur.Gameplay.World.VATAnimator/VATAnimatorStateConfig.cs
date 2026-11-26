using System;
using System.Collections.Generic;

namespace Azur.Gameplay.World.VATAnimator;

[Serializable]
public class VATAnimatorStateConfig
{
	public string stateName;

	public string animName;

	public string assetPath;

	public List<string> additionalAssetPaths = new List<string>();

	public string fallbackStateName;

	public bool isLoop;

	public bool canInterruptSelf;

	public float defaultCrossFadeTime = 0.1f;

	public List<string> tags = new List<string>();
}
