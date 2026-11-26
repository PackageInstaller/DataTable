using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.UI;

public class FsmGachaShowTimeline : IStateNode
{
	private PlayableDirector director;

	private GachaShowOptions options;

	private StateMachine stateMachine;

	private uint instanceId;

	private uint presentationRequestId;

	private Dictionary<int, string> dic_color = new Dictionary<int, string>
	{
		{ 3, "blue" },
		{ 4, "purple" },
		{ 5, "gold" }
	};

	private List<string> upgradeColor = new List<string> { "blue_gold", "purple_gold" };

	private string timelineStarPath = "[effect]/star/stars_ltor";

	private Transform trTimelineStarRoot;

	public void OnCreate(StateMachine machine)
	{
		stateMachine = machine;
	}

	public void OnEnter()
	{
		options = (GachaShowOptions)stateMachine.GetBlackboardValue("GachaShowOptions");
		if (options.showSkip != null)
		{
			options.showSkip(obj: false);
		}
		if (string.IsNullOrEmpty(options.timelinePath))
		{
			NextState();
		}
		uint requestId = ++presentationRequestId;
		instanceId = UIManager.uiLoader.SpawnAsync(options.timelinePath, (uint id, GameObject timelineGo) =>
		{
			try
			{
				if (requestId != presentationRequestId)
				{
					PrefabManager.Instance.RecycleByLoader(id);
				}
				else if (timelineGo == null)
				{
					stateMachine.ChangeState<FsmGachaShowEnd>();
				}
				else
				{
					trTimelineStarRoot = timelineGo.transform.Find(timelineStarPath);
					SetGachaStarShow();
					Transform transform = CommonUtil.FindTransformByName(timelineGo.transform, "[sequence]");
					if (transform != null)
					{
						PlayableDirector component = transform.GetComponent<PlayableDirector>();
						if (component == null)
						{
							stateMachine.ChangeState<FsmGachaShowEnd>();
						}
						else
						{
							director = component;
							foreach (TrackAsset rootTrack in (component.playableAsset as TimelineAsset).GetRootTracks())
							{
								if (rootTrack is GroupTrack)
								{
									foreach (TrackAsset childTrack in rootTrack.GetChildTracks())
									{
										if (childTrack is AkTimelineEventTrack)
										{
											ReplaceAudio(childTrack as AkTimelineEventTrack);
										}
									}
									if (rootTrack.name.Equals("VFX"))
									{
										SetGachaTracks(options.isTen, options.rarity, rootTrack as GroupTrack, options.isBlueGoldUpgrad, options.isPurpleGoldUpgrad);
									}
								}
							}
							component.Play();
							if (options.onTimelinLoaded != null)
							{
								options.onTimelinLoaded(component);
							}
							component.stopped += OnTimelineStoped;
						}
					}
					else
					{
						MJLog.LogError("未找到[sequence]节点");
					}
				}
			}
			finally
			{
			}
		}, LuaUtility.GetRootNode(), defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page"), instantiateAsync: true);
	}

	private void SetGachaStarShow()
	{
		if (!(trTimelineStarRoot != null))
		{
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			string text = "";
			text = ((i >= 9) ? (i + 1).ToString() : ("0" + (i + 1)));
			Transform t = trTimelineStarRoot.Find(text);
			if (options.rarityOrder.Count < i + 1)
			{
				continue;
			}
			foreach (Transform child in t.GetChildren())
			{
				child.gameObject.SetActive(child.name.Equals($"pre_star_{dic_color.get_Item(options.rarityOrder.get_Item(i) + 1)}_appear"));
			}
		}
	}

	private void ReplaceAudio(AkTimelineEventTrack track)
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
			string text2 = ((options.rarity == 4) ? "Play_SFX_Timeline_Gacha_Basic_Gold" : "Play_SFX_Timeline_Gacha_Basic");
			text2 = ((options.isBlueGoldUpgrad || options.isPurpleGoldUpgrad) ? "Play_SFX_Timeline_Gacha_SP_Gold" : text2);
			if (options.isTen)
			{
				text2 += "_10x";
			}
			akTimelineEventPlayable.akEvent.eventName = text2;
			int eventInfoIndex = AudioManager.GetEventInfoIndex(text2);
			if (eventInfoIndex != -1)
			{
				ref readonly EventInfoRuntime eventInfo = ref AudioManager.GetEventInfo(eventInfoIndex);
				float num = 0f;
				if (SoundBankRuntimeUtil.EnumTryParseWwiseLanguage(text, out var lang))
				{
					num = eventInfo.GetDurationMaxByType(lang);
				}
				clip.displayName = text2;
				if (num > 0f && akTimelineEventPlayable.UseWwiseEventDuration)
				{
					clip.duration = num;
				}
			}
		}
	}

	private void SetGachaTracks(bool isTen, int rarity, GroupTrack groupTrack, bool isBlueGoldUpgrad, bool isPurpleGoldUpgrad)
	{
		string text = ((rarity != 4) ? "shot01_normal" : "shot01_gold");
		text = ((isBlueGoldUpgrad | isPurpleGoldUpgrad) ? "shot01_normal" : text);
		foreach (TrackAsset childTrack in groupTrack.GetChildTracks())
		{
			if (!(childTrack is GroupTrack))
			{
				continue;
			}
			string format = (isTen ? "shot0{0}_10" : "shot0{0}_1");
			string value = (isTen ? "tenpull" : "onepull");
			if (!childTrack.name.Equals(value))
			{
				childTrack.muted = true;
				continue;
			}
			childTrack.muted = false;
			foreach (TrackAsset childTrack2 in childTrack.GetChildTracks())
			{
				if (!(childTrack2 is GroupTrack))
				{
					continue;
				}
				if (childTrack2.name.Equals(string.Format(format, 1)))
				{
					foreach (TrackAsset childTrack3 in childTrack2.GetChildTracks())
					{
						if (childTrack3 is GroupTrack)
						{
							childTrack3.muted = !childTrack3.name.Equals(text);
						}
					}
					continue;
				}
				foreach (TrackAsset childTrack4 in childTrack2.GetChildTracks())
				{
					if (!(childTrack4 is GroupTrack) || childTrack4.name.Equals("followcam") || childTrack4.name.Equals("world"))
					{
						continue;
					}
					bool muted = true;
					if (!(isBlueGoldUpgrad | isPurpleGoldUpgrad))
					{
						for (int i = 3; i < 5; i++)
						{
							if (childTrack4.name.Equals($"shot0{i}_{dic_color.get_Item(rarity + 1)}"))
							{
								muted = false;
							}
						}
					}
					else if (childTrack4.name.Equals($"shot04_{dic_color.get_Item(5)}"))
					{
						muted = false;
					}
					else
					{
						if (isBlueGoldUpgrad)
						{
							if (childTrack4.name.Equals($"shot03_{upgradeColor.get_Item(0)}"))
							{
								muted = false;
							}
							if (isTen && childTrack4.name.Equals($"shot03_{upgradeColor.get_Item(1)}"))
							{
								muted = false;
							}
						}
						if (isPurpleGoldUpgrad && childTrack4.name.Equals($"shot03_{upgradeColor.get_Item(1)}"))
						{
							muted = false;
						}
					}
					childTrack4.muted = muted;
				}
			}
		}
	}

	private void SetSceneActive(bool active)
	{
		UISceneManager.SetSceneActive(active);
		AzurWorld.HomeMgr.SetAllPetHide(!active, "gachaShowTimeline");
		AzurWorld.HomeMgr.SetRootActive(active);
		AzurWorld.HUDMgr.SetAllVisible(active);
	}

	private void OnTimelineStoped(PlayableDirector director)
	{
		if (options.onTimelinePlayEnd != null)
		{
			options.onTimelinePlayEnd();
		}
		NextState();
	}

	public void OnExit()
	{
		presentationRequestId++;
		if (director != null)
		{
			director.stopped -= OnTimelineStoped;
			director.Stop();
			director = null;
		}
		PrefabManager.Instance.RecycleByLoader(instanceId);
		instanceId = 0u;
	}

	public void OnUpdate()
	{
	}

	private void NextState()
	{
	}
}
