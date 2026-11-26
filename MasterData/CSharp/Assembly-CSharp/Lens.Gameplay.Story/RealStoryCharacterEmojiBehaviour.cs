using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.Face;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class RealStoryCharacterEmojiBehaviour : PlayableBehaviour
{
	private bool m_IsPlayed;

	private StoryCharacterAnimationControl m_Control;

	public ECharacterCheekEmojiType cheekIndex = ECharacterCheekEmojiType.None;

	public ECharacterEyeEmojiType eyeIndex = ECharacterEyeEmojiType.None;

	public ECharacterMouthEmojiType mouthIndex = ECharacterMouthEmojiType.None;

	public bool isCommon = true;

	public bool isResumeDefault;

	public int pupilIndex = -1;

	public int faceMaskIndex = -1;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		m_IsPlayed = false;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (m_IsPlayed)
		{
			return;
		}
		StoryCharacterAnimationControl storyCharacterAnimationControl = playerData as StoryCharacterAnimationControl;
		if (storyCharacterAnimationControl == null)
		{
			MJLog.LogError("Timeline播放角色贴片表情失败, 没有找到StoryCharacterAnimationControl组件, 请检查Timeline绑定或者该角色是否有StoryCharacterAnimationControl组件.  Timeline路径: {0}", (playable.GetGraph().GetResolver() as PlayableDirector)?.transform.GetTransformFullPath(), ELogModule.Story);
			return;
		}
		m_Control = storyCharacterAnimationControl;
		FaceExpression faceExpression = storyCharacterAnimationControl.CharacterActor?.FaceExpression;
		if (faceExpression != null)
		{
			if (isResumeDefault)
			{
				faceExpression.ResumeDefaultExpression();
				ResetMaterialExpression(faceExpression);
			}
			else
			{
				faceExpression.SetOverrideCheekIndex((int)cheekIndex);
				faceExpression.SetOverrideEyeIndex((int)eyeIndex);
				faceExpression.SetOverrideMouthIndex((int)mouthIndex);
				faceExpression.SetOverrideCommon(isCommon);
				faceExpression.SetPupilIndex(pupilIndex);
				faceExpression.SetFaceMaskEnable(faceMaskIndex >= 0);
			}
			SetOriginalPartsHide(eyeIndex != ECharacterEyeEmojiType.None && !isResumeDefault, 0);
			SetOriginalPartsHide(mouthIndex != ECharacterMouthEmojiType.None && !isResumeDefault, 1);
		}
		else
		{
			MJLog.LogError("Timeline播放角色贴片表情失败, 没有找到FaceExpression组件, 请检查Timeline绑定或者该角色是否有FaceExpression组件. Timeline路径: {0}, Character: {1}", (playable.GetGraph().GetResolver() as PlayableDirector)?.transform.GetTransformFullPath(), storyCharacterAnimationControl.gameObject.name, ELogModule.Story);
		}
		m_IsPlayed = true;
	}

	private static void ResetMaterialExpression(FaceExpression faceExpression)
	{
		faceExpression.SetPupilIndex(-1);
		faceExpression.SetFaceMaskEnable(enableMask: false);
	}

	private void SetOriginalPartsHide(bool isHide, int type)
	{
		if (m_Control == null)
		{
			return;
		}
		if (isHide)
		{
			switch (type)
			{
			case 0:
				m_Control.CharacterActor?.CloseBlinkEye(CharacterActor.EBlinkEyeCloseMask.Emoji);
				m_Control.SetBlendShapeValueWithSource("eyelash_none_l", 100f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.None);
				m_Control.SetBlendShapeValueWithSource("eyelash_none_r", 100f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.None);
				if (!(m_Control.CharacterActor == null) && m_Control.CharacterActor.unitId == 104022)
				{
					m_Control.SetBlendShapeValueWithSource("eyelash_close_l", 100f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.None);
					m_Control.SetBlendShapeValueWithSource("eyelash_close_r", 100f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.None);
				}
				break;
			case 1:
				m_Control.SetBlendShapeValueWithSource("mouth_none", 100f, StoryCharacterAnimationControl.BlendShapeSource.Emoji, autoReset: false, forcedCrossFade: false, StoryCharacterAnimationControl.EBlendType.None);
				break;
			}
		}
		else
		{
			switch (type)
			{
			case 0:
				m_Control.CharacterActor?.OpenBlinkEye(CharacterActor.EBlinkEyeCloseMask.Emoji);
				m_Control.ReleaseBlendShapeSource("eyelash_none_l", StoryCharacterAnimationControl.BlendShapeSource.Emoji, -1f, StoryCharacterAnimationControl.EBlendType.None);
				m_Control.ReleaseBlendShapeSource("eyelash_none_r", StoryCharacterAnimationControl.BlendShapeSource.Emoji, -1f, StoryCharacterAnimationControl.EBlendType.None);
				m_Control.ReleaseBlendShapeSource("eyelash_close_l", StoryCharacterAnimationControl.BlendShapeSource.Emoji, -1f, StoryCharacterAnimationControl.EBlendType.None);
				m_Control.ReleaseBlendShapeSource("eyelash_close_r", StoryCharacterAnimationControl.BlendShapeSource.Emoji, -1f, StoryCharacterAnimationControl.EBlendType.None);
				m_Control.DestroyAllStates(11);
				break;
			case 1:
				m_Control.ReleaseBlendShapeSource("mouth_none", StoryCharacterAnimationControl.BlendShapeSource.Emoji, -1f, StoryCharacterAnimationControl.EBlendType.None);
				m_Control.DestroyAllStates(12);
				break;
			}
		}
	}
}
