using System.Collections.Generic;
using UnityEngine;

namespace Lens.Simulate.VAT;

[AddComponentMenu("Simulate/Anim Baker")]
public class AnimBaker : MonoBehaviour
{
	[SerializeField]
	private string folder;

	[SerializeField]
	private string extra = "__s0m0w0pv";

	[SerializeField]
	private bool fixRotError;

	[SerializeField]
	private Vector2 posRange = new Vector2(-1f, 1f);

	[SerializeField]
	private Material targetMat;

	public List<AnimationClip> clips;

	[NonReorderable]
	public List<AnimStateInfo> animInfo;
}
