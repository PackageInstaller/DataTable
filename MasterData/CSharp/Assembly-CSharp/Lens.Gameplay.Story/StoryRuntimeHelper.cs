using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Cinemachine;
using CriWare.CriTimeline.Mana;
using Gameplay.Modules.BigWorld.Entity.Common.System.Story;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Story.NpcDialog;
using Lens.Gameplay.Story.Identity;
using Lens.Gameplay.Story.ResStream;
using Lens.Gameplay.Tools;
using Lens.Gameplay.Tools.TimelineExtensions;
using Lens.Gameplay.UI;
using MagicaCloth2;
using Protocal.Cs;
using Spine.Unity;
using Spine.Unity.Playables;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryRuntimeHelper
{
	public enum AniType
	{
		Base,
		Part,
		Head,
		Face,
		Mouth
	}

	private struct MouthShapeClipCache(AnimationClip clip, AssetOperation handle)
	{
		public AnimationClip clip = clip;

		public AssetOperation handle = handle;

		public void Release()
		{
			clip = null;
			if (handle.IsValid)
			{
				handle.Dispose();
				handle = default;
			}
		}
	}

	private const string MatchNumMale = "1150";

	private const string MatchNumFemale = "1060";

	public const string MaleConfigID = "112001";

	public const string FeMaleConfigID = "104001";

	public const string IDMale = "199002";

	public const string IDFemale = "199001";

	public const string AudioEventGroupMale = "Group2";

	public const string AudioEventGroupFemale = "Group1";

	public const string GroupTrackNameMale1 = "chara_male";

	public const string GroupTrackNameFemale1 = "chara_female";

	private const string GroupTrackNameMale2 = "199002_active";

	private const string GroupTrackNameFemale2 = "199001_active";

	private const string GroupTrackNameVfx = "vfx";

	private const string GroupTrackNameEffect = "effect";

	private const string PlatformMobileSuffix = "_mobile";

	public const string DefaultNullPath = "NULL";

	public static List<UnityEngine.Object> cachedNewObjs = new List<UnityEngine.Object>();

	private const string MouthPathAnchor = "/Mouth/";

	private static readonly Dictionary<string, MouthShapeClipCache> s_MouthShapeClipCaches = new Dictionary<string, MouthShapeClipCache>();

	private const double _exDiffAudioTime = 0.5;

	public static void Dispose()
	{
		foreach (UnityEngine.Object cachedNewObj in cachedNewObjs)
		{
			if (cachedNewObj != null)
			{
				AssetManager.Instance.DestroyNewAsset(cachedNewObj);
			}
		}
		cachedNewObjs.Clear();
	}

	public static void InitStoryCharacterAnimationControlClips(CharacterActor characterActor)
	{
		if (!Application.isPlaying || characterActor == null || !characterActor.isMainPlayer)
		{
			return;
		}
		BiologyAvatar biologyAvatar = AzurWorld.StoryMgr.controller.mainPlayerGo?.GetComponentInChildren<BiologyAvatar>();
		if (biologyAvatar == null)
		{
			return;
		}
		StoryCharacterAnimationControl orAddComponent = characterActor.gameObject.GetOrAddComponent<StoryCharacterAnimationControl>();
		if (orAddComponent == null)
		{
			return;
		}
		bool isMale = AzurWorld.StoryMgr.IsMale;
		string aniNameRaw = "Idle";
		List<AnimationClip> list = new List<AnimationClip>();
		AnimationClip aniClip = GetAniClip(isMale, "1", "Idle", AniType.Base);
		if (aniClip != null)
		{
			list.Add(aniClip);
		}
		foreach (string key in biologyAvatar.part.avatarPartMap.Keys)
		{
			aniClip = GetAniClip(isMale, key, aniNameRaw, AniType.Part);
			if (aniClip != null)
			{
				list.Add(aniClip);
			}
		}
		orAddComponent.DefaultClips.Clear();
		orAddComponent.DefaultClips.AddRange(list);
	}

	public static void ChangeAvatarLod(StoryAvatar storyAvatar, PartAsset.LodLv lodLv)
	{
		CharacterActor characterActor = storyAvatar?.characterActor;
		if (!(characterActor == null) && !(characterActor.avatar?.biologyAvatar == null))
		{
			characterActor.ChangeBiologyAvatarLod(lodLv);
		}
	}

	public static void TryUpdateMagicaCloth(IMagicaCloth magicCloth, CharacterActor.MagicaClothData magicaClothData = null)
	{
		if (magicaClothData != null && magicaClothData.enabled)
		{
			CharacterActor.EMagicaClothItem[] items = magicaClothData.items;
			if (items != null && items.Length != 0)
			{
				magicCloth.gameObject.SetActive(value: true);
				magicCloth.enabled = true;
				CharacterActor.EMagicaClothItem[] items2 = magicaClothData.items;
				foreach (CharacterActor.EMagicaClothItem eMagicaClothItem in items2)
				{
					if (eMagicaClothItem.clothType == CharacterActor.EMagicaClothType.Hair && magicCloth.name.Contains("_hair"))
					{
						magicCloth.SetBlendWeight(eMagicaClothItem.weight);
						break;
					}
				}
				return;
			}
		}
		magicCloth.gameObject.SetActive(value: false);
		magicCloth.enabled = false;
	}

	public static bool CheckIsMainPlayer(Transform transform)
	{
		if (!(transform.name == "pre_1_15_199002"))
		{
			return transform.name == "pre_1_06_199001";
		}
		return true;
	}

	public static TDStoryText GetText(int id)
	{
		return TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetData(id);
	}

	public static string GetRealHeroId(string heroId, out bool changed)
	{
		changed = false;
		if (Application.isPlaying)
		{
			bool isMale = AzurWorld.StoryMgr.IsMale;
			if (heroId == "199002" && !isMale)
			{
				changed = true;
				return "199001";
			}
			if ((heroId == "199001") & isMale)
			{
				changed = true;
				return "199002";
			}
		}
		return heroId;
	}

	public static string GetRealHeroDialogContent(TDStoryText textData)
	{
		if (textData == null || textData.dialog_Detail == null)
		{
			return string.Empty;
		}
		return GetContentByPlayerSex(textData.dialog_Detail.value.Replace("\\n", "\n")).Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
	}

	public static string GetRealDialogContent(string dialogDetail, string speakerName)
	{
		if (string.IsNullOrEmpty(dialogDetail))
		{
			return string.Empty;
		}
		return GetContentByPlayerSex(dialogDetail.Replace("\\n", "\n")).Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
	}

	public static string GetRealSpeakerName(string speakerName)
	{
		if (string.IsNullOrEmpty(speakerName))
		{
			return string.Empty;
		}
		return speakerName.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
	}

	public static string GetRealHeroPath(string heroPath, bool isMale, out bool changed)
	{
		changed = false;
		if (string.IsNullOrEmpty(heroPath))
		{
			return heroPath;
		}
		string text = "_199002";
		string text2 = "_199001";
		int num = heroPath.LastIndexOf(".");
		if (num != -1)
		{
			string text3 = heroPath.Substring(num);
			text += text3;
			text2 += text3;
		}
		if (heroPath.EndsWith(text) && !isMale)
		{
			changed = true;
			return heroPath.Replace(text, text2);
		}
		if (heroPath.EndsWith(text2) & isMale)
		{
			changed = true;
			return heroPath.Replace(text2, text);
		}
		return heroPath;
	}

	public static string GetContentByPlayerSex(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return content;
		}
		int num = content.IndexOf("|");
		if (num != -1)
		{
			if (!Application.isPlaying || AzurWorld.StoryMgr.IsMale)
			{
				return content.Substring(0, num);
			}
			return content.Substring(num + 1);
		}
		return content;
	}

	public static string GetAudioEventMarkerPath(string akEventName)
	{
		if (string.IsNullOrEmpty(akEventName))
		{
			return "";
		}
		string text = akEventName;
		if (text.StartsWith("Play_"))
		{
			text = text.Substring("Play_".Length);
		}
		bool flag = !Application.isPlaying || AzurWorld.StoryMgr.IsMale;
		string text2 = "_199002";
		string text3 = "_199001";
		if (flag && text.EndsWith(text3))
		{
			text = text.Replace(text3, text2);
		}
		else if (!flag && text.EndsWith(text2))
		{
			text = text.Replace(text2, text3);
		}
		return $"Config/StoryAudioEventMarkerConfig/txt_{text}.json";
	}

	public static string GetVoiceEventIdBySex(bool isMale, string voiceEventId)
	{
		if (string.IsNullOrEmpty(voiceEventId))
		{
			return voiceEventId;
		}
		string text = "_199002";
		string text2 = "_199001";
		if (!isMale && voiceEventId.EndsWith(text))
		{
			return voiceEventId.Replace(text, text2);
		}
		if (isMale && voiceEventId.EndsWith(text2))
		{
			return voiceEventId.Replace(text2, text);
		}
		if (!isMale && voiceEventId.EndsWith("_Group2"))
		{
			return voiceEventId.Replace("_Group2", "_Group1");
		}
		if (isMale && voiceEventId.EndsWith("_Group1"))
		{
			return voiceEventId.Replace("_Group1", "_Group2");
		}
		return voiceEventId;
	}

	public static List<StoryBranchOption> GetStoryBranchOptions(TDStoryText textData, List<int> nextIDList, List<DialogOptionData> options = null, HashSet<int> selectedOptionIndices = null)
	{
		List<StoryBranchOption> branchOption = textData.GetBranchOption(nextIDList);
		if (options != null)
		{
			foreach (StoryBranchOption item in branchOption)
			{
				if (item.optionIndex < options.Count && options.get_Item(item.optionIndex) != null)
				{
					item.IconType = options.get_Item(item.optionIndex).IconType;
				}
			}
		}
		FilterBranchOptionsByCallParam(branchOption);
		FilterBranchOptionsByBranchType(branchOption, options, selectedOptionIndices);
		ProcessBranchOptionContent(branchOption, textData);
		return branchOption;
	}

	private static void FilterBranchOptionsByCallParam(List<StoryBranchOption> branchOptions)
	{
		StoryCallPlayParam storyCallPlayParam = AzurWorld.StoryMgr.controller?.playParam?.param;
		if (storyCallPlayParam == null || storyCallPlayParam.customMode == StoryCallPlayParam.ECustomDisplayMode.None || storyCallPlayParam.customDisplayFragmentOptionDic == null)
		{
			return;
		}
		StoryFragment storyFragment = AzurWorld.StoryMgr.Section?.CurrentFragment;
		if (!storyFragment || !storyCallPlayParam.customDisplayFragmentOptionDic.TryGetValue(storyFragment.id, out var value))
		{
			return;
		}
		for (int num = branchOptions.Count - 1; num >= 0; num--)
		{
			if (storyCallPlayParam.customMode == StoryCallPlayParam.ECustomDisplayMode.WhiteList)
			{
				if (!value.Contains(branchOptions.get_Item(num).optionIndex))
				{
					branchOptions.RemoveAt(num);
				}
			}
			else if (storyCallPlayParam.customMode == StoryCallPlayParam.ECustomDisplayMode.BlackList && value.Contains(branchOptions.get_Item(num).optionIndex))
			{
				branchOptions.RemoveAt(num);
			}
		}
	}

	private static void FilterBranchOptionsByBranchType(List<StoryBranchOption> branchOptions, List<DialogOptionData> options, HashSet<int> selectedOptionIndices)
	{
		if (options == null || selectedOptionIndices == null || selectedOptionIndices.Count == 0)
		{
			return;
		}
		for (int num = branchOptions.Count - 1; num >= 0; num--)
		{
			StoryBranchOption storyBranchOption = branchOptions.get_Item(num);
			if (selectedOptionIndices.Contains(storyBranchOption.optionIndex))
			{
				switch ((storyBranchOption.optionIndex < options.Count && options.get_Item(storyBranchOption.optionIndex) != null) ? options.get_Item(storyBranchOption.optionIndex).BranchType : EStoryBranchType.Default)
				{
				case EStoryBranchType.Hidden:
					branchOptions.RemoveAt(num);
					break;
				case EStoryBranchType.GreyOut:
					storyBranchOption.isGreyed = true;
					break;
				}
			}
		}
	}

	private static void ProcessBranchOptionContent(List<StoryBranchOption> branchOptions, TDStoryText textData)
	{
		foreach (StoryBranchOption branchOption in branchOptions)
		{
			branchOption.content = GetContentByPlayerSex(branchOption.content);
			if (branchOption.content.Contains("{playerName}"))
			{
				branchOption.content = branchOption.content.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
			}
		}
	}

	public static AnimationClip GetAniClip(bool isMale, string groupName, string aniNameRaw, AniType aniType, string lang = "")
	{
		string matchNum = (isMale ? "1150" : "1060");
		string text = aniNameRaw;
		int num = aniNameRaw.IndexOf("@");
		if (num != -1)
		{
			string text2 = aniNameRaw.Substring(0, num);
			text = aniNameRaw.Substring(num + 1);
			string text3 = text2.Split("_")[^1];
			if (int.TryParse(text3, out var _))
			{
				switch (text3)
				{
				case "1150":
				case "1060":
					matchNum = (isMale ? "1150" : "1060");
					break;
				case "199002":
				case "199001":
					matchNum = (isMale ? "199002" : "199001");
					break;
				}
			}
		}
		AnimationClip animationClip = null;
		switch (aniType)
		{
		case AniType.Base:
			return StoryAnimManager.instance?.GetAniClip("Base", matchNum, text, lang);
		case AniType.Head:
		{
			string text5 = (isMale ? "15_" : "06_");
			if (text.StartsWith("15_"))
			{
				text = text.Substring(3);
			}
			if (text.StartsWith("06_"))
			{
				text = text.Substring(3);
			}
			text = text5 + text;
			return StoryAnimManager.instance?.GetAniClip("Head", matchNum, text);
		}
		case AniType.Face:
		{
			string text4 = (isMale ? "15_" : "06_");
			if (text.StartsWith("15_"))
			{
				text = text.Substring(3);
			}
			if (text.StartsWith("06_"))
			{
				text = text.Substring(3);
			}
			text = text4 + text;
			return StoryAnimManager.instance?.GetAniClip("Face", matchNum, text);
		}
		case AniType.Mouth:
			return StoryAnimManager.instance?.GetAniClip(groupName, matchNum, text, lang);
		default:
			return StoryAnimManager.instance?.GetAniClip(groupName, matchNum, text, lang);
		}
	}

	public static string GetAniClipPath(bool isMale, string groupName, string aniNameRaw, AniType aniType, string lang = "")
	{
		string matchNum = (isMale ? "1150" : "1060");
		string text = aniNameRaw;
		int num = aniNameRaw.IndexOf("@");
		if (num != -1)
		{
			string text2 = aniNameRaw.Substring(0, num);
			text = aniNameRaw.Substring(num + 1);
			string text3 = text2.Split("_")[^1];
			if (int.TryParse(text3, out var _))
			{
				switch (text3)
				{
				case "1150":
				case "1060":
					matchNum = (isMale ? "1150" : "1060");
					break;
				case "199002":
				case "199001":
					matchNum = (isMale ? "199002" : "199001");
					break;
				}
			}
		}
		string text4 = "";
		switch (aniType)
		{
		case AniType.Base:
			return StoryAnimManager.instance?.GetAniClipPath("Base", matchNum, text, lang);
		case AniType.Face:
		{
			string text5 = (isMale ? "15_" : "06_");
			if (text.StartsWith("15_"))
			{
				text = text.Substring(3);
			}
			if (text.StartsWith("06_"))
			{
				text = text.Substring(3);
			}
			text = text5 + text;
			return StoryAnimManager.instance?.GetAniClipPath("Face", matchNum, text);
		}
		case AniType.Mouth:
			return StoryAnimManager.instance?.GetAniClipPath(groupName, matchNum, text, lang);
		default:
			return StoryAnimManager.instance?.GetAniClipPath(groupName, matchNum, text, lang);
		}
	}

	public static void CloneTimelineAssetAndInitTracks(PlayableDirector director, bool isMale)
	{
		TimelineUtility.CloneAndReBindTimelineAsset(director, new Type[13]
		{
			typeof(StoryCharacterAnimationTrack),
			typeof(StoryCharacterExpressionTrack),
			typeof(StoryCharacterMouthShapeTrack),
			typeof(AvatarAnimationTrack),
			typeof(AkTimelineEventTrack),
			typeof(CriManaTrack),
			typeof(AttachEffectTrack),
			typeof(CinemachineTrack),
			typeof(ActivationTrack),
			typeof(ControlTrack),
			typeof(SpineAnimationStateGraphicTrack),
			typeof(StoryAnimancerTrack),
			typeof(IStoryStretchableTrack)
		}, cachedNewObjs);
		TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			InitMainPlayer_TrackAsset(outputTrack, director, isMale);
		}
	}

	public static void AutoMuteMaleFemaleTrack(TrackAsset track, bool isMale)
	{
		if (!(track.parent is GroupTrack { name: var name } groupTrack))
		{
			return;
		}
		bool flag = false;
		if (isMale)
		{
			if (name.Contains("chara_female") || name.Contains("199001_active"))
			{
				if (!groupTrack.muted)
				{
					groupTrack.muted = true;
				}
				flag = true;
			}
			if (name.Contains("chara_male") || name.Contains("199002_active"))
			{
				if (groupTrack.muted)
				{
					groupTrack.muted = false;
				}
				flag = true;
			}
		}
		else
		{
			if (name.Contains("chara_male") || name.Contains("199002_active"))
			{
				if (!groupTrack.muted)
				{
					groupTrack.muted = true;
				}
				flag = true;
			}
			if (name.Contains("chara_female") || name.Contains("199001_active"))
			{
				if (groupTrack.muted)
				{
					groupTrack.muted = false;
				}
				flag = true;
			}
		}
		if (flag && track.muted != groupTrack.muted)
		{
			track.muted = groupTrack.muted;
		}
	}

	public static void InitMainPlayerAnimationTrack(TrackAsset track, PlayableDirector director, bool isMale)
	{
		if (track is StoryCharacterAnimationTrack track2)
		{
			InitMainPlayer_StoryCharacterAnimationTrack(track2, director, isMale);
		}
		else if (track is StoryMouthAvatarTrack track3)
		{
			InitMainPlayer_StoryMouthAvatarTrack(track3, director, isMale);
		}
		else if (track is AvatarAnimationTrack track4)
		{
			InitMainPlayer_AvatarAnimationTrack(track4, director, isMale);
		}
		else
		{
			if (track is StoryCharacterExpressionTrack storyCharacterExpressionTrack)
			{
				if (storyCharacterExpressionTrack.customTag == "Head" || storyCharacterExpressionTrack.customTag == "Face")
				{
					return;
				}
				{
					foreach (TimelineClip clip in track.GetClips())
					{
						if (clip == null || clip.asset == null)
						{
							continue;
						}
						StoryCharacterExpressionClip storyCharacterExpressionClip = clip.asset as StoryCharacterExpressionClip;
						if (!(storyCharacterExpressionClip == null) && !(storyCharacterExpressionClip.config.clip == null))
						{
							AnimationClip aniClip = GetAniClip(isMale, "1", storyCharacterExpressionClip.config.clip.name, AniType.Face);
							if (aniClip != null)
							{
								storyCharacterExpressionClip.config.clip = aniClip;
							}
						}
					}
					return;
				}
			}
			if (!(track is StoryCharacterMouthShapeTrack))
			{
				return;
			}
			foreach (TimelineClip clip2 in track.GetClips())
			{
				if (clip2 == null || clip2.asset == null)
				{
					continue;
				}
				StoryCharacterMouthShapeClip storyCharacterMouthShapeClip = clip2.asset as StoryCharacterMouthShapeClip;
				if (storyCharacterMouthShapeClip == null || storyCharacterMouthShapeClip.config.clip == null)
				{
					continue;
				}
				AnimationClip aniClip2 = GetAniClip(isMale, "Mouth", storyCharacterMouthShapeClip.config.clip.name, AniType.Mouth, Lens.Framework.Core.Define.audio_language);
				if (aniClip2 != null)
				{
					storyCharacterMouthShapeClip.config.clip = aniClip2;
					if (aniClip2.length > 0f)
					{
						clip2.duration = aniClip2.length;
					}
				}
			}
		}
	}

	private static void InitMainPlayer_StoryCharacterAnimationTrack(StoryCharacterAnimationTrack track, PlayableDirector director, bool isMale)
	{
		BiologyAvatar biologyAvatar = null;
		StoryCharacterAnimationControl storyCharacterAnimationControl = director.GetGenericBinding(track) as StoryCharacterAnimationControl;
		if (storyCharacterAnimationControl != null && storyCharacterAnimationControl.PlayableAnimancer != null)
		{
			biologyAvatar = storyCharacterAnimationControl.PlayableAnimancer.GetComponent<BiologyAvatar>();
		}
		if (biologyAvatar == null || biologyAvatar.part.avatarPartMap.Count == 0)
		{
			return;
		}
		foreach (TimelineClip clip in track.GetClips())
		{
			StoryCharacterAnimationClip storyCharacterAnimationClip = clip.asset as StoryCharacterAnimationClip;
			if (storyCharacterAnimationClip.config.clips.Count == 0 || storyCharacterAnimationClip.config.clips.get_Item(0) == null)
			{
				continue;
			}
			List<AnimationClip> list = new List<AnimationClip>();
			string name = storyCharacterAnimationClip.config.clips.get_Item(0).name;
			AnimationClip aniClip = GetAniClip(isMale, biologyAvatar.raceType, name, AniType.Base);
			if (aniClip != null)
			{
				list.Add(aniClip);
			}
			else
			{
				list.Add(storyCharacterAnimationClip.config.clips.get_Item(0));
			}
			foreach (string key in biologyAvatar.part.avatarPartMap.Keys)
			{
				aniClip = GetAniClip(isMale, key, name, AniType.Part);
				if (aniClip != null)
				{
					list.Add(aniClip);
				}
			}
			if (list.Count > 0)
			{
				storyCharacterAnimationClip.config.clips = list;
			}
		}
	}

	private static void InitMainPlayer_StoryMouthAvatarTrack(StoryMouthAvatarTrack track, PlayableDirector director, bool isMale)
	{
		foreach (TimelineClip clip in track.GetClips())
		{
			if (clip == null)
			{
				continue;
			}
			StoryMouthAvatarClip storyMouthAvatarClip = clip.asset as StoryMouthAvatarClip;
			if (!(storyMouthAvatarClip == null) && storyMouthAvatarClip.clips != null && storyMouthAvatarClip.clips.Length != 0 && !(storyMouthAvatarClip.clips[0] == null))
			{
				string name = storyMouthAvatarClip.clips[0].name;
				AnimationClip aniClip = GetAniClip(isMale, "Mouth", name, AniType.Mouth, Lens.Framework.Core.Define.audio_language);
				if (aniClip != null)
				{
					storyMouthAvatarClip.clips = new AnimationClip[1] { aniClip };
				}
			}
		}
	}

	private static void InitMainPlayer_AvatarAnimationTrack(AvatarAnimationTrack track, PlayableDirector director, bool isMale)
	{
		BiologyAvatar biologyAvatar = null;
		Animator animator = director.GetGenericBinding(track) as Animator;
		if (animator != null)
		{
			biologyAvatar = animator.GetComponent<BiologyAvatar>();
		}
		if (biologyAvatar == null || biologyAvatar.part.avatarPartMap.Count == 0)
		{
			return;
		}
		foreach (TimelineClip clip in track.GetClips())
		{
			AvatarAnimPlayable avatarAnimPlayable = clip.asset as AvatarAnimPlayable;
			string text = "";
			if (avatarAnimPlayable.clips != null && avatarAnimPlayable.clips.Length != 0 && avatarAnimPlayable.clips[0] != null)
			{
				text = avatarAnimPlayable.clips[0].name;
			}
			if (text == "")
			{
				if (string.IsNullOrEmpty(avatarAnimPlayable.selectBodyClipName))
				{
					continue;
				}
				string[] array = avatarAnimPlayable.selectBodyClipName.Split("@");
				if (array.Length < 2)
				{
					continue;
				}
				int num = array[0].IndexOf("_");
				array[0].Substring(num + 1);
				text = array[1];
			}
			List<AnimationClip> list = new List<AnimationClip>();
			AnimationClip aniClip = GetAniClip(isMale, biologyAvatar.raceType, text, AniType.Base);
			if (aniClip != null)
			{
				list.Add(aniClip);
			}
			else if (avatarAnimPlayable.clips != null && avatarAnimPlayable.clips.Length != 0 && avatarAnimPlayable.clips[0] != null)
			{
				list.Add(avatarAnimPlayable.clips[0]);
			}
			aniClip = GetAniClip(isMale, biologyAvatar.raceType, text, AniType.Face);
			if (aniClip != null)
			{
				list.Add(aniClip);
			}
			foreach (string key in biologyAvatar.part.avatarPartMap.Keys)
			{
				aniClip = GetAniClip(isMale, key, text, AniType.Part);
				if (aniClip != null)
				{
					list.Add(aniClip);
				}
			}
			if (list.Count > 0)
			{
				avatarAnimPlayable.clips = list.ToArray();
			}
		}
	}

	public static void ReplaceMainPlayerTrackAsset(TrackAsset track, PlayableDirector director, bool isMale)
	{
		InitMainPlayer_TrackAsset(track, director, isMale);
	}

	private static void InitMainPlayer_TrackAsset(TrackAsset track, PlayableDirector director, bool isMale)
	{
		if (track is AkTimelineEventTrack)
		{
			if (track.muted)
			{
				return;
			}
			string text = "";
			if (Application.isPlaying)
			{
				text = I18NManager.CurAudioLanguage.ToString().ToLower();
			}
			if (text.Equals(I18NConst.ELanguage.Cht.ToString()))
			{
				text = I18NConst.ELanguage.Chs.ToString();
			}
			{
				foreach (TimelineClip clip in track.GetClips())
				{
					if (clip == null || !clip.asset)
					{
						continue;
					}
					AkTimelineEventPlayable akTimelineEventPlayable = clip.asset as AkTimelineEventPlayable;
					if (!akTimelineEventPlayable || akTimelineEventPlayable?.akEvent == null)
					{
						continue;
					}
					string voiceEventIdBySex = GetVoiceEventIdBySex(isMale, akTimelineEventPlayable.akEvent.eventName);
					akTimelineEventPlayable.akEvent.eventName = voiceEventIdBySex;
					int eventInfoIndex = AudioManager.GetEventInfoIndex(voiceEventIdBySex);
					if (eventInfoIndex != -1)
					{
						ref readonly EventInfoRuntime eventInfo = ref AudioManager.GetEventInfo(eventInfoIndex);
						float num = 0f;
						if (SoundBankRuntimeUtil.EnumTryParseWwiseLanguage(text, out var lang))
						{
							num = eventInfo.GetDurationMaxByType(lang);
						}
						clip.displayName = voiceEventIdBySex;
						if (num > 0f && akTimelineEventPlayable.UseWwiseEventDuration)
						{
							clip.duration = num;
						}
					}
				}
				return;
			}
		}
		if (track is CriManaTrack)
		{
			foreach (TimelineClip clip2 in track.GetClips())
			{
				if (clip2 != null && (bool)clip2.asset)
				{
					CriManaClip criManaClip = clip2.asset as CriManaClip;
					if ((bool)criManaClip && !string.IsNullOrEmpty(criManaClip.m_moviePath))
					{
						string realHeroPath = GetRealHeroPath(criManaClip.m_moviePath, isMale, out var changed);
						if (changed)
						{
							criManaClip.m_moviePath = realHeroPath;
						}
					}
				}
			}
			return;
		}
		if (track is ControlTrack)
		{
			if (director == null)
			{
				return;
			}
			{
				foreach (TimelineClip clip3 in track.GetClips())
				{
					if (clip3 == null || !clip3.asset)
					{
						continue;
					}
					ControlPlayableAsset controlPlayableAsset = clip3.asset as ControlPlayableAsset;
					if (!controlPlayableAsset)
					{
						continue;
					}
					PlayableDirector playableDirector = controlPlayableAsset.sourceGameObject.Resolve(director)?.GetComponent<PlayableDirector>();
					if (playableDirector == null || playableDirector.playableAsset == null)
					{
						continue;
					}
					foreach (TrackAsset outputTrack in (playableDirector.playableAsset as TimelineAsset).GetOutputTracks())
					{
						InitMainPlayer_TrackAsset(outputTrack, playableDirector, isMale);
					}
				}
				return;
			}
		}
		if (track is SpineAnimationStateGraphicTrack)
		{
			if (director == null)
			{
				return;
			}
			SkeletonGraphic skeletonGraphic = director.GetGenericBinding(track) as SkeletonGraphic;
			if (skeletonGraphic == null)
			{
				return;
			}
			SkeletonDataAsset skeletonDataAsset = skeletonGraphic.SkeletonDataAsset;
			if (skeletonDataAsset == null)
			{
				return;
			}
			string name = skeletonDataAsset.name;
			bool flag = name.Contains("199001");
			bool flag2 = name.Contains("199002");
			if (!(flag | flag2) || flag2 == isMale)
			{
				return;
			}
			string matchNum = (isMale ? "199002" : "199001");
			{
				foreach (TimelineClip clip4 in track.GetClips())
				{
					if (!(clip4?.asset is SpineAnimationStateClip { template: var template } spineAnimationStateClip))
					{
						continue;
					}
					AnimationReferenceAsset animationReferenceAsset = template?.animationReference;
					if (!(animationReferenceAsset == null))
					{
						string name2 = animationReferenceAsset.name;
						AnimationReferenceAsset spineAnimationReference = Story2DAnimManager.instance.GetSpineAnimationReference(matchNum, name2);
						if (spineAnimationReference != null)
						{
							spineAnimationStateClip.template.animationReference = spineAnimationReference;
						}
					}
				}
				return;
			}
		}
		if (!(track is StoryAnimancerTrack) || director == null)
		{
			return;
		}
		StoryAnimancerControl storyAnimancerControl = director.GetGenericBinding(track) as StoryAnimancerControl;
		if (storyAnimancerControl == null || storyAnimancerControl.animancer == null || storyAnimancerControl.animancer.Animator == null)
		{
			return;
		}
		string name3 = storyAnimancerControl.animancer.Animator.name;
		bool flag3 = name3.Contains("199001");
		bool flag4 = name3.Contains("199002");
		if (!(flag3 | flag4) || flag4 == isMale)
		{
			return;
		}
		string matchNum2 = (isMale ? "199002" : "199001");
		foreach (TimelineClip clip5 in track.GetClips())
		{
			if (clip5?.asset is StoryAnimancerClip { config: var config } storyAnimancerClip && !(config?.clip == null))
			{
				AnimationClip live2DAnimationClip = Story2DAnimManager.instance.GetLive2DAnimationClip(matchNum2, storyAnimancerClip.config.clip.name);
				if (live2DAnimationClip != null)
				{
					storyAnimancerClip.config.clip = live2DAnimationClip;
				}
			}
		}
	}

	private static bool IsSamePrefab(string originalName, string newName)
	{
		if (originalName.MEndsWith("199002") || originalName.MEndsWith("199001"))
		{
			if (!newName.MEndsWith("199002"))
			{
				return newName.MEndsWith("199001");
			}
			return true;
		}
		return newName.MStartsWith(originalName);
	}

	public static T GetAsset<T>(string assetPath, out AssetOperation assetOperation) where T : UnityEngine.Object
	{
		assetOperation = default;
		T result = null;
		if (AssetManager.Instance.HasAsset(assetPath))
		{
			assetOperation = AssetManager.Instance.LoadAssetSync<T>(assetPath, EAssetOperationModule.Story);
			if (assetOperation.Success)
			{
				return assetOperation.GetAsset<T>();
			}
			assetOperation.Dispose();
			assetOperation = default;
			StoryLog.LogWarning("assetHandle.AssetObject is null, " + assetPath);
		}
		return result;
	}

	public static void SetFullScreen(RectTransform rect)
	{
		if (!(rect == null))
		{
			rect.anchorMin = Vector2.zero;
			rect.anchorMax = Vector2.one;
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
			rect.anchoredPosition = Vector2.zero;
			rect.sizeDelta = Vector2.zero;
		}
	}

	public static CinemachineBrain GetMainCinemachineBrain()
	{
		Camera camera = Camera.main ?? AzurWorld.StoryMgr?.StoryCamera;
		if (!(camera != null))
		{
			return null;
		}
		return camera.gameObject.GetOrAddComponent<CinemachineBrain>();
	}

	public static double GetTimelineTime(TimelineAsset timeline)
	{
		if (timeline == null)
		{
			return 0.0;
		}
		if (timeline.durationMode == TimelineAsset.DurationMode.FixedLength)
		{
			return timeline.duration;
		}
		double num = 0.0;
		foreach (TrackAsset outputTrack in timeline.GetOutputTracks())
		{
			if (!outputTrack.muted && !(outputTrack is AkTimelineEventTrack))
			{
				num = Math.Max(num, outputTrack.end);
			}
		}
		return num;
	}

	private static bool IsTrackUnderGroup(TrackAsset track, string groupName)
	{
		TrackAsset trackAsset = track.parent as TrackAsset;
		while (trackAsset != null)
		{
			if (trackAsset.name == groupName)
			{
				return true;
			}
			trackAsset = trackAsset.parent as TrackAsset;
		}
		return false;
	}

	public static void SetFragControlTime(StoryFragment frag, TimelineClip controlFragClip)
	{
		if (!(frag == null) && controlFragClip != null)
		{
			double num = controlFragClip.start;
			double end = controlFragClip.end;
			StoryFragment controlLastFrag = frag.controlLastFrag;
			if (controlLastFrag != null && controlLastFrag.controlEndTime > num && controlLastFrag.controlEndTime - num < 0.0001)
			{
				num = (controlFragClip.start = controlLastFrag.controlEndTime);
			}
			frag.SetControlTime(num, end);
		}
	}

	public static void CloneAudioClipsToFragment(StoryFragment frag, List<Tuple<double, TimelineClip>> clipInfos, bool isMale, bool hasControlAudioTrack)
	{
		if ((!hasControlAudioTrack && (clipInfos == null || clipInfos.Count == 0)) || frag == null || frag.director == null || frag.director.playableAsset == null)
		{
			return;
		}
		TimelineAsset timelineAsset = frag.director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		GroupTrack groupTrack = null;
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			if (rootTrack is GroupTrack groupTrack2 && rootTrack.name == "Audio Group")
			{
				groupTrack = groupTrack2;
			}
		}
		if (groupTrack != null)
		{
			groupTrack.muted = false;
			List<TrackAsset> list = new List<TrackAsset>();
			TimelineUtility.GetAllSubTracks(groupTrack, list);
			foreach (TrackAsset item3 in list)
			{
				item3.muted = true;
			}
			list.Clear();
		}
		if (clipInfos == null || clipInfos.Count == 0)
		{
			return;
		}
		if (groupTrack == null)
		{
			groupTrack = timelineAsset.CreateTrack<GroupTrack>("Audio Group");
		}
		Dictionary<string, TrackAsset> dictionary = new Dictionary<string, TrackAsset>();
		foreach (Tuple<double, TimelineClip> clipInfo in clipInfos)
		{
			double item = clipInfo.Item1;
			TimelineClip item2 = clipInfo.Item2;
			string name = item2.GetParentTrack().name;
			if (!dictionary.TryGetValue(name, out var value))
			{
				value = timelineAsset.CreateTrack(item2.GetParentTrack().GetType(), groupTrack, name);
				dictionary.Add(name, value);
			}
			TimelineClip timelineClip = value.CreateDefaultClip();
			timelineClip.displayName = item2.displayName;
			timelineClip.start = item2.start - item;
			timelineClip.duration = item2.duration;
			timelineClip.asset = AssetManager.Instance.Instantiate("StoryRuntimeHelper CloneAC", item2.asset);
			timelineClip.asset.name = item2.asset.name;
			cachedNewObjs.Add(timelineClip.asset);
			InitMainPlayer_TrackAsset(value, frag.director, isMale);
		}
		dictionary.Clear();
	}

	public static void AddAudioSubtitleClip(StoryFragment frag, List<StoryAudioSubtitleClipInfo> clipInfos)
	{
		if (clipInfos == null || clipInfos.Count <= 0 || frag == null || frag.director == null || frag.director.playableAsset == null)
		{
			return;
		}
		TimelineAsset timelineAsset = frag.director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		double duration = timelineAsset.duration;
		StorySubtitle2Track storySubtitle2Track = timelineAsset.CreateTrack<StorySubtitle2Track>();
		if (storySubtitle2Track == null)
		{
			MJLog.LogError("添加音频字幕 出现错误 track is null", ELogModule.Story);
			return;
		}
		TimelineClip timelineClip = storySubtitle2Track.CreateDefaultClip();
		if (timelineClip == null)
		{
			MJLog.LogError("添加音频字幕 出现错误 clip is null", ELogModule.Story);
			return;
		}
		frag.director.SetGenericBinding(storySubtitle2Track, frag);
		timelineClip.start = 0.0;
		timelineClip.duration = duration;
		StorySubtitle2Clip storySubtitle2Clip = timelineClip.asset as StorySubtitle2Clip;
		if (storySubtitle2Clip == null)
		{
			MJLog.LogError("添加音频字幕 出现错误 clipAsset is null", ELogModule.Story);
			return;
		}
		if (storySubtitle2Clip.config == null)
		{
			storySubtitle2Clip.config = new StorySubtitle2Config();
		}
		List<SubtitleData> list = new List<SubtitleData>();
		for (int i = 0; i < clipInfos.Count; i++)
		{
			StoryAudioSubtitleClipInfo storyAudioSubtitleClipInfo = clipInfos.get_Item(i);
			if (!(storyAudioSubtitleClipInfo.startTime > duration))
			{
				SubtitleData subtitleData = new SubtitleData();
				list.Add(subtitleData);
				subtitleData.id = storyAudioSubtitleClipInfo.id;
				subtitleData.startTime = storyAudioSubtitleClipInfo.startTime;
				subtitleData.endTime = storyAudioSubtitleClipInfo.startTime + storyAudioSubtitleClipInfo.duration;
			}
		}
		list.Sort((SubtitleData l, SubtitleData r) => (l.startTime != r.startTime) ? ((l.startTime > r.startTime) ? 1 : (-1)) : 0);
		storySubtitle2Clip.config.datas = list.ToArray();
	}

	public static bool TryToInt(long value, out int result)
	{
		if (value >= int.MinValue && value <= int.MaxValue)
		{
			result = (int)value;
			return true;
		}
		result = 0;
		return false;
	}

	public static void AutoMutePlatformGroups(TimelineAsset timeline)
	{
		if (timeline == null)
		{
			return;
		}
		GroupTrack groupTrack = null;
		GroupTrack groupTrack2 = null;
		foreach (TrackAsset rootTrack in timeline.GetRootTracks())
		{
			if (rootTrack is GroupTrack groupTrack3 && IsPlatformVfxGroup(groupTrack3.name, out var isMobileGroup))
			{
				if (isMobileGroup)
				{
					groupTrack2 = groupTrack3;
				}
				else
				{
					groupTrack = groupTrack3;
				}
			}
		}
		if (!(groupTrack == null) && !(groupTrack2 == null))
		{
			bool isMobilePlatform = AppConfigManager.IsMobilePlatform;
			GroupTrack groupTrack4 = (isMobilePlatform ? groupTrack : groupTrack2);
			GroupTrack groupTrack5 = (isMobilePlatform ? groupTrack2 : groupTrack);
			if (!groupTrack4.muted)
			{
				groupTrack4.muted = true;
			}
			if (groupTrack5.muted)
			{
				groupTrack5.muted = false;
			}
		}
	}

	private static bool IsPlatformVfxGroup(string groupName, out bool isMobileGroup)
	{
		isMobileGroup = groupName.MEndsWith("_mobile", ignoreCase: true);
		string text = (isMobileGroup ? groupName.Substring(0, groupName.Length - "_mobile".Length) : groupName);
		if (!text.Equals("vfx", StringComparison.OrdinalIgnoreCase))
		{
			return text.Equals("effect", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static void SwitchMainControllerToIdle()
	{
		if (EntityManager.ControllingEntity == null)
		{
			return;
		}
		if (EntityManager.ControllingEntity.entity is MountEntity mountEntity)
		{
			if (mountEntity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstFly)
			{
				EntityManager.ControllingEntity?.entity.state.ForceChangeState(EFsmStateType.FlyIdle);
				EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.Play("FlyIdle");
				((AliveEntity)(EntityManager.ControllingHeroEntity?.entity))?.Play("FlyIdle");
			}
			else if (mountEntity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstHookfly)
			{
				EntityManager.ControllingEntity?.entity.state.ForceChangeState(EFsmStateType.HookFlyIdle);
				EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.Play("FlyIdle_H");
				((AliveEntity)(EntityManager.ControllingHeroEntity?.entity))?.Play("FlyIdle_H");
			}
			else if (mountEntity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstGlide)
			{
				EntityManager.ControllingEntity?.entity.state.ForceChangeState(EFsmStateType.GlideIdle);
				EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.Play("FlyIdle_P");
				((AliveEntity)(EntityManager.ControllingHeroEntity?.entity))?.Play("FlyIdle_P");
			}
			else
			{
				EntityManager.ControllingEntity?.entity.state.ForceChangeState(EFsmStateType.Idle);
				EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.Play("Idle_Mount");
				((AliveEntity)(EntityManager.ControllingHeroEntity?.entity))?.Play("Idle_Mount");
			}
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			if (entity.data.aliveState == EEntityAliveState.Alive)
			{
				entity.state.ForceChangeState(EFsmStateType.Idle);
				entity.Play("Idle");
			}
			else if (entity.data.aliveState == EEntityAliveState.OverHurt)
			{
				entity.aliveStateNetwork.EnterOverHurt(force: true);
				entity.state.ForceChangeState(EFsmStateType.OverHurt);
				EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.EntityAliveStateChange, VarList.Get() < entity.data.UUID < 1);
			}
		}
	}

	public static bool PrewarmHeadMovie(PlayableDirector director, Action onPrewarmed = null)
	{
		if (director == null)
		{
			return false;
		}
		TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return false;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (outputTrack is CriManaTrack criManaTrack && criManaTrack.PrewarmHeadClip(director, onPrewarmed))
			{
				return true;
			}
		}
		return false;
	}

	public static bool LoadAndApplyLocalizedMouthAvatarClip(StoryMouthAvatarClip clipAsset)
	{
		if (clipAsset == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(clipAsset.sourceAnimPath))
		{
			return false;
		}
		AnimationClip existingClip = ((clipAsset.clips != null && clipAsset.clips.Length != 0) ? clipAsset.clips[0] : null);
		if (!TryLoadLocalizedMouthShapeClip(clipAsset.sourceAnimPath, existingClip, out var clip))
		{
			return false;
		}
		if (clip == null)
		{
			return false;
		}
		clipAsset.clips = new AnimationClip[1] { clip };
		return true;
	}

	public static bool LoadAndApplyLocalizedMouthShapeClip(StoryCharacterMouthShapeClip clipAsset, TimelineClip timelineClip = null)
	{
		StoryCharacterMouthShapeAsset storyCharacterMouthShapeAsset = clipAsset?.config;
		if (storyCharacterMouthShapeAsset == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(storyCharacterMouthShapeAsset.animPath))
		{
			return false;
		}
		if (!TryLoadLocalizedMouthShapeClip(storyCharacterMouthShapeAsset.animPath, storyCharacterMouthShapeAsset.clip, out var clip))
		{
			return false;
		}
		storyCharacterMouthShapeAsset.clip = clip;
		if (timelineClip != null && clip != null && clip.length > 0f)
		{
			timelineClip.duration = clip.length;
		}
		return clip != null;
	}

	public static void DisposeLocalizedMouthShapeClips()
	{
		_ = s_MouthShapeClipCaches.Count;
		_ = 0;
		foreach (MouthShapeClipCache value in s_MouthShapeClipCaches.Values)
		{
			value.Release();
		}
		s_MouthShapeClipCaches.Clear();
	}

	public static bool TryLoadLocalizedMouthShapeClip(string animPath, AnimationClip existingClip, out AnimationClip clip)
	{
		clip = null;
		if (string.IsNullOrEmpty(animPath))
		{
			return false;
		}
		string curAudioLanguageTag = I18NManager.CurAudioLanguageTag;
		if (TryLoadMouthShapeClip(GetMouthShapeLanguagePath(animPath, curAudioLanguageTag), animPath, existingClip, out clip))
		{
			return true;
		}
		if (existingClip != null)
		{
			clip = existingClip;
			return true;
		}
		return false;
	}

	private static bool TryLoadMouthShapeClip(string path, string originalPath, AnimationClip existingClip, out AnimationClip clip)
	{
		clip = null;
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		if (string.Equals(path, originalPath) && existingClip != null)
		{
			clip = existingClip;
			return true;
		}
		if (s_MouthShapeClipCaches.TryGetValue(path, out var value))
		{
			clip = value.clip;
			return clip != null;
		}
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<AnimationClip>(path, EAssetOperationModule.Story);
		if (handle.Success)
		{
			clip = handle.GetAsset<AnimationClip>();
			s_MouthShapeClipCaches.set_Item(path, new MouthShapeClipCache(clip, handle));
			return true;
		}
		StoryLog.LogWarning("[MouthShape] 加载失败: " + path);
		if (handle.IsValid)
		{
			handle.Dispose();
		}
		return false;
	}

	private static string GetMouthShapeLanguagePath(string animPath, string targetLanguage)
	{
		if (string.IsNullOrEmpty(animPath) || string.IsNullOrEmpty(targetLanguage))
		{
			return animPath;
		}
		string text = animPath.Replace('\\', '/');
		int num = text.IndexOf("/Mouth/");
		if (num < 0)
		{
			return text;
		}
		int num2 = num + "/Mouth/".Length;
		int num3 = text.IndexOf('/', num2);
		if (num3 < 0)
		{
			return text;
		}
		return text.Substring(0, num2) + targetLanguage + text.Substring(num3);
	}

	public static void AdjustTimelineLength(StoryFragment frag, PlayableDirector controlDirector, double lastTimelineDuration)
	{
		if (frag == null)
		{
			return;
		}
		PlayableDirector director = frag.director;
		if (!(director == null))
		{
			TimelineAsset timelineAsset = director.playableAsset as TimelineAsset;
			if (!(timelineAsset == null) && StretchFragTimelineToAudio(timelineAsset, lastTimelineDuration, out var durationDiff))
			{
				StretchControlTimelineForFrag(controlDirector, frag, durationDiff);
			}
		}
	}

	private static bool StretchFragTimelineToAudio(TimelineAsset fragTimeline, double lastTimelineDuration, out double durationDiff)
	{
		List<TimelineClip> list = new List<TimelineClip>();
		double num = 0.0;
		durationDiff = 0.0;
		foreach (TrackAsset outputTrack in fragTimeline.GetOutputTracks())
		{
			if (outputTrack is AkTimelineEventTrack)
			{
				foreach (TimelineClip clip in outputTrack.GetClips())
				{
					if (!(clip.asset == null) && num < clip.end)
					{
						num = clip.end;
					}
				}
				continue;
			}
			switch (GetFragStretchMode(outputTrack))
			{
			case FragStretchMode.LastClip:
			{
				TimelineClip timelineClip = null;
				foreach (TimelineClip clip2 in outputTrack.GetClips())
				{
					if (!(clip2.asset == null) && (timelineClip == null || timelineClip.end < clip2.end))
					{
						timelineClip = clip2;
					}
				}
				if (timelineClip != null)
				{
					list.Add(timelineClip);
				}
				break;
			}
			case FragStretchMode.EndAligned:
				foreach (TimelineClip clip3 in outputTrack.GetClips())
				{
					if (!(clip3.asset == null) && Mathf.Approximately((float)clip3.end, (float)lastTimelineDuration))
					{
						list.Add(clip3);
					}
				}
				break;
			}
		}
		durationDiff = num - lastTimelineDuration;
		if (durationDiff <= 0.1)
		{
			return false;
		}
		durationDiff += 0.5;
		foreach (TimelineClip item in list)
		{
			item.end = num + 0.5;
		}
		return true;
	}

	private static FragStretchMode GetFragStretchMode(TrackAsset track)
	{
		if (track is IStoryStretchableTrack storyStretchableTrack)
		{
			return storyStretchableTrack.FragStretchMode;
		}
		if (track is CinemachineTrack)
		{
			return FragStretchMode.LastClip;
		}
		if (track is ActivationTrack)
		{
			return FragStretchMode.EndAligned;
		}
		if (track is ControlTrack)
		{
			return FragStretchMode.EndAligned;
		}
		return FragStretchMode.None;
	}

	private static void StretchControlTimelineForFrag(PlayableDirector controlDirector, StoryFragment frag, double durationDiff)
	{
		if (controlDirector == null || controlDirector.playableAsset == null)
		{
			return;
		}
		TimelineAsset timelineAsset = controlDirector.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		double controlStartTime = frag.controlStartTime;
		double controlEndTime = frag.controlEndTime;
		StoryFragment storyFragment = null;
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (clip == null || clip.asset == null)
				{
					continue;
				}
				bool flag = false;
				if (clip.start >= controlEndTime || Mathf.Approximately((float)clip.start, (float)controlEndTime))
				{
					clip.start += durationDiff;
					flag = true;
				}
				bool flag2 = false;
				StoryFragment storyFragment2 = null;
				if (outputTrack is ControlTrack)
				{
					StoryFragment storyFragment3 = (clip.asset as ControlPlayableAsset).sourceGameObject.Resolve(controlDirector)?.GetComponent<StoryFragment>();
					if (storyFragment3 != null)
					{
						if (storyFragment3 == frag)
						{
							flag2 = true;
							storyFragment2 = storyFragment3;
						}
						else if (flag)
						{
							storyFragment2 = storyFragment3;
						}
					}
				}
				else if (IsControlStretchable(outputTrack) && IsClipAlignedOrCoveringFrag(clip, controlStartTime, controlEndTime))
				{
					flag2 = true;
				}
				if (flag2)
				{
					clip.duration += durationDiff;
				}
				if (storyFragment2 != null)
				{
					if (flag && storyFragment != null && storyFragment != storyFragment2 && storyFragment.controlEndTime != clip.start && Mathf.Approximately((float)storyFragment.controlEndTime, (float)clip.start))
					{
						double end = clip.end;
						clip.start = storyFragment.controlEndTime;
						clip.end = end;
					}
					SetFragControlTime(storyFragment2, clip);
					storyFragment = storyFragment2;
				}
			}
		}
		if (controlDirector.playableGraph.IsValid())
		{
			controlDirector.RebuildGraph();
		}
	}

	private static bool IsControlStretchable(TrackAsset track)
	{
		if (track is IStoryStretchableTrack storyStretchableTrack)
		{
			return storyStretchableTrack.ControlStretchMode == ControlStretchMode.Participate;
		}
		if (track is CinemachineTrack)
		{
			return true;
		}
		if (track is AnimationTrack && IsTrackUnderGroup(track, "Control 2D Track"))
		{
			return true;
		}
		return false;
	}

	private static bool IsClipAlignedOrCoveringFrag(TimelineClip clip, double fragStartBefore, double fragEndBefore)
	{
		if (clip.start < fragEndBefore)
		{
			if (!(clip.end >= fragEndBefore))
			{
				return Mathf.Approximately((float)clip.end, (float)fragEndBefore);
			}
			return true;
		}
		return false;
	}

	public static void OpenMask(PageStoryMaskOptions opt)
	{
		PageStoryMask page = UIManager.GetPage<PageStoryMask>("pageStoryMask");
		if (page != null)
		{
			page.Play(opt);
		}
		else
		{
			UIManager.Open<PageStoryMask>(opt);
		}
	}

	public static void FadeOutMask()
	{
		UIManager.GetPage<PageStoryMask>("pageStoryMask")?.FadeOut();
	}

	public static void CloseMask()
	{
		if (UIManager.IsPageShowed("pageStoryMask"))
		{
			UIManager.Close("pageStoryMask");
		}
	}

	public static bool IsMaskShowing()
	{
		return UIManager.IsPageShowed("pageStoryMask");
	}

	public static StoryObjectMarker CreateResStub(StoryResEntry e, Transform container, int siblingIndex, Transform template)
	{
		StoryResStubSnapshot snap = StoryResStubSnapshot.Capture(template);
		snap.container = container;
		snap.siblingIndex = siblingIndex;
		return CreateResStub(e, in snap);
	}

	public static StoryObjectMarker CreateResStub(StoryResEntry e, in StoryResStubSnapshot snap)
	{
		if (snap.container == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject(snap.goName);
		Transform transform = (snap.isRect ? gameObject.AddComponent<RectTransform>() : gameObject.transform);
		transform.SetParent(snap.container, worldPositionStays: false);
		transform.SetSiblingIndex(snap.siblingIndex);
		transform.localPosition = snap.localPosition;
		transform.localRotation = snap.localRotation;
		transform.localScale = snap.localScale;
		if (snap.isRect)
		{
			RectTransform rectTransform = (RectTransform)transform;
			rectTransform.anchorMin = snap.anchorMin;
			rectTransform.anchorMax = snap.anchorMax;
			rectTransform.pivot = snap.pivot;
			rectTransform.sizeDelta = snap.sizeDelta;
			rectTransform.anchoredPosition3D = snap.anchoredPosition3D;
		}
		gameObject.SetActive(snap.isActiveSelf);
		StoryObjectMarker storyObjectMarker = gameObject.AddComponent<StoryObjectMarker>();
		storyObjectMarker.id = e.uid;
		storyObjectMarker.sourcePath = e.sourcePath;
		storyObjectMarker.isStub = true;
		return storyObjectMarker;
	}

	public static void StoryRetarget(GameObject dynamicGo, IList<ITImelineRetarget> scripts)
	{
		foreach (ITImelineRetarget script in scripts)
		{
			if (!(script is MonoBehaviour))
			{
				continue;
			}
			if (script is FollowTarget followTarget)
			{
				ReTargetFollowTarget(followTarget, dynamicGo);
			}
			else if (script is FollowTargetList followTargetList)
			{
				ReTargetFollowTargetList(followTargetList, dynamicGo);
			}
			else if (script is CharacterColorAdjust colorAdjust)
			{
				ReTargetCharacterColorAdjust(colorAdjust, dynamicGo);
			}
			else if (script is CharacterBiologyDataBlend assistBase)
			{
				ReTargetCharacterAssistBase(assistBase, dynamicGo);
			}
			else if (script is CharacterFadeGroup characterFadeGroup)
			{
				if (AzurWorld.StoryMgr.Section.StoryType == StoryType.TimelineStory)
				{
					break;
				}
				characterFadeGroup.characterRoot = dynamicGo;
				ReTargetSelf(script, dynamicGo);
			}
			else if (script is EffectMaterialHelper || script is ImmuneBuffHelper || script is EffectCommonHelper || script is EffectAutoMultiCol)
			{
				ReTargetSelf(script, dynamicGo);
			}
			else
			{
				ReTargetCommon(script, dynamicGo);
			}
		}
	}

	public static void ProcessesAfterReplaceStoryActor(StoryExporterData exporterData, GameObject dynamicGO)
	{
		if ((bool)exporterData && (bool)dynamicGO)
		{
			if (exporterData.timelineRetargetsSet)
			{
				StoryRetarget(dynamicGO, exporterData.timelineRetargetList);
				return;
			}
			RebindFollowTargetRelated(exporterData, dynamicGO);
			InitCharacterColorAdjusts(exporterData.colorAdjusts, dynamicGO);
			InitEffectMaterialHelpers(exporterData.effectMaterials, dynamicGO);
			InitImmuneBuffHelpers(exporterData.immuneBuffs, dynamicGO);
			InitCharacterAssistBases(exporterData.characterBiologyDataBlends, dynamicGO);
		}
	}

	private static void ReTargetCommon(ITImelineRetarget iRetarget, GameObject target)
	{
		GameObject characterRoot = iRetarget.GetCharacterRoot();
		if ((bool)characterRoot && ((CheckIsMainPlayer(characterRoot.transform) && CheckIsMainPlayer(target.transform)) || !(characterRoot.name != target.name)))
		{
			iRetarget.ReTarget(target);
		}
	}

	private static void ReTargetSelf(ITImelineRetarget iRetarget, GameObject target)
	{
		GameObject characterRoot = iRetarget.GetCharacterRoot();
		if (AzurWorld.StoryMgr.Section.StoryType == StoryType.TimelineStory)
		{
			if ((bool)characterRoot && ((CheckIsMainPlayer(characterRoot.transform) && CheckIsMainPlayer(target.transform)) || !(characterRoot.name != target.name)))
			{
				iRetarget.ReTarget(target);
			}
		}
		else
		{
			iRetarget.ReTarget(target);
		}
	}

	private static void ReTargetCharacterColorAdjust(CharacterColorAdjust colorAdjust, GameObject target)
	{
		bool flag = false;
		Renderer[] targetRenderers = colorAdjust.targetRenderers;
		foreach (Renderer renderer in targetRenderers)
		{
			if (renderer == null)
			{
				continue;
			}
			Transform parent = renderer.transform.parent;
			if (!(parent == null))
			{
				if ((CheckIsMainPlayer(parent) && CheckIsMainPlayer(target.transform)) || parent.name == target.name)
				{
					flag = true;
					break;
				}
				parent = parent.parent;
				if (!(parent == null) && ((CheckIsMainPlayer(parent) && CheckIsMainPlayer(target.transform)) || parent.name == target.name))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			colorAdjust.ReTarget(target);
		}
	}

	private static void ReTargetCharacterAssistBase(CharacterBiologyDataBlend assistBase, GameObject target)
	{
		if ((bool)assistBase.target && (CheckIsMainPlayer(target.transform) || !(assistBase.target.name != target.name)))
		{
			assistBase.ReTarget(target);
		}
	}

	private static void InitCharacterColorAdjusts(CharacterColorAdjust[] colorAdjusts, GameObject target)
	{
		if (colorAdjusts == null || target == null)
		{
			return;
		}
		foreach (CharacterColorAdjust characterColorAdjust in colorAdjusts)
		{
			if ((bool)characterColorAdjust)
			{
				ReTargetCharacterColorAdjust(characterColorAdjust, target);
			}
		}
	}

	private static void InitEffectMaterialHelpers(EffectMaterialHelper[] effectMaterials, GameObject target)
	{
		if (effectMaterials == null || target == null)
		{
			return;
		}
		foreach (EffectMaterialHelper effectMaterialHelper in effectMaterials)
		{
			if ((bool)effectMaterialHelper)
			{
				ReTargetCommon(effectMaterialHelper, target);
			}
		}
	}

	private static void InitImmuneBuffHelpers(ImmuneBuffHelper[] immuneBuffs, GameObject target)
	{
		if (immuneBuffs == null || target == null)
		{
			return;
		}
		foreach (ImmuneBuffHelper immuneBuffHelper in immuneBuffs)
		{
			if ((bool)immuneBuffHelper)
			{
				ReTargetSelf(immuneBuffHelper, target);
			}
		}
	}

	private static void InitCharacterAssistBases(CharacterBiologyDataBlend[] assistBases, GameObject target)
	{
		if (assistBases == null || target == null)
		{
			return;
		}
		foreach (CharacterBiologyDataBlend characterBiologyDataBlend in assistBases)
		{
			if ((bool)characterBiologyDataBlend)
			{
				ReTargetCharacterAssistBase(characterBiologyDataBlend, target);
			}
		}
	}

	private static void RebindFollowTargetRelated(StoryExporterData exporterData, GameObject dynamicGO)
	{
		if (!Application.isPlaying || !exporterData || !dynamicGO)
		{
			return;
		}
		if (exporterData.followTargetLists != null)
		{
			FollowTargetList[] followTargetLists = exporterData.followTargetLists;
			foreach (FollowTargetList followTargetList in followTargetLists)
			{
				if ((bool)followTargetList)
				{
					ReTargetFollowTargetList(followTargetList, dynamicGO);
				}
			}
		}
		if (exporterData.followTargets == null)
		{
			return;
		}
		FollowTarget[] followTargets = exporterData.followTargets;
		foreach (FollowTarget followTarget in followTargets)
		{
			if ((bool)followTarget)
			{
				ReTargetFollowTarget(followTarget, dynamicGO);
			}
		}
	}

	private static void ReTargetFollowTarget(FollowTarget followTarget, GameObject newTargetRoot)
	{
		if (!followTarget.target)
		{
			return;
		}
		Transform story_root = newTargetRoot.transform.parent?.parent?.parent?.parent;
		Transform transform = FindCorrespondTargetInOtherGameObject(followTarget.target, followTarget.pathToTargetRoot, followTarget.targetRootIdentify, newTargetRoot.transform, story_root, out var isParent);
		if (transform != null)
		{
			if (isParent)
			{
				followTarget.target.SetParent(transform, worldPositionStays: true);
			}
			else
			{
				followTarget.target = transform;
			}
		}
	}

	private static void ReTargetFollowTargetList(FollowTargetList followTargetList, GameObject newTargetRoot)
	{
		Transform story_root = newTargetRoot.transform.parent?.parent?.parent?.parent;
		int num = followTargetList.targets.Length;
		List<Transform> list = AzurCollectionPool<List<Transform>, Transform>.Get();
		list.AddRange(followTargetList.targets);
		for (int i = 0; i < num; i++)
		{
			Transform transform = followTargetList.targets[i];
			string targetPath = ((i < followTargetList.targetsPathToRoot.Length) ? followTargetList.targetsPathToRoot[i] : string.Empty);
			string targetRootIdentify = ((i < followTargetList.targetsRootIdentify.Length) ? followTargetList.targetsRootIdentify[i] : string.Empty);
			if (!transform)
			{
				continue;
			}
			Transform transform2 = FindCorrespondTargetInOtherGameObject(transform, targetPath, targetRootIdentify, newTargetRoot.transform, story_root, out var isParent);
			if (transform2 != null)
			{
				if (isParent)
				{
					transform.SetParent(transform2, worldPositionStays: true);
				}
				else
				{
					followTargetList.targets[i] = transform2;
				}
			}
		}
		AzurCollectionPool<List<Transform>, Transform>.Release(list);
	}

	public static Transform FindCorrespondTargetInOtherGameObject(Transform target, string targetPath, string targetRootIdentify, Transform otherGO, Transform story_root, out bool isParent)
	{
		isParent = false;
		if (target == null)
		{
			return null;
		}
		string empty = string.Empty;
		bool flag = false;
		if (!string.IsNullOrEmpty(targetPath))
		{
			if (targetPath.MEquals("NULL"))
			{
				return target;
			}
			if (!IsSamePrefab(targetRootIdentify, otherGO.name))
			{
				return target;
			}
			empty = targetPath;
		}
		else
		{
			empty = target.name;
			Transform parent = target.parent;
			while (parent != null && parent.GetComponent<BiologyAvatar>() == null)
			{
				empty = StringTool.Concat(parent.name, '/', empty);
				parent = parent.parent;
				if (parent == story_root)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return target;
			}
			if (parent != null && !IsSamePrefab(parent.name, otherGO.name))
			{
				return target;
			}
		}
		Transform transform = otherGO.transform.Find(empty);
		if (transform != null)
		{
			return transform;
		}
		int num = empty.MLastIndexOf("/");
		if (num > 0)
		{
			string n = empty.Substring(0, num);
			transform = otherGO.transform.Find(n);
			if (transform != null)
			{
				isParent = true;
				return transform;
			}
		}
		return target;
	}

	public static void CheckReplaceParam(PlayableDirector director, TrackAsset track, UnityEngine.Object bindObj)
	{
		if (bindObj == null)
		{
			return;
		}
		Transform transform = null;
		if (bindObj is Transform transform2)
		{
			transform = transform2;
		}
		else if (bindObj is GameObject gameObject)
		{
			transform = gameObject.transform;
		}
		else if (bindObj is Component component)
		{
			transform = component.transform;
		}
		if (transform == null)
		{
			return;
		}
		List<StoryReplaceItem> replaceItems = AzurWorld.StoryMgr.Section.storyReplaceParam.replaceItems;
		for (int i = 0; i < replaceItems.Count; i++)
		{
			StoryReplaceItem storyReplaceItem = replaceItems.get_Item(i);
			if (storyReplaceItem.target == null)
			{
				continue;
			}
			if (transform == storyReplaceItem.target)
			{
				bool bindIsBiology = storyReplaceItem.target.GetComponent<BiologyAvatar>() != null;
				ReplaceWorldObj(storyReplaceItem, director, track, bindObj, bindIsBiology, i);
				break;
			}
			if (transform.parent == storyReplaceItem.target)
			{
				if (transform.GetComponent<BiologyAvatar>() != null)
				{
					ReplaceWorldObj(storyReplaceItem, director, track, bindObj, bindIsBiology: true, i);
				}
				break;
			}
			if (transform == storyReplaceItem.target.parent)
			{
				if (storyReplaceItem.target.GetComponent<BiologyAvatar>() != null)
				{
					ReplaceWorldObj(storyReplaceItem, director, track, bindObj, bindIsBiology: false, i);
				}
				break;
			}
		}
	}

	private static void ReplaceWorldObj(StoryReplaceItem replaceItem, PlayableDirector director, TrackAsset track, UnityEngine.Object bindObj, bool bindIsBiology, int replaceItemIndex)
	{
		if (replaceItem.replaceType == StoryReplaceType.AliveEntity && replaceItem.entityFinder != null)
		{
			EntityHandle replaceTargetEntity = replaceItem.entityFinder.GetReplaceTargetEntity();
			AliveEntity aliveEntity = replaceTargetEntity?.GetEntity<AliveEntity>();
			if (aliveEntity == null || aliveEntity.model == null)
			{
				return;
			}
			BiologyAvatar biologyAvatar = aliveEntity.model.Get<BiologyAvatar>();
			if (biologyAvatar == null)
			{
				StoryLog.LogError($"替换绑定 未找到BiologyData {bindObj} {bindObj.GetType()}");
				return;
			}
			biologyAvatar.GetComponent<KiboExpression>()?.SetControl(result: false, KiboExpression.ELayer.EStory);
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			gameObject2 = ((!bindIsBiology) ? aliveEntity.transform.gameObject : biologyAvatar.gameObject);
			bool flag = false;
			UnityEngine.Object obj = null;
			if (bindObj is Transform transform)
			{
				gameObject = transform.gameObject;
				obj = gameObject2.transform;
			}
			else if (bindObj is GameObject gameObject3)
			{
				gameObject = gameObject3;
				obj = gameObject2;
			}
			else if (bindObj is Component component)
			{
				gameObject = component.gameObject;
				obj = gameObject2.GetComponent(bindObj.GetType());
				if (obj == null)
				{
					obj = gameObject2.AddComponent(bindObj.GetType());
					flag = true;
				}
				if (obj is StoryCharacterAnimationControl storyCharacterAnimationControl)
				{
					storyCharacterAnimationControl.ClearInitTag();
					storyCharacterAnimationControl.Init();
				}
			}
			if (obj == null)
			{
				StoryLog.LogError($"替换绑定 未找到对象 {bindObj} {bindObj.GetType()}");
				return;
			}
			if (bindIsBiology && gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
			StoryReplaceRecord storyReplaceRecord = null;
			StoryReplaceSystem system = aliveEntity.GetSystem<StoryReplaceSystem>();
			if (system == null)
			{
				bool flag2 = bindIsBiology && gameObject2 != aliveEntity.transform.gameObject;
				bool flag3 = flag2;
				bool flag4 = false;
				bool flag5 = false;
				bool flag6 = false;
				storyReplaceRecord = ClassManager.Get<StoryReplaceRecord>();
				storyReplaceRecord.replaceType = replaceItem.replaceType;
				storyReplaceRecord.replaceItemIndex = replaceItemIndex;
				storyReplaceRecord.gameObject = gameObject2;
				storyReplaceRecord.aliveEntityHandle = replaceTargetEntity;
				foreach (StoryReplaceRecord value in AzurWorld.StoryMgr.Section.storyReplacedObjs.Values)
				{
					if (value.hasRecordParentTRS && gameObject2 == value.gameObject.transform.parent.gameObject)
					{
						storyReplaceRecord.localPosition = value.parentLocalPosition;
						storyReplaceRecord.localRotation = value.parentLocalRotation;
						storyReplaceRecord.localScale = value.parentLocalScale;
						flag4 = true;
					}
					if (flag3 && value.gameObject == gameObject2.transform.parent.gameObject)
					{
						flag3 = false;
					}
					if (value.aliveEntityHandle == replaceTargetEntity)
					{
						flag5 = true;
						if (value.hasRecordEntityParentTRS && !flag6)
						{
							storyReplaceRecord.hasRecordEntityParentTRS = true;
							storyReplaceRecord.entityParent = value.entityParent;
							storyReplaceRecord.entitySiblingIndex = value.entitySiblingIndex;
							storyReplaceRecord.entityLocalPosition = value.entityLocalPosition;
							storyReplaceRecord.entityLocalRotation = value.entityLocalRotation;
							storyReplaceRecord.entityLocalScale = value.entityLocalScale;
							flag6 = true;
						}
					}
				}
				if (!flag5)
				{
					storyReplaceRecord.aliveEntityName = aliveEntity.transform.gameObject.name;
				}
				if (!flag4)
				{
					storyReplaceRecord.localPosition = gameObject2.transform.localPosition;
					storyReplaceRecord.localRotation = gameObject2.transform.localRotation;
					storyReplaceRecord.localScale = gameObject2.transform.localScale;
				}
				if (flag3)
				{
					storyReplaceRecord.hasRecordParentTRS = true;
					storyReplaceRecord.parentLocalPosition = gameObject2.transform.parent.localPosition;
					storyReplaceRecord.parentLocalRotation = gameObject2.transform.parent.localRotation;
					storyReplaceRecord.parentLocalScale = gameObject2.transform.parent.localScale;
				}
				storyReplaceRecord.active = gameObject2.activeSelf;
				Transform rawTransform = aliveEntity.transform.GetRawTransform();
				if (!flag6)
				{
					storyReplaceRecord.hasRecordEntityParentTRS = true;
					storyReplaceRecord.entityParent = rawTransform.parent;
					storyReplaceRecord.entitySiblingIndex = rawTransform.GetSiblingIndex();
					storyReplaceRecord.entityLocalPosition = rawTransform.localPosition;
					storyReplaceRecord.entityLocalRotation = rawTransform.localRotation;
					storyReplaceRecord.entityLocalScale = rawTransform.localScale;
				}
				AzurWorld.StoryMgr.Section.storyReplacedObjs.Add(storyReplaceRecord.gameObject, storyReplaceRecord);
				if (aliveEntity.GetSystem<StoryReplaceSystem>() == null)
				{
					StoryReplaceSystem storyReplaceSystem = ClassManager.Get<StoryReplaceSystem>();
					storyReplaceSystem.SetRecord(storyReplaceRecord);
					aliveEntity.AddSystem(storyReplaceSystem);
				}
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				aliveEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				aliveEntity.Transmit(ETransmitType.StopSkillEffect, null);
				ClassManager.Free(skillStopTransmitArgs);
				Transform parent = gameObject.transform.parent;
				int siblingIndex = gameObject.transform.GetSiblingIndex();
				if (flag2)
				{
					parent = gameObject.transform.parent.parent;
					siblingIndex = gameObject.transform.parent.GetSiblingIndex();
				}
				aliveEntity.ForceGraduallyFadeEnd();
				DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
				dissolveArgs.isShow = true;
				dissolveArgs.dissolveTime = 0f;
				dissolveArgs.delaySolveTime = 0f;
				aliveEntity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
				dissolveArgs.Free();
				aliveEntity.SetLogicActive(active: false, EntityVisibleData.EEntityVisibleSourceType.SupStoryManager);
				AzurWorld.visbleMgr.SetEntityVisibleForStoryLogic(show: false, aliveEntity.data.entityId);
				AzurWorld.Instance.SetEntityDeattach(aliveEntity.data.entityId, aliveEntity.data.relatedWorldNode);
				if (rawTransform.parent != parent)
				{
					rawTransform.SetParent(parent);
					rawTransform.SetSiblingIndex(siblingIndex);
					aliveEntity.transform.gameObject.name = (flag2 ? gameObject.transform.parent.gameObject.name : gameObject.name);
				}
				if (biologyAvatar.gameObject != aliveEntity.transform.gameObject)
				{
					BiologyAvatar biologyAvatar2 = ((replaceItem.target != null) ? replaceItem.target.GetComponentInChildren<BiologyAvatar>(includeInactive: true) : null);
					if (biologyAvatar2 != null && biologyAvatar.gameObject.name != biologyAvatar2.gameObject.name)
					{
						storyReplaceRecord.bindBiologyName = biologyAvatar.gameObject.name;
						biologyAvatar.gameObject.name = biologyAvatar2.gameObject.name;
					}
				}
				if (bindIsBiology)
				{
					SetupBiologyForReplace(storyReplaceRecord, biologyAvatar, replaceItem);
				}
				gameObject2.transform.localPosition = gameObject.transform.localPosition;
				gameObject2.transform.localRotation = gameObject.transform.localRotation;
				gameObject2.transform.localScale = gameObject.transform.localScale;
				if (flag3)
				{
					gameObject2.transform.parent.localPosition = gameObject.transform.parent.localPosition;
					gameObject2.transform.parent.localRotation = gameObject.transform.parent.localRotation;
					gameObject2.transform.parent.localScale = gameObject.transform.parent.localScale;
				}
			}
			else
			{
				storyReplaceRecord = system.Record;
			}
			if (((system != null) & bindIsBiology) && !storyReplaceRecord.biologySetupDone)
			{
				if (gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
				SetupBiologyForReplace(storyReplaceRecord, biologyAvatar, replaceItem);
			}
			if (flag)
			{
				storyReplaceRecord.newComponents.Add(obj as Component);
			}
			AzurWorld.AOI.SetIgnoreRangeCheck(aliveEntity.data.entityId, ignore: true);
			TimelineAssetActiveManager componentInParent = director.GetComponentInParent<TimelineAssetActiveManager>();
			if (componentInParent != null)
			{
				componentInParent.ReTarget(gameObject, gameObject2);
			}
			director.SetGenericBinding(track, obj);
		}
		else if (replaceItem.entityFinder == null)
		{
			StoryLog.LogError("替换绑定entity查找器未配置");
		}
		else
		{
			StoryLog.LogError($"替换绑定 {replaceItem.replaceType} 不支持");
		}
	}

	private static void SetupBiologyForReplace(StoryReplaceRecord replaceRecord, BiologyAvatar biologyData, StoryReplaceItem replaceItem)
	{
		replaceRecord.biologySetupDone = true;
		if ((bool)biologyData.animator)
		{
			replaceRecord.animatorEnabled = biologyData.animator.enabled;
			replaceRecord.animatorApplyRootMotion = biologyData.animator.applyRootMotion;
			replaceRecord.animatorCullingMode = biologyData.animator.cullingMode;
			biologyData.animator.enabled = false;
			biologyData.animator.applyRootMotion = false;
			biologyData.animator.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		if (replaceItem.biologyDataTheoryLodLv != PartAsset.LodLv.None)
		{
			replaceRecord.biologyDataChanged = true;
			replaceRecord.biologyDataIsSync = biologyData.isSync;
			replaceRecord.biologyDataTheoryLodLv = biologyData.lod.theoryLodLv;
			replaceRecord.biologyDataTheoryShadowLodLv = biologyData.lod.theoryShadowLodLv;
			biologyData.isSync = true;
			biologyData.UsePreviewLevel(replaceItem.biologyDataTheoryLodLv);
			biologyData.UpdateAllPart();
		}
	}

	public static void RevertReplaceWorldObj()
	{
		if (!Application.isPlaying || AzurWorld.StoryMgr.Section.storyReplacedObjs == null)
		{
			return;
		}
		foreach (StoryReplaceRecord item in new List<StoryReplaceRecord>(AzurWorld.StoryMgr.Section.storyReplacedObjs.Values))
		{
			if (item == null)
			{
				continue;
			}
			AliveEntity aliveEntity = item.aliveEntityHandle?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				StoryReplaceSystem system = aliveEntity.GetSystem<StoryReplaceSystem>();
				if (system != null && !system.IsReverted)
				{
					system.Revert();
					aliveEntity.RemoveSystem(system);
				}
			}
		}
		AzurWorld.StoryMgr.Section.storyReplacedObjs.Clear();
	}

	public static (double start, double duration) FindVoiceClipTime(PlayableDirector director, string eventName)
	{
		if (director == null || string.IsNullOrEmpty(eventName))
		{
			return (start: 0.0, duration: 0.0);
		}
		if (!(director.playableAsset is TimelineAsset timelineAsset))
		{
			return (start: 0.0, duration: 0.0);
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (outputTrack.muted || !(outputTrack is AkTimelineEventTrack))
			{
				continue;
			}
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (clip != null)
				{
					AkTimelineEventPlayable akTimelineEventPlayable = clip.asset as AkTimelineEventPlayable;
					if ((bool)akTimelineEventPlayable && akTimelineEventPlayable.akEvent != null && akTimelineEventPlayable.akEvent.eventName == eventName)
					{
						return (start: clip.start, duration: clip.duration);
					}
				}
			}
		}
		return (start: 0.0, duration: 0.0);
	}

	public static GameObject GetVoiceNpcGameObject(EVoiceNpcType voiceNpcType, List<int> voiceNpcId)
	{
		if (voiceNpcId == null || voiceNpcId.Count == 0)
		{
			return null;
		}
		EntityHandle entityHandle = null;
		switch (voiceNpcType)
		{
		case EVoiceNpcType.WorldNpc:
			entityHandle = EntityManager.GetAliveEntityToWorldMapId(voiceNpcId.get_Item(0));
			break;
		case EVoiceNpcType.TaskNpc:
			if (voiceNpcId.Count >= 2)
			{
				int taskId = voiceNpcId.get_Item(0);
				int num = voiceNpcId.get_Item(1);
				if (AzurWorld.TaskMgr.GetTaskCreateNpc(taskId, num) is TaskNpcObject taskNpcObject)
				{
					entityHandle = taskNpcObject.GetAliveEntity();
				}
			}
			break;
		}
		if (entityHandle != null && entityHandle.IsValid())
		{
			return entityHandle.entity.transform.gameObject;
		}
		return null;
	}
}
