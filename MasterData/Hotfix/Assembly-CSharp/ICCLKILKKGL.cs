using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Darkov.Common;
using UnityEngine;

public sealed class ICCLKILKKGL
{
	private const float BJENHKJFHMF = 0.1f;

	private const float COIEFAPHLLM = 0.15f;

	private const float INIDBCKPLIJ = 1f;

	private static readonly ICCLKILKKGL MHOJJOCEKBK = new ICCLKILKKGL(new PMMCCMOAHPE(), new CHPLLEDBPLA());

	private readonly FHOIBDBJCAK JBOKCKBCDFF;

	private readonly NPNMHECBEOO NHDLKNHGFMJ;

	private readonly List<DarkovMapRegionConfig> LOMFGDDLCLB = new List<DarkovMapRegionConfig>(8);

	private readonly Dictionary<uint, DarkovMapRegionConfig> ELPJIMFCBOG = new Dictionary<uint, DarkovMapRegionConfig>();

	private readonly List<KCENGHNLNHD> LMGLMPFLKHD = new List<KCENGHNLNHD>(128);

	private readonly HashSet<uint> OHCCIIJABJB = new HashSet<uint>();

	private uint NLLOMKBHNHA;

	private ulong EPJCMMNDOLK;

	private bool KENAHNJIHDF;

	private uint OCAGLENAHND;

	private float DCBHPCICPAJ;

	private float JODMHGAEKLN;

	private uint HEKEAONCCKF;

	private float IGBEFJPPHMO;

	private bool? KCCAPLNOPGD;

	private bool AHPEILHOJEA;

	private uint KGAPNLPFNEG;

	private float DJAEHLNALKI;

	private int LKLHLNOMHIO;

	[CompilerGenerated]
	private uint GAKBAEHMMLJ__BackingField;

	[CompilerGenerated]
	private uint LDMGNEAAOMC__BackingField;

	[CompilerGenerated]
	private bool IHDDHLLGCIC__BackingField;

	[CompilerGenerated]
	private uint HDNMPBKEGKC__BackingField;

	internal string LLFLKKLELIK => $"level={NLLOMKBHNHA} room={EPJCMMNDOLK} matchInitialized={KENAHNJIHDF}";

	public static ICCLKILKKGL IMEHFOJFKKB => MHOJJOCEKBK;

	public uint FHBLCKGFABL
	{
		[CompilerGenerated]
		get
		{
			return GAKBAEHMMLJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GAKBAEHMMLJ__BackingField = value;
		}
	}

	public uint MLCCMEPDDGO
	{
		[CompilerGenerated]
		get
		{
			return LDMGNEAAOMC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LDMGNEAAOMC__BackingField = value;
		}
	}

	public bool DLIGGBAKMDB
	{
		[CompilerGenerated]
		get
		{
			return IHDDHLLGCIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IHDDHLLGCIC__BackingField = value;
		}
	}

	public uint LHIGOHJEJPO
	{
		[CompilerGenerated]
		get
		{
			return HDNMPBKEGKC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDNMPBKEGKC__BackingField = value;
		}
	}

	public uint KJCIKGFCDEP => NLLOMKBHNHA;

	public IReadOnlyList<DarkovMapRegionConfig> FHEKCGFFFOA => LOMFGDDLCLB;

	public bool GLHILHOKHFD => LOMFGDDLCLB.Count > 0;

	public event Action PJJAIIFIMAG;

	private static bool EMOCNHCGNLI()
	{
		ICNKKIBOOAG.NMIEEMMOGEP nMIEEMMOGEP = IFDFPIGHBAG.JGOBFFOHCHL;
		if (nMIEEMMOGEP != null && nMIEEMMOGEP.NFNGGFIAHMF)
		{
			return !ANONFFFAHIH.IJPHMELIOHJ;
		}
		return false;
	}

	private void HNMDIMGICKF(uint PBKALMJHNED)
	{
		NFAIGNKEFFH.CMHFCBLMKEL($"Arrival {LLFLKKLELIK} region={PBKALMJHNED} configured={ELPJIMFCBOG.ContainsKey(PBKALMJHNED)} unlocked={NHDLKNHGFMJ.FNLGCMJABCJ(PBKALMJHNED)} pending={OHCCIIJABJB.Contains(PBKALMJHNED)}");
		if (PBKALMJHNED == 0 || NHDLKNHGFMJ.FNLGCMJABCJ(PBKALMJHNED) || !ELPJIMFCBOG.ContainsKey(PBKALMJHNED))
		{
			NFAIGNKEFFH.CMHFCBLMKEL($"ArrivalSkipped {LLFLKKLELIK} region={PBKALMJHNED} reason=ZeroOrUnlockedOrUnconfigured");
			return;
		}
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI == null || gBOPGKBJMFI.JLKAOBMDGLP != GBOPGKBJMFI.AFFGBMCACNC.Online)
		{
			NFAIGNKEFFH.CMHFCBLMKEL(string.Format("LocalUnlock {0} region={1} matchManagerPresent={2} entryMode={3}", LLFLKKLELIK, PBKALMJHNED, gBOPGKBJMFI != null, gBOPGKBJMFI?.JLKAOBMDGLP.ToString() ?? "Missing"));
			IDHNKHMOEHN(PBKALMJHNED);
			return;
		}
		if (OHCCIIJABJB.Contains(PBKALMJHNED))
		{
			NFAIGNKEFFH.CMHFCBLMKEL($"ArrivalSkipped {LLFLKKLELIK} region={PBKALMJHNED} reason=AlreadyPending");
			return;
		}
		if (!EMOCNHCGNLI())
		{
			FNINHLKPECA(PBKALMJHNED);
			return;
		}
		OHCCIIJABJB.Add(PBKALMJHNED);
		PGMKEDJOELM pGMKEDJOELM = IFDFPIGHBAG.LBNEBCGOFEG<PGMKEDJOELM>();
		bool flag = pGMKEDJOELM?.FEFCMDCNIAL(PBKALMJHNED).KACFPBGMEPG() ?? false;
		NFAIGNKEFFH.CMHFCBLMKEL($"SendAdmission {LLFLKKLELIK} region={PBKALMJHNED} opCreated={pGMKEDJOELM != null} accepted={flag}");
		if (!flag)
		{
			OHCCIIJABJB.Remove(PBKALMJHNED);
			FNINHLKPECA(PBKALMJHNED);
		}
		else
		{
			BJKNAPBDJFM();
		}
	}

	public void IPHBJLADIIF()
	{
		NLLOMKBHNHA = JBOKCKBCDFF.KJCIKGFCDEP;
		LOMFGDDLCLB.Clear();
		ELPJIMFCBOG.Clear();
		IReadOnlyList<DarkovMapRegionConfig> readOnlyList = JBOKCKBCDFF.PKOHEGIANJL();
		if (readOnlyList != null)
		{
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				DarkovMapRegionConfig darkovMapRegionConfig = readOnlyList.get_Item(i);
				if (darkovMapRegionConfig != null && darkovMapRegionConfig.regionId != 0 && !ELPJIMFCBOG.ContainsKey(darkovMapRegionConfig.regionId))
				{
					LOMFGDDLCLB.Add(darkovMapRegionConfig);
					ELPJIMFCBOG.Add(darkovMapRegionConfig.regionId, darkovMapRegionConfig);
				}
			}
		}
		LHIGOHJEJPO = ((LOMFGDDLCLB.Count > 0) ? LOMFGDDLCLB.get_Item(0).regionId : 0u);
		if (!ELPJIMFCBOG.ContainsKey(HEKEAONCCKF))
		{
			BJKNAPBDJFM();
		}
		AHPEILHOJEA = false;
		NFAIGNKEFFH.CMHFCBLMKEL($"InGameConfig {LLFLKKLELIK} sourceCount={readOnlyList?.Count ?? 0} validCount={LOMFGDDLCLB.Count} defaultRegion={LHIGOHJEJPO}");
		foreach (DarkovMapRegionConfig item in LOMFGDDLCLB)
		{
			NFAIGNKEFFH.CMHFCBLMKEL(string.Format("InGameRegion {0} region={1} min={2} size={3} sprite={4}", LLFLKKLELIK, item.regionId, item.sceneMin.ToString("F2"), item.sceneSize.ToString("F2"), item.mapSpritePath));
		}
		if (!ELPJIMFCBOG.ContainsKey(FHBLCKGFABL))
		{
			FHBLCKGFABL = 0u;
			OCAGLENAHND = 0u;
			DCBHPCICPAJ = 0f;
			JODMHGAEKLN = 0f;
		}
		if (!ELPJIMFCBOG.ContainsKey(MLCCMEPDDGO))
		{
			MLCCMEPDDGO = 0u;
			DLIGGBAKMDB = false;
		}
		PJJAIIFIMAG?.Invoke();
	}

	private void BJKNAPBDJFM()
	{
		HEKEAONCCKF = 0u;
		IGBEFJPPHMO = 0f;
	}

	internal void EPPLNIGKGBI(uint PBKALMJHNED)
	{
		NFAIGNKEFFH.CMHFCBLMKEL($"UnlockCancelled {LLFLKKLELIK} region={PBKALMJHNED} wasPending={OHCCIIJABJB.Contains(PBKALMJHNED)} playerRegion={FHBLCKGFABL}");
		OHCCIIJABJB.Remove(PBKALMJHNED);
	}

	public void IOLHBOHKOIN(IEnumerable<uint> OKDBGNHFGIG)
	{
		NHDLKNHGFMJ.GGMBBFPLMHH();
		OHCCIIJABJB.Clear();
		BJKNAPBDJFM();
		if (OKDBGNHFGIG != null)
		{
			foreach (uint item in OKDBGNHFGIG)
			{
				NHDLKNHGFMJ.IDHNKHMOEHN(item);
			}
		}
		List<uint> list = new List<uint>();
		NHDLKNHGFMJ.LJFFBIOEJBA(list);
		NFAIGNKEFFH.CMHFCBLMKEL(string.Format("StartSnapshot {0} snapshotPresent={1} unlocked=[{2}]", LLFLKKLELIK, OKDBGNHFGIG != null, string.Join(",", list)));
		PJJAIIFIMAG?.Invoke();
	}

	public bool FHPELKKIMGA(Vector3 NMKNAJPAIIM, uint PBKALMJHNED)
	{
		if (PBKALMJHNED != 0)
		{
			return NLBFOLAIDFD(NMKNAJPAIIM) == PBKALMJHNED;
		}
		return true;
	}

	internal void ECBKHCACDGD(uint PBKALMJHNED)
	{
		NFAIGNKEFFH.CMHFCBLMKEL($"UnlockConfirmed {LLFLKKLELIK} region={PBKALMJHNED} wasUnlocked={NHDLKNHGFMJ.FNLGCMJABCJ(PBKALMJHNED)} wasPending={OHCCIIJABJB.Contains(PBKALMJHNED)}");
		OHCCIIJABJB.Remove(PBKALMJHNED);
		if (NHDLKNHGFMJ.IDHNKHMOEHN(PBKALMJHNED))
		{
			PJJAIIFIMAG?.Invoke();
		}
	}

	internal ICCLKILKKGL(FHOIBDBJCAK KHJCHAJKFLL, NPNMHECBEOO KCELKCDJAGI)
	{
		JBOKCKBCDFF = KHJCHAJKFLL ?? throw new ArgumentNullException("configSource");
		NHDLKNHGFMJ = KCELKCDJAGI ?? throw new ArgumentNullException("unlockStore");
	}

	private void FNINHLKPECA(uint PBKALMJHNED)
	{
		bool flag = HEKEAONCCKF != PBKALMJHNED;
		HEKEAONCCKF = PBKALMJHNED;
		IGBEFJPPHMO = Time.realtimeSinceStartup + 1f;
		if (flag)
		{
			NFAIGNKEFFH.CMHFCBLMKEL($"ArrivalDeferred {LLFLKKLELIK} region={PBKALMJHNED}");
		}
	}

	public void PEDLPEAMHBP(string GPFGOBALKKM)
	{
		for (int num = LMGLMPFLKHD.Count - 1; num >= 0; num--)
		{
			if (LMGLMPFLKHD.get_Item(num).BBIBCNNCPOL == GPFGOBALKKM)
			{
				LMGLMPFLKHD.RemoveAt(num);
			}
		}
	}

	public void LJFFBIOEJBA(List<uint> JNPKKNPHAOK)
	{
		NHDLKNHGFMJ.LJFFBIOEJBA(JNPKKNPHAOK);
	}

	public void IBMDPDHLMEN(List<KCENGHNLNHD> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK != null)
		{
			JNPKKNPHAOK.Clear();
			JNPKKNPHAOK.AddRange(LMGLMPFLKHD);
		}
	}

	internal bool OONDJAIKBBM(uint PBKALMJHNED)
	{
		return OHCCIIJABJB.Contains(PBKALMJHNED);
	}

	private void JLEDHPNILGP(Vector3 OPADFCOKLIM, uint KOOLEEOEOHN)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = !AHPEILHOJEA || KGAPNLPFNEG != KOOLEEOEOHN;
		if (flag || (LKLHLNOMHIO < 8 && !(realtimeSinceStartup < DJAEHLNALKI)))
		{
			if (!flag)
			{
				LKLHLNOMHIO++;
			}
			AHPEILHOJEA = true;
			KGAPNLPFNEG = KOOLEEOEOHN;
			DJAEHLNALKI = realtimeSinceStartup + 5f;
			NFAIGNKEFFH.CMHFCBLMKEL(string.Format("PositionProbe {0} pos={1} resolved={2} playerRegion={3} candidate={4} candidateTime={5:F3} configCount={6} unlocked={7} pending={8} timeReady={9}", LLFLKKLELIK, OPADFCOKLIM.ToString("F2"), KOOLEEOEOHN, FHBLCKGFABL, OCAGLENAHND, DCBHPCICPAJ, LOMFGDDLCLB.Count, NHDLKNHGFMJ.FNLGCMJABCJ(KOOLEEOEOHN), OHCCIIJABJB.Contains(KOOLEEOEOHN), IFDFPIGHBAG.JGOBFFOHCHL?.NFNGGFIAHMF ?? false));
		}
	}

	internal void DELMJMFBOAC(bool PPPEAFMFOCE)
	{
		if (KCCAPLNOPGD != PPPEAFMFOCE)
		{
			KCCAPLNOPGD = PPPEAFMFOCE;
			NFAIGNKEFFH.CMHFCBLMKEL($"PlayerProbeSource {LLFLKKLELIK} controlUnitAvailable={PPPEAFMFOCE}");
		}
	}

	public void HCBIIADBMPM(Vector3 NMKNAJPAIIM, float MDIJHOFAPFM)
	{
		HDBONMEAGFJ();
		if (LOMFGDDLCLB.Count == 0)
		{
			JLEDHPNILGP(NMKNAJPAIIM, 0u);
			return;
		}
		JODMHGAEKLN += Mathf.Max(0f, MDIJHOFAPFM);
		if (JODMHGAEKLN < 0.1f)
		{
			return;
		}
		float jODMHGAEKLN = JODMHGAEKLN;
		JODMHGAEKLN = 0f;
		uint num = NLBFOLAIDFD(NMKNAJPAIIM);
		JLEDHPNILGP(NMKNAJPAIIM, num);
		if (num == FHBLCKGFABL)
		{
			OCAGLENAHND = 0u;
			DCBHPCICPAJ = 0f;
			LGMINKBLPDC();
			return;
		}
		if (OCAGLENAHND != num)
		{
			OCAGLENAHND = num;
			DCBHPCICPAJ = 0f;
			return;
		}
		DCBHPCICPAJ += jODMHGAEKLN;
		if (DCBHPCICPAJ >= 0.15f)
		{
			KJNNILKOCKB(num, BHDLDICKEBD: true);
		}
	}

	public bool FNLGCMJABCJ(uint PBKALMJHNED)
	{
		return NHDLKNHGFMJ.FNLGCMJABCJ(PBKALMJHNED);
	}

	public bool HJAJILNEJDI(uint PBKALMJHNED, out DarkovMapRegionConfig OFFJPDGKNDL)
	{
		HDBONMEAGFJ();
		return ELPJIMFCBOG.TryGetValue(PBKALMJHNED, out OFFJPDGKNDL);
	}

	public void OOPBDGGGELK(ulong FGGOFDJBDKM, IEnumerable<uint> OKDBGNHFGIG)
	{
		if (KENAHNJIHDF && FGGOFDJBDKM != 0L && EPJCMMNDOLK != FGGOFDJBDKM)
		{
			HJDAFEMMMAG(HLMFEMPKOEP: false);
		}
		KENAHNJIHDF = true;
		EPJCMMNDOLK = FGGOFDJBDKM;
		NFAIGNKEFFH.CMHFCBLMKEL("BeginMatch " + LLFLKKLELIK);
		HDBONMEAGFJ();
		IOLHBOHKOIN(OKDBGNHFGIG);
	}

	public uint NLBFOLAIDFD(Vector3 NMKNAJPAIIM)
	{
		HDBONMEAGFJ();
		for (int i = 0; i < LOMFGDDLCLB.Count; i++)
		{
			DarkovMapRegionConfig darkovMapRegionConfig = LOMFGDDLCLB.get_Item(i);
			if (darkovMapRegionConfig.IFJABGMAMOB(NMKNAJPAIIM))
			{
				return darkovMapRegionConfig.regionId;
			}
		}
		return 0u;
	}

	public bool NNILFKJKNOG(uint PBKALMJHNED)
	{
		HDBONMEAGFJ();
		if (!ELPJIMFCBOG.ContainsKey(PBKALMJHNED) || !NHDLKNHGFMJ.FNLGCMJABCJ(PBKALMJHNED))
		{
			return false;
		}
		HJPCEEJOPMD(PBKALMJHNED, CPKLKAOOBPN: true);
		return true;
	}

	private void HJPCEEJOPMD(uint PBKALMJHNED, bool CPKLKAOOBPN)
	{
		bool num = MLCCMEPDDGO != PBKALMJHNED || DLIGGBAKMDB != CPKLKAOOBPN;
		MLCCMEPDDGO = PBKALMJHNED;
		DLIGGBAKMDB = CPKLKAOOBPN;
		if (num)
		{
			PJJAIIFIMAG?.Invoke();
		}
	}

	private void HJDAFEMMMAG(bool HLMFEMPKOEP)
	{
		NFAIGNKEFFH.CMHFCBLMKEL(string.Format("ResetMatch {0} playerRegion={1} pending=[{2}]", LLFLKKLELIK, FHBLCKGFABL, string.Join(",", OHCCIIJABJB)));
		NHDLKNHGFMJ.GGMBBFPLMHH();
		OHCCIIJABJB.Clear();
		BJKNAPBDJFM();
		FHBLCKGFABL = 0u;
		MLCCMEPDDGO = 0u;
		DLIGGBAKMDB = false;
		OCAGLENAHND = 0u;
		DCBHPCICPAJ = 0f;
		JODMHGAEKLN = 0f;
		KCCAPLNOPGD = null;
		AHPEILHOJEA = false;
		LKLHLNOMHIO = 0;
		DJAEHLNALKI = 0f;
		KENAHNJIHDF = false;
		EPJCMMNDOLK = 0uL;
		LMGLMPFLKHD.Clear();
		if (HLMFEMPKOEP)
		{
			PJJAIIFIMAG?.Invoke();
		}
	}

	private uint DNICIALFGDC()
	{
		if (FHBLCKGFABL != 0 && NHDLKNHGFMJ.FNLGCMJABCJ(FHBLCKGFABL))
		{
			return FHBLCKGFABL;
		}
		if (LHIGOHJEJPO != 0 && NHDLKNHGFMJ.FNLGCMJABCJ(LHIGOHJEJPO))
		{
			return LHIGOHJEJPO;
		}
		for (int i = 0; i < LOMFGDDLCLB.Count; i++)
		{
			if (NHDLKNHGFMJ.FNLGCMJABCJ(LOMFGDDLCLB.get_Item(i).regionId))
			{
				return LOMFGDDLCLB.get_Item(i).regionId;
			}
		}
		return LHIGOHJEJPO;
	}

	public void DLLEPINAPAH(string GPFGOBALKKM, string PAPJDGEPNMB, string LOFOELMBDBM, Vector3 NMKNAJPAIIM, uint PBKALMJHNED)
	{
		LMGLMPFLKHD.Add(new KCENGHNLNHD
		{
			BBIBCNNCPOL = GPFGOBALKKM,
			NLCEOGLCJCH = PAPJDGEPNMB,
			MOLMKCBPIAH = LOFOELMBDBM,
			PKGABAEELAA = NMKNAJPAIIM,
			JMDOGCNAFMP = PBKALMJHNED
		});
	}

	private void LGMINKBLPDC()
	{
		if (HEKEAONCCKF != 0 && HEKEAONCCKF == FHBLCKGFABL && !NHDLKNHGFMJ.FNLGCMJABCJ(HEKEAONCCKF) && !OHCCIIJABJB.Contains(HEKEAONCCKF) && !(Time.realtimeSinceStartup < IGBEFJPPHMO) && EMOCNHCGNLI())
		{
			NFAIGNKEFFH.CMHFCBLMKEL($"ArrivalRetry {LLFLKKLELIK} region={HEKEAONCCKF}");
			HNMDIMGICKF(HEKEAONCCKF);
		}
	}

	public void JPEHLEEGJHK()
	{
		HDBONMEAGFJ();
		DLIGGBAKMDB = false;
		uint pBKALMJHNED = ((FHBLCKGFABL != 0) ? FHBLCKGFABL : DNICIALFGDC());
		HJPCEEJOPMD(pBKALMJHNED, CPKLKAOOBPN: false);
	}

	public void NNNDOJILKPF()
	{
		HDBONMEAGFJ();
		bool flag = false;
		for (int i = 0; i < LOMFGDDLCLB.Count; i++)
		{
			flag |= NHDLKNHGFMJ.IDHNKHMOEHN(LOMFGDDLCLB.get_Item(i).regionId);
		}
		if (flag)
		{
			PJJAIIFIMAG?.Invoke();
		}
	}

	public bool LNMFDACOKKM(Vector3 NMKNAJPAIIM, out DarkovMapRegionConfig OFFJPDGKNDL)
	{
		uint key = NLBFOLAIDFD(NMKNAJPAIIM);
		return ELPJIMFCBOG.TryGetValue(key, out OFFJPDGKNDL);
	}

	public void LDHBGEHDNCK()
	{
		HJDAFEMMMAG(HLMFEMPKOEP: true);
	}

	private void HDBONMEAGFJ()
	{
		if (NLLOMKBHNHA != JBOKCKBCDFF.KJCIKGFCDEP)
		{
			IPHBJLADIIF();
		}
	}

	public void GMAAODLDPNI(uint PBKALMJHNED)
	{
		NHDLKNHGFMJ.GMAAODLDPNI(PBKALMJHNED);
		if (MLCCMEPDDGO == PBKALMJHNED)
		{
			HJPCEEJOPMD(DNICIALFGDC(), CPKLKAOOBPN: false);
		}
		else
		{
			PJJAIIFIMAG?.Invoke();
		}
	}

	public void JFEMAKGFJDP(uint PBKALMJHNED)
	{
		HDBONMEAGFJ();
		if (PBKALMJHNED == 0 || ELPJIMFCBOG.ContainsKey(PBKALMJHNED))
		{
			KJNNILKOCKB(PBKALMJHNED, BHDLDICKEBD: false);
		}
	}

	public bool IDHNKHMOEHN(uint PBKALMJHNED)
	{
		HDBONMEAGFJ();
		OHCCIIJABJB.Remove(PBKALMJHNED);
		int num;
		if (ELPJIMFCBOG.ContainsKey(PBKALMJHNED))
		{
			num = (NHDLKNHGFMJ.IDHNKHMOEHN(PBKALMJHNED) ? 1 : 0);
			if (num != 0)
			{
				Action action = PJJAIIFIMAG;
				if (action == null)
				{
					return (byte)num != 0;
				}
				action();
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	private void KJNNILKOCKB(uint PBKALMJHNED, bool BHDLDICKEBD)
	{
		NFAIGNKEFFH.CMHFCBLMKEL($"PlayerRegionChanged {LLFLKKLELIK} from={FHBLCKGFABL} to={PBKALMJHNED} reportArrival={BHDLDICKEBD}");
		BJKNAPBDJFM();
		OCAGLENAHND = 0u;
		DCBHPCICPAJ = 0f;
		FHBLCKGFABL = PBKALMJHNED;
		if (!DLIGGBAKMDB)
		{
			MLCCMEPDDGO = ((PBKALMJHNED != 0) ? PBKALMJHNED : MLCCMEPDDGO);
		}
		PJJAIIFIMAG?.Invoke();
		if (BHDLDICKEBD)
		{
			HNMDIMGICKF(PBKALMJHNED);
		}
	}
}
