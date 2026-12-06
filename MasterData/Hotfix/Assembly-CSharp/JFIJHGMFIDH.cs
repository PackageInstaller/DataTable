using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CriWare;
using Lobby.World.Furniture;
using LogEngine;
using UnityEngine;

public class JFIJHGMFIDH
{
	private readonly Dictionary<GameObject, ONKCNCPHGBL> PPMDGBHDMJN = new Dictionary<GameObject, ONKCNCPHGBL>();

	private Dictionary<GameObject, CFNKCILGHPH> NHGAPEILALK = new Dictionary<GameObject, CFNKCILGHPH>();

	private readonly List<GameObject> IKFLOJBIBIE = new List<GameObject>();

	private readonly List<GameObject> NAIKJCFFMND = new List<GameObject>();

	private float NKIAANPCKJL;

	private float IDBOCHAHNCD;

	private float GDGAIHNOJGH;

	private float GIGPFIIFIMB = 0.5f;

	private readonly Dictionary<GameObject, (KCOENLLBIBO source, IDisposable hold)> ONCPLPJAAKH = new Dictionary<GameObject, (KCOENLLBIBO, IDisposable)>();

	[CompilerGenerated]
	private static JFIJHGMFIDH DHBKPJJECND__BackingField;

	private bool HHIJAMMOMJA;

	private Transform JPALHBKINPG;

	public static JFIJHGMFIDH IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public bool GOIMPGFCHML
	{
		get
		{
			return HHIJAMMOMJA;
		}
		set
		{
			if (HHIJAMMOMJA != value)
			{
				HHIJAMMOMJA = value;
				LoggerHelper.Info($"[LobbyFurnitureMute] IsMute -> {value}");
				FJKEGBFFCEG(value);
				if (value)
				{
					BFALFMAGNKB();
				}
			}
		}
	}

	public Transform EHCMMOLACNH
	{
		get
		{
			if (JPALHBKINPG == null && Camera.main != null)
			{
				JPALHBKINPG = Camera.main.transform;
			}
			return JPALHBKINPG;
		}
		set
		{
			JPALHBKINPG = value;
		}
	}

	private void EKMGBBFOJHH(GameObject PJIBLJBPEAO)
	{
		if ((!(PJIBLJBPEAO != null) || !PJIBLJBPEAO.activeInHierarchy || (!PPMDGBHDMJN.ContainsKey(PJIBLJBPEAO) && !NHGAPEILALK.ContainsKey(PJIBLJBPEAO))) && ONCPLPJAAKH.TryGetValue(PJIBLJBPEAO, out (KCOENLLBIBO, IDisposable) value))
		{
			ONCPLPJAAKH.Remove(PJIBLJBPEAO);
			value.Item2.Dispose();
		}
	}

	public void Update()
	{
		IOPJCOCHIOJ();
	}

	internal void LFIGHMEGAKD(GameObject PJIBLJBPEAO)
	{
		if ((object)PJIBLJBPEAO != null && PPMDGBHDMJN.TryGetValue(PJIBLJBPEAO, out var value))
		{
			EMPIJFPOGEP(PJIBLJBPEAO, value);
			PPMDGBHDMJN.Remove(PJIBLJBPEAO);
			EKMGBBFOJHH(PJIBLJBPEAO);
			IOPJCOCHIOJ(IIJFIGAMCPL: true);
		}
	}

	private void IOPJCOCHIOJ(bool IIJFIGAMCPL = false)
	{
		IKFLOJBIBIE.Clear();
		NAIKJCFFMND.Clear();
		Transform transform = EHCMMOLACNH;
		bool flag = !GOIMPGFCHML && transform != null && transform.gameObject.activeInHierarchy;
		float IEELGIJIDAL = 0f;
		bool DFHNJHPMCGG = false;
		foreach (KeyValuePair<GameObject, ONKCNCPHGBL> item in PPMDGBHDMJN)
		{
			GameObject key = item.Key;
			ONKCNCPHGBL value = item.Value;
			KCOENLLBIBO kCOENLLBIBO = DPEMJKMDICB(key);
			if (kCOENLLBIBO == null || !key.activeInHierarchy || !kCOENLLBIBO.IMIHGEPEBJD(value.EMMOGKMBEIP, value.IPOOHDCBDBG, out var AJFOPBEKJPA))
			{
				IKFLOJBIBIE.Add(key);
			}
			else if (flag & AJFOPBEKJPA)
			{
				JLIOGGCKOLJ(key, (float)value.KFLOCINDAAA.CBMMNJHIOLH, transform, ref IEELGIJIDAL, ref DFHNJHPMCGG);
			}
		}
		foreach (KeyValuePair<GameObject, CFNKCILGHPH> item2 in NHGAPEILALK)
		{
			GameObject key2 = item2.Key;
			if (key2 == null)
			{
				NAIKJCFFMND.Add(key2);
			}
			else if (flag && key2.activeInHierarchy)
			{
				JLIOGGCKOLJ(key2, item2.Value.MEEPBPJJGMN, transform, ref IEELGIJIDAL, ref DFHNJHPMCGG);
			}
		}
		foreach (GameObject item3 in IKFLOJBIBIE)
		{
			if (item3 != null && !item3.activeInHierarchy)
			{
				EMPIJFPOGEP(item3, PPMDGBHDMJN.get_Item(item3));
			}
			PPMDGBHDMJN.Remove(item3);
			EKMGBBFOJHH(item3);
		}
		foreach (GameObject item4 in NAIKJCFFMND)
		{
			NHGAPEILALK.Remove(item4);
			EKMGBBFOJHH(item4);
		}
		bool iEKENHGJGHD = IEELGIJIDAL == 0f && (IIJFIGAMCPL || !DFHNJHPMCGG || IKFLOJBIBIE.Count > 0 || NAIKJCFFMND.Count > 0);
		KJHIMHFJBPI(IEELGIJIDAL, iEKENHGJGHD);
	}

	public static float GEANJOLIFKC(ref float JOCLPKEJGPM, ref float JMOMKFIFFKD, float IEELGIJIDAL, float HJMKCLFPFAO)
	{
		IEELGIJIDAL = Mathf.Clamp01(IEELGIJIDAL);
		JOCLPKEJGPM = Mathf.SmoothDamp(JOCLPKEJGPM, IEELGIJIDAL, ref JMOMKFIFFKD, HJMKCLFPFAO);
		JOCLPKEJGPM = Mathf.Clamp01(JOCLPKEJGPM);
		return JOCLPKEJGPM;
	}

	public void KOONIHAAGEJ(GameObject IMJEPJKHLDA, float MEEPBPJJGMN)
	{
		NHGAPEILALK.set_Item(IMJEPJKHLDA, new CFNKCILGHPH
		{
			LLJMDMEOLKJ = IMJEPJKHLDA,
			MEEPBPJJGMN = MEEPBPJJGMN
		});
		if (GOIMPGFCHML)
		{
			CGJKIJIPLMM(IMJEPJKHLDA);
		}
	}

	internal void IPMOPPBKIKJ(GameObject PJIBLJBPEAO, uint FCPGFIFHLFO, uint ANMNDKFBGLL, bool JGOKJJCEKEH, bool NCMCKBNHNBG)
	{
		if (PJIBLJBPEAO == null || (!JGOKJJCEKEH && !NCMCKBNHNBG))
		{
			return;
		}
		StcTableDataMap<KGJJDHJHAJI> stcTableDataMap = LKPKEOCIFAI.NACFFPNCGBL;
		KGJJDHJHAJI kGJJDHJHAJI = ((ANMNDKFBGLL != 0) ? stcTableDataMap.GetDataById(ANMNDKFBGLL, ignoreEmpty: true) : null);
		if (kGJJDHJHAJI == null)
		{
			kGJJDHJHAJI = stcTableDataMap.GetDataById(FCPGFIFHLFO, ignoreEmpty: true);
		}
		if (kGJJDHJHAJI == null || kGJJDHJHAJI.PFMGBJIDGNE == 0)
		{
			LFIGHMEGAKD(PJIBLJBPEAO);
			return;
		}
		int iHCHOJFOAAJ = (int)kGJJDHJHAJI.PFMGBJIDGNE;
		if (!CGBMGEDJEOK.ICPHCBHKMOM(iHCHOJFOAAJ, out var BDIEBJOKKBI, out var IPOOHDCBDBG, out var BEBFPFAFNNB, JJILELKKDLH: false) || (BEBFPFAFNNB != PIHHLFFNOCK.Sound && BEBFPFAFNNB != PIHHLFFNOCK.StreamingSound))
		{
			LFIGHMEGAKD(PJIBLJBPEAO);
			if (NCMCKBNHNBG)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(iHCHOJFOAAJ, PJIBLJBPEAO);
			}
		}
		else
		{
			if (!JGOKJJCEKEH || !PJIBLJBPEAO.activeInHierarchy)
			{
				return;
			}
			if (PPMDGBHDMJN.TryGetValue(PJIBLJBPEAO, out var value))
			{
				if (value.EMMOGKMBEIP == BDIEBJOKKBI && value.IPOOHDCBDBG == IPOOHDCBDBG)
				{
					KCOENLLBIBO kCOENLLBIBO = DPEMJKMDICB(PJIBLJBPEAO);
					if (kCOENLLBIBO != null && kCOENLLBIBO.BHKKAKIGOPD(BDIEBJOKKBI, IPOOHDCBDBG))
					{
						value.KFLOCINDAAA = kGJJDHJHAJI;
						return;
					}
				}
				LFIGHMEGAKD(PJIBLJBPEAO);
			}
			FurnitureBinding component = PJIBLJBPEAO.GetComponent<FurnitureBinding>();
			KCOENLLBIBO kCOENLLBIBO2 = DPEMJKMDICB(PJIBLJBPEAO) ?? INENFKCGEIF(PJIBLJBPEAO, component);
			if (kCOENLLBIBO2 == null || !kCOENLLBIBO2.BHKKAKIGOPD(BDIEBJOKKBI, IPOOHDCBDBG))
			{
				CGBMGEDJEOK.GIHGGCIHBLK(iHCHOJFOAAJ, PJIBLJBPEAO);
				kCOENLLBIBO2 = DPEMJKMDICB(PJIBLJBPEAO);
			}
			if (component != null && kCOENLLBIBO2 != null)
			{
				component.FHEBDBDKJIF = kCOENLLBIBO2;
			}
			if (kCOENLLBIBO2 != null && kCOENLLBIBO2.BHKKAKIGOPD(BDIEBJOKKBI, IPOOHDCBDBG))
			{
				PPMDGBHDMJN.Add(PJIBLJBPEAO, new ONKCNCPHGBL
				{
					FCPGFIFHLFO = FCPGFIFHLFO,
					LLJMDMEOLKJ = PJIBLJBPEAO,
					KFLOCINDAAA = kGJJDHJHAJI,
					EMMOGKMBEIP = BDIEBJOKKBI,
					IPOOHDCBDBG = IPOOHDCBDBG
				});
				if (GOIMPGFCHML)
				{
					CGJKIJIPLMM(PJIBLJBPEAO);
				}
			}
		}
	}

	public static void HHGJHJMEBLA(GameObject PJIBLJBPEAO, uint FCPGFIFHLFO, uint ANMNDKFBGLL)
	{
		IMEHFOJFKKB?.IPMOPPBKIKJ(PJIBLJBPEAO, FCPGFIFHLFO, ANMNDKFBGLL, JGOKJJCEKEH: true, NCMCKBNHNBG: true);
	}

	private static KCOENLLBIBO INENFKCGEIF(GameObject PJIBLJBPEAO, FurnitureBinding NFOHEPHCHGM)
	{
		if (NFOHEPHCHGM == null)
		{
			return null;
		}
		KCOENLLBIBO kCOENLLBIBO = NFOHEPHCHGM.FHEBDBDKJIF;
		CriAtomSource criAtomSource = kCOENLLBIBO?.BIOFEJMNAIB;
		CriWareAudioController criWareAudioController = CriWareAudioController.IMEHFOJFKKB;
		Dictionary<GameObject, KCOENLLBIBO> dictionary = criWareAudioController?.MJMMNHPCFLJ;
		if (!(criAtomSource == null))
		{
			CriAtomExPlayer player = criAtomSource.player;
			if (player != null && player.isAvailable && dictionary != null && !dictionary.ContainsKey(PJIBLJBPEAO))
			{
				HashSet<KCOENLLBIBO> hashSet = criWareAudioController.OOPPNBJJIKG;
				if (hashSet != null && hashSet.Contains(kCOENLLBIBO))
				{
					dictionary.Add(PJIBLJBPEAO, kCOENLLBIBO);
					return kCOENLLBIBO;
				}
			}
		}
		return null;
	}

	public void OKGKDFAHOMC(GameObject IMJEPJKHLDA)
	{
		if (NHGAPEILALK.Remove(IMJEPJKHLDA))
		{
			EKMGBBFOJHH(IMJEPJKHLDA);
			IOPJCOCHIOJ(IIJFIGAMCPL: true);
		}
	}

	private void FJKEGBFFCEG(bool AIHNDAKLADB)
	{
		if (AIHNDAKLADB)
		{
			foreach (KeyValuePair<GameObject, ONKCNCPHGBL> item in PPMDGBHDMJN)
			{
				CGJKIJIPLMM(item.Key);
			}
			foreach (KeyValuePair<GameObject, CFNKCILGHPH> item2 in NHGAPEILALK)
			{
				CGJKIJIPLMM(item2.Key);
			}
			LoggerHelper.Info($"[LobbyFurnitureMute] paused {ONCPLPJAAKH.Count} source(s)");
		}
		else if (ONCPLPJAAKH.Count != 0)
		{
			HCIHOMDMBAE();
			LoggerHelper.Info("[LobbyFurnitureMute] resumed");
		}
	}

	internal void BFALFMAGNKB()
	{
		KJHIMHFJBPI(0f, IEKENHGJGHD: true);
	}

	private void KJHIMHFJBPI(float IMBDBDFDNLH, bool IEKENHGJGHD = false)
	{
		NKIAANPCKJL = IMBDBDFDNLH;
		if (IEKENHGJGHD)
		{
			IDBOCHAHNCD = IMBDBDFDNLH;
			GDGAIHNOJGH = 0f;
		}
		else
		{
			IDBOCHAHNCD = GEANJOLIFKC(ref IDBOCHAHNCD, ref GDGAIHNOJGH, NKIAANPCKJL, GIGPFIIFIMB);
		}
		CriWareAudioController.NMKGCILPGJL("Lobby_BGM", IDBOCHAHNCD);
	}

	private static void EMPIJFPOGEP(GameObject PJIBLJBPEAO, ONKCNCPHGBL GAOLLCBEAPP)
	{
		if (DPEMJKMDICB(PJIBLJBPEAO) != null)
		{
			CriWareAudioController.FIFOKKDPEHH(GAOLLCBEAPP.EMMOGKMBEIP, GAOLLCBEAPP.IPOOHDCBDBG, PJIBLJBPEAO);
		}
	}

	private void CGJKIJIPLMM(GameObject PJIBLJBPEAO)
	{
		if (PJIBLJBPEAO == null || !PJIBLJBPEAO.activeInHierarchy)
		{
			return;
		}
		KCOENLLBIBO kCOENLLBIBO = DPEMJKMDICB(PJIBLJBPEAO);
		if (kCOENLLBIBO == null)
		{
			return;
		}
		if (ONCPLPJAAKH.TryGetValue(PJIBLJBPEAO, out (KCOENLLBIBO, IDisposable) value))
		{
			if (value.Item1 == kCOENLLBIBO)
			{
				return;
			}
			value.Item2.Dispose();
		}
		ONCPLPJAAKH.set_Item(PJIBLJBPEAO, (kCOENLLBIBO, kCOENLLBIBO.MFOFPDFGOMD()));
	}

	private static void JLIOGGCKOLJ(GameObject PJIBLJBPEAO, float MEEPBPJJGMN, Transform FGNENDIPBHM, ref float IEELGIJIDAL, ref bool DFHNJHPMCGG)
	{
		if (MEEPBPJJGMN > 0f && !float.IsInfinity(MEEPBPJJGMN))
		{
			DFHNJHPMCGG = true;
			float num = Vector3.Distance(PJIBLJBPEAO.transform.position, FGNENDIPBHM.position);
			IEELGIJIDAL = Mathf.Max(IEELGIJIDAL, Mathf.Clamp01(1f - num / MEEPBPJJGMN));
		}
	}

	private void HCIHOMDMBAE()
	{
		foreach (var value in ONCPLPJAAKH.Values)
		{
			value.hold.Dispose();
		}
		ONCPLPJAAKH.Clear();
	}

	private static KCOENLLBIBO DPEMJKMDICB(GameObject PJIBLJBPEAO)
	{
		Dictionary<GameObject, KCOENLLBIBO> dictionary = CriWareAudioController.IMEHFOJFKKB?.MJMMNHPCFLJ;
		if (PJIBLJBPEAO == null || dictionary == null || !dictionary.TryGetValue(PJIBLJBPEAO, out var value))
		{
			return null;
		}
		CriAtomSource criAtomSource = value?.BIOFEJMNAIB;
		if (criAtomSource != null)
		{
			CriAtomExPlayer player = criAtomSource.player;
			if (player != null && player.isAvailable)
			{
				return value;
			}
		}
		return null;
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<GameObject, ONKCNCPHGBL> item in PPMDGBHDMJN)
		{
			EMPIJFPOGEP(item.Key, item.Value);
		}
		PPMDGBHDMJN.Clear();
		NHGAPEILALK.Clear();
		IKFLOJBIBIE.Clear();
		NAIKJCFFMND.Clear();
		HCIHOMDMBAE();
		BFALFMAGNKB();
		HHIJAMMOMJA = false;
		IMEHFOJFKKB = null;
	}
}
