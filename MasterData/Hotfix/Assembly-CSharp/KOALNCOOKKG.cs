using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using Lobby.World.Furniture;
using LogEngine;
using UnityEngine;

public class KOALNCOOKKG
{
	public uint FGGOFDJBDKM;

	public uint FCPGFIFHLFO;

	public bool NNDKKKIIBOH;

	[CompilerGenerated]
	private PJOLOJOBHBJ PKHCLMJINGN__BackingField;

	private GameObject KOAAKCPEGAG;

	private GameObject NJBIPEBJFFD;

	private GameObject LAEAACMGCPN;

	private GameObject NIFLOKLKKGJ;

	private GameObject KGNLLCPEHEL;

	private GameObject NMJCHCIKODC;

	private bool DNHLLPJDDCD;

	private bool ILIMIOMAJKD;

	[CompilerGenerated]
	private FurnitureBinding NBNOIPFCAHF__BackingField;

	[CompilerGenerated]
	private LEHLFIHMDPK JKIPBFAOCAF__BackingField;

	[CompilerGenerated]
	private PFKKGPEDNLA DEOKHDMEDPE__BackingField;

	[CompilerGenerated]
	private CONDFODNIPL PGCNJMIEBCF__BackingField;

	public List<KODADNOCELN> MDDAAOBADCH = new List<KODADNOCELN>();

	private bool OIFPMECFHMF = true;

	private PPKBLAEHNAG GGGPFJMCOBN;

	[CompilerGenerated]
	private bool KIMKDGNNDBB__BackingField;

	[CompilerGenerated]
	private bool GMDEIEDLOEB__BackingField;

	[CompilerGenerated]
	private FurnitureSpot ALBBNBOGPLI__BackingField;

	private Dictionary<uint, List<Transform>> GHDCKBCPNII = new Dictionary<uint, List<Transform>>();

	private Dictionary<string, Transform> KPFNMILPLGH = new Dictionary<string, Transform>();

	public PJOLOJOBHBJ DHKDAEOFAHE
	{
		[CompilerGenerated]
		get
		{
			return PKHCLMJINGN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PKHCLMJINGN__BackingField = value;
		}
	}

	public bool MLLIOADHKLB => DHKDAEOFAHE != null;

	public FurnitureBinding NGDDIIBGNLA
	{
		[CompilerGenerated]
		get
		{
			return NBNOIPFCAHF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NBNOIPFCAHF__BackingField = value;
		}
	}

	public LEHLFIHMDPK OEGPPIBHOMI
	{
		[CompilerGenerated]
		get
		{
			return JKIPBFAOCAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JKIPBFAOCAF__BackingField = value;
		}
	}

	public PFKKGPEDNLA DLFMFHKOPDO
	{
		[CompilerGenerated]
		get
		{
			return DEOKHDMEDPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DEOKHDMEDPE__BackingField = value;
		}
	}

	public CONDFODNIPL OOHDFJPKHDH
	{
		[CompilerGenerated]
		get
		{
			return PGCNJMIEBCF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PGCNJMIEBCF__BackingField = value;
		}
	}

	public bool DLKHPDFHMBP
	{
		get
		{
			if (OOHDFJPKHDH != null)
			{
				return OOHDFJPKHDH.MMHFDJOJMJC;
			}
			return OEGPPIBHOMI.MMHFDJOJMJC;
		}
	}

	public string BPAJEKKHIDH
	{
		get
		{
			if (OOHDFJPKHDH != null && OOHDFJPKHDH.EBGDFPKGDBA != 0)
			{
				IHDMGCPOKLN dataById = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(OOHDFJPKHDH.EBGDFPKGDBA);
				if (dataById != null)
				{
					if (!LobbyHelper.ELPMFBDPLID())
					{
						return dataById.GBJCOJJGHGE;
					}
					return dataById.IAKMBLNNDOG;
				}
			}
			return "";
		}
	}

	public bool FGHPJNKLJLD => Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(FCPGFIFHLFO);

	public bool EHBHHAJMBNL => OIFPMECFHMF;

	public bool FPCEPDFOBKG
	{
		get
		{
			DDGIPDFHABD dataById = LKPKEOCIFAI.CBHJHEKFNHA.GetDataById(OEGPPIBHOMI.PKIOIDKPECP, ignoreEmpty: true);
			if (dataById == null)
			{
				return false;
			}
			foreach (uint item in dataById.KNBIGFFGJJF)
			{
				BDFCAFEJNNF dataById2 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(item);
				if (dataById2 != null && dataById2.DPFBBPLKOGF == 1 && dataById2.ONFNKGIOIAH.Contains(FCPGFIFHLFO))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool BICMPIPKKFC
	{
		[CompilerGenerated]
		get
		{
			return KIMKDGNNDBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KIMKDGNNDBB__BackingField = value;
		}
	}

	public bool JFPOGAGGFHP
	{
		[CompilerGenerated]
		get
		{
			return GMDEIEDLOEB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GMDEIEDLOEB__BackingField = value;
		}
	}

	public FurnitureSpot KCGOKEBMBGA
	{
		[CompilerGenerated]
		get
		{
			return ALBBNBOGPLI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ALBBNBOGPLI__BackingField = value;
		}
	}

	public uint AIKMAGMNIGP(uint HDDAFLOJBLL, out Transform IEELGIJIDAL)
	{
		uint result = 0u;
		Transform transform = CBAOPPPPHLO(HDDAFLOJBLL);
		if (transform != null && transform.childCount > 0)
		{
			IEELGIJIDAL = transform.GetChild(0);
			string[] array = IEELGIJIDAL.name.Split('_');
			if (array.Length == 2 && array[0] == "Camera")
			{
				uint.TryParse(array[1], out result);
			}
		}
		else
		{
			IEELGIJIDAL = null;
		}
		return result;
	}

	private void JFPJEABMNDP()
	{
		if (OEGPPIBHOMI != null)
		{
			DLFMFHKOPDO.JFPJEABMNDP();
		}
	}

	private void MJONBFHKJJP(string HOMCBAJLLJF)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DEBLBKMAFNE(HOMCBAJLLJF);
		if (gameObject != null)
		{
			NJBIPEBJFFD = gameObject;
			NJBIPEBJFFD.transform.SetParent(NGDDIIBGNLA.transform, worldPositionStays: false);
		}
		if (DLFMFHKOPDO != null && DLFMFHKOPDO.EPDPNMADJHD() != null)
		{
			DLFMFHKOPDO.MHEEICBDOEE();
			DLFMFHKOPDO.DJKFBOHJDBP(NJBIPEBJFFD);
		}
	}

	public void MALGHODLJGG()
	{
		if (MDDAAOBADCH.Count > 0)
		{
			MALGHODLJGG(MDDAAOBADCH.get_Item(0).KKLDDNLAGHN);
		}
	}

	public Transform NIDCENICJGO()
	{
		if (NGDDIIBGNLA != null)
		{
			return NGDDIIBGNLA.transform.Find("InteractPoint");
		}
		return null;
	}

	public void BNNFCDLNJCN()
	{
		if (PCBHIJOLLKJ())
		{
			OIFGBLHNECK();
		}
		else
		{
			if (LFCCHPJMAED() || OEGPPIBHOMI == null || OOHDFJPKHDH == null)
			{
				return;
			}
			LoggerHelper.Info($"[ChangeFurnitureOutfit] 家具id = {FCPGFIFHLFO},外观id = 0");
			OOHDFJPKHDH = null;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.OPDHIKGEPBG();
			if (!OIFPMECFHMF)
			{
				EPJOLKJAFGP(OEGPPIBHOMI.KBBFODEPNLK, JLKKIELGBJL: true);
			}
			OGOOLJCOOMM();
			JPKMJAFPEFF();
			if (!string.IsNullOrEmpty(OEGPPIBHOMI.EJECGJJFDDC))
			{
				string item = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.MBKKGGABLJG(FGGOFDJBDKM).Item1;
				if (FPCEPDFOBKG && !string.IsNullOrEmpty(item))
				{
					OGIMELBPMAF();
					return;
				}
				MeshRenderer[] componentsInChildren = GBNCDMBLKMC().GetComponentsInChildren<MeshRenderer>();
				ILEPGCPHMII(componentsInChildren, OEGPPIBHOMI.EJECGJJFDDC, OEGPPIBHOMI.JOFIAMOEKMI, JLKKIELGBJL: true);
				AAHIADGFLPN();
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.EENLEOJHMGF(GBNCDMBLKMC());
			OGIMELBPMAF();
		}
	}

	private bool CHGEGFMPDME(Transform AKGFJPOGHIF)
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	public void HBOGOAJHBLN(bool DEFDKNHGHEM)
	{
		if (GGGPFJMCOBN != null)
		{
			GGGPFJMCOBN.HEGKEKAGGDH(DEFDKNHGHEM);
		}
	}

	private void EJNFLPLJKKL(bool NDPCBFBHLNG)
	{
		if (OEGPPIBHOMI == null || !OEGPPIBHOMI.LEJFNFDIDHG)
		{
			return;
		}
		Animator animator = NGDDIIBGNLA?.animator;
		if (!(animator != null) || animator.IsInTransition(0))
		{
			return;
		}
		string text = (NDPCBFBHLNG ? "Open" : "Close");
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (!currentAnimatorStateInfo.IsName(text))
		{
			if (currentAnimatorStateInfo.IsName("Open") || currentAnimatorStateInfo.IsName("Close"))
			{
				animator.SetTrigger(text);
			}
			else
			{
				animator.Play(text, 0, 1f);
			}
		}
	}

	public static bool KPDAIDKKHHO(uint IHCHOJFOAAJ)
	{
		if (!JKMBECCFDJK.CDHEEBAMEAN((JKMBECCFDJK.EDADDPEFNPC)MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(IHCHOJFOAAJ).OEGPPIBHOMI.HBAPDNOAEOI))
		{
			return false;
		}
		POAKFPDCHCF pOAKFPDCHCF = Singleton<KCCEOAPFOEH>.Instance.BAFNCNKPPJJ(IHCHOJFOAAJ);
		if (pOAKFPDCHCF == null)
		{
			Debug.LogError($"FurnitureEntity:NeedShowCleanButton partData is null, furnitureId: {IHCHOJFOAAJ}.");
			return false;
		}
		return pOAKFPDCHCF.DOOMPPCCIDO <= Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
	}

	private void MPMJNDOINFL()
	{
		if (NJBIPEBJFFD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NJBIPEBJFFD);
			NJBIPEBJFFD = null;
		}
	}

	public Transform EHCGMBKGCGB(int MFKPKHGPOCK)
	{
		if (NGDDIIBGNLA != null)
		{
			Transform transform = NGDDIIBGNLA.transform.Find("CameraPoint_" + MFKPKHGPOCK);
			if (transform == null)
			{
				GameObject gameObject = new GameObject("CameraPoint_" + MFKPKHGPOCK);
				LEPPMJMDLIE dataById = LKPKEOCIFAI.GLIFOAKLKNO.GetDataById(MFKPKHGPOCK + 1);
				gameObject.transform.SetParent(NGDDIIBGNLA.transform, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3((float)dataById.NBGEMHEBIJO[0], (float)dataById.NBGEMHEBIJO[1], (float)dataById.NBGEMHEBIJO[2]);
				gameObject.transform.localEulerAngles = new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]);
				transform = gameObject.transform;
			}
			return transform;
		}
		return null;
	}

	private void JPKMJAFPEFF()
	{
		MPMJNDOINFL();
		if (DLFMFHKOPDO != null)
		{
			DLFMFHKOPDO.MHEEICBDOEE();
			DLFMFHKOPDO.JFPJEABMNDP();
		}
	}

	private void ILNAJBFNGPL(string FHIBFKPEFOG)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EPAPLELECAJ(FHIBFKPEFOG);
		if (gameObject != null)
		{
			KOAAKCPEGAG = gameObject;
			KOAAKCPEGAG.transform.SetParent(NGDDIIBGNLA.transform, worldPositionStays: false);
		}
	}

	private void IJPDPBJFINJ()
	{
		List<KIFAHDCJPML> list = HJFIHDFHLNM.IBFBHCPJHPP(OEGPPIBHOMI.PMCABJDFNDH);
		BBAPBOIAFCH dataById = LKPKEOCIFAI.NDIFJAMGAPA.GetDataById(100068L);
		foreach (KIFAHDCJPML item in list)
		{
			RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(item);
			for (int i = 0; i < repeatedField.Count; i++)
			{
				KODADNOCELN kODADNOCELN = null;
				uint num = repeatedField[i];
				switch (num)
				{
				case 101u:
				case 102u:
				case 103u:
				case 104u:
					kODADNOCELN = DJKINHPPLHP<OOKDAJEPOFC>(item);
					break;
				case 601u:
					if (dataById.IJGFEIPLPLK == 1)
					{
						kODADNOCELN = DJKINHPPLHP<DAIDDFGPHPI>(item);
					}
					break;
				case 908u:
					if (dataById.IJGFEIPLPLK == 1)
					{
						kODADNOCELN = DJKINHPPLHP<DAIDDFGPHPI>(item);
					}
					break;
				case 607u:
				case 906u:
					kODADNOCELN = DJKINHPPLHP<ONMHMLGMBMJ>(item);
					break;
				case 603u:
				case 907u:
					kODADNOCELN = DJKINHPPLHP<KJGJGHBOIJM>(item);
					break;
				case 608u:
				case 913u:
					kODADNOCELN = DJKINHPPLHP<HPHLFGIFBGA>(item);
					break;
				case 604u:
				case 904u:
					kODADNOCELN = DJKINHPPLHP<EPJBEABFMDJ>(item);
					break;
				case 602u:
				case 912u:
					kODADNOCELN = DJKINHPPLHP<EAEIMPLJCEI>(item);
					break;
				case 609u:
				case 909u:
					kODADNOCELN = DJKINHPPLHP<KPBGICKOOLO>(item);
					break;
				case 610u:
				case 905u:
					kODADNOCELN = DJKINHPPLHP<HIDLBEPOJDK>(item);
					break;
				case 613u:
				case 614u:
				case 617u:
				case 618u:
				case 637u:
					kODADNOCELN = DJKINHPPLHP<CMHNPCFOBNH>(item);
					break;
				case 605u:
				case 903u:
					kODADNOCELN = DJKINHPPLHP<FAKINPMEMMO>(item);
					break;
				case 9999u:
					kODADNOCELN = DJKINHPPLHP<DBNCMLPOMFJ>(item);
					break;
				case 606u:
					kODADNOCELN = DJKINHPPLHP<NEOPBOGFFGE>(item);
					break;
				case 402u:
				case 403u:
				case 404u:
				case 405u:
				case 406u:
				case 407u:
				case 408u:
				case 409u:
				case 410u:
				case 411u:
				case 412u:
				case 413u:
				case 414u:
				case 415u:
				case 911u:
					kODADNOCELN = DJKINHPPLHP<CIMFEGCMEIB>(item);
					break;
				case 611u:
				case 910u:
					kODADNOCELN = DJKINHPPLHP<GJKBMAMJKND>(item);
					break;
				case 701u:
					kODADNOCELN = DJKINHPPLHP<GFEGKOIIDDJ>(item);
					break;
				case 638u:
					kODADNOCELN = DJKINHPPLHP<BMKACJKLGPN>(item);
					break;
				case 616u:
					kODADNOCELN = DJKINHPPLHP<HHFKEKBDJFF>(item);
					break;
				case 615u:
					kODADNOCELN = DJKINHPPLHP<GDGMKBINICO>(item);
					break;
				case 619u:
					kODADNOCELN = DJKINHPPLHP<PDGNMDBNNCF>(item);
					break;
				case 702u:
					kODADNOCELN = DJKINHPPLHP<BENGPKKHKLI>(item);
					break;
				case 620u:
					kODADNOCELN = DJKINHPPLHP<FGLCBOLKHHE>(item);
					break;
				case 621u:
					kODADNOCELN = DJKINHPPLHP<NBJJMLEHDCE>(item);
					break;
				case 632u:
					kODADNOCELN = DJKINHPPLHP<BHLAJGBDHAA>(item);
					break;
				case 634u:
					kODADNOCELN = DJKINHPPLHP<CPKDPPMBEGD>(item);
					break;
				case 636u:
					kODADNOCELN = DJKINHPPLHP<HDOAMOOLFKC>(item);
					break;
				}
				if (kODADNOCELN != null)
				{
					kODADNOCELN.KKLDDNLAGHN = (KLDJMLMACHB)num;
				}
			}
		}
	}

	private void OELDECCKDGJ()
	{
		GameObject gameObject = GBNCDMBLKMC();
		if (!(gameObject == null))
		{
			ODKLGJBFFIA(gameObject.transform, 2);
		}
	}

	public GameObject GBNCDMBLKMC()
	{
		if (NGDDIIBGNLA != null)
		{
			return NGDDIIBGNLA.gameObject;
		}
		return null;
	}

	public void BGKHPFGFAFE(uint ANMNDKFBGLL)
	{
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL);
		if (dataById == null)
		{
			return;
		}
		MJKGILDKGDH dataById2 = LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById.LEJCBAAFINL);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.HGDCIDANMCL)
		{
			if (item == FCPGFIFHLFO)
			{
				HGHLFDPBKGO(ANMNDKFBGLL);
				break;
			}
		}
	}

	public void EPPJKIFBJGM(uint OAIEIPFCFFJ, string ALHEGFAJBDG, bool JMIBAFKJDJF)
	{
		if (GBNCDMBLKMC() == null)
		{
			return;
		}
		if (!GHDCKBCPNII.ContainsKey(OAIEIPFCFFJ))
		{
			GHDCKBCPNII.Add(OAIEIPFCFFJ, new List<Transform>());
			if (!MFOJJCADFLK.FNGCCMMKDEK(ALHEGFAJBDG) && ALHEGFAJBDG != "0")
			{
				Transform transform = GBNCDMBLKMC().transform.Find(ALHEGFAJBDG);
				if (transform != null)
				{
					GHDCKBCPNII.get_Item(OAIEIPFCFFJ).Add(transform);
				}
			}
			else
			{
				for (int i = 0; i < GBNCDMBLKMC().transform.childCount; i++)
				{
					Transform child = GBNCDMBLKMC().transform.GetChild(i);
					if (child.gameObject.activeSelf)
					{
						GHDCKBCPNII.get_Item(OAIEIPFCFFJ).Add(child);
					}
				}
			}
		}
		foreach (Transform item in GHDCKBCPNII.get_Item(OAIEIPFCFFJ))
		{
			item.KJKHOEOBEPE(JMIBAFKJDJF);
		}
	}

	public void MALGHODLJGG(KLDJMLMACHB KKLDDNLAGHN)
	{
		try
		{
			if (!OEGPPIBHOMI.BCBAEGKIIPL.Equals(Vector3.zero))
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FJOCHNHAOLH(OEGPPIBHOMI.BCBAEGKIIPL, OEGPPIBHOMI.LGJOJCKGNPI);
			}
			if (KKLDDNLAGHN == KLDJMLMACHB.IsoPlantingFlower && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.EJECNEKDCLK(31410u))
			{
				return;
			}
			foreach (KODADNOCELN item in MDDAAOBADCH)
			{
				if (item.KKLDDNLAGHN == KKLDDNLAGHN)
				{
					item.PJGMCHGLMAD();
					break;
				}
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(string.Concat(new object[4] { "TryInteractionError: ", ex, ",interactionType = ", KKLDDNLAGHN }));
		}
	}

	private void ILEPGCPHMII(MeshRenderer[] EKPGHPFMOBK, string GCCCBHHKFIM, uint IALOCOGCGKF, bool JLKKIELGBJL)
	{
		string[] array = GCCCBHHKFIM.Split(',');
		for (int i = 0; i < EKPGHPFMOBK.Length; i++)
		{
			Match match = Regex.Match(EKPGHPFMOBK[i].name, "_(\\d{2})");
			if (!match.Success)
			{
				continue;
			}
			int num = int.Parse(match.Groups.get_Item(1).Value) - 1;
			if (num < array.Length && num >= 0)
			{
				switch (IALOCOGCGKF)
				{
				case 1u:
				{
					Material material2 = (JLKKIELGBJL ? Singleton<JIHMNDGPNMF>.Instance.EDDLANMCIDN(array[num]) : Singleton<JIHMNDGPNMF>.Instance.CAIABEJGCGI(array[num]));
					EKPGHPFMOBK[i].material = material2;
					break;
				}
				case 2u:
				{
					Material material = (JLKKIELGBJL ? Singleton<JIHMNDGPNMF>.Instance.IDMDLIFCFCK(array[num]) : Singleton<JIHMNDGPNMF>.Instance.PBKOGBDEILC(array[num]));
					EKPGHPFMOBK[i].material = material;
					break;
				}
				}
			}
		}
	}

	private void ODKLGJBFFIA(Transform NMMILDIJDLE, int NAKFAFBGGBL)
	{
		if (NAKFAFBGGBL <= 0 || NMMILDIJDLE == null)
		{
			return;
		}
		for (int i = 0; i < NMMILDIJDLE.childCount; i++)
		{
			Transform child = NMMILDIJDLE.GetChild(i);
			if (child != null && !CHGEGFMPDME(child))
			{
				ODKLGJBFFIA(child, NAKFAFBGGBL - 1);
			}
		}
	}

	internal void LCEFKAIFIOK()
	{
		ILIMIOMAJKD = true;
		OGIMELBPMAF();
	}

	public void HGHLFDPBKGO(uint ANMNDKFBGLL)
	{
		if (OEGPPIBHOMI == null)
		{
			return;
		}
		if (ANMNDKFBGLL == 0)
		{
			BNNFCDLNJCN();
			AAHIADGFLPN();
		}
		else
		{
			if (OOHDFJPKHDH != null && OOHDFJPKHDH.HNIDJCFPKDO == ANMNDKFBGLL)
			{
				return;
			}
			LoggerHelper.Info($"[ChangeFurnitureOutfit] 家具id = {FCPGFIFHLFO},外观id = {ANMNDKFBGLL}");
			CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL);
			if (dataById == null)
			{
				BNNFCDLNJCN();
				AAHIADGFLPN();
				return;
			}
			OOHDFJPKHDH = dataById;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.OPDHIKGEPBG();
			if (!string.IsNullOrEmpty(OOHDFJPKHDH.FAJGLAIKEKK))
			{
				EPJOLKJAFGP(OOHDFJPKHDH.FAJGLAIKEKK, JLKKIELGBJL: false);
			}
			else if (string.IsNullOrEmpty(OOHDFJPKHDH.FAJGLAIKEKK) && !OIFPMECFHMF)
			{
				EPJOLKJAFGP(OEGPPIBHOMI.KBBFODEPNLK, JLKKIELGBJL: true);
			}
			OGOOLJCOOMM();
			if (!string.IsNullOrEmpty(OOHDFJPKHDH.FHIBFKPEFOG))
			{
				ILNAJBFNGPL(OOHDFJPKHDH.FHIBFKPEFOG);
			}
			JPKMJAFPEFF();
			if (!string.IsNullOrEmpty(OOHDFJPKHDH.HOMCBAJLLJF))
			{
				MJONBFHKJJP(OOHDFJPKHDH.HOMCBAJLLJF);
			}
			if (!string.IsNullOrEmpty(OOHDFJPKHDH.EHPDAKJDAPA))
			{
				MeshRenderer[] componentsInChildren = GBNCDMBLKMC().GetComponentsInChildren<MeshRenderer>();
				ILEPGCPHMII(componentsInChildren, OOHDFJPKHDH.EHPDAKJDAPA, OEGPPIBHOMI.JOFIAMOEKMI, JLKKIELGBJL: false);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.EENLEOJHMGF(GBNCDMBLKMC());
			LNKFFLJALDN();
			AAHIADGFLPN();
		}
	}

	private void NFHMBEGNHLH()
	{
		if (DLFMFHKOPDO != null)
		{
			DLFMFHKOPDO.NFHMBEGNHLH();
		}
	}

	private KODADNOCELN DJKINHPPLHP<T>(KIFAHDCJPML DKAFGABDJLJ = null) where T : KODADNOCELN
	{
		T val = Activator.CreateInstance<T>();
		val.PKBKGFGNFBL(this, FGGOFDJBDKM, FCPGFIFHLFO, OEGPPIBHOMI);
		val.FNMCIBMKENJ(DKAFGABDJLJ);
		MDDAAOBADCH.Add(val);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(val);
		return val;
	}

	internal void OGIMELBPMAF(bool NCMCKBNHNBG = false)
	{
		if (!DNHLLPJDDCD && OEGPPIBHOMI != null && !(NGDDIIBGNLA == null))
		{
			uint aNMNDKFBGLL = OOHDFJPKHDH?.HNIDJCFPKDO ?? 0;
			JFIJHGMFIDH.IMEHFOJFKKB?.IPMOPPBKIKJ(NGDDIIBGNLA.gameObject, FCPGFIFHLFO, aNMNDKFBGLL, ILIMIOMAJKD && NGDDIIBGNLA.isActiveAndEnabled, NCMCKBNHNBG);
		}
	}

	private void DAFFCFNMHOL()
	{
		if (LAEAACMGCPN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LAEAACMGCPN);
			LAEAACMGCPN = null;
		}
		if (NIFLOKLKKGJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NIFLOKLKKGJ);
			NIFLOKLKKGJ = null;
		}
	}

	public void OIFGBLHNECK(uint KMFPLPHLAFP = 0u)
	{
		FurnitureBinding furnitureBinding = NGDDIIBGNLA;
		DAFFCFNMHOL();
		OAPCJLJDEDA oAPCJLJDEDA = Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF();
		if (oAPCJLJDEDA == OAPCJLJDEDA.None)
		{
			if (KMFPLPHLAFP != 0)
			{
				HKJDEHHCHOI dataById = LKPKEOCIFAI.CHGHFLBEGFC.GetDataById(KMFPLPHLAFP);
				if (!string.IsNullOrEmpty(dataById.AOMNHBLIEOK))
				{
					EPJOLKJAFGP(dataById.AOMNHBLIEOK, JLKKIELGBJL: false);
				}
				else if (string.IsNullOrEmpty(dataById.AOMNHBLIEOK) && !OIFPMECFHMF)
				{
					EPJOLKJAFGP(OEGPPIBHOMI.KBBFODEPNLK, JLKKIELGBJL: true);
				}
			}
			if (NGDDIIBGNLA != furnitureBinding)
			{
				OGIMELBPMAF();
			}
			return;
		}
		BJDIAEPAPMC bJDIAEPAPMC = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK;
		HKJDEHHCHOI dataById2 = LKPKEOCIFAI.CHGHFLBEGFC.GetDataById(bJDIAEPAPMC.KDLGOFFHGDH);
		if (dataById2 == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(dataById2.AOMNHBLIEOK))
		{
			EPJOLKJAFGP(dataById2.AOMNHBLIEOK, JLKKIELGBJL: false);
		}
		else if (string.IsNullOrEmpty(dataById2.AOMNHBLIEOK) && !OIFPMECFHMF)
		{
			EPJOLKJAFGP(OEGPPIBHOMI.KBBFODEPNLK, JLKKIELGBJL: true);
		}
		if (NGDDIIBGNLA != furnitureBinding)
		{
			OGIMELBPMAF();
		}
		float y = (float)dataById2.BFEGNCCNCEN;
		switch (oAPCJLJDEDA)
		{
		case OAPCJLJDEDA.Growing:
		case OAPCJLJDEDA.Mature:
		{
			GMABEGALFID gMABEGALFID = Singleton<ELCLECKEIGP>.Instance.CKOBNMAMLOK();
			if (gMABEGALFID.JJDBINEHHEK == 5)
			{
				LAEAACMGCPN = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(dataById2.LEJGMIELLCL);
			}
			else if (gMABEGALFID.JJDBINEHHEK == 6)
			{
				LAEAACMGCPN = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(dataById2.HOCBKNIBBEH);
			}
			else
			{
				LAEAACMGCPN = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(gMABEGALFID.DOEDNPPGCON);
			}
			break;
		}
		case OAPCJLJDEDA.Withered:
		case OAPCJLJDEDA.Dead:
			LAEAACMGCPN = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(LKPKEOCIFAI.AJNEACNDGFF.IJFNMDDKJLC);
			break;
		}
		if (LAEAACMGCPN != null)
		{
			LAEAACMGCPN.transform.SetParent(GBNCDMBLKMC().transform);
			LAEAACMGCPN.transform.localPosition = new Vector3(0f, y, 0f);
			LAEAACMGCPN.transform.localEulerAngles = Vector3.zero;
		}
		HHLEDEFBCLL hHLEDEFBCLL = BNBIEELLEML.CHHLGPGMKJD(bJDIAEPAPMC.JENMMJFKBCO);
		if (hHLEDEFBCLL != null && !string.IsNullOrEmpty(hHLEDEFBCLL.PGIMOHJPJPO) && oAPCJLJDEDA != OAPCJLJDEDA.Mature)
		{
			NIFLOKLKKGJ = Singleton<JIHMNDGPNMF>.Instance.EBDIKFMNGIM(hHLEDEFBCLL.PGIMOHJPJPO);
			if (NIFLOKLKKGJ != null)
			{
				NIFLOKLKKGJ.transform.SetParent(GBNCDMBLKMC().transform);
				NIFLOKLKKGJ.transform.localPosition = Vector3.zero;
				NIFLOKLKKGJ.transform.localEulerAngles = Vector3.zero;
			}
		}
	}

	public bool LFCCHPJMAED()
	{
		if (OEGPPIBHOMI != null)
		{
			return OEGPPIBHOMI.JIIPDDKNOML == 1;
		}
		return false;
	}

	public bool PCBHIJOLLKJ()
	{
		if (OEGPPIBHOMI != null)
		{
			return OEGPPIBHOMI.JIIPDDKNOML == 2;
		}
		return false;
	}

	public void LKOLLIOIEBI()
	{
		if (GGGPFJMCOBN != null)
		{
			GGGPFJMCOBN.Update();
		}
		HNPEHOONOBO();
	}

	public void IDLGIOCPGGO(bool JMIBAFKJDJF)
	{
		if (GGGPFJMCOBN != null)
		{
			bool flag = Singleton<BMBOLPLPHGK>.Instance.GHNBGJIIIKH(FCPGFIFHLFO);
			GGGPFJMCOBN.PHGOAMJKHEP(JMIBAFKJDJF & flag);
		}
	}

	public Transform HPNNKKAJCHP()
	{
		if (NGDDIIBGNLA != null)
		{
			Transform transform = NGDDIIBGNLA.transform.Find("CameraPoint");
			if (transform == null)
			{
				GameObject gameObject = new GameObject("CameraPoint");
				gameObject.transform.SetParent(NGDDIIBGNLA.transform, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3(0f, 2f, 3.6f);
				gameObject.transform.localEulerAngles = new Vector3(20f, -180f, 0f);
				transform = gameObject.transform;
			}
			return transform;
		}
		return null;
	}

	private void EPJOLKJAFGP(string PGBJEGKDNEF, bool JLKKIELGBJL)
	{
		if (OEGPPIBHOMI.JOFIAMOEKMI == 3)
		{
			PGBJEGKDNEF += BNBIEELLEML.GAFDJMEFEJO();
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DHEMOHEABAG(PGBJEGKDNEF);
		if (!(gameObject == null) && !(NGDDIIBGNLA == null))
		{
			OIFPMECFHMF = JLKKIELGBJL;
			gameObject.transform.SetParent(NGDDIIBGNLA.transform.parent);
			gameObject.transform.position = NGDDIIBGNLA.transform.position;
			gameObject.transform.localEulerAngles = NGDDIIBGNLA.transform.localEulerAngles;
			FurnitureBinding component = gameObject.GetComponent<FurnitureBinding>();
			if (component != null)
			{
				component.OEOKGCNADEJ(this);
			}
			if (NGDDIIBGNLA != null)
			{
				NGDDIIBGNLA.MHEEICBDOEE();
				DLFMFHKOPDO.MHEEICBDOEE();
			}
			NGDDIIBGNLA = component;
			GHDCKBCPNII.Clear();
			DDADKNNALBM();
			ECBNCAJMOIG();
			OELDECCKDGJ();
		}
	}

	public void BBEFGHMKJMN(uint LCHBIFICKIB)
	{
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(LCHBIFICKIB);
		foreach (uint item in dataById.ANIKJFPGFHO)
		{
			CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item);
			if (dataById2 == null)
			{
				continue;
			}
			MJKGILDKGDH dataById3 = LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById2.LEJCBAAFINL);
			if (dataById3 == null)
			{
				continue;
			}
			foreach (uint item2 in dataById3.HGDCIDANMCL)
			{
				if (item2 == FCPGFIFHLFO)
				{
					HGHLFDPBKGO(item);
					return;
				}
			}
		}
		foreach (uint item3 in dataById.NLALHJPFMHC)
		{
			IHDMGCPOKLN dataById4 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item3);
			if (dataById4 == null)
			{
				continue;
			}
			BDFCAFEJNNF dataById5 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(dataById4.MEENMNCCEFJ);
			if (dataById5 == null)
			{
				continue;
			}
			foreach (uint item4 in dataById5.ONFNKGIOIAH)
			{
				if (item4 != FCPGFIFHLFO)
				{
					continue;
				}
				LEHLFIHMDPK dataById6 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item4);
				NCKCOELMFJL dataById7 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(dataById6.LEJCBAAFINL);
				if (dataById7 == null)
				{
					continue;
				}
				foreach (uint item5 in dataById7.CBNANIEIDMO)
				{
					CONDFODNIPL dataById8 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item5);
					if (dataById8.EBGDFPKGDBA == item3 && dataById8.EJAINCBCOHJ == LCHBIFICKIB)
					{
						HGHLFDPBKGO(item5);
						return;
					}
				}
			}
		}
	}

	public string DPFKAHJAECA()
	{
		if (OEGPPIBHOMI == null)
		{
			return "";
		}
		return OEGPPIBHOMI.JOAPNCJEPOL.EFBNCCHMFCE;
	}

	private void AAHIADGFLPN()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyRoomOutfit, null, FGGOFDJBDKM);
	}

	public void LNKFFLJALDN()
	{
		OGIMELBPMAF(NCMCKBNHNBG: true);
	}

	private void OGOOLJCOOMM()
	{
		if (KOAAKCPEGAG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KOAAKCPEGAG);
			KOAAKCPEGAG = null;
		}
	}

	public bool AHBBFCFCLMB(uint GHBFIPLHELO)
	{
		foreach (KODADNOCELN item in MDDAAOBADCH)
		{
			if (item.JNDFOMBONDE.ENJFAHGNLKK == GHBFIPLHELO)
			{
				return true;
			}
		}
		return false;
	}

	private void OFIBOPNLAJI()
	{
		if (OEGPPIBHOMI != null)
		{
			DLFMFHKOPDO.OFIBOPNLAJI();
		}
	}

	private void HNPEHOONOBO()
	{
		Transform transform = GBNCDMBLKMC()?.transform;
		if (transform == null)
		{
			return;
		}
		bool flag = true;
		foreach (uint item in OEGPPIBHOMI.AKLAEDIDDBC)
		{
			ECBMNFJIJGM dataById = LKPKEOCIFAI.FNFAPPPEJBP.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			switch (dataById.CANDAPLNOMJ)
			{
			case 101u:
			case 102u:
			{
				string[] array2 = dataById.FJPEDDJOIPP.Split(',');
				if (array2.Length != 2)
				{
					break;
				}
				float num3 = float.Parse(array2[0]);
				float num4 = float.Parse(array2[1]);
				Transform transform2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
				if (!(transform2 != null))
				{
					break;
				}
				float num5 = Vector3.Distance(new Vector3(transform2.position.x, 0f, transform2.position.z), new Vector3(transform.position.x, 0f, transform.position.z));
				if (dataById.CANDAPLNOMJ == 101)
				{
					if (num5 > num3)
					{
						flag = false;
					}
					else if (Mathf.Abs(transform2.position.y - transform.position.y) > num4)
					{
						flag = false;
					}
				}
				else if (dataById.CANDAPLNOMJ == 102)
				{
					if (num5 < num3)
					{
						flag = false;
					}
					else if (Mathf.Abs(transform2.position.y - transform.position.y) < num4)
					{
						flag = false;
					}
				}
				break;
			}
			case 201u:
			{
				int num = int.Parse(dataById.FJPEDDJOIPP);
				int num2 = ((!LobbyHelper.ELPMFBDPLID()) ? 1 : 0);
				if (num != num2)
				{
					flag = false;
				}
				break;
			}
			case 301u:
			case 302u:
			{
				string[] array = dataById.FJPEDDJOIPP.Split(',');
				if (array.Length != 2 || !DateTime.TryParse(array[0] + " " + array[1], out var result))
				{
					break;
				}
				if (dataById.CANDAPLNOMJ == 301)
				{
					if (DateTime.Now > result)
					{
						flag = false;
					}
				}
				else if (dataById.CANDAPLNOMJ == 302 && DateTime.Now < result)
				{
					flag = false;
				}
				break;
			}
			}
			if (!flag)
			{
				break;
			}
		}
		EJNFLPLJKKL(flag);
		foreach (string item2 in OEGPPIBHOMI.PLFNCMOFLGE)
		{
			if (KPFNMILPLGH.TryGetValue(item2, out var value))
			{
				value.KJKHOEOBEPE(flag);
			}
		}
	}

	public void EKAIALCAEOO()
	{
		if (MDDAAOBADCH.Count > 0)
		{
			if (GGGPFJMCOBN != null)
			{
				GGGPFJMCOBN.BGEOHDGJPOC();
			}
			GGGPFJMCOBN = new PPKBLAEHNAG();
			GGGPFJMCOBN.LPGHBBNLIFA(this);
			IDLGIOCPGGO(JMIBAFKJDJF: true);
		}
	}

	private void ECBNCAJMOIG()
	{
		KPFNMILPLGH.Clear();
		Transform transform = GBNCDMBLKMC()?.transform;
		if (transform == null)
		{
			return;
		}
		foreach (uint item in OEGPPIBHOMI.AKLAEDIDDBC)
		{
			if (LKPKEOCIFAI.FNFAPPPEJBP.GetDataById(item) == null)
			{
				continue;
			}
			foreach (string item2 in OEGPPIBHOMI.PLFNCMOFLGE)
			{
				if (!KPFNMILPLGH.ContainsKey(item2))
				{
					Transform transform2 = transform.Find(item2);
					if (transform2 != null)
					{
						KPFNMILPLGH.set_Item(item2, transform2);
					}
				}
			}
		}
	}

	public BoxCollider IPLMDEILFHP()
	{
		return GBNCDMBLKMC()?.GetComponent<BoxCollider>();
	}

	public void LPGHBBNLIFA(FurnitureBinding NGDDIIBGNLA, bool NNDKKKIIBOH, PJOLOJOBHBJ FGBBNAOCOJJ = null)
	{
		this.NNDKKKIIBOH = NNDKKKIIBOH;
		if (NGDDIIBGNLA == null)
		{
			return;
		}
		FGGOFDJBDKM = NGDDIIBGNLA.roomId;
		FCPGFIFHLFO = NGDDIIBGNLA.furnitureId;
		this.NGDDIIBGNLA = NGDDIIBGNLA;
		DHKDAEOFAHE = FGBBNAOCOJJ;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HJHOFADOCIJ(this);
		if (FCPGFIFHLFO == 0)
		{
			return;
		}
		OEGPPIBHOMI = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		if (OEGPPIBHOMI == null)
		{
			return;
		}
		IJPDPBJFINJ();
		OELDECCKDGJ();
		EKAIALCAEOO();
		DLFMFHKOPDO = JKMBECCFDJK.CJJJCBGEKEF(this);
		DDADKNNALBM();
		ECBNCAJMOIG();
		KCGOKEBMBGA = GBNCDMBLKMC()?.GetComponent<FurnitureSpot>();
		LNKFFLJALDN();
		if (MLLIOADHKLB)
		{
			GameObject gameObject = GBNCDMBLKMC();
			if (gameObject != null)
			{
				KGNLLCPEHEL = gameObject.transform.Find("Collision/staircase")?.gameObject;
				NMJCHCIKODC = gameObject.transform.Find("Collision/staircase_slope")?.gameObject;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.OAOBFAJFBDP(FGGOFDJBDKM, KGNLLCPEHEL, NMJCHCIKODC);
			}
		}
	}

	public void PFFIJPJBPJM(bool EHFFMDCELCN)
	{
		if (FGHPJNKLJLD)
		{
			NFHMBEGNHLH();
		}
		else if (EHFFMDCELCN)
		{
			OFIBOPNLAJI();
		}
		else
		{
			NFHMBEGNHLH();
		}
	}

	public void DDADKNNALBM()
	{
		if (!BICMPIPKKFC)
		{
			DLFMFHKOPDO.DDADKNNALBM();
		}
		IDLGIOCPGGO(FGHPJNKLJLD);
	}

	public void PBGFKLPHAOP(bool JLDANEKNAAH)
	{
		if (NGDDIIBGNLA != null && !JFPOGAGGFHP)
		{
			if (JLDANEKNAAH)
			{
				DLFMFHKOPDO.DDADKNNALBM();
			}
			else
			{
				NGDDIIBGNLA.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public Transform CBAOPPPPHLO(uint HDDAFLOJBLL)
	{
		if (NGDDIIBGNLA != null)
		{
			return NGDDIIBGNLA.transform.Find($"PlacementGroup/Point{HDDAFLOJBLL}");
		}
		return null;
	}

	public void MHEEICBDOEE()
	{
		if (DNHLLPJDDCD)
		{
			return;
		}
		DNHLLPJDDCD = true;
		if (MLLIOADHKLB)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AHNIHLCOEEE(FGGOFDJBDKM, KGNLLCPEHEL, NMJCHCIKODC);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.NHNNIHDMJJB(this);
		OGOOLJCOOMM();
		MPMJNDOINFL();
		DAFFCFNMHOL();
		foreach (KODADNOCELN item in MDDAAOBADCH)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(item);
			item.OONPKLNIDAK();
		}
		if (NGDDIIBGNLA != null)
		{
			NGDDIIBGNLA.MHEEICBDOEE();
			NGDDIIBGNLA = null;
		}
		if (GGGPFJMCOBN != null)
		{
			GGGPFJMCOBN.BGEOHDGJPOC();
			GGGPFJMCOBN = null;
		}
		if (DLFMFHKOPDO != null)
		{
			DLFMFHKOPDO.MHEEICBDOEE();
			DLFMFHKOPDO = null;
		}
	}
}
