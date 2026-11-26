using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.Face;
using Lens.Gameplay.Tools.TimelineExtensions;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryCharacterExpressionMixer : PlayableBehaviour, IStoryFragmentLifecycle
{
	[NonSerialized]
	public StoryCharacterExpressionTrack track;

	[NonSerialized]
	public StoryCharacterAnimationControl control;

	private Dictionary<StoryCharacterExpressionAsset, bool> m_dicIsPlay = new Dictionary<StoryCharacterExpressionAsset, bool>();

	private List<StoryCharacterExpressionAsset> m_ClearOnEndList = new List<StoryCharacterExpressionAsset>();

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
		AzurWorld.StoryMgr?.Section?.CurrentFragment?.RegisterLifecycle(this);
	}

	void IStoryFragmentLifecycle.OnFragmentPreEnd(StoryFragment fragment)
	{
		if (!(m_Director == null) && !(control == null) && m_Director.playableGraph.IsValid() && m_CurInput != null && m_CurInput is StoryCharacterExpressionAsset { timelineClip: not null } storyCharacterExpressionAsset && !(storyCharacterExpressionAsset.timelineClip.curves == null) && m_Director.time < storyCharacterExpressionAsset.timelineClip.end)
		{
			StoryCharacterExpressionAsset info = TimelineUtility.SeekTimelineCurves(storyCharacterExpressionAsset.timelineClip.curves, storyCharacterExpressionAsset, storyCharacterExpressionAsset.timelineClip.duration);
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
		foreach (StoryCharacterExpressionAsset clearOnEnd in m_ClearOnEndList)
		{
			_ = clearOnEnd;
			control?.DestroyAllStates(GetAniLayer());
		}
		m_ClearOnEndList.Clear();
		if (control?.CharacterActor != null)
		{
			control.CharacterActor.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.Expression);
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
			StoryCharacterExpressionAsset behaviour = ((ScriptPlayable<StoryCharacterExpressionAsset>)playable.GetInput(i)).GetBehaviour();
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
							control.CharacterActor.CloseBlinkEye(CharacterActor.EBlinkEyeCloseMask.Expression);
						}
						else
						{
							control.CharacterActor.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.Expression);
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
		if (info == null || control == null || control.CharacterActor == null || control.CharacterActor.BlinkEye == null || !(info is StoryCharacterExpressionAsset storyCharacterExpressionAsset))
		{
			return;
		}
		float num = control.CharacterActor.shakeEyeData.intervalMin;
		float num2 = control.CharacterActor.shakeEyeData.intervalMax;
		float num3 = control.CharacterActor.shakeEyeData.amplitudeMin;
		float num4 = control.CharacterActor.shakeEyeData.amplitudeMax;
		if (storyCharacterExpressionAsset.isOpenEyeShake)
		{
			if (storyCharacterExpressionAsset.isChange_eyeShakeIntervalMin)
			{
				num = storyCharacterExpressionAsset.eyeShakeIntervalMin;
			}
			if (storyCharacterExpressionAsset.isChange_eyeShakeIntervalMax)
			{
				num2 = storyCharacterExpressionAsset.eyeShakeIntervalMax;
			}
			if (storyCharacterExpressionAsset.isChange_eyeShakeAmplitudeMin)
			{
				num3 = storyCharacterExpressionAsset.eyeShakeAmplitudeMin;
			}
			if (storyCharacterExpressionAsset.isChange_eyeShakeAmplitudeMax)
			{
				num4 = storyCharacterExpressionAsset.eyeShakeAmplitudeMax;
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
		if (!(control == null) && info != null && info is StoryCharacterExpressionAsset storyCharacterExpressionAsset)
		{
			UpdateEyeShakeValue(storyCharacterExpressionAsset, autoClear);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			if (storyCharacterExpressionAsset.isChangeEyebrow_anger)
			{
				SetBlendShapeValue("eyebrow_anger", storyCharacterExpressionAsset.eyebrow_anger, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyebrow_happy)
			{
				SetBlendShapeValue("eyebrow_happy", storyCharacterExpressionAsset.eyebrow_happy, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyebrow_sad)
			{
				SetBlendShapeValue("eyebrow_sad", storyCharacterExpressionAsset.eyebrow_sad, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyebrow_level)
			{
				SetBlendShapeValue("eyebrow_level", storyCharacterExpressionAsset.eyebrow_level, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyebrow_middle_up)
			{
				SetBlendShapeValue("eyebrow_middle_up", storyCharacterExpressionAsset.eyebrow_middle_up, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyebrow_middle_down)
			{
				SetBlendShapeValue("eyebrow_middle_down", storyCharacterExpressionAsset.eyebrow_middle_down, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyebrow_up)
			{
				SetBlendShapeValue("eyebrow_up", storyCharacterExpressionAsset.eyebrow_up, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyebrow_down)
			{
				SetBlendShapeValue("eyebrow_down", storyCharacterExpressionAsset.eyebrow_down, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_close_l)
			{
				SetBlendShapeValue("eyelash_close_l", storyCharacterExpressionAsset.eyelash_close_l, autoClear, storyCharacterExpressionAsset);
				num += storyCharacterExpressionAsset.eyelash_close_l;
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_close_r)
			{
				SetBlendShapeValue("eyelash_close_r", storyCharacterExpressionAsset.eyelash_close_r, autoClear, storyCharacterExpressionAsset);
				num2 += storyCharacterExpressionAsset.eyelash_close_r;
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_none_l)
			{
				SetBlendShapeValue("eyelash_none_l", storyCharacterExpressionAsset.eyelash_none_l, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_none_r)
			{
				SetBlendShapeValue("eyelash_none_r", storyCharacterExpressionAsset.eyelash_none_r, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_wink_l)
			{
				SetBlendShapeValue("eyelash_wink_l", storyCharacterExpressionAsset.eyelash_wink_l, autoClear, storyCharacterExpressionAsset);
				num3 += storyCharacterExpressionAsset.eyelash_wink_l;
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_wink_r)
			{
				SetBlendShapeValue("eyelash_wink_r", storyCharacterExpressionAsset.eyelash_wink_r, autoClear, storyCharacterExpressionAsset);
				num4 += storyCharacterExpressionAsset.eyelash_wink_r;
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_up_l)
			{
				SetBlendShapeValue("eyelash_up_l", storyCharacterExpressionAsset.eyelash_up_l, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_up_r)
			{
				SetBlendShapeValue("eyelash_up_r", storyCharacterExpressionAsset.eyelash_up_r, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_down_l)
			{
				SetBlendShapeValue("eyelash_down_l", storyCharacterExpressionAsset.eyelash_down_l, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_down_r)
			{
				SetBlendShapeValue("eyelash_down_r", storyCharacterExpressionAsset.eyelash_down_r, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_anger)
			{
				SetBlendShapeValue("eyelash_anger", storyCharacterExpressionAsset.eyelash_anger, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeEyelash_squint)
			{
				SetBlendShapeValue("eyelash_squint", storyCharacterExpressionAsset.eyelash_squint, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_a)
			{
				SetBlendShapeValue("mouth_a", storyCharacterExpressionAsset.mouth_a, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_big)
			{
				SetBlendShapeValue("mouth_big", storyCharacterExpressionAsset.mouth_big, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_none)
			{
				SetBlendShapeValue("mouth_none", storyCharacterExpressionAsset.mouth_none, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_o)
			{
				SetBlendShapeValue("mouth_o", storyCharacterExpressionAsset.mouth_o, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_i)
			{
				SetBlendShapeValue("mouth_i", storyCharacterExpressionAsset.mouth_i, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_sad)
			{
				SetBlendShapeValue("mouth_sad", storyCharacterExpressionAsset.mouth_sad, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_happy)
			{
				SetBlendShapeValue("mouth_happy", storyCharacterExpressionAsset.mouth_happy, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_smile)
			{
				SetBlendShapeValue("mouth_smile", storyCharacterExpressionAsset.mouth_smile, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_amaze)
			{
				SetBlendShapeValue("mouth_amaze", storyCharacterExpressionAsset.mouth_amaze, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_anger)
			{
				SetBlendShapeValue("mouth_anger", storyCharacterExpressionAsset.mouth_anger, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_daily)
			{
				SetBlendShapeValue("mouth_daily", storyCharacterExpressionAsset.mouth_daily, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_level)
			{
				SetBlendShapeValue("mouth_level", storyCharacterExpressionAsset.mouth_level, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_a2)
			{
				SetBlendShapeValue("mouth_a2", storyCharacterExpressionAsset.mouth_a2, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_o2)
			{
				SetBlendShapeValue("mouth_o2", storyCharacterExpressionAsset.mouth_o2, autoClear, storyCharacterExpressionAsset);
			}
			if (storyCharacterExpressionAsset.isChangeMouth_i2)
			{
				SetBlendShapeValue("mouth_i2", storyCharacterExpressionAsset.mouth_i2, autoClear, storyCharacterExpressionAsset);
			}
			BSBlinkEye bSBlinkEye = control.CharacterActor?.BlinkEye;
			if (bSBlinkEye != null)
			{
				bSBlinkEye.eyeWeightLimitMin[0] = Mathf.Clamp(num, 0f, 100f);
				bSBlinkEye.eyeWeightLimitMin[1] = Mathf.Clamp(num2, 0f, 100f);
				bSBlinkEye.eyeWeightLimitMax[0] = 100f - Mathf.Clamp(num3, 0f, 100f);
				bSBlinkEye.eyeWeightLimitMax[1] = 100f - Mathf.Clamp(num4, 0f, 100f);
			}
			UpdateEmojiTransformValues(storyCharacterExpressionAsset, autoClear);
			UpdateMaterialExpressionValues(storyCharacterExpressionAsset, autoClear);
		}
	}

	private void SetBlendShapeValue(string bsName, float value, bool autoClear, StoryCharacterExpressionAsset asset)
	{
		if (!(control == null))
		{
			if ((asset != null && asset.IsReset) || (autoClear && value == 0f))
			{
				control.ReleaseBlendShapeSource(bsName, StoryCharacterAnimationControl.BlendShapeSource.Expression);
			}
			else
			{
				control.SetBlendShapeValueWithSource(bsName, value, StoryCharacterAnimationControl.BlendShapeSource.Expression, autoClear);
			}
		}
	}

	private void UpdateEmojiTransformValues(StoryCharacterExpressionAsset asset, bool autoClear = false)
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

	private void UpdateMaterialExpressionValues(StoryCharacterExpressionAsset asset, bool autoClear = false)
	{
		FaceExpression faceExpression = control?.CharacterActor?.FaceExpression;
		if (faceExpression == null)
		{
			return;
		}
		if (autoClear)
		{
			ResetMaterialExpressionParams(faceExpression);
			return;
		}
		if (asset.isChange_pupil_scale)
		{
			faceExpression.SetPupilScale(asset.pupil_scale);
		}
		if (asset.isChange_pupil_rotate)
		{
			faceExpression.SetPupilRotate(asset.pupil_rotate);
		}
		if (asset.isChange_pupil_intensity)
		{
			faceExpression.SetPupilIntensity(asset.pupil_intensity);
		}
		if (asset.isChange_faceMask_intensity)
		{
			faceExpression.SetFaceMaskIntensity(asset.faceMask_intensity);
		}
	}

	private static void ResetMaterialExpressionParams(FaceExpression faceExpression)
	{
		if (!(faceExpression == null))
		{
			faceExpression.SetPupilScale(1f);
			faceExpression.SetPupilRotate(0f);
			faceExpression.SetPupilIntensity(1f);
			faceExpression.SetFaceMaskIntensity(0f);
		}
	}

	private void OnReset()
	{
		if (!m_IsReset)
		{
			m_IsReset = true;
			control?.ReleaseAllBlendShapeBySource(StoryCharacterAnimationControl.BlendShapeSource.Expression, StoryCharacterAnimationControl.EBlendType.None);
			control?.DestroyAllStates(GetAniLayer());
			control?.CharacterActor?.BlinkEye?.ResetEyeWeightLimit();
			control?.CharacterActor?.FaceExpression?.ReleaseAllEmojiTransformBySource(EmojiTransformSource.Expression);
			ResetMaterialExpressionParams(control?.CharacterActor?.FaceExpression);
			if (control?.CharacterActor != null)
			{
				control.CharacterActor.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.Expression);
			}
		}
	}
}
