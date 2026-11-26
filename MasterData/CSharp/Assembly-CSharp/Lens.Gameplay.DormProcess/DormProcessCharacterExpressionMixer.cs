using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.Face;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterExpressionMixer : PlayableBehaviour, IDormProcessFragmentLifeCycle
{
	[NonSerialized]
	public DormProcessCharacterExpressionTrack track;

	[NonSerialized]
	public DormProcessCharacterAnimationControl control;

	private Dictionary<DormProcessCharacterExpressionAsset, bool> m_dicIsPlay = new Dictionary<DormProcessCharacterExpressionAsset, bool>();

	private List<DormProcessCharacterExpressionAsset> m_ClearOnEndList = new List<DormProcessCharacterExpressionAsset>();

	private bool m_LastIsEnableBlinkEye;

	private bool m_IsForceCloseBlinkEye;

	private PlayableDirector m_Director;

	private PlayableBehaviour m_CurInput;

	private bool m_IsHeadFaceExpression;

	private bool m_IsReset;

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		m_dicIsPlay.Clear();
		m_ClearOnEndList.Clear();
		m_CurInput = null;
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
		m_dicIsPlay.Clear();
		m_ClearOnEndList.Clear();
		if (track != null && (track.customTag == "Head" || track.customTag == "Face"))
		{
			m_IsHeadFaceExpression = true;
			return;
		}
		m_Director = playable.GetGraph().GetResolver() as PlayableDirector;
		AzurWorld.DormProcessMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	void IDormProcessFragmentLifeCycle.OnFragmentPreEnd(DormProcessFragment fragment)
	{
		if (!(m_Director == null) && !(control == null) && m_Director.playableGraph.IsValid() && m_CurInput != null && m_CurInput is DormProcessCharacterExpressionAsset { timelineClip: not null } dormProcessCharacterExpressionAsset && !(dormProcessCharacterExpressionAsset.timelineClip.curves == null) && m_Director.time < dormProcessCharacterExpressionAsset.timelineClip.end)
		{
			DormProcessCharacterExpressionAsset info = TimelineUtility.SeekTimelineCurves(dormProcessCharacterExpressionAsset.timelineClip.curves, dormProcessCharacterExpressionAsset, dormProcessCharacterExpressionAsset.timelineClip.duration);
			UpdateBsShapeValue(info, autoClear: true);
		}
	}

	private int GetAniLayer()
	{
		return 9;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		m_dicIsPlay.Clear();
		m_ClearOnEndList.Clear();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		if (m_ClearOnEndList.Count <= 0)
		{
			return;
		}
		foreach (DormProcessCharacterExpressionAsset clearOnEnd in m_ClearOnEndList)
		{
			_ = clearOnEnd;
			control?.DestroyAllStates(GetAniLayer());
		}
		m_ClearOnEndList.Clear();
		if (control?.CharacterActor != null && m_IsForceCloseBlinkEye)
		{
			m_IsForceCloseBlinkEye = false;
			control.CharacterActor.EnableBlinkEye(m_LastIsEnableBlinkEye);
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (m_IsHeadFaceExpression || control == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount < 0)
		{
			return;
		}
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			DormProcessCharacterExpressionAsset behaviour = ((ScriptPlayable<DormProcessCharacterExpressionAsset>)playable.GetInput(i)).GetBehaviour();
			if (Mathf.Approximately(inputWeight, 0f))
			{
				if (!behaviour.IsOverrideClip)
				{
					int num = m_ClearOnEndList.IndexOf(behaviour);
					if (num != -1)
					{
						m_ClearOnEndList.RemoveAt(num);
					}
				}
				else
				{
					UpdateBsShapeValue(behaviour, autoClear: true);
				}
				m_IsReset = false;
			}
			else if (Mathf.Approximately(inputWeight, 1f))
			{
				if (behaviour.IsOverrideClip)
				{
					m_CurInput = behaviour;
					UpdateBsShapeValue(m_CurInput);
					if (!m_dicIsPlay.ContainsKey(behaviour))
					{
						m_dicIsPlay.Add(behaviour, value: true);
					}
				}
				else if (!m_dicIsPlay.ContainsKey(behaviour))
				{
					m_dicIsPlay.Add(behaviour, value: true);
					float fadeTime = 0f;
					if (behaviour.enableFadeToClip)
					{
						float num2 = (float)behaviour.timelineClip.mixInDuration;
						fadeTime = (Mathf.Approximately(num2, 0f) ? 0.25f : num2);
					}
					List<AnimationClip> list = new List<AnimationClip> { behaviour.clip };
					if ((bool)behaviour.earClip)
					{
						list.Add(behaviour.earClip);
					}
					if ((bool)behaviour.earClip)
					{
						list.Add(behaviour.tailClip);
					}
					control.AddAdditiveClipsToPlay(list, GetAniLayer(), fadeTime);
					if (behaviour.IsClearOnEnd)
					{
						m_ClearOnEndList.Add(behaviour);
					}
					if (control.CharacterActor?.BlinkEye != null)
					{
						if (behaviour.clipHasEyeData)
						{
							m_IsForceCloseBlinkEye = true;
							m_LastIsEnableBlinkEye = control.CharacterActor.BlinkEye.isEyeBlinkEnabled;
							control.CharacterActor.EnableBlinkEye(isEnable: false);
						}
						else if (m_IsForceCloseBlinkEye)
						{
							m_IsForceCloseBlinkEye = false;
							control.CharacterActor.EnableBlinkEye(m_LastIsEnableBlinkEye);
						}
						else
						{
							control.CharacterActor.EnableBlinkEye(control.CharacterActor.blinkEyeData.enabled);
						}
					}
				}
				if (behaviour.IsReset)
				{
					OnReset();
				}
			}
			else if (behaviour.IsOverrideClip && m_dicIsPlay.ContainsKey(behaviour))
			{
				m_CurInput = null;
			}
		}
	}

	private void UpdateEyeShakeValue(PlayableBehaviour info, bool autoClear = false)
	{
		if (info == null || control == null || control.CharacterActor == null || control.CharacterActor.BlinkEye == null || !(info is DormProcessCharacterExpressionAsset dormProcessCharacterExpressionAsset))
		{
			return;
		}
		float num = control.CharacterActor.shakeEyeData.intervalMin;
		float num2 = control.CharacterActor.shakeEyeData.intervalMax;
		float num3 = control.CharacterActor.shakeEyeData.amplitudeMin;
		float num4 = control.CharacterActor.shakeEyeData.amplitudeMax;
		if (dormProcessCharacterExpressionAsset.isOpenEyeShake)
		{
			if (dormProcessCharacterExpressionAsset.isChange_eyeShakeIntervalMin)
			{
				num = dormProcessCharacterExpressionAsset.eyeShakeIntervalMin;
			}
			if (dormProcessCharacterExpressionAsset.isChange_eyeShakeIntervalMax)
			{
				num2 = dormProcessCharacterExpressionAsset.eyeShakeIntervalMax;
			}
			if (dormProcessCharacterExpressionAsset.isChange_eyeShakeAmplitudeMin)
			{
				num3 = dormProcessCharacterExpressionAsset.eyeShakeAmplitudeMin;
			}
			if (dormProcessCharacterExpressionAsset.isChange_eyeShakeAmplitudeMax)
			{
				num4 = dormProcessCharacterExpressionAsset.eyeShakeAmplitudeMax;
			}
			if (num2 < num)
			{
				num2 = num;
			}
			if (num4 < num3)
			{
				num4 = num3;
			}
			control.CharacterActor.BlinkEye.shakeEyes.intervalMin = num;
			control.CharacterActor.BlinkEye.shakeEyes.intervalMax = num2;
			control.CharacterActor.BlinkEye.shakeEyes.amplitudeMin = num3;
			control.CharacterActor.BlinkEye.shakeEyes.amplitudeMax = num4;
		}
		else
		{
			control.CharacterActor.BlinkEye.shakeEyes.intervalMin = num;
			control.CharacterActor.BlinkEye.shakeEyes.intervalMax = num2;
			control.CharacterActor.BlinkEye.shakeEyes.amplitudeMin = num3;
			control.CharacterActor.BlinkEye.shakeEyes.amplitudeMax = num4;
		}
	}

	private void UpdateBsShapeValue(PlayableBehaviour info, bool autoClear = false)
	{
		if (!(control == null) && info != null && info is DormProcessCharacterExpressionAsset dormProcessCharacterExpressionAsset)
		{
			UpdateEyeShakeValue(dormProcessCharacterExpressionAsset, autoClear);
			float num = 0f;
			float num2 = 0f;
			if (dormProcessCharacterExpressionAsset.isChangeEyebrow_anger)
			{
				SetBlendShapeValue("eyebrow_anger", dormProcessCharacterExpressionAsset.eyebrow_anger, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyebrow_happy)
			{
				SetBlendShapeValue("eyebrow_happy", dormProcessCharacterExpressionAsset.eyebrow_happy, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyebrow_sad)
			{
				SetBlendShapeValue("eyebrow_sad", dormProcessCharacterExpressionAsset.eyebrow_sad, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyebrow_level)
			{
				SetBlendShapeValue("eyebrow_level", dormProcessCharacterExpressionAsset.eyebrow_level, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_close_l)
			{
				SetBlendShapeValue("eyelash_close_l", dormProcessCharacterExpressionAsset.eyelash_close_l, autoClear, dormProcessCharacterExpressionAsset);
				num += dormProcessCharacterExpressionAsset.eyelash_close_l;
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_close_r)
			{
				SetBlendShapeValue("eyelash_close_r", dormProcessCharacterExpressionAsset.eyelash_close_r, autoClear, dormProcessCharacterExpressionAsset);
				num2 += dormProcessCharacterExpressionAsset.eyelash_close_r;
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_none_l)
			{
				SetBlendShapeValue("eyelash_none_l", dormProcessCharacterExpressionAsset.eyelash_none_l, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_none_r)
			{
				SetBlendShapeValue("eyelash_none_r", dormProcessCharacterExpressionAsset.eyelash_none_r, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_wink_l)
			{
				SetBlendShapeValue("eyelash_wink_l", dormProcessCharacterExpressionAsset.eyelash_wink_l, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_wink_r)
			{
				SetBlendShapeValue("eyelash_wink_r", dormProcessCharacterExpressionAsset.eyelash_wink_r, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_up_l)
			{
				SetBlendShapeValue("eyelash_up_l", dormProcessCharacterExpressionAsset.eyelash_up_l, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_up_r)
			{
				SetBlendShapeValue("eyelash_up_r", dormProcessCharacterExpressionAsset.eyelash_up_r, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_down_l)
			{
				SetBlendShapeValue("eyelash_down_l", dormProcessCharacterExpressionAsset.eyelash_down_l, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_down_r)
			{
				SetBlendShapeValue("eyelash_down_r", dormProcessCharacterExpressionAsset.eyelash_down_r, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_anger)
			{
				SetBlendShapeValue("eyelash_anger", dormProcessCharacterExpressionAsset.eyelash_anger, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeEyelash_squint)
			{
				SetBlendShapeValue("eyelash_squint", dormProcessCharacterExpressionAsset.eyelash_squint, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_a)
			{
				SetBlendShapeValue("mouth_a", dormProcessCharacterExpressionAsset.mouth_a, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_big)
			{
				SetBlendShapeValue("mouth_big", dormProcessCharacterExpressionAsset.mouth_big, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_none)
			{
				SetBlendShapeValue("mouth_none", dormProcessCharacterExpressionAsset.mouth_none, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_o)
			{
				SetBlendShapeValue("mouth_o", dormProcessCharacterExpressionAsset.mouth_o, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_i)
			{
				SetBlendShapeValue("mouth_i", dormProcessCharacterExpressionAsset.mouth_i, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_sad)
			{
				SetBlendShapeValue("mouth_sad", dormProcessCharacterExpressionAsset.mouth_sad, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_happy)
			{
				SetBlendShapeValue("mouth_happy", dormProcessCharacterExpressionAsset.mouth_happy, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_smile)
			{
				SetBlendShapeValue("mouth_smile", dormProcessCharacterExpressionAsset.mouth_smile, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_amaze)
			{
				SetBlendShapeValue("mouth_amaze", dormProcessCharacterExpressionAsset.mouth_amaze, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_anger)
			{
				SetBlendShapeValue("mouth_anger", dormProcessCharacterExpressionAsset.mouth_anger, autoClear, dormProcessCharacterExpressionAsset);
			}
			if (dormProcessCharacterExpressionAsset.isChangeMouth_daily)
			{
				SetBlendShapeValue("mouth_daily", dormProcessCharacterExpressionAsset.mouth_daily, autoClear, dormProcessCharacterExpressionAsset);
			}
			BSBlinkEye bSBlinkEye = control.CharacterActor?.BlinkEye;
			if (bSBlinkEye != null)
			{
				bSBlinkEye.eyeWeightLimitMin[0] = Mathf.Clamp(num, 0f, 100f);
				bSBlinkEye.eyeWeightLimitMin[1] = Mathf.Clamp(num2, 0f, 100f);
			}
			UpdateEmojiTransformValues(dormProcessCharacterExpressionAsset, autoClear);
		}
	}

	private void SetBlendShapeValue(string bsName, float value, bool autoClear, DormProcessCharacterExpressionAsset asset)
	{
		if (!(control == null))
		{
			if ((asset != null && asset.IsReset) || (autoClear && value == 0f))
			{
				control.ReleaseBlendShapeSource(bsName, DormProcessCharacterAnimationControl.BlendShapeSource.Expression);
			}
			else
			{
				control.SetBlendShapeValueWithSource(bsName, value, DormProcessCharacterAnimationControl.BlendShapeSource.Expression, autoClear);
			}
		}
	}

	private void UpdateEmojiTransformValues(DormProcessCharacterExpressionAsset asset, bool autoClear = false)
	{
		FaceExpression faceExpression = control?.CharacterActor?.FaceExpression;
		if (faceExpression == null)
		{
			return;
		}
		if (autoClear)
		{
			faceExpression.ReleaseAllEmojiTransformBySource(EmojiTransformSource.Expression);
			return;
		}
		EmojiTransformSource source = EmojiTransformSource.Expression;
		if (asset.isChange_cheek_translateX)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.TranslateX, asset.cheek_translateX, source);
		}
		if (asset.isChange_cheek_translateY)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.TranslateY, asset.cheek_translateY, source);
		}
		if (asset.isChange_cheek_rotate)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.Rotate, asset.cheek_rotate, source);
		}
		if (asset.isChange_cheek_scaleTop)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.ScaleTop, asset.cheek_scaleTop, source);
		}
		if (asset.isChange_cheek_scaleBottom)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.ScaleBottom, asset.cheek_scaleBottom, source);
		}
		if (asset.isChange_cheek_scaleLeft)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.ScaleLeft, asset.cheek_scaleLeft, source);
		}
		if (asset.isChange_cheek_scaleRight)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.ScaleRight, asset.cheek_scaleRight, source);
		}
		if (asset.isChange_cheek_depthOffset)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.DepthOffset, asset.cheek_depthOffset, source);
		}
		if (asset.isChange_cheek_transparency)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Cheek, EmojiProperty.Transparency, asset.cheek_transparency, source);
		}
		if (asset.isChange_eyel_translateX)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.TranslateX, asset.eyel_translateX, source);
		}
		if (asset.isChange_eyel_translateY)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.TranslateY, asset.eyel_translateY, source);
		}
		if (asset.isChange_eyel_rotate)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.Rotate, asset.eyel_rotate, source);
		}
		if (asset.isChange_eyel_scaleTop)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.ScaleTop, asset.eyel_scaleTop, source);
		}
		if (asset.isChange_eyel_scaleBottom)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.ScaleBottom, asset.eyel_scaleBottom, source);
		}
		if (asset.isChange_eyel_scaleLeft)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.ScaleLeft, asset.eyel_scaleLeft, source);
		}
		if (asset.isChange_eyel_scaleRight)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.ScaleRight, asset.eyel_scaleRight, source);
		}
		if (asset.isChange_eyel_depthOffset)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.DepthOffset, asset.eyel_depthOffset, source);
		}
		if (asset.isChange_eyel_transparency)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeL, EmojiProperty.Transparency, asset.eyel_transparency, source);
		}
		if (asset.isChange_eyer_translateX)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.TranslateX, asset.eyer_translateX, source);
		}
		if (asset.isChange_eyer_translateY)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.TranslateY, asset.eyer_translateY, source);
		}
		if (asset.isChange_eyer_rotate)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.Rotate, asset.eyer_rotate, source);
		}
		if (asset.isChange_eyer_scaleTop)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.ScaleTop, asset.eyer_scaleTop, source);
		}
		if (asset.isChange_eyer_scaleBottom)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.ScaleBottom, asset.eyer_scaleBottom, source);
		}
		if (asset.isChange_eyer_scaleLeft)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.ScaleLeft, asset.eyer_scaleLeft, source);
		}
		if (asset.isChange_eyer_scaleRight)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.ScaleRight, asset.eyer_scaleRight, source);
		}
		if (asset.isChange_eyer_depthOffset)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.DepthOffset, asset.eyer_depthOffset, source);
		}
		if (asset.isChange_eyer_transparency)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.EyeR, EmojiProperty.Transparency, asset.eyer_transparency, source);
		}
		if (asset.isChange_mouth_emoji_translateX)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.TranslateX, asset.mouth_emoji_translateX, source);
		}
		if (asset.isChange_mouth_emoji_translateY)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.TranslateY, asset.mouth_emoji_translateY, source);
		}
		if (asset.isChange_mouth_emoji_rotate)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.Rotate, asset.mouth_emoji_rotate, source);
		}
		if (asset.isChange_mouth_emoji_scaleTop)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.ScaleTop, asset.mouth_emoji_scaleTop, source);
		}
		if (asset.isChange_mouth_emoji_scaleBottom)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.ScaleBottom, asset.mouth_emoji_scaleBottom, source);
		}
		if (asset.isChange_mouth_emoji_scaleLeft)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.ScaleLeft, asset.mouth_emoji_scaleLeft, source);
		}
		if (asset.isChange_mouth_emoji_scaleRight)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.ScaleRight, asset.mouth_emoji_scaleRight, source);
		}
		if (asset.isChange_mouth_emoji_depthOffset)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.DepthOffset, asset.mouth_emoji_depthOffset, source);
		}
		if (asset.isChange_mouth_emoji_transparency)
		{
			faceExpression.SetEmojiTransformValue(EmojiPart.Mouth, EmojiProperty.Transparency, asset.mouth_emoji_transparency, source);
		}
	}

	private void OnReset()
	{
		if (!m_IsReset)
		{
			m_IsReset = true;
			control?.ReleaseAllBlendShapeBySource(DormProcessCharacterAnimationControl.BlendShapeSource.Expression);
			control?.DestroyAllStates(GetAniLayer());
			control?.CharacterActor?.BlinkEye?.ResetEyeWeightLimit();
			control?.CharacterActor?.FaceExpression?.ReleaseAllEmojiTransformBySource(EmojiTransformSource.Expression);
			if (control?.CharacterActor != null && m_IsForceCloseBlinkEye)
			{
				m_IsForceCloseBlinkEye = false;
				control.CharacterActor.EnableBlinkEye(m_LastIsEnableBlinkEye);
			}
		}
	}
}
