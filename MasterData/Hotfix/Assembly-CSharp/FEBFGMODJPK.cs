using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Timeline;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public static class FEBFGMODJPK
{
	private static Dictionary<PlayableAsset, KGHFHDLAKGI> DNJOBBEKJEE = new Dictionary<PlayableAsset, KGHFHDLAKGI>();

	public const string NGCIDKBCOJE = "Character_Unique";

	public const string BHOHEODBPNC = "Character_Special";

	public const string OPBAKEKNJAC = "Mirage_Body";

	public const string DJCJPAJCFHL = "Mirage_Weapon";

	private static void FFDHLLBJDOM(PlayableDirector GJLMNAGABCP, string EEOJANDGDGI, CFBHFDKHMPL GMACHKFPFDG, OMHMDBKIOKA INHNIEPPOHA = OMHMDBKIOKA.Default)
	{
		foreach (TrackAsset rootTrack in ((TimelineAsset)GJLMNAGABCP.playableAsset).GetRootTracks())
		{
			OOGAELEGMKG(null, rootTrack, EEOJANDGDGI, GMACHKFPFDG, INHNIEPPOHA);
		}
	}

	public static void MBAGHKDEMIK(PlayableDirector GFIGMMNGFAH, GameObject NBMNFGMMBOH)
	{
		MultiMeshMaterialSwitcher multiMeshMaterialSwitcher = NBMNFGMMBOH?.GetComponent<MultiMeshMaterialSwitcher>();
		if (multiMeshMaterialSwitcher == null)
		{
			return;
		}
		foreach (PlayableBinding output in GFIGMMNGFAH.playableAsset.outputs)
		{
			if (output.sourceObject is MultiMeshMaterialSwitchTrack)
			{
				GFIGMMNGFAH.SetGenericBinding(output.sourceObject, multiMeshMaterialSwitcher);
			}
		}
	}

	public static void IONIINEHEHI(this PlayableDirector GJLMNAGABCP, UnityEngine.Object IOJPEFJHEJM, bool HGJBNJAKENI = false, bool DMMEEGPIEGH = false, bool LOFAOOHEHNE = true)
	{
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (output.streamName.Contains("Character"))
			{
				GJLMNAGABCP.SetGenericBinding(output.sourceObject, IOJPEFJHEJM);
			}
			if (!output.streamName.Contains("Private"))
			{
				continue;
			}
			UnityEngine.Object sourceObject = output.sourceObject;
			bool flag = output.streamName.Contains("Private01").Equals(DMMEEGPIEGH);
			if (sourceObject.GetType() == typeof(AnimationTrack))
			{
				((AnimationTrack)sourceObject).muted = !flag;
			}
			if (sourceObject.GetType() == typeof(SkipTimeTrack))
			{
				SkipTimeTrack skipTimeTrack = (SkipTimeTrack)sourceObject;
				if (output.streamName == "Skip_Private01")
				{
					skipTimeTrack.muted = !(!HGJBNJAKENI & DMMEEGPIEGH);
				}
				else
				{
					skipTimeTrack.muted = !flag;
				}
			}
		}
		if (LOFAOOHEHNE)
		{
			GJLMNAGABCP.RebuildGraph();
		}
	}

	private static void CJJHAKIEPNK(PFJJBEMIKFM BLPPMOENDDC, TrackAsset IHHBGAMECID, string EEOJANDGDGI, bool MOOEAIDOGJM, KGHFHDLAKGI HBPIDIGCCAA = null, bool DMMEEGPIEGH = false)
	{
		if (!IHHBGAMECID.muted)
		{
			bool flag = AOOCCFELBIC(IHHBGAMECID.name);
			bool flag2 = NGKMCIIPFPD(IHHBGAMECID.name);
			uint num = (IHHBGAMECID.name.EndsWith("01") ? 1u : 2u);
			bool flag3 = IHHBGAMECID.name.EndsWith("_Unique");
			if (flag3)
			{
				num = (DMMEEGPIEGH ? 1u : 2u);
			}
			if (flag | flag2)
			{
				foreach (TimelineClip clip in IHHBGAMECID.GetClips())
				{
					string text = string.Format(clip.displayName, EEOJANDGDGI);
					if (flag3 && num != 1)
					{
						text += "_N";
					}
					AnimationPlayableAsset pDPDNNHGBML = (AnimationPlayableAsset)clip.asset;
					if (BLPPMOENDDC != null)
					{
						BLPPMOENDDC.LDLOOKIHCMO(new KCLELKKEMOH(pDPDNNHGBML, num, EEOJANDGDGI, text));
					}
					else
					{
						KCLELKKEMOH.PPECPIKNACL(pDPDNNHGBML, num, EEOJANDGDGI, text, MOOEAIDOGJM, HBPIDIGCCAA);
					}
				}
			}
		}
		foreach (TrackAsset childTrack in IHHBGAMECID.GetChildTracks())
		{
			CJJHAKIEPNK(BLPPMOENDDC, childTrack, EEOJANDGDGI, MOOEAIDOGJM, HBPIDIGCCAA, DMMEEGPIEGH);
		}
	}

	public static void MCEFOMKGDNN(PlayableDirector GJLMNAGABCP, string EEOJANDGDGI, bool MOOEAIDOGJM, KGHFHDLAKGI HBPIDIGCCAA = null, bool DMMEEGPIEGH = false)
	{
		foreach (TrackAsset rootTrack in ((TimelineAsset)GJLMNAGABCP.playableAsset).GetRootTracks())
		{
			CJJHAKIEPNK(null, rootTrack, EEOJANDGDGI, MOOEAIDOGJM, HBPIDIGCCAA, DMMEEGPIEGH);
		}
	}

	public static bool MBGPIAIBCJA<T>(PlayableDirector GJLMNAGABCP, T IMBDBDFDNLH, string JANFKIIFBHG = null) where T : UnityEngine.Object
	{
		bool result = false;
		if (GJLMNAGABCP.playableAsset is TimelineAsset timelineAsset)
		{
			Type typeFromHandle = typeof(T);
			foreach (PlayableBinding output in timelineAsset.outputs)
			{
				if (output.sourceObject != null && (string.IsNullOrEmpty(JANFKIIFBHG) || JANFKIIFBHG.Equals(output.sourceObject.name)))
				{
					TrackBindingTypeAttribute trackBindingTypeAttribute = (TrackBindingTypeAttribute)Attribute.GetCustomAttribute(output.sourceObject.GetType(), typeof(TrackBindingTypeAttribute));
					if (trackBindingTypeAttribute != null && trackBindingTypeAttribute.type == typeFromHandle)
					{
						GJLMNAGABCP.SetGenericBinding(output.sourceObject, IMBDBDFDNLH);
						result = true;
					}
				}
			}
		}
		return result;
	}

	public static bool HBIKDBCOJMC(PlayableDirector GJLMNAGABCP, string JANFKIIFBHG)
	{
		if (GJLMNAGABCP.playableAsset is TimelineAsset timelineAsset)
		{
			foreach (PlayableBinding output in timelineAsset.outputs)
			{
				if (output.sourceObject != null && JANFKIIFBHG.Equals(output.sourceObject.name))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void MJICDGNNLIP(PlayableDirector GJLMNAGABCP, UnityEngine.Object IOJPEFJHEJM, string EEOJANDGDGI, bool MOOEAIDOGJM, bool HGJBNJAKENI = false, bool DMMEEGPIEGH = false)
	{
		if (GJLMNAGABCP.playableAsset == null)
		{
			return;
		}
		if (DNJOBBEKJEE.TryGetValue(GJLMNAGABCP.playableAsset, out var value))
		{
			if (!value.DPINEBNONJO)
			{
				value.LBCDGHGLDAP();
			}
		}
		else
		{
			value = new KGHFHDLAKGI(GJLMNAGABCP.playableAsset);
			DNJOBBEKJEE.Add(GJLMNAGABCP.playableAsset, value);
		}
		GJLMNAGABCP.IONIINEHEHI(IOJPEFJHEJM, HGJBNJAKENI, DMMEEGPIEGH, LOFAOOHEHNE: false);
		MCEFOMKGDNN(GJLMNAGABCP, EEOJANDGDGI, MOOEAIDOGJM, value, DMMEEGPIEGH);
		KPLLJFLLNAP(GJLMNAGABCP, EEOJANDGDGI);
		LEKDNFDDCGO(GJLMNAGABCP, IOJPEFJHEJM);
		GJLMNAGABCP.RebuildGraph();
	}

	public static void JMMOCHDFBKJ(PlayableDirector GJLMNAGABCP, TrackAsset IHHBGAMECID, GameObject IOJPEFJHEJM)
	{
		if (!CMJNLHGHFDC(IHHBGAMECID.name))
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = IOJPEFJHEJM.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!skinnedMeshRenderer.name.Contains("_face_lod0"))
			{
				continue;
			}
			Material[] materials = skinnedMeshRenderer.materials;
			foreach (Material material in materials)
			{
				if (material.name.Contains("_faceuber"))
				{
					GJLMNAGABCP.SetGenericBinding(IHHBGAMECID, material);
					return;
				}
			}
		}
	}

	public static void FFDHLLBJDOM(PlayableDirector GJLMNAGABCP, string EEOJANDGDGI, bool MOOEAIDOGJM, KGHFHDLAKGI HBPIDIGCCAA = null, bool DMMEEGPIEGH = false)
	{
		foreach (TrackAsset rootTrack in ((TimelineAsset)GJLMNAGABCP.playableAsset).GetRootTracks())
		{
			OOGAELEGMKG(null, rootTrack, EEOJANDGDGI, MOOEAIDOGJM, HBPIDIGCCAA, DMMEEGPIEGH);
		}
	}

	public static void MGKBIIJEBHN(PlayableDirector GFIGMMNGFAH, GameObject NBMNFGMMBOH)
	{
		foreach (PlayableBinding output in GFIGMMNGFAH.playableAsset.outputs)
		{
			if (output.sourceObject is ModelMaterialTrack)
			{
				GFIGMMNGFAH.SetGenericBinding(output.sourceObject, NBMNFGMMBOH);
			}
		}
	}

	private static KGHFHDLAKGI AHIGCOCGGNB(PlayableDirector GJLMNAGABCP)
	{
		PlayableAsset playableAsset = GJLMNAGABCP.playableAsset;
		if (playableAsset == null)
		{
			GameObject gameObject = GJLMNAGABCP.gameObject;
			Debug.LogError(string.Format("{0}上的脚本{1}的Playable为空！请检查预设！", gameObject, "PlayableDirector"), gameObject);
		}
		if (DNJOBBEKJEE.TryGetValue(playableAsset, out var value))
		{
			if (!value.MAILKJNHCIJ)
			{
				Debug.LogError(string.Format("检测到未正确卸载的{0}{1}", "TimelineAsset", value.MLCGMDINDOK));
				value.DEAGFOOGAHP();
			}
			if (!value.DPINEBNONJO)
			{
				value.LBCDGHGLDAP();
			}
		}
		else
		{
			value = new KGHFHDLAKGI(playableAsset);
			DNJOBBEKJEE.Add(playableAsset, value);
		}
		return value;
	}

	private static bool CMJNLHGHFDC(string JANFKIIFBHG)
	{
		return JANFKIIFBHG.StartsWith("Lounge Model Material Track");
	}

	private static void OOGAELEGMKG(TrackAsset IHHBGAMECID, string EEOJANDGDGI, CFBHFDKHMPL GMACHKFPFDG, OMHMDBKIOKA INHNIEPPOHA = OMHMDBKIOKA.Default)
	{
		if (AOOCCFELBIC(IHHBGAMECID.name) || NGKMCIIPFPD(IHHBGAMECID.name))
		{
			foreach (TimelineClip clip in IHHBGAMECID.GetClips())
			{
				AnimationPlayableAsset animationPlayableAsset = (AnimationPlayableAsset)clip.asset;
				clip.displayName = GGLEKJFCGAJ(clip.displayName);
				uint num = ((INHNIEPPOHA != OMHMDBKIOKA.Default) ? 1u : 2u);
				string text = FFHMEDHDOCG.BPEHGDCOJGL(EEOJANDGDGI);
				string text2 = string.Format(clip.displayName, EEOJANDGDGI);
				if (IHHBGAMECID.name.EndsWith("_Unique") && num != 1)
				{
					text2 += "_N";
				}
				string text3 = "";
				switch (GMACHKFPFDG)
				{
				default:
					text3 = "Assets/ArtsResource/PlayerNonBattle/Nonbattle_Anim/Barrack_Anim/" + EEOJANDGDGI + "/" + text2 + ".anim";
					break;
				case CFBHFDKHMPL.DormTimeline:
					text3 = "Assets/ArtsResource/Player/" + text + "/" + EEOJANDGDGI + "/Animations/" + text2 + ".anim";
					break;
				case CFBHFDKHMPL.AimoTimeline:
					text3 = "Assets/ArtsResource/Player/" + text + "/" + EEOJANDGDGI + "Lobby/" + text2 + ".anim";
					break;
				case CFBHFDKHMPL.UltraSkillTimeline:
				case CFBHFDKHMPL.PreUltraSkillTimeline:
					text3 = "Assets/ArtsResource/Player/" + text + "/" + EEOJANDGDGI + "/Animations_0" + num + "/" + text2 + ".anim";
					break;
				}
				if (GMACHKFPFDG == CFBHFDKHMPL.UltraSkillTimeline || GMACHKFPFDG == CFBHFDKHMPL.PreUltraSkillTimeline)
				{
					animationPlayableAsset.clip = null;
					clip.asset = animationPlayableAsset;
				}
				else if (Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(text3) == null)
				{
					string text4 = IHHBGAMECID.name + "中的" + text2 + "找不到对应的clip";
					if (animationPlayableAsset.clip != null)
					{
						clip.displayName = GGLEKJFCGAJ(animationPlayableAsset.clip.name);
						text4 = text4 + "，当前clip名字为" + animationPlayableAsset.clip.name + "，已进行强制替换，需再运行一次该脚本。";
					}
					Debug.LogError(text4);
				}
				else
				{
					animationPlayableAsset.clip = null;
					clip.asset = animationPlayableAsset;
				}
			}
		}
		foreach (TrackAsset childTrack in IHHBGAMECID.GetChildTracks())
		{
			OOGAELEGMKG(childTrack, EEOJANDGDGI, GMACHKFPFDG);
		}
	}

	public static void ICHNEEJOAPC(PlayableDirector GJLMNAGABCP, uint MFEDIPDEJIO)
	{
		AKLDDIPLEHF.ICHNEEJOAPC(GJLMNAGABCP, new GBPICLDNMDJ
		{
			GEHDGIPELJC = MFEDIPDEJIO
		});
	}

	private static void OOGAELEGMKG(PFJJBEMIKFM BLPPMOENDDC, TrackAsset IHHBGAMECID, string EEOJANDGDGI, CFBHFDKHMPL GMACHKFPFDG, OMHMDBKIOKA INHNIEPPOHA = OMHMDBKIOKA.Default)
	{
		if (!IHHBGAMECID.muted)
		{
			bool flag = AOOCCFELBIC(IHHBGAMECID.name);
			bool flag2 = NGKMCIIPFPD(IHHBGAMECID.name);
			uint num = ((INHNIEPPOHA != OMHMDBKIOKA.Default) ? 1u : 2u);
			if (flag | flag2)
			{
				foreach (TimelineClip clip in IHHBGAMECID.GetClips())
				{
					FFHMEDHDOCG.BPEHGDCOJGL(EEOJANDGDGI);
					string text = string.Format(clip.displayName, EEOJANDGDGI);
					if (IHHBGAMECID.name.EndsWith("_Unique") && num != 1)
					{
						text += "_N";
					}
					AnimationPlayableAsset pDPDNNHGBML = (AnimationPlayableAsset)clip.asset;
					if (BLPPMOENDDC != null)
					{
						BLPPMOENDDC.LDLOOKIHCMO(new KCLELKKEMOH(pDPDNNHGBML, num, EEOJANDGDGI, text));
					}
					else
					{
						KCLELKKEMOH.HCNACLAIJAB(pDPDNNHGBML, num, EEOJANDGDGI, text, GMACHKFPFDG);
					}
				}
			}
		}
		foreach (TrackAsset childTrack in IHHBGAMECID.GetChildTracks())
		{
			OOGAELEGMKG(BLPPMOENDDC, childTrack, EEOJANDGDGI, GMACHKFPFDG, INHNIEPPOHA);
		}
	}

	public static void BFOEEPFICJG(Action JJKNCOLEFOO, PlayableDirector GJLMNAGABCP, string EEOJANDGDGI, bool MOOEAIDOGJM, KGHFHDLAKGI HBPIDIGCCAA = null, bool DMMEEGPIEGH = false)
	{
		TimelineAsset timelineAsset = (TimelineAsset)GJLMNAGABCP.playableAsset;
		PFJJBEMIKFM pFJJBEMIKFM = new PFJJBEMIKFM(GJLMNAGABCP, JJKNCOLEFOO, MOOEAIDOGJM, HBPIDIGCCAA);
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			OOGAELEGMKG(pFJJBEMIKFM, rootTrack, EEOJANDGDGI, MOOEAIDOGJM, HBPIDIGCCAA, DMMEEGPIEGH);
		}
		pFJJBEMIKFM.HCNACLAIJAB();
	}

	public static void FJLLINDMFFE()
	{
		foreach (KeyValuePair<PlayableAsset, KGHFHDLAKGI> item in DNJOBBEKJEE)
		{
			item.Value.LBCDGHGLDAP();
		}
		DNJOBBEKJEE.Clear();
	}

	public static void NAPEBHPKMDG(PlayableDirector GJLMNAGABCP, UnityEngine.Object IOJPEFJHEJM, string EEOJANDGDGI, bool MOOEAIDOGJM, bool HGJBNJAKENI = false, bool DMMEEGPIEGH = false)
	{
		KGHFHDLAKGI hBPIDIGCCAA = AHIGCOCGGNB(GJLMNAGABCP);
		GJLMNAGABCP.IONIINEHEHI(IOJPEFJHEJM, HGJBNJAKENI, DMMEEGPIEGH, LOFAOOHEHNE: false);
		FFDHLLBJDOM(GJLMNAGABCP, EEOJANDGDGI, MOOEAIDOGJM, hBPIDIGCCAA, DMMEEGPIEGH);
		KPLLJFLLNAP(GJLMNAGABCP, EEOJANDGDGI);
		GJLMNAGABCP.RebuildGraph();
	}

	public static void KCEFBHCGMEK(PlayableDirector GJLMNAGABCP, string EEOJANDGDGI, CFBHFDKHMPL GMACHKFPFDG, OMHMDBKIOKA INHNIEPPOHA = OMHMDBKIOKA.Default)
	{
		foreach (TrackAsset rootTrack in ((TimelineAsset)GJLMNAGABCP.playableAsset).GetRootTracks())
		{
			OOGAELEGMKG(rootTrack, EEOJANDGDGI, GMACHKFPFDG, INHNIEPPOHA);
		}
		GJLMNAGABCP.RebuildGraph();
	}

	public static void OGKFLIFCLFL(PlayableDirector GJLMNAGABCP, uint NLCJHAFHLMG)
	{
		if (NLCJHAFHLMG != 0)
		{
			string pHIKJNHGPAA = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG).HACANAMJBIG;
			KPLLJFLLNAP(GJLMNAGABCP, pHIKJNHGPAA);
		}
	}

	public static void BGELHLAHDAK(PlayableDirector GJLMNAGABCP, string EEOJANDGDGI, CFBHFDKHMPL GMACHKFPFDG, OMHMDBKIOKA INHNIEPPOHA = OMHMDBKIOKA.Default)
	{
		FEFCDEBOAAA(GJLMNAGABCP, INHNIEPPOHA);
		FFDHLLBJDOM(GJLMNAGABCP, EEOJANDGDGI, GMACHKFPFDG, INHNIEPPOHA);
		KPLLJFLLNAP(GJLMNAGABCP, EEOJANDGDGI);
		GJLMNAGABCP.RebuildGraph();
	}

	private static void OOGAELEGMKG(PFJJBEMIKFM BLPPMOENDDC, TrackAsset IHHBGAMECID, string EEOJANDGDGI, bool MOOEAIDOGJM, KGHFHDLAKGI HBPIDIGCCAA = null, bool DMMEEGPIEGH = false)
	{
		if (!IHHBGAMECID.muted)
		{
			bool flag = AOOCCFELBIC(IHHBGAMECID.name);
			bool flag2 = NGKMCIIPFPD(IHHBGAMECID.name);
			uint num = (IHHBGAMECID.name.EndsWith("01") ? 1u : 2u);
			bool flag3 = IHHBGAMECID.name.EndsWith("_Unique") || IHHBGAMECID.name.EndsWith("_Special");
			if (flag3)
			{
				num = (DMMEEGPIEGH ? 1u : 2u);
			}
			if (flag | flag2)
			{
				foreach (TimelineClip clip in IHHBGAMECID.GetClips())
				{
					string text = string.Format(clip.displayName, EEOJANDGDGI);
					if (flag3 && num != 1)
					{
						text += "_N";
					}
					AnimationPlayableAsset animationPlayableAsset = (AnimationPlayableAsset)clip.asset;
					if (!(animationPlayableAsset == null))
					{
						if (BLPPMOENDDC != null)
						{
							BLPPMOENDDC.LDLOOKIHCMO(new KCLELKKEMOH(animationPlayableAsset, num, EEOJANDGDGI, text));
						}
						else
						{
							KCLELKKEMOH.HCNACLAIJAB(animationPlayableAsset, num, EEOJANDGDGI, text, MOOEAIDOGJM, HBPIDIGCCAA);
						}
						LoggerHelper.Info($"[动作log自动化专用] 加载了{text}，角色名字{EEOJANDGDGI}，枪盒子类型{num}");
					}
				}
			}
		}
		foreach (TrackAsset childTrack in IHHBGAMECID.GetChildTracks())
		{
			OOGAELEGMKG(BLPPMOENDDC, childTrack, EEOJANDGDGI, MOOEAIDOGJM, HBPIDIGCCAA, DMMEEGPIEGH);
		}
	}

	private static bool AOOCCFELBIC(string JANFKIIFBHG)
	{
		return JANFKIIFBHG.StartsWith("Character");
	}

	public static void FEFCDEBOAAA(PlayableDirector GJLMNAGABCP, OMHMDBKIOKA INHNIEPPOHA = OMHMDBKIOKA.Default)
	{
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (output.streamName.Contains("Private"))
			{
				UnityEngine.Object sourceObject = output.sourceObject;
				Type type = sourceObject.GetType();
				bool flag = output.streamName.EndsWith("Private01");
				if (type == typeof(AnimationTrack))
				{
					AnimationTrack animationTrack = (AnimationTrack)sourceObject;
					bool flag2 = flag == INHNIEPPOHA >= OMHMDBKIOKA.SameWeapon;
					animationTrack.muted = !flag2;
				}
				else if (type == typeof(SkipTimeTrack))
				{
					((SkipTimeTrack)sourceObject).muted = !flag || INHNIEPPOHA == OMHMDBKIOKA.PrivateWeapon;
				}
			}
		}
	}

	public static void KPLLJFLLNAP(PlayableDirector GJLMNAGABCP, string PHIKJNHGPAA)
	{
		if (string.IsNullOrEmpty(PHIKJNHGPAA) || GJLMNAGABCP == null)
		{
			return;
		}
		TimelineAsset timelineAsset = GJLMNAGABCP.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (!outputTrack.name.Contains("PlayerCostumeEffect"))
			{
				continue;
			}
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (clip.asset is LoadEffectClip loadEffectClip)
				{
					loadEffectClip.DLMMFBOMLCK(PHIKJNHGPAA);
				}
			}
		}
	}

	public static void LEKDNFDDCGO(PlayableDirector GJLMNAGABCP, UnityEngine.Object IOJPEFJHEJM)
	{
		GameObject iOJPEFJHEJM = IOJPEFJHEJM as GameObject;
		foreach (TrackAsset outputTrack in ((TimelineAsset)GJLMNAGABCP.playableAsset).GetOutputTracks())
		{
			JMMOCHDFBKJ(GJLMNAGABCP, outputTrack, iOJPEFJHEJM);
			foreach (TrackAsset childTrack in outputTrack.GetChildTracks())
			{
				JMMOCHDFBKJ(GJLMNAGABCP, childTrack, iOJPEFJHEJM);
			}
		}
	}

	private static string GGLEKJFCGAJ(string JNIONEANHGN)
	{
		int num = JNIONEANHGN.IndexOf("_", 0);
		int num2 = JNIONEANHGN.IndexOf("_", num + 1);
		string text = JNIONEANHGN.Substring(0, num + 1);
		string text2 = JNIONEANHGN.Substring(num2, JNIONEANHGN.Length - num2);
		return text + "{0}" + text2;
	}

	public static void CBBIOKLAKDP(PlayableDirector GJLMNAGABCP, bool PLIFPIJGMFO = true)
	{
		PlayableAsset playableAsset = GJLMNAGABCP.playableAsset;
		if (!(playableAsset == null) && DNJOBBEKJEE.TryGetValue(playableAsset, out var value))
		{
			value.DEAGFOOGAHP();
			value.LBCDGHGLDAP();
			DNJOBBEKJEE.Remove(playableAsset);
		}
	}

	public static void PIENFOLEJNE(PlayableDirector GJLMNAGABCP, Action JJKNCOLEFOO, string EEOJANDGDGI, bool GLHCPBIHJAF, uint KLJHMGFHEJD, uint EKJLDBIECKN)
	{
		bool dMMEEGPIEGH = true;
		if (GLHCPBIHJAF)
		{
			dMMEEGPIEGH = Singleton<JPNCPBHPNLA>.Instance.GKPPPLJANMI(KLJHMGFHEJD, EKJLDBIECKN);
		}
		KGHFHDLAKGI hBPIDIGCCAA = AHIGCOCGGNB(GJLMNAGABCP);
		KPLLJFLLNAP(GJLMNAGABCP, EEOJANDGDGI);
		BFOEEPFICJG(JJKNCOLEFOO, GJLMNAGABCP, EEOJANDGDGI, MOOEAIDOGJM: true, hBPIDIGCCAA, dMMEEGPIEGH);
	}

	private static bool NGKMCIIPFPD(string JANFKIIFBHG)
	{
		return JANFKIIFBHG.StartsWith("Camera");
	}
}
