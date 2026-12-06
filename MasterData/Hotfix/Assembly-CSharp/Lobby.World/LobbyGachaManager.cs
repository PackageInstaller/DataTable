using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lobby.World;

public class LobbyGachaManager : MonoSingleton<LobbyGachaManager>
{
	public static bool needPlayTimeline;

	public PlayableDirector playableDirector;

	private KeyframeEventEmitter IFDHHLICEKL;

	public GameObject oneGo;

	public GameObject tenGo;

	public List<SkinnedMeshRenderer> oneMeshRenders;

	public List<SkinnedMeshRenderer> tenMeshRenders;

	private List<PGCEMCDNEJI> IACBPLCLAPG;

	private bool IEHFALEJFNN;

	private Dictionary<Transform, bool> LNIPGAEPGLP = new Dictionary<Transform, bool>();

	public Material colorfulMaterial;

	public Material goldMaterial;

	public Material purpleMaterial;

	public Material whiteMaterial;

	private double IDBPBJDPCMF;

	public float triggerBeforeEnd = 0.2f;

	private bool JACGBICBJEK;

	private void JMCLBHALJAC()
	{
		foreach (KeyValuePair<Transform, bool> item in LNIPGAEPGLP)
		{
			item.Key.gameObject.KJKHOEOBEPE(item.Value);
		}
	}

	private void BJMHHKALLOJ(string FCMKJABEDAA)
	{
		OELFPJFHGOM();
	}

	private int KKDEEFDHFBM(OIJFLKHENML OEDJAIAEONJ)
	{
		int result = OEDJAIAEONJ.LLHOLOLDGHL;
		DBMCFCHIPCG dataById = LKPKEOCIFAI.OAADKCHOIIE.GetDataById(OEDJAIAEONJ.IHCHOJFOAAJ);
		if (dataById != null)
		{
			result = (int)dataById.LLHOLOLDGHL;
		}
		return result;
	}

	[CompilerGenerated]
	private int LJNMIIDHOGI(PGCEMCDNEJI MDLJCPCEJCM, PGCEMCDNEJI JNMGEKPDOCF)
	{
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(MDLJCPCEJCM.HFECNFHCGGM);
		OIJFLKHENML oEDJAIAEONJ2 = HOMJKCMHFCE.OMFPOKKFHHO(JNMGEKPDOCF.HFECNFHCGGM);
		return KKDEEFDHFBM(oEDJAIAEONJ2).CompareTo(KKDEEFDHFBM(oEDJAIAEONJ));
	}

	private TrackAsset GANMDGFLBHF(string JANFKIIFBHG)
	{
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (timelineAsset != null)
		{
			foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
			{
				if (rootTrack.name == JANFKIIFBHG)
				{
					return rootTrack;
				}
			}
		}
		return null;
	}

	private void Update()
	{
		if (playableDirector != null && playableDirector.playableAsset != null)
		{
			double duration = playableDirector.playableAsset.duration;
			double time = playableDirector.time;
			double num = duration - (double)triggerBeforeEnd;
			if (time >= num && !JACGBICBJEK)
			{
				KPDPGKGAPMF();
				JACGBICBJEK = true;
			}
			if (time < num)
			{
				JACGBICBJEK = false;
			}
		}
	}

	private List<TrackAsset> DDMKHEOOABO(string ODJCMCFCABD)
	{
		List<TrackAsset> list = new List<TrackAsset>();
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (timelineAsset != null)
		{
			foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
			{
				if (rootTrack.name.EndsWith(ODJCMCFCABD))
				{
					list.Add(rootTrack);
				}
			}
		}
		return list;
	}

	private void KPDPGKGAPMF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnGachaTimelineFinished, this, null);
	}

	private List<TrackAsset> KIELDAPPBBI(string JANFKIIFBHG)
	{
		List<TrackAsset> list = new List<TrackAsset>();
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (timelineAsset != null)
		{
			foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
			{
				if (rootTrack.name == JANFKIIFBHG)
				{
					list.Add(rootTrack);
				}
				foreach (TrackAsset childTrack in rootTrack.GetChildTracks())
				{
					if (childTrack.name == JANFKIIFBHG)
					{
						list.Add(childTrack);
					}
				}
			}
		}
		return list;
	}

	[CompilerGenerated]
	private void HBEKJBMPAHI()
	{
		OELFPJFHGOM();
		if (IDBPBJDPCMF > 0.0)
		{
			playableDirector.time = IDBPBJDPCMF;
			return;
		}
		double time = playableDirector.playableAsset.duration - (double)triggerBeforeEnd;
		playableDirector.time = time;
	}

	public override void Awake()
	{
		base.Awake();
		Transform[] componentsInChildren = playableDirector.GetComponentsInChildren<Transform>(includeInactive: true);
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				LNIPGAEPGLP.set_Item(componentsInChildren[i], componentsInChildren[i].gameObject.activeSelf);
			}
		}
		IFDHHLICEKL = playableDirector.gameObject.GGIKAPJFCNL<KeyframeEventEmitter>();
		IFDHHLICEKL.BJMHHKALLOJ += BJMHHKALLOJ;
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (timelineAsset != null)
		{
			MarkerTrack markerTrack = timelineAsset.markerTrack;
			if (markerTrack != null)
			{
				foreach (IMarker marker in markerTrack.GetMarkers())
				{
					if (marker is KeyframeMarker)
					{
						IDBPBJDPCMF = marker.time;
						break;
					}
				}
			}
		}
		playableDirector.extrapolationMode = DirectorWrapMode.Hold;
		playableDirector.playOnAwake = false;
		playableDirector.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void PDNJDHNIIGA()
	{
		if (!needPlayTimeline)
		{
			return;
		}
		needPlayTimeline = false;
		RepeatedField<PGCEMCDNEJI> repeatedField = Singleton<HAICIEFCEOB>.Instance.IACBPLCLAPG;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnGachaTimelineFinished, this, null);
			return;
		}
		JMCLBHALJAC();
		GMGBEMGBALK.EAOPHKOBHBM lCHDHKPOFMB = new GMGBEMGBALK.EAOPHKOBHBM(GMGBEMGBALK.AGFDCMAILDC.LobbyGacha, () =>
		{
			OELFPJFHGOM();
			if (IDBPBJDPCMF > 0.0)
			{
				playableDirector.time = IDBPBJDPCMF;
			}
			else
			{
				double time = playableDirector.playableAsset.duration - (double)triggerBeforeEnd;
				playableDirector.time = time;
			}
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		IACBPLCLAPG = repeatedField.ToList();
		IACBPLCLAPG.Sort((PGCEMCDNEJI MDLJCPCEJCM, PGCEMCDNEJI JNMGEKPDOCF) =>
		{
			OIJFLKHENML oEDJAIAEONJ2 = HOMJKCMHFCE.OMFPOKKFHHO(MDLJCPCEJCM.HFECNFHCGGM);
			OIJFLKHENML oEDJAIAEONJ3 = HOMJKCMHFCE.OMFPOKKFHHO(JNMGEKPDOCF.HFECNFHCGGM);
			return KKDEEFDHFBM(oEDJAIAEONJ3).CompareTo(KKDEEFDHFBM(oEDJAIAEONJ2));
		});
		IEHFALEJFNN = IACBPLCLAPG.Count == 1;
		oneGo.JMHGAPHAOEO(IEHFALEJFNN);
		tenGo.JMHGAPHAOEO(!IEHFALEJFNN);
		List<TrackAsset> list = DDMKHEOOABO("_One");
		List<TrackAsset> list2 = DDMKHEOOABO("_Ten");
		foreach (TrackAsset item in list)
		{
			item.muted = !IEHFALEJFNN;
		}
		foreach (TrackAsset item2 in list2)
		{
			item2.muted = IEHFALEJFNN;
		}
		List<TrackAsset> cMCNGEHDEGG = KIELDAPPBBI("Colorful");
		List<TrackAsset> cMCNGEHDEGG2 = KIELDAPPBBI("Golden");
		List<TrackAsset> cMCNGEHDEGG3 = KIELDAPPBBI("Purple");
		List<TrackAsset> cMCNGEHDEGG4 = KIELDAPPBBI("White");
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(IACBPLCLAPG.get_Item(0).HFECNFHCGGM);
		int num = KKDEEFDHFBM(oEDJAIAEONJ);
		if (num >= 6)
		{
			LPCBDCNOGBP(cMCNGEHDEGG, FDKIAGLGPJB: false);
			LPCBDCNOGBP(cMCNGEHDEGG2, FDKIAGLGPJB: true);
			LPCBDCNOGBP(cMCNGEHDEGG3, FDKIAGLGPJB: true);
			LPCBDCNOGBP(cMCNGEHDEGG4, FDKIAGLGPJB: true);
		}
		else
		{
			switch (num)
			{
			case 5:
				LPCBDCNOGBP(cMCNGEHDEGG, FDKIAGLGPJB: true);
				LPCBDCNOGBP(cMCNGEHDEGG2, FDKIAGLGPJB: false);
				LPCBDCNOGBP(cMCNGEHDEGG3, FDKIAGLGPJB: true);
				LPCBDCNOGBP(cMCNGEHDEGG4, FDKIAGLGPJB: true);
				break;
			case 4:
				LPCBDCNOGBP(cMCNGEHDEGG, FDKIAGLGPJB: true);
				LPCBDCNOGBP(cMCNGEHDEGG2, FDKIAGLGPJB: true);
				LPCBDCNOGBP(cMCNGEHDEGG3, FDKIAGLGPJB: false);
				LPCBDCNOGBP(cMCNGEHDEGG4, FDKIAGLGPJB: true);
				break;
			default:
				LPCBDCNOGBP(cMCNGEHDEGG, FDKIAGLGPJB: true);
				LPCBDCNOGBP(cMCNGEHDEGG2, FDKIAGLGPJB: true);
				LPCBDCNOGBP(cMCNGEHDEGG3, FDKIAGLGPJB: true);
				LPCBDCNOGBP(cMCNGEHDEGG4, FDKIAGLGPJB: false);
				break;
			}
		}
		playableDirector.RebuildGraph();
		KAJOLFJNBCO();
		playableDirector.time = 0.0;
		playableDirector.Play();
	}

	private void KAJOLFJNBCO()
	{
		List<SkinnedMeshRenderer> list = (IEHFALEJFNN ? oneMeshRenders : tenMeshRenders);
		for (int i = 0; i < list.Count && i < IACBPLCLAPG.Count; i++)
		{
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(IACBPLCLAPG.get_Item(i).HFECNFHCGGM);
			int num = KKDEEFDHFBM(oEDJAIAEONJ);
			if (num >= 6)
			{
				list.get_Item(i).material = colorfulMaterial;
				continue;
			}
			switch (num)
			{
			case 5:
				list.get_Item(i).material = goldMaterial;
				break;
			case 4:
				list.get_Item(i).material = purpleMaterial;
				break;
			default:
				list.get_Item(i).material = whiteMaterial;
				break;
			}
		}
	}

	private TrackAsset HONKJGBIABI(TrackAsset LIMALJKEFIK, string DEECNIJOKEH)
	{
		if (LIMALJKEFIK == null)
		{
			return null;
		}
		foreach (TrackAsset childTrack in LIMALJKEFIK.GetChildTracks())
		{
			if (childTrack.name == DEECNIJOKEH)
			{
				return childTrack;
			}
		}
		return null;
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (IFDHHLICEKL != null)
		{
			IFDHHLICEKL.BJMHHKALLOJ -= BJMHHKALLOJ;
		}
	}

	private void OELFPJFHGOM()
	{
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GMGBEMGBALK>(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.GIMHJEHLCLM();
	}

	private void LPCBDCNOGBP(List<TrackAsset> CMCNGEHDEGG, bool FDKIAGLGPJB)
	{
		foreach (TrackAsset item in CMCNGEHDEGG)
		{
			item.muted = FDKIAGLGPJB;
		}
	}
}
