using System;

namespace Lens.Gameplay.Tools;

[Serializable]
public struct SimpleAnimState
{
	public string animName;

	public int animIndex;

	public string nextAnimName;

	public bool isLoop;

	public float animLength;
}
