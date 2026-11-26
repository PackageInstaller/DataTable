using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Cinemachine;
using CriWare.CriTimeline.Mana;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using Lens.Gameplay.Tools.MagicaCloth;
using Lens.Gameplay.Tools.TimelineExtensions;
using MagicaCloth2;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessRuntimeHelper
{
	public enum EAniType
	{
		Base,
		Part,
		Face,
		Mouth
	}

	private const string MatchNumMale = "1150";

	private const string MatchNumFemale = "1060";

	public const string MaleConfigID = "112001";

	public const string FeMaleConfigID = "104001";

	public const string IDMale = "199002";

	public const string IDFemale = "199001";

	public const string GroupTrackNameMale1 = "chara_male";

	public const string GroupTrackNameFemale1 = "chara_female";

	private const string GroupTrackNameMale2 = "199002_active";

	private const string GroupTrackNameFemale2 = "199001_active";

	public const string DefaultNullPath = "NULL";

	public static List<UnityEngine.Object> cachedNewObjs = new List<UnityEngine.Object>();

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

	public static void InitStoryCharacterAnimationControlClips(DormProcessCharacterActor characterActor)
	{
	}

	public static bool InitBiologyDatas(Action initCallback, DormProcessCharacterActor.MagicaClothData magicaClothData = null, params BiologyAvatar[] biologyDatas)
	{
		if (biologyDatas == null || biologyDatas.Length == 0)
		{
			initCallback?.Invoke();
			return false;
		}
		int remainLoadCount = 0;
		foreach (BiologyAvatar biologyAvatar in biologyDatas)
		{
			if (!(biologyAvatar == null))
			{
				DormProcessCharacterActor componentInParent = biologyAvatar.GetComponentInParent<DormProcessCharacterActor>();
				biologyAvatar.isSync = true;
				if ((bool)componentInParent && componentInParent.avatarData.lodLevel != PartAsset.LodLv.None)
				{
					biologyAvatar.lod.lockLod = false;
					biologyAvatar.UsePreviewLevel(componentInParent.avatarData.lodLevel);
				}
				else
				{
					biologyAvatar.UsePreviewLevel();
				}
				biologyAvatar.SetUpdateWhenOffscreen(val: true, EUpdateWhenOffscreenLayer.Timeline);
				biologyAvatar.Init();
				IMagicaCloth[] componentsInChildren = biologyAvatar.GetComponentsInChildren<IMagicaCloth>(includeInactive: true);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					TryUpdateMagicaCloth(componentsInChildren[j], magicaClothData);
				}
				MagicaBoneSpring[] componentsInChildren2 = biologyAvatar.GetComponentsInChildren<MagicaBoneSpring>(includeInactive: true);
				foreach (MagicaBoneSpring obj in componentsInChildren2)
				{
					obj.gameObject.SetActive(value: false);
					obj.enabled = false;
				}
				GrounderIK component = biologyAvatar.GetComponent<GrounderIK>();
				if ((bool)component)
				{
					component.enabled = false;
				}
				if (!WaitForBiologyDataLoaded(biologyAvatar, CheckAllBiologyDataLoaded))
				{
					remainLoadCount++;
				}
			}
		}
		CheckAllBiologyDataLoaded(null);
		return remainLoadCount == 0;
		void CheckAllBiologyDataLoaded(BiologyAvatar data)
		{
			if (data != null)
			{
				remainLoadCount--;
			}
			if (remainLoadCount == 0)
			{
				initCallback?.Invoke();
			}
		}
	}

	public static void TryUpdateMagicaCloth(IMagicaCloth magicCloth, DormProcessCharacterActor.MagicaClothData magicaClothData = null)
	{
		if (magicaClothData != null && magicaClothData.enabled)
		{
			DormProcessCharacterActor.EMagicaClothItem[] items = magicaClothData.items;
			if (items != null && items.Length != 0)
			{
				magicCloth.gameObject.SetActive(value: true);
				magicCloth.enabled = true;
				DormProcessCharacterActor.EMagicaClothItem[] items2 = magicaClothData.items;
				foreach (DormProcessCharacterActor.EMagicaClothItem eMagicaClothItem in items2)
				{
					if (eMagicaClothItem.clothType == DormProcessCharacterActor.EMagicaClothType.Hair && magicCloth.name.Contains("_hair"))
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

	private static bool WaitForBiologyDataLoaded(BiologyAvatar biologyData, Action<BiologyAvatar> callback)
	{
		return true;
	}

	private static bool CheckAllPartLoaded(BiologyAvatar biologyData)
	{
		if (biologyData == null)
		{
			return false;
		}
		foreach (KeyValuePair<string, AvatarPart> item in biologyData.part.avatarPartMap)
		{
			if (!item.Value.isLoaded)
			{
				return false;
			}
		}
		return true;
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
			bool isMale = AzurWorld.DormProcessMgr.IsMale;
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
		string text = textData.dialog_Detail.value.Replace("\\n", "\n");
		if (textData.speaker_Name.value.Contains("{playerName}"))
		{
			text = GetContentByPlayerSex(text);
		}
		return text.Replace("{playerName}", AzurWorld.DormProcessMgr.PlayerName);
	}

	public static string GetRealDialogContent(string dialogDetail, string speakerName)
	{
		if (string.IsNullOrEmpty(dialogDetail))
		{
			return string.Empty;
		}
		string text = dialogDetail.Replace("\\n", "\n");
		if (!string.IsNullOrEmpty(speakerName) && speakerName.Contains("{playerName}"))
		{
			text = GetContentByPlayerSex(text);
		}
		return text.Replace("{playerName}", AzurWorld.DormProcessMgr.PlayerName);
	}

	public static string GetRealSpeakerName(string speakerName)
	{
		if (string.IsNullOrEmpty(speakerName))
		{
			return string.Empty;
		}
		return speakerName.Replace("{playerName}", AzurWorld.DormProcessMgr.PlayerName);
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
			if (!Application.isPlaying || AzurWorld.DormProcessMgr.IsMale)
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
		bool flag = !Application.isPlaying || AzurWorld.DormProcessMgr.IsMale;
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
		return $"Config/DormProcessAudioEventMarkerConfig/txt_{text}.json";
	}

	public static string GetVoiceEventIdMale(string voiceEventId)
	{
		string newValue = "_199002";
		string text = "_199001";
		if (voiceEventId.EndsWith(text))
		{
			return voiceEventId.Replace(text, newValue);
		}
		return voiceEventId;
	}

	public static string GetVoiceEventIdBySex(bool isMale, string voiceEventId)
	{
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
		return voiceEventId;
	}

	public static List<StoryBranchOption> GetStoryBranchOptions(TDStoryText textData, List<int> nextIDList)
	{
		return null;
	}

	public static void CloneTimelineAssetAndInitTracks(PlayableDirector director, bool isMale)
	{
		TimelineUtility.CloneAndReBindTimelineAsset(director, new Type[10]
		{
			typeof(DormProcessCharacterAnimationTrack),
			typeof(DormProcessCharacterMouthShapeTrack),
			typeof(AvatarAnimationTrack),
			typeof(AkTimelineEventTrack),
			typeof(CriManaTrack),
			typeof(AttachEffectTrack),
			typeof(CinemachineTrack),
			typeof(DormProcessNothingTrack),
			typeof(ActivationTrack),
			typeof(ControlTrack)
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
	}

	public static void ReplaceMainPlayerTrackAsset(TrackAsset track, PlayableDirector director, bool isMale)
	{
		InitMainPlayer_TrackAsset(track, director, isMale);
	}

	private static void InitMainPlayer_TrackAsset(TrackAsset track, PlayableDirector director, bool isMale)
	{
	}

	public static void CheckReplaceParam(PlayableDirector director, TrackAsset track, UnityEngine.Object bindObj)
	{
	}

	public static void RevertReplaceWorldObj()
	{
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
			DormProcessLog.LogWarning("assetHandle.AssetObject is null, " + assetPath);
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
		Camera camera = Camera.main ?? AzurWorld.DormProcessMgr?.DormProcessCamera;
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

	public static void AdjustTimelineLength(DormProcessFragment frag, PlayableDirector controlDirector, double lastTimelineDuration)
	{
	}

	public static void CloneAudioClipsToFragment(DormProcessFragment frag, List<Tuple<double, TimelineClip>> clipInfos, bool isMale)
	{
		if (clipInfos == null || clipInfos.Count == 0 || frag == null || frag.director == null || frag.director.playableAsset == null)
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
		else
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

	public static bool TryGetNoMixInputBehaviour<T>(Playable playable, out T behaviour) where T : PlayableBehaviour, new()
	{
		int num = -1;
		for (int i = 0; i < playable.GetInputCount(); i++)
		{
			if (!Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				num = i;
			}
		}
		if (num == -1)
		{
			behaviour = null;
			return false;
		}
		behaviour = ((ScriptPlayable<T>)playable.GetInput(num)).GetBehaviour();
		return true;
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
				if (AzurWorld.DormProcessMgr.Section.StoryType == EDormProcessType.TimelineStory)
				{
					break;
				}
				characterFadeGroup.characterRoot = dynamicGo;
				ReTargetSelf(script, dynamicGo);
			}
			else if (script is EffectMaterialHelper || script is ImmuneBuffHelper)
			{
				ReTargetSelf(script, dynamicGo);
			}
			else
			{
				ReTargetCommon(script, dynamicGo);
			}
		}
	}

	private static void ReTargetCommon(ITImelineRetarget iRetarget, GameObject target)
	{
		iRetarget.ReTarget(target);
	}

	private static void ReTargetSelf(ITImelineRetarget iRetarget, GameObject target)
	{
		GameObject characterRoot = iRetarget.GetCharacterRoot();
		if (AzurWorld.DormProcessMgr.Section.StoryType == EDormProcessType.TimelineStory)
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
		if (CheckIsMainPlayer(target.transform) || !(assistBase.target.name != target.name))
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
}
