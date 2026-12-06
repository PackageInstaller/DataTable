using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CriWare;
using GF.DarKov;
using LogEngine;
using UnityEngine;

public class DHLHPCMGJBB : NNMDFGDHBIO
{
	[CompilerGenerated]
	private sealed class LGKNJEPMJHM
	{
		public int lifecycleVersion;

		public DHLHPCMGJBB _003C_003E4__this;

		public string requestedSceneKey;

		public LGKNJEPMJHM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void PGIKJIFLMLL(JKABNNJDGBI result)
		{
			if (lifecycleVersion == _003C_003E4__this.MKGBPJGMEJG)
			{
				bool flag = result.OCJLDFIPPNN && DIELJCFGOMJ.AANOMJOAADJ(result.GFEKNIHPIAA, ABJOBFFEDIH.CKKLMEPGEBC);
				_003C_003E4__this.FLFHNOONLCF = flag;
				if (flag)
				{
					_003C_003E4__this.HDPCPJANEKA();
					return;
				}
				_003C_003E4__this.EHDPBBNAGHJ();
				LoggerHelper.Error($"[DarKovEnvironmentAudio][Scene={requestedSceneKey}][Request={result.JHOFKPPGHHH}] " + $"DarKov ACF is not ready, status={result.OFCHBADIANN}, target={result.HAALDLJNEAK}, " + "effective=" + result.GFEKNIHPIAA + ", message=" + result.FDGEILFLDCM);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FLHKJAKBPLK
	{
		public int lifecycleVersion;

		public DHLHPCMGJBB _003C_003E4__this;

		public FLHKJAKBPLK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void NBJLOOFHFFP(JKABNNJDGBI result)
		{
			if (lifecycleVersion == _003C_003E4__this.MKGBPJGMEJG)
			{
				_003C_003E4__this.FLFHNOONLCF = false;
				if (!result.OCJLDFIPPNN || !DIELJCFGOMJ.AANOMJOAADJ(result.GFEKNIHPIAA, ABJOBFFEDIH.OBEOMPAHBIM))
				{
					LoggerHelper.Error($"[DarKovEnvironmentAudio][Request={result.JHOFKPPGHHH}] 普通ACF恢复失败，" + $"status={result.OFCHBADIANN}, target={result.HAALDLJNEAK}, " + "effective=" + result.GFEKNIHPIAA + ", message=" + result.FDGEILFLDCM);
				}
			}
		}
	}

	private const uint EBDIENLMFDG = 202u;

	private const int EHNLKCAJIGI = 9400001;

	private const int GNBMGGJPGGC = 9400002;

	private const float DFHNEEILKOD = 0.2f;

	private const float GAAGAONJHKA = 0.0001f;

	private static readonly string[] EEPPKBNBMNE = new string[1] { "TKV_Hit_Critical" };

	private static readonly string[] LOGKOJIHEHK = new string[1] { "Normal" };

	private static readonly string[] LAKFDLLHDNC = new string[1] { "Critical" };

	private bool FLFHNOONLCF;

	private bool LDJBMNHLPBP;

	private bool AHHNPPAJAPJ;

	private bool BCCKJHIJMPH;

	private int MKGBPJGMEJG;

	private bool MDPCBPDFABE;

	private DarKovPlayerHeightAudioListener MPLIPMOEJHJ;

	private float JFMADOHAOEJ;

	private int PHKENIDCNFO;

	private string CCOPOCDCPHM = string.Empty;

	private DCHNKFPDIKG PJAOHLAENIA;

	private DCHNKFPDIKG PLMPNLFBFCC;

	private DCHNKFPDIKG AGPPHFFMLNE;

	private string JPDEFPGOJOE = string.Empty;

	private IReadOnlyList<LAKLLKAEEEN.HBKKODEOLBO> CALFOFMFBAF;

	private float FIOLHAMAMAD;

	private bool JAHIKMCMBEA;

	private readonly Dictionary<string, DCHNKFPDIKG> GCOLJBLGKJM = new Dictionary<string, DCHNKFPDIKG>();

	private readonly HashSet<string> EIEELIODOGO = new HashSet<string>();

	private readonly List<string> AIFHDLFFHGC = new List<string>();

	private NOOABDAJFFL DHJKKOHIJKG => DMAIBPDOCDD.IIGOBJPAPDM;

	private LAKLLKAEEEN CCJMMDLNFKD => DHJKKOHIJKG?.CNLKFBPNHDP;

	public bool KGAHNAOHNAM => DHJKKOHIJKG?.KGAHNAOHNAM ?? false;

	public bool CIOEGDOAKHL => KGAHNAOHNAM;

	public string KCEAMBKOABH => DHJKKOHIJKG?.NKHIABBNHON ?? string.Empty;

	public string JDMCHFNPDOF => DHJKKOHIJKG?.GBAHFINIFKF ?? string.Empty;

	public string EHKABAIEGEI => DHJKKOHIJKG?.FPPKHJEIHML ?? string.Empty;

	public float MFKMANHONDP => DHJKKOHIJKG?.NBHBMMAOPDM ?? 0f;

	private void JFBAMNAHLPP(NOOABDAJFFL.HJGJBPGBEMN DMKLENDGHAA)
	{
		OFJFEBNGAAO(DMKLENDGHAA.ABINACAJJKD, DMKLENDGHAA.KNIAEGJFBCD);
		DGEPACHCGBM(DMKLENDGHAA.ABINACAJJKD, DMKLENDGHAA.IGANCIMPHNK, DMKLENDGHAA.KNIAEGJFBCD);
	}

	public void EBKKIHOJBOO()
	{
		bool lDJBMNHLPBP = LDJBMNHLPBP;
		EHDPBBNAGHJ();
		LDJBMNHLPBP = lDJBMNHLPBP;
		DHJKKOHIJKG?.CHGDLJDLDPB();
		if (lDJBMNHLPBP)
		{
			OLAAIMNBKHE();
		}
		HDPCPJANEKA();
	}

	private void HDPCPJANEKA()
	{
		if (!AHHNPPAJAPJ && FLFHNOONLCF && LDJBMNHLPBP && CCJMMDLNFKD != null)
		{
			OLAAIMNBKHE();
			AHHNPPAJAPJ = true;
			JFMADOHAOEJ = 0.2f;
		}
	}

	public void JDDBLLKLDCF(GameObject IMJEPJKHLDA, uint CFOJAGIBLJB)
	{
		if (CFOJAGIBLJB == 0)
		{
			NKPCJIMOOLG.NHADPLDNKPF("DarKov武器开火音效ID为空，跳过播放");
			return;
		}
		GICAPNFOIMC(IMJEPJKHLDA, CFOJAGIBLJB);
		GKCJBPOCIJB(IMJEPJKHLDA);
	}

	private void IHHNBGPJBDB(GameObject IMJEPJKHLDA, float HIEIONGJBHK)
	{
		CriWareAudioController.JGDJDMGLLPB(IMJEPJKHLDA, HIEIONGJBHK);
	}

	private void FBEBDEFBJMH()
	{
		if (!MDPCBPDFABE)
		{
			return;
		}
		CriWareAudioController criWareAudioController = CriWareAudioController.IMEHFOJFKKB;
		if (criWareAudioController == null || !criWareAudioController.gameObject.activeInHierarchy || !CriAtomPlugin.IsLibraryInitialized())
		{
			if (MPLIPMOEJHJ != null)
			{
				MPLIPMOEJHJ.GPEJFPNDJJG();
			}
			return;
		}
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		if (MPLIPMOEJHJ == null)
		{
			if (!DarKovPlayerHeightAudioListener.GFHDCDNOHOJ(camera))
			{
				return;
			}
			GameObject gameObject = new GameObject("DarKovPlayerHeightAudioListener");
			gameObject.transform.SetParent(criWareAudioController.transform, worldPositionStays: true);
			gameObject.transform.SetPositionAndRotation(camera.transform.position, camera.transform.rotation);
			MPLIPMOEJHJ = gameObject.AddComponent<DarKovPlayerHeightAudioListener>();
			MPLIPMOEJHJ.enabled = false;
		}
		MPLIPMOEJHJ.MOHBCBPFHOK(camera);
	}

	private void EHDPBBNAGHJ()
	{
		PKMBNFOCICB();
		KCPGINNKBHM();
		AHHNPPAJAPJ = false;
		LDJBMNHLPBP = false;
		JFMADOHAOEJ = 0f;
		PHKENIDCNFO = 0;
		CCOPOCDCPHM = string.Empty;
		CIBNHLBKBOD(ref PJAOHLAENIA);
		CIBNHLBKBOD(ref PLMPNLFBFCC);
		CIBNHLBKBOD(ref AGPPHFFMLNE);
		foreach (KeyValuePair<string, DCHNKFPDIKG> item in GCOLJBLGKJM)
		{
			item.Value?.GCOIBHGFMOC();
		}
		GCOLJBLGKJM.Clear();
		AIFHDLFFHGC.Clear();
		EIEELIODOGO.Clear();
	}

	public void OMLBNCPEGIL(GameObject IMJEPJKHLDA, string JKHGACPNEMP, string NKBLLIDEIHL, bool DFOHHLDOJHC)
	{
		if (!(IMJEPJKHLDA == null))
		{
			CGBMGEDJEOK.GIHGGCIHBLK(9400002, IMJEPJKHLDA, JKHGACPNEMP, NKBLLIDEIHL, EEPPKBNBMNE, DFOHHLDOJHC ? LAKFDLLHDNC : LOGKOJIHEHK);
		}
	}

	private void OLAAIMNBKHE()
	{
		if (!BCCKJHIJMPH && DMAIBPDOCDD.NLLDHFAACJG != null)
		{
			DMAIBPDOCDD.NLLDHFAACJG.GMANLEGEABB.BKLNOBHICGJ(JIFIDFPFLKK);
			BCCKJHIJMPH = true;
			PHKENIDCNFO = DMAIBPDOCDD.NLLDHFAACJG.HJAJDIOHKIK;
			CCOPOCDCPHM = PHKENIDCNFO.ToString();
		}
	}

	internal void FNFMFOPOCAA(Vector3 OPADFCOKLIM, uint FIHOEPPJAIH)
	{
		if (FIHOEPPJAIH == 0)
		{
			FIHOEPPJAIH = 202u;
		}
		PKCNNECNDJB dataById = LKPKEOCIFAI.PKELGAAHMLA.GetDataById(FIHOEPPJAIH);
		if (dataById != null)
		{
			FNFMFOPOCAA(OPADFCOKLIM, dataById.JKHGACPNEMP, dataById.ELNHEKLHDIE);
		}
	}

	public void HCNJGHGAOAL(int CFOJAGIBLJB, GameObject IMJEPJKHLDA)
	{
		if (!(IMJEPJKHLDA == null))
		{
			CGBMGEDJEOK.GIHGGCIHBLK(CFOJAGIBLJB, IMJEPJKHLDA);
		}
	}

	private void GAOCDJBLJNA(ref DCHNKFPDIKG EJEAFLAIJLG, int OPKKHNPBHJN, string BEBMNLFPADE, JGCNHHPKNOH AOOKDDNLFPK, IReadOnlyList<string> NDNECPOPJBM = null, float JMNOIENMPDL = 0f)
	{
		if (OPKKHNPBHJN <= 0)
		{
			CIBNHLBKBOD(ref EJEAFLAIJLG);
		}
		else if (EJEAFLAIJLG == null || EJEAFLAIJLG.CCLNFHBHAFC || EJEAFLAIJLG.KGFHPBMADND != OPKKHNPBHJN || !(EJEAFLAIJLG.OMLJOLDNBOE == BEBMNLFPADE))
		{
			CIBNHLBKBOD(ref EJEAFLAIJLG);
			EGALOFKLMIK(OPKKHNPBHJN, BEBMNLFPADE, AOOKDDNLFPK, ANMLFNFHHLH: false, Vector3.zero, out EJEAFLAIJLG, NDNECPOPJBM, JMNOIENMPDL);
		}
	}

	private void MINNBBAKPLF(float HIEIONGJBHK)
	{
		if (CALFOFMFBAF != null)
		{
			for (int i = 0; i < CALFOFMFBAF.Count; i++)
			{
				LAKLLKAEEEN.HBKKODEOLBO hBKKODEOLBO = CALFOFMFBAF.get_Item(i);
				CriAtomExCategory.SetAisacControl(hBKKODEOLBO.EAFDBBKJPPI, hBKKODEOLBO.JOGMLGOADNO, HIEIONGJBHK);
			}
			FIOLHAMAMAD = HIEIONGJBHK;
			JAHIKMCMBEA = true;
		}
	}

	private static void CIBNHLBKBOD(ref DCHNKFPDIKG EJEAFLAIJLG)
	{
		EJEAFLAIJLG?.GCOIBHGFMOC();
		EJEAFLAIJLG = null;
	}

	public void GKCJBPOCIJB(GameObject IMJEPJKHLDA)
	{
		CriWareAudioController.GOJCDHEMLHH(IMJEPJKHLDA);
	}

	private void JIFIDFPFLKK(int PBOAPBOOKLK)
	{
		PHKENIDCNFO = PBOAPBOOKLK;
		CCOPOCDCPHM = PBOAPBOOKLK.ToString();
	}

	public override void HFDIIEGCJFF()
	{
		FLHKJAKBPLK CS_0024_003C_003E8__locals6 = new FLHKJAKBPLK();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.lifecycleVersion = ++MKGBPJGMEJG;
		GEFBEEAEDOG();
		EHDPBBNAGHJ();
		FLFHNOONLCF = false;
		CriWareAudioController.ICHILDFNFIP(ABJOBFFEDIH.OBEOMPAHBIM, (JKABNNJDGBI result) =>
		{
			if (CS_0024_003C_003E8__locals6.lifecycleVersion == CS_0024_003C_003E8__locals6._003C_003E4__this.MKGBPJGMEJG)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.FLFHNOONLCF = false;
				if (!result.OCJLDFIPPNN || !DIELJCFGOMJ.AANOMJOAADJ(result.GFEKNIHPIAA, ABJOBFFEDIH.OBEOMPAHBIM))
				{
					LoggerHelper.Error($"[DarKovEnvironmentAudio][Request={result.JHOFKPPGHHH}] 普通ACF恢复失败，" + $"status={result.OFCHBADIANN}, target={result.HAALDLJNEAK}, " + "effective=" + result.GFEKNIHPIAA + ", message=" + result.FDGEILFLDCM);
				}
			}
		}, $"DarKovDestroy:Lifecycle={CS_0024_003C_003E8__locals6.lifecycleVersion}");
	}

	private void OFJFEBNGAAO(LAKLLKAEEEN.APJLMLDOBKA FDDMBOMMIPI, float HIEIONGJBHK)
	{
		IReadOnlyList<LAKLLKAEEEN.HBKKODEOLBO> readOnlyList = FDDMBOMMIPI?.CFNLFOMFNPL;
		if (readOnlyList != null && readOnlyList.Count == 0)
		{
			readOnlyList = null;
		}
		string text = ((readOnlyList != null) ? FDDMBOMMIPI.BJHIGAPDGBP : string.Empty);
		if (CALFOFMFBAF != readOnlyList || JPDEFPGOJOE != text)
		{
			PKMBNFOCICB();
			if (readOnlyList != null)
			{
				CALFOFMFBAF = readOnlyList;
				JPDEFPGOJOE = text;
				MINNBBAKPLF(Mathf.Clamp01(HIEIONGJBHK));
			}
		}
		else if (readOnlyList != null)
		{
			float num = Mathf.Clamp01(HIEIONGJBHK);
			if (!JAHIKMCMBEA || !(Mathf.Abs(FIOLHAMAMAD - num) <= 0.0001f))
			{
				MINNBBAKPLF(num);
			}
		}
	}

	private bool EGALOFKLMIK(int CFOJAGIBLJB, string JJHIEGJDPCP, JGCNHHPKNOH AOOKDDNLFPK, bool ANMLFNFHHLH, Vector3 OPADFCOKLIM, out DCHNKFPDIKG EJEAFLAIJLG, IReadOnlyList<string> NDNECPOPJBM = null, float JMNOIENMPDL = 0f)
	{
		string item = string.Concat(AOOKDDNLFPK, ":", JJHIEGJDPCP, ":", CFOJAGIBLJB);
		if (EIEELIODOGO.Contains(item))
		{
			EJEAFLAIJLG = null;
			return false;
		}
		if (DCHNKFPDIKG.HLCMLHODOEA(CFOJAGIBLJB, JJHIEGJDPCP, AOOKDDNLFPK, ANMLFNFHHLH, OPADFCOKLIM, NDNECPOPJBM, JMNOIENMPDL, out EJEAFLAIJLG, out var PGJKIKKCAPJ))
		{
			return true;
		}
		if (EIEELIODOGO.Add(item))
		{
			LoggerHelper.Error($"[DarKovEnvironmentAudio][Scene={DHJKKOHIJKG?.LCIAAIMEJFD}][{AOOKDDNLFPK}:{JJHIEGJDPCP}][audioId={CFOJAGIBLJB}] Voice creation failed: {PGJKIKKCAPJ}");
		}
		return false;
	}

	public void AEBNKBJOANK(GameObject IMJEPJKHLDA, out string JKHGACPNEMP, out string NKBLLIDEIHL)
	{
		JKHGACPNEMP = "TKV_CharacterGun";
		NKBLLIDEIHL = (CIOEGDOAKHL ? "In" : "Out");
	}

	public void FNFMFOPOCAA(Vector3 OPADFCOKLIM, string JKHGACPNEMP, string NKBLLIDEIHL)
	{
		CGBMGEDJEOK.NKOKCJFCDPD(9400001, OPADFCOKLIM, JKHGACPNEMP, NKBLLIDEIHL);
	}

	public override void DMACILDKJIL()
	{
		MDPCBPDFABE = true;
		FBEBDEFBJMH();
		LDJBMNHLPBP = true;
		OLAAIMNBKHE();
		HDPCPJANEKA();
		CGBMGEDJEOK.FHDBJEBELGP(229);
	}

	private void PKMBNFOCICB()
	{
		if (CALFOFMFBAF != null)
		{
			for (int i = 0; i < CALFOFMFBAF.Count; i++)
			{
				LAKLLKAEEEN.HBKKODEOLBO hBKKODEOLBO = CALFOFMFBAF.get_Item(i);
				CriAtomExCategory.SetAisacControl(hBKKODEOLBO.EAFDBBKJPPI, hBKKODEOLBO.JOGMLGOADNO, 0f);
			}
		}
		JPDEFPGOJOE = string.Empty;
		CALFOFMFBAF = null;
		FIOLHAMAMAD = 0f;
		JAHIKMCMBEA = false;
	}

	public void OMLBNCPEGIL(GameObject IMJEPJKHLDA, long AHAHJBOGLBC, bool DFOHHLDOJHC)
	{
		if (!(IMJEPJKHLDA == null) && AHAHJBOGLBC > 0)
		{
			AKLAGOLEIHA dataById = LKPKEOCIFAI.OPKPEDKEHAF.GetDataById(AHAHJBOGLBC, ignoreEmpty: true);
			if (dataById != null && !string.IsNullOrEmpty(dataById.KBEPBBADHGN) && !string.IsNullOrEmpty(dataById.MJOCEGMKOED))
			{
				OMLBNCPEGIL(IMJEPJKHLDA, dataById.KBEPBBADHGN, dataById.MJOCEGMKOED, DFOHHLDOJHC);
			}
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		FBEBDEFBJMH();
		NOOABDAJFFL.HJGJBPGBEMN dMKLENDGHAA = DHJKKOHIJKG?.KPLBHDKBGBK ?? default(NOOABDAJFFL.HJGJBPGBEMN);
		if (dMKLENDGHAA.ACNMBCGFDHN && CCJMMDLNFKD != null && AHHNPPAJAPJ)
		{
			JFBAMNAHLPP(dMKLENDGHAA);
			JFMADOHAOEJ += PHLIBECGKMO;
			if (!(JFMADOHAOEJ < 0.2f))
			{
				JFMADOHAOEJ = 0f;
				NFJJBLDAAOG(dMKLENDGHAA.JCPECDOIIMB);
			}
		}
	}

	private void NFJJBLDAAOG(Vector3 GLALOEKLOMI)
	{
		LAKLLKAEEEN lAKLLKAEEEN = CCJMMDLNFKD;
		if (lAKLLKAEEEN == null)
		{
			return;
		}
		for (int i = 0; i < lAKLLKAEEEN.OPDPKCGMMFM.Count; i++)
		{
			LAKLLKAEEEN.OAKJIBNKJCA oAKJIBNKJCA = lAKLLKAEEEN.OPDPKCGMMFM.get_Item(i);
			for (int j = 0; j < oAKJIBNKJCA.IJKEAFKNBND.Count; j++)
			{
				LAKLLKAEEEN.EGEFGOANFGP eGEFGOANFGP = oAKJIBNKJCA.IJKEAFKNBND.get_Item(j);
				string text = oAKJIBNKJCA.BJHIGAPDGBP + "/" + eGEFGOANFGP.BJHIGAPDGBP;
				float sqrMagnitude = (GLALOEKLOMI - eGEFGOANFGP.BMPKMJAHGJB).sqrMagnitude;
				if (GCOLJBLGKJM.TryGetValue(text, out var value))
				{
					if (sqrMagnitude > oAKJIBNKJCA.HDJBNEEPBMK)
					{
						value.GCOIBHGFMOC();
						AIFHDLFFHGC.Add(text);
					}
				}
				else if (sqrMagnitude <= oAKJIBNKJCA.NBNFBGAJJNN && EGALOFKLMIK(oAKJIBNKJCA.KGFHPBMADND, text, JGCNHHPKNOH.Point, ANMLFNFHHLH: true, eGEFGOANFGP.BMPKMJAHGJB, out value))
				{
					GCOLJBLGKJM.Add(text, value);
				}
			}
		}
		for (int k = 0; k < AIFHDLFFHGC.Count; k++)
		{
			GCOLJBLGKJM.Remove(AIFHDLFFHGC.get_Item(k));
		}
		AIFHDLFFHGC.Clear();
	}

	private void GEFBEEAEDOG()
	{
		MDPCBPDFABE = false;
		DarKovPlayerHeightAudioListener mPLIPMOEJHJ = MPLIPMOEJHJ;
		MPLIPMOEJHJ = null;
		if (!(mPLIPMOEJHJ == null))
		{
			mPLIPMOEJHJ.GPEJFPNDJJG();
			Object.Destroy(mPLIPMOEJHJ.gameObject);
		}
	}

	private void DGEPACHCGBM(LAKLLKAEEEN.APJLMLDOBKA HDGODABGPJC, LAKLLKAEEEN.FIOEMDJBPPH FHPEIBHNCNJ, float LFGAIHBPHEB)
	{
		int value = 0;
		CCJMMDLNFKD.AINGAENHJEI.TryGetValue(PHKENIDCNFO, out value);
		GAOCDJBLJNA(ref PJAOHLAENIA, value, CCOPOCDCPHM, JGCNHHPKNOH.Weather);
		GAOCDJBLJNA(ref PLMPNLFBFCC, FHPEIBHNCNJ?.KGFHPBMADND ?? 0, (FHPEIBHNCNJ != null) ? FHPEIBHNCNJ.BJHIGAPDGBP : string.Empty, JGCNHHPKNOH.Area);
		GAOCDJBLJNA(ref AGPPHFFMLNE, HDGODABGPJC?.KGFHPBMADND ?? 0, (HDGODABGPJC != null) ? HDGODABGPJC.BJHIGAPDGBP : string.Empty, JGCNHHPKNOH.Room, HDGODABGPJC?.BJCEPHEDLFN, LFGAIHBPHEB);
		if (HDGODABGPJC != null && AGPPHFFMLNE != null)
		{
			AGPPHFFMLNE.OJDDDGOALMN(LFGAIHBPHEB);
		}
	}

	public override void BIAFEHHDHEF()
	{
		LGKNJEPMJHM CS_0024_003C_003E8__locals13 = new LGKNJEPMJHM();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.lifecycleVersion = ++MKGBPJGMEJG;
		GEFBEEAEDOG();
		EHDPBBNAGHJ();
		FLFHNOONLCF = false;
		CS_0024_003C_003E8__locals13.requestedSceneKey = DHJKKOHIJKG?.LCIAAIMEJFD;
		if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals13.requestedSceneKey))
		{
			CS_0024_003C_003E8__locals13.requestedSceneKey = "unavailable";
		}
		CriWareAudioController.ICHILDFNFIP(ABJOBFFEDIH.CKKLMEPGEBC, (JKABNNJDGBI result) =>
		{
			if (CS_0024_003C_003E8__locals13.lifecycleVersion == CS_0024_003C_003E8__locals13._003C_003E4__this.MKGBPJGMEJG)
			{
				bool flag = result.OCJLDFIPPNN && DIELJCFGOMJ.AANOMJOAADJ(result.GFEKNIHPIAA, ABJOBFFEDIH.CKKLMEPGEBC);
				CS_0024_003C_003E8__locals13._003C_003E4__this.FLFHNOONLCF = flag;
				if (flag)
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.HDPCPJANEKA();
				}
				else
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.EHDPBBNAGHJ();
					LoggerHelper.Error($"[DarKovEnvironmentAudio][Scene={CS_0024_003C_003E8__locals13.requestedSceneKey}][Request={result.JHOFKPPGHHH}] " + $"DarKov ACF is not ready, status={result.OFCHBADIANN}, target={result.HAALDLJNEAK}, " + "effective=" + result.GFEKNIHPIAA + ", message=" + result.FDGEILFLDCM);
				}
			}
		}, $"DarKovPreLoad:Scene={CS_0024_003C_003E8__locals13.requestedSceneKey}:Lifecycle={CS_0024_003C_003E8__locals13.lifecycleVersion}");
	}

	private void KCPGINNKBHM()
	{
		if (BCCKJHIJMPH)
		{
			if (DMAIBPDOCDD.NLLDHFAACJG != null)
			{
				DMAIBPDOCDD.NLLDHFAACJG.GMANLEGEABB.MODICEEOPPK(JIFIDFPFLKK);
			}
			BCCKJHIJMPH = false;
		}
	}

	public void GICAPNFOIMC(GameObject IMJEPJKHLDA, uint CFOJAGIBLJB)
	{
		AEBNKBJOANK(IMJEPJKHLDA, out var JKHGACPNEMP, out var NKBLLIDEIHL);
		CGBMGEDJEOK.FOCAJLGDIHB((int)CFOJAGIBLJB, IMJEPJKHLDA, null, 0, 1, 1f, JKHGACPNEMP, NKBLLIDEIHL);
	}
}
