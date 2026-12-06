using System.Collections.Generic;
using CommonFrameWork;
using CriTimeline.Atom;
using CriWare;
using UnityEngine;
using UnityEngine.Playables;

public class BMBOHINFALC : PlayableBehaviour
{
	public CriAtomTriggerAsset LPGLJLFKGKP;

	public bool MOKCMBDJAIA;

	public GameObject MCBHLKJFKEK;

	public PlayableDirector AOCHLPLMAOP;

	public BOKIHGAIAGG BHJDOHAKMLE;

	private const long MFAPHFPAAMI = 0L;

	private bool LDNDHKMHBNL;

	private List<CriAtomExPlayback> AAFPDKOJDJL;

	private bool BGLBBMEPHEH;

	private GameObject GPBHNJFINOF;

	private string[] LPKBOJOOFAM;

	private string[] IMLNNOPBLCD;

	private string[] LFKBAIIHIBI;

	private string[] BGDJKLJFFFI;

	private void JHDCGCOPFNI()
	{
		if (AAFPDKOJDJL == null)
		{
			return;
		}
		foreach (CriAtomExPlayback item in AAFPDKOJDJL)
		{
			item.Stop();
		}
		AAFPDKOJDJL.Clear();
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		JHDCGCOPFNI();
	}

	private void AGBCDKKEOAJ(bool KCILNKKMMAA)
	{
		if (AAFPDKOJDJL == null)
		{
			return;
		}
		foreach (CriAtomExPlayback item in AAFPDKOJDJL)
		{
			if (KCILNKKMMAA)
			{
				item.Pause();
			}
			else
			{
				item.Resume(CriAtomEx.ResumeMode.PausedPlayback);
			}
		}
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		AGBCDKKEOAJ(KCILNKKMMAA: false);
		if (!(LPGLJLFKGKP != null) || LPGLJLFKGKP.audioId == 0 || !Application.isPlaying || (!LPGLJLFKGKP.isLoopTimeline && BGLBBMEPHEH))
		{
			return;
		}
		BGLBBMEPHEH = true;
		BOKIHGAIAGG bOKIHGAIAGG = (MOKCMBDJAIA ? BHJDOHAKMLE : LPGLJLFKGKP.SkillTimelineIns);
		uint aOFNGAPGDJK = LPGLJLFKGKP.audioWeaponTypeId;
		uint[] array = LPGLJLFKGKP.audioWeaponPartTypeId;
		uint lCNCFIPHIMH = LPGLJLFKGKP.audioWeaponSkinId;
		List<uint> list = LPGLJLFKGKP.audioWeaponPartSkinId;
		GameObject gameObject = LPGLJLFKGKP.sourceObject;
		int audioId = LPGLJLFKGKP.audioId;
		if (bOKIHGAIAGG != null && bOKIHGAIAGG.HMCIPCHCCCH != null)
		{
			GDEKFHEBPLB gDEKFHEBPLB = bOKIHGAIAGG.HMCIPCHCCCH;
			if (gDEKFHEBPLB.HDNOFLPMLOE is OIHCGDHOFOO)
			{
				PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(audioId, ignoreEmpty: true);
				if (dataById != null && dataById.NLCEOGLCJCH == GOOHDNDEOJK.CharacterVoice)
				{
					return;
				}
			}
			HGMCBKNLAEM hGMCBKNLAEM = gDEKFHEBPLB.MAGNLEIPGKK;
			if (hGMCBKNLAEM != null)
			{
				aOFNGAPGDJK = hGMCBKNLAEM.KKMHHJBOLMF();
				array = hGMCBKNLAEM.DECHNIFBANJ();
				lCNCFIPHIMH = hGMCBKNLAEM.BJBBGOFLBJE;
				list = hGMCBKNLAEM.FHEPNMNJANI();
			}
		}
		HMPMFFELAPA.KPCECKEDIJD(aOFNGAPGDJK, lCNCFIPHIMH, out var NEIECDLMAOC, out var LIGKODKEHFE);
		int num = 1;
		MINFKMCIPBJ dataById2 = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(num, ignoreEmpty: true);
		string text = ((dataById2 == null) ? string.Empty : dataById2.JKHGACPNEMP);
		string text2 = ((dataById2 == null) ? string.Empty : dataById2.ELNHEKLHDIE);
		if (array != null && array.Length != 0)
		{
			int num2 = array.Length;
			string[] lPKBOJOOFAM = LPKBOJOOFAM;
			if (lPKBOJOOFAM == null || lPKBOJOOFAM.Length != num2)
			{
				LPKBOJOOFAM = new string[num2];
			}
			string[] iMLNNOPBLCD = IMLNNOPBLCD;
			if (iMLNNOPBLCD == null || iMLNNOPBLCD.Length != num2)
			{
				IMLNNOPBLCD = new string[num2];
			}
			for (int i = 0; i < num2; i++)
			{
				uint oBPCDBEKMAJ = array[i];
				uint nBILAPPPOIN = ((list != null && list.Count > i) ? list.get_Item(i) : 0u);
				HMPMFFELAPA.BKNDLJMLFAO(oBPCDBEKMAJ, nBILAPPPOIN, out var MAIOGAJDLBD, out var GKEEAHPHADA);
				LPKBOJOOFAM[i] = (string.IsNullOrEmpty(MAIOGAJDLBD) ? text : MAIOGAJDLBD);
				IMLNNOPBLCD[i] = (string.IsNullOrEmpty(GKEEAHPHADA) ? text2 : GKEEAHPHADA);
			}
		}
		else
		{
			if (LFKBAIIHIBI == null)
			{
				LFKBAIIHIBI = new string[1] { text };
			}
			if (BGDJKLJFFFI == null)
			{
				BGDJKLJFFFI = new string[1] { text2 };
			}
			LPKBOJOOFAM = LFKBAIIHIBI;
			IMLNNOPBLCD = BGDJKLJFFFI;
		}
		if (MOKCMBDJAIA && CGBMGEDJEOK.BIKDKDKMMAF(audioId, out var BEBFPFAFNNB) && BEBFPFAFNNB == PIHHLFFNOCK.Voice)
		{
			LDNDHKMHBNL = true;
			if (AAFPDKOJDJL == null)
			{
				AAFPDKOJDJL = new List<CriAtomExPlayback>();
			}
			CGBMGEDJEOK.BIGFBIMBBLH(audioId, out var HEBLKCKHGKI, out BEBFPFAFNNB);
			CGBMGEDJEOK.FHNOAKBJLBJ(audioId, HEBLKCKHGKI, AOCHLPLMAOP, MCBHLKJFKEK, 0L, NEIECDLMAOC, LIGKODKEHFE, AAFPDKOJDJL, LPKBOJOOFAM, IMLNNOPBLCD);
			return;
		}
		if (gameObject == null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB != null)
			{
				OPAIOHOAACK oPAIOHOAACK = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.OCBKAFDGGAJ();
				if (oPAIOHOAACK != OPAIOHOAACK.Battle && oPAIOHOAACK != OPAIOHOAACK.DarkSpace)
				{
					Camera main = Camera.main;
					if (main != null)
					{
						gameObject = main.gameObject;
					}
				}
				else
				{
					gameObject = NKKIJGDCLGA.NKAPEHMHMDB.gameObject;
				}
			}
			else
			{
				gameObject = NKKIJGDCLGA.NKAPEHMHMDB.gameObject;
			}
		}
		if ((bool)DebugCenter.Instance && DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable))
		{
			if (bOKIHGAIAGG == null)
			{
				_ = string.Empty;
			}
			else
			{
				bOKIHGAIAGG.ToString();
			}
		}
		CGBMGEDJEOK.FPONFGEEMIP(audioId, GPBHNJFINOF = JCEOLIPFFMK(gameObject), AOCHLPLMAOP, MCBHLKJFKEK, 0L, NEIECDLMAOC, LIGKODKEHFE, LPKBOJOOFAM, IMLNNOPBLCD);
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (AOCHLPLMAOP != null && AOCHLPLMAOP.state == PlayState.Paused)
		{
			AGBCDKKEOAJ(KCILNKKMMAA: true);
		}
	}

	private GameObject JCEOLIPFFMK(GameObject GMGFIDINPKJ)
	{
		if (!LPGLJLFKGKP.ignoreSourceObject)
		{
			return GMGFIDINPKJ;
		}
		return null;
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		if (LDNDHKMHBNL || (MOKCMBDJAIA && LPGLJLFKGKP != null && CGBMGEDJEOK.BIKDKDKMMAF(LPGLJLFKGKP.audioId, out var BEBFPFAFNNB) && BEBFPFAFNNB == PIHHLFFNOCK.Voice))
		{
			JHDCGCOPFNI();
		}
		else if (LPGLJLFKGKP != null && LPGLJLFKGKP.stopAudioWhenTimelineStop)
		{
			CGBMGEDJEOK.OJMKMFCLKOJ(LPGLJLFKGKP.audioId, GPBHNJFINOF, AOCHLPLMAOP, MCBHLKJFKEK, 0L);
		}
	}
}
