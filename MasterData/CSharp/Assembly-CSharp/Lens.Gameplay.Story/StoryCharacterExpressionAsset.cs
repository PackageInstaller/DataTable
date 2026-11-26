using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterExpressionAsset : PlayableBehaviour
{
	[NonSerialized]
	[HideInInspector]
	public TimelineClip timelineClip;

	public AnimationClip clip;

	public AnimationClip earClip;

	public AnimationClip tailClip;

	public bool enableFadeToClip;

	public bool clipHasEyeData;

	[NonSerialized]
	public StoryCharacterAnimationControl Control;

	public bool IsClearOnEnd;

	public bool IsReset;

	public bool IsOverrideClip;

	public bool isOpenEyeShake;

	public float eyeShakeIntervalMin;

	public float eyeShakeIntervalMax;

	public float eyeShakeAmplitudeMin;

	public float eyeShakeAmplitudeMax;

	public bool isChange_eyeShakeIntervalMin;

	public bool isChange_eyeShakeIntervalMax;

	public bool isChange_eyeShakeAmplitudeMin;

	public bool isChange_eyeShakeAmplitudeMax;

	public float eyebrow_sad;

	public float eyebrow_anger;

	public float eyebrow_happy;

	public float eyebrow_level;

	public float eyebrow_middle_up;

	public float eyebrow_middle_down;

	public float eyebrow_up;

	public float eyebrow_down;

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

	public float mouth_anger;

	public float mouth_daily;

	public float mouth_level;

	public float mouth_a2;

	public float mouth_o2;

	public float mouth_i2;

	public bool isChangeEyebrow_sad;

	public bool isChangeEyebrow_anger;

	public bool isChangeEyebrow_happy;

	public bool isChangeEyebrow_level;

	public bool isChangeEyebrow_middle_up;

	public bool isChangeEyebrow_middle_down;

	public bool isChangeEyebrow_up;

	public bool isChangeEyebrow_down;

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

	public bool isChangeMouth_anger;

	public bool isChangeMouth_daily;

	public bool isChangeMouth_level;

	public bool isChangeMouth_a2;

	public bool isChangeMouth_o2;

	public bool isChangeMouth_i2;

	public float cheek_translateX;

	public float cheek_translateY;

	public float cheek_rotate;

	public float cheek_scaleTop = 1f;

	public float cheek_scaleBottom = 1f;

	public float cheek_scaleLeft = 1f;

	public float cheek_scaleRight = 1f;

	public float cheek_depthOffset = -0.05f;

	public float cheek_transparency = 1f;

	public bool isChange_cheek_translateX;

	public bool isChange_cheek_translateY;

	public bool isChange_cheek_rotate;

	public bool isChange_cheek_scaleTop;

	public bool isChange_cheek_scaleBottom;

	public bool isChange_cheek_scaleLeft;

	public bool isChange_cheek_scaleRight;

	public bool isChange_cheek_depthOffset;

	public bool isChange_cheek_transparency;

	public float eyel_translateX;

	public float eyel_translateY;

	public float eyel_rotate;

	public float eyel_scaleTop = 1f;

	public float eyel_scaleBottom = 1f;

	public float eyel_scaleLeft = 1f;

	public float eyel_scaleRight = 1f;

	public float eyel_depthOffset = -0.05f;

	public float eyel_transparency = 1f;

	public bool isChange_eyel_translateX;

	public bool isChange_eyel_translateY;

	public bool isChange_eyel_rotate;

	public bool isChange_eyel_scaleTop;

	public bool isChange_eyel_scaleBottom;

	public bool isChange_eyel_scaleLeft;

	public bool isChange_eyel_scaleRight;

	public bool isChange_eyel_depthOffset;

	public bool isChange_eyel_transparency;

	public float eyer_translateX;

	public float eyer_translateY;

	public float eyer_rotate;

	public float eyer_scaleTop = 1f;

	public float eyer_scaleBottom = 1f;

	public float eyer_scaleLeft = 1f;

	public float eyer_scaleRight = 1f;

	public float eyer_depthOffset = -0.05f;

	public float eyer_transparency = 1f;

	public bool isChange_eyer_translateX;

	public bool isChange_eyer_translateY;

	public bool isChange_eyer_rotate;

	public bool isChange_eyer_scaleTop;

	public bool isChange_eyer_scaleBottom;

	public bool isChange_eyer_scaleLeft;

	public bool isChange_eyer_scaleRight;

	public bool isChange_eyer_depthOffset;

	public bool isChange_eyer_transparency;

	public float mouth_emoji_translateX;

	public float mouth_emoji_translateY;

	public float mouth_emoji_rotate;

	public float mouth_emoji_scaleTop = 1f;

	public float mouth_emoji_scaleBottom = 1f;

	public float mouth_emoji_scaleLeft = 1f;

	public float mouth_emoji_scaleRight = 1f;

	public float mouth_emoji_depthOffset = -0.05f;

	public float mouth_emoji_transparency = 1f;

	public bool isChange_mouth_emoji_translateX;

	public bool isChange_mouth_emoji_translateY;

	public bool isChange_mouth_emoji_rotate;

	public bool isChange_mouth_emoji_scaleTop;

	public bool isChange_mouth_emoji_scaleBottom;

	public bool isChange_mouth_emoji_scaleLeft;

	public bool isChange_mouth_emoji_scaleRight;

	public bool isChange_mouth_emoji_depthOffset;

	public bool isChange_mouth_emoji_transparency;

	public float pupil_scale = 1f;

	public float pupil_rotate;

	public float pupil_intensity = 1f;

	public float faceMask_intensity = 1f;

	public bool isChange_pupil_scale;

	public bool isChange_pupil_rotate;

	public bool isChange_pupil_intensity;

	public bool isChange_faceMask_intensity;
}
