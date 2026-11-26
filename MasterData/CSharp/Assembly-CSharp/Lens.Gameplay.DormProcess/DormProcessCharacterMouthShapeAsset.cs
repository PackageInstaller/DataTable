using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessCharacterMouthShapeAsset : PlayableBehaviour
{
	public AnimationClip clip;

	public string animPath;

	public int animAioType;

	public DormProcessCharacterAnimationControl Control;

	[NonSerialized]
	public TimelineClip timelineClip;

	public bool IsOverrideClip;

	public float eyebrow_sad;

	public float eyebrow_anger;

	public float eyebrow_happy;

	public float eyebrow_level;

	public float eyelash_close_l;

	public float eyelash_close_r;

	public float eyelash_none_l;

	public float eyelash_none_r;

	public float eyelash_wink_l;

	public float eyelash_wink_r;

	public float eyelash_up_l;

	public float eyelash_up_r;

	public float eyelash_down_l;

	public float eyelash_down_r;

	public float eyelash_anger;

	public float eyelash_squint;

	public float mouth_a;

	public float mouth_none;

	public float mouth_big;

	public float mouth_o;

	public float mouth_i;

	public float mouth_sad;

	public float mouth_happy;

	public float mouth_smile;

	public float mouth_amaze;

	public bool isChangeEyebrow_sad;

	public bool isChangeEyebrow_anger;

	public bool isChangeEyebrow_happy;

	public bool isChangeEyebrow_level;

	public bool isChangeEyelash_close_l;

	public bool isChangeEyelash_close_r;

	public bool isChangeEyelash_none_l;

	public bool isChangeEyelash_none_r;

	public bool isChangeEyelash_wink_l;

	public bool isChangeEyelash_wink_r;

	public bool isChangeEyelash_up_l;

	public bool isChangeEyelash_up_r;

	public bool isChangeEyelash_down_l;

	public bool isChangeEyelash_down_r;

	public bool isChangeEyelash_anger;

	public bool isChangeEyelash_squint;

	public bool isChangeMouth_a;

	public bool isChangeMouth_none;

	public bool isChangeMouth_big;

	public bool isChangeMouth_o;

	public bool isChangeMouth_i;

	public bool isChangeMouth_sad;

	public bool isChangeMouth_happy;

	public bool isChangeMouth_smile;

	public bool isChangeMouth_amaze;

	public float easyInDuration;

	public float easyOutDuration;
}
