using System;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessSingleQteConfig
{
	[SerializeField]
	public AnimationClip anim;

	[SerializeField]
	public EInputKeyType inputKeyType;

	public float playbackSpeed = 1f / 18f;

	public bool isSettlement;

	public int successJumpFragId;

	public int failJumpFragId;
}
