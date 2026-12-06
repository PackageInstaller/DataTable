using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

namespace UI._3DModel.CollectionRoom;

public class CollectionRoomObjManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GCJEOJKFHLL
	{
		public Action callback;

		internal void CCJIBLCJPLM(int no)
		{
			callback?.Invoke();
		}

		public GCJEOJKFHLL()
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
	}

	public int ObjLayer;

	private Transform MGCFPAILPAN;

	private Transform CHGBILFNBCA;

	private Transform FKFILMBNPAI;

	private Dictionary<uint, AEALEEPCNCO> NEHAKAPGHOC = new Dictionary<uint, AEALEEPCNCO>();

	private RaycastHit[] BLPLCHDGCKA = new RaycastHit[3];

	private HBMFFGOAAJB NFDFLDCFAFE;

	private CNMMKFNGAMN NIFKPJELMNL;

	private GameObject DPENNDNAPNE;

	private GameObject MKNEBOECPAG
	{
		get
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0007: Stack underflow*/ == 3L)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xED*/;
		}
	}

	public Transform GLNLIIKAMIO => CHGBILFNBCA;

	public Transform DJDGLCJLEIH => FKFILMBNPAI;

	public Dictionary<uint, AEALEEPCNCO> GGCKNHPMDEH => NEHAKAPGHOC;

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public HBMFFGOAAJB EPBBKCBJPDK => NFDFLDCFAFE;

	public void GCOIBHGFMOC()
	{
		IEJCJIFLBMD();
		NFDFLDCFAFE?.GCOIBHGFMOC();
		CPKIJNDICPK();
	}

	public void KBPNLPGNDNK(bool IDJOLHPECMD)
	{
		MKNEBOECPAG?.KJKHOEOBEPE(!IDJOLHPECMD);
		CHGBILFNBCA?.KJKHOEOBEPE(!IDJOLHPECMD);
		FKFILMBNPAI?.KJKHOEOBEPE(!IDJOLHPECMD);
	}

	private void LPLBGDCPCJB()
	{
		NFDFLDCFAFE?.GCOIBHGFMOC();
		NFDFLDCFAFE = new HBMFFGOAAJB(this);
		NFDFLDCFAFE.JNMIACLMIMC(Singleton<OCOKBDONLOK>.Instance.BDBLIFFMHNC, Singleton<OCOKBDONLOK>.Instance.OPLJIBBDCDE);
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	public void KMPNMPOOLLC(uint HBEALIHDADG)
	{
		NFDFLDCFAFE?.KMPNMPOOLLC(HBEALIHDADG);
	}

	public void JFBKIFLMANC(GameObject BPNAMLNEDMJ)
	{
		NFDFLDCFAFE?.GCOIBHGFMOC();
		NFDFLDCFAFE = new HBMFFGOAAJB(this);
		NFDFLDCFAFE.JFBKIFLMANC(BPNAMLNEDMJ);
		CHGBILFNBCA.position = NFDFLDCFAFE.EEICGDNBCHC.position;
		CHGBILFNBCA.eulerAngles = NFDFLDCFAFE.EEICGDNBCHC.eulerAngles;
	}

	public bool HLALIONNOKO(uint HBEALIHDADG, uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		return NFDFLDCFAFE.HLALIONNOKO(HBEALIHDADG, FDFDMHAIGAM, AIGIHCNDCGL);
	}

	public void GECNEJLEEIK()
	{
		IEJCJIFLBMD();
		foreach (KeyValuePair<uint, GPDKGJNAOKO> item in Singleton<OCOKBDONLOK>.Instance.HCOOEBEGNDK)
		{
			DPAFNDEMMFC(item.Key, NGBEIAMOCNC: false, NJHOOKGFIDN: false);
		}
	}

	public void CPKIJNDICPK()
	{
		if (!(null == DPENNDNAPNE))
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DPENNDNAPNE);
			DPENNDNAPNE = null;
			NIFKPJELMNL = null;
		}
	}

	public void JLKCLNKNGPK(GameObject GCMJDPMOHGA)
	{
		ObjLayer = LayerMask.NameToLayer("Friend");
	}

	public void DPFICIBAILK(uint HBEALIHDADG, uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		NFDFLDCFAFE?.DPFICIBAILK(HBEALIHDADG, FDFDMHAIGAM, AIGIHCNDCGL);
	}

	private void FHMJGPCACOM()
	{
		FKFILMBNPAI = new GameObject("[CollectionItemRoot]").transform;
		FKFILMBNPAI.SetParent(transform);
		FKFILMBNPAI.localPosition = Vector3.zero;
		FKFILMBNPAI.localEulerAngles = Vector3.zero;
	}

	public void FCNAJPOKDJF()
	{
		if (NEHAKAPGHOC.Count <= 0)
		{
			return;
		}
		foreach (AEALEEPCNCO value in NEHAKAPGHOC.Values)
		{
			Singleton<JAFOLEPKFME>.Instance.COKECCCMNEA(value.KGKGMBEKGAO);
		}
	}

	public void DPAFNDEMMFC(uint HCGPJEEKLPB, bool NGBEIAMOCNC = false, bool NJHOOKGFIDN = true)
	{
		if (HCGPJEEKLPB == 0)
		{
			return;
		}
		NEHAKAPGHOC.TryGetValue(HCGPJEEKLPB, out var value);
		if (value != null)
		{
			value.FBDPGDOINDK();
			return;
		}
		value = new AEALEEPCNCO(this);
		value.MHEECDNELNJ(HCGPJEEKLPB);
		if (NGBEIAMOCNC)
		{
			value.BALPIEBDPNB();
		}
		NEHAKAPGHOC.Add(HCGPJEEKLPB, value);
		if (NJHOOKGFIDN)
		{
			Singleton<JAFOLEPKFME>.Instance.GLFGOPOJCNA(HCGPJEEKLPB);
		}
	}

	public AEALEEPCNCO NPEBDAGGJGE(uint CEBGMKEMANG)
	{
		AEALEEPCNCO aEALEEPCNCO = new AEALEEPCNCO(this);
		aEALEEPCNCO.OCFIFJOMCOH(CEBGMKEMANG);
		NEHAKAPGHOC.Add(aEALEEPCNCO.KGKGMBEKGAO, aEALEEPCNCO);
		return aEALEEPCNCO;
	}

	public Vector3 JPFBCEEIMMM(uint HBEALIHDADG, uint FDFDMHAIGAM)
	{
		return NFDFLDCFAFE.JPFBCEEIMMM(HBEALIHDADG, FDFDMHAIGAM);
	}

	public void IEJCJIFLBMD()
	{
		if (NEHAKAPGHOC.Count > 0)
		{
			foreach (AEALEEPCNCO value in NEHAKAPGHOC.Values)
			{
				value?.GCOIBHGFMOC();
			}
		}
		NEHAKAPGHOC = new Dictionary<uint, AEALEEPCNCO>();
	}

	public void HLLAFKMLFGL(uint DIFPDBHBDAA)
	{
		if (NEHAKAPGHOC.Count <= 0)
		{
			return;
		}
		foreach (AEALEEPCNCO item in PCGPLLGBFMF(DIFPDBHBDAA))
		{
			DGOJBKOMHOK(item.KGKGMBEKGAO);
		}
	}

	public void GKHNNHJIBCN(LMINNHHJCFP FMJMFGLKGEP)
	{
		NFDFLDCFAFE?.GCOIBHGFMOC();
		NFDFLDCFAFE = new HBMFFGOAAJB(this);
		NFDFLDCFAFE.JNMIACLMIMC(FMJMFGLKGEP.MFBBLNDDNGC, FMJMFGLKGEP.OPLJIBBDCDE);
		IEJCJIFLBMD();
		RepeatedField<uint> repeatedField = FMJMFGLKGEP.NDHDOOMPOGJ;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint hCGPJEEKLPB = repeatedField[i];
			DPAFNDEMMFC(hCGPJEEKLPB);
		}
	}

	public void PLNDGPBBFBG(uint HBEALIHDADG, uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		NFDFLDCFAFE?.PLNDGPBBFBG(HBEALIHDADG, FDFDMHAIGAM, AIGIHCNDCGL);
	}

	public (uint areaIndex, uint posIndex) HAMLJADMKOP(uint DIFPDBHBDAA)
	{
		return NFDFLDCFAFE.HAMLJADMKOP(DIFPDBHBDAA);
	}

	public AEALEEPCNCO MGJMNLGJHDD(Vector3 GPAMMKPMLML)
	{
		if (Physics.RaycastNonAlloc(KPADMDOFCMJ.ScreenPointToRay(GPAMMKPMLML), BLPLCHDGCKA, 100f, 1 << KBEBLHEANKM.HFBHJCMDEBI) == 0)
		{
			return null;
		}
		RaycastHit raycastHit = BLPLCHDGCKA[0];
		RaycastHit[] bLPLCHDGCKA = BLPLCHDGCKA;
		for (int i = 0; i < bLPLCHDGCKA.Length; i++)
		{
			RaycastHit raycastHit2 = bLPLCHDGCKA[i];
			if (!(null == raycastHit2.transform) && !(raycastHit2.transform == NFDFLDCFAFE.EEICGDNBCHC))
			{
				raycastHit = raycastHit2;
				break;
			}
		}
		foreach (AEALEEPCNCO value in NEHAKAPGHOC.Values)
		{
			if (!(raycastHit.transform != value.LLFPEJHNBOJ.transform))
			{
				return value;
			}
		}
		return null;
	}

	public void GIMONDNJNPA(uint DIFPDBHBDAA, bool MDGMOALONOI)
	{
		MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomCameraManager.HIMINJBGPJG(MDGMOALONOI);
		CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA);
		if (dataById == null || (NIFKPJELMNL != null && NIFKPJELMNL.BGDMCMHAOEP.Equals(dataById.BGDMCMHAOEP) && null != DPENNDNAPNE))
		{
			return;
		}
		if (null != DPENNDNAPNE)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DPENNDNAPNE);
		}
		NIFKPJELMNL = dataById;
		if (dataById.PAPJDGEPNMB == 1)
		{
			DPENNDNAPNE = Singleton<JIHMNDGPNMF>.Instance.FEBHAKGMFLL(dataById.FLFACOEDHGC, dataById.BGDMCMHAOEP);
		}
		else if (dataById.PAPJDGEPNMB == 2)
		{
			DPENNDNAPNE = Singleton<JIHMNDGPNMF>.Instance.FGNCBNADIMI(dataById.BGDMCMHAOEP);
		}
		if (!(null != DPENNDNAPNE))
		{
			return;
		}
		Transform transform = null;
		string text = dataById.NCJNDEEICPN;
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			text = text.Substring(1);
			string[] array = text.Split(',');
			if (array.Length == 9)
			{
				try
				{
					Vector3 localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
					Vector3 localEulerAngles = new Vector3(float.Parse(array[3]), float.Parse(array[4]), float.Parse(array[5]));
					Vector3 localScale = new Vector3(float.Parse(array[6]), float.Parse(array[7]), float.Parse(array[8]));
					if (MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB != null)
					{
						transform = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomCameraManager.TransformerRoot;
						transform.localPosition = localPosition;
						transform.localEulerAngles = localEulerAngles;
						transform.localScale = localScale;
					}
				}
				catch (Exception arg)
				{
					transform = null;
					LoggerHelper.Error($"Set transformer failed, more detail: [{arg}]");
					throw;
				}
			}
		}
		Vector3 localPosition2;
		if (transform != null)
		{
			DPENNDNAPNE.transform.SetParent(transform, worldPositionStays: false);
			localPosition2 = Vector3.zero;
		}
		else
		{
			DPENNDNAPNE.transform.SetParent(MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomCameraManager.HandmadeRotateRoot, worldPositionStays: false);
			localPosition2 = new Vector3(0f, -1.5f, 0f);
		}
		Transform transform2 = DPENNDNAPNE.transform.Find("lgp_axis");
		if (null != transform2)
		{
			localPosition2 = new Vector3(0f - transform2.localPosition.x, 0f - transform2.localPosition.y, transform2.localPosition.z);
		}
		DPENNDNAPNE.transform.localPosition = localPosition2;
		DPENNDNAPNE.GetComponent<LODCustomGroup>()?.FOILKELLMPC(0);
		Animator component = DPENNDNAPNE.GetComponent<Animator>();
		if (dataById.PAPJDGEPNMB == 1 && null != component)
		{
			component.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			RuntimeAnimatorController runtimeAnimatorController = component.runtimeAnimatorController;
			AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController();
			animatorOverrideController.runtimeAnimatorController = runtimeAnimatorController;
			component.runtimeAnimatorController = animatorOverrideController;
			string mCIGEDGMPKK = $"c_{NIFKPJELMNL.BGDMCMHAOEP}_slg_Handmade.anim";
			AnimationClip value = Singleton<JIHMNDGPNMF>.Instance.NGCBLGNMKAN(NIFKPJELMNL.FLFACOEDHGC + "/" + NIFKPJELMNL.BGDMCMHAOEP, mCIGEDGMPKK);
			animatorOverrideController.set_Item("Idle", value);
		}
	}

	public void DGOJBKOMHOK(uint HCGPJEEKLPB)
	{
		if (NEHAKAPGHOC.Count > 0 && NEHAKAPGHOC.TryGetValue(HCGPJEEKLPB, out var value))
		{
			GPDKGJNAOKO gPDKGJNAOKO = value.GPDKGJNAOKO;
			if (gPDKGJNAOKO.IPEKHAONMNO != 255)
			{
				CollectionShowcaseItem collectionShowcaseItem = NFDFLDCFAFE.COHGGALCHDO.get_Item((int)gPDKGJNAOKO.IPEKHAONMNO);
				PLNDGPBBFBG(gPDKGJNAOKO.IPEKHAONMNO, gPDKGJNAOKO.CBGMJKOMMPB, value.DJKPAMKMLEG);
				collectionShowcaseItem.DAICJNFOHJJ();
			}
			value.GCOIBHGFMOC();
			NEHAKAPGHOC.Remove(HCGPJEEKLPB);
			Singleton<JAFOLEPKFME>.Instance.COKECCCMNEA(HCGPJEEKLPB);
		}
	}

	public bool HAMLJADMKOP(uint DIFPDBHBDAA, bool KFGPEHFOADM)
	{
		if (NFDFLDCFAFE == null)
		{
			return false;
		}
		(uint, uint) tuple = NFDFLDCFAFE.HAMLJADMKOP(DIFPDBHBDAA);
		if (tuple.Item1 == 255 || tuple.Item2 == 255)
		{
			return false;
		}
		uint hCGPJEEKLPB = GPDKGJNAOKO.GMLPDEGJOFB(DIFPDBHBDAA, tuple.Item1, tuple.Item2);
		if (KFGPEHFOADM)
		{
			DPAFNDEMMFC(hCGPJEEKLPB, NGBEIAMOCNC: true);
		}
		return true;
	}

	public List<AEALEEPCNCO> PCGPLLGBFMF(uint DIFPDBHBDAA)
	{
		List<AEALEEPCNCO> list = new List<AEALEEPCNCO>();
		foreach (KeyValuePair<uint, AEALEEPCNCO> item in NEHAKAPGHOC)
		{
			if (item.Value.MMABGJHKGAM == DIFPDBHBDAA)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void BKAPFBDPKCJ(Action JJKNCOLEFOO)
	{
		GCJEOJKFHLL CS_0024_003C_003E8__locals2 = new GCJEOJKFHLL();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		Singleton<OCOKBDONLOK>.Instance.FBJMOHNKNHJ((int no) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	private void Awake()
	{
		KPEFLNIIBIF();
		FHMJGPCACOM();
	}

	public void KIPJPCNPKEG(uint AKLAMDBKJHO = 67841u)
	{
		DGOJBKOMHOK(AKLAMDBKJHO);
	}

	public bool IOONADHKGLB()
	{
		List<uint> first = NEHAKAPGHOC.Keys.ToList();
		RepeatedField<uint> second = Singleton<OCOKBDONLOK>.Instance.ONFCFNKGCBA;
		bool flag = first.SequenceEqual(second);
		bool flag2 = Singleton<JAFOLEPKFME>.Instance.JMGOECLMJII();
		return !flag | flag2;
	}

	public void LAOLKEMMNML(AEALEEPCNCO COAAMFNLIEF, uint NCNBMBLJIDD)
	{
		if (NEHAKAPGHOC.ContainsKey(NCNBMBLJIDD))
		{
			NEHAKAPGHOC.Remove(NCNBMBLJIDD);
		}
		NEHAKAPGHOC.Add(COAAMFNLIEF.KGKGMBEKGAO, COAAMFNLIEF);
	}

	public void BAIAOLBGAEM(bool HAGLNLAFGNA)
	{
		NFDFLDCFAFE?.BAIAOLBGAEM(HAGLNLAFGNA);
	}

	public void DAAMKNPDBNE()
	{
		LPLBGDCPCJB();
		if (Singleton<ELCLECKEIGP>.Instance.AHPDLPLOALI())
		{
			GECNEJLEEIK();
		}
	}

	public void DAICJNFOHJJ()
	{
		NFDFLDCFAFE.DAICJNFOHJJ();
	}

	public void OKCGAKMDNND(uint AKLAMDBKJHO = 67841u)
	{
		DPAFNDEMMFC(AKLAMDBKJHO);
	}

	public void JFFLCIKFLJP(uint AKLAMDBKJHO)
	{
		if (NEHAKAPGHOC.TryGetValue(AKLAMDBKJHO, out var _))
		{
			DPAFNDEMMFC(AKLAMDBKJHO);
		}
	}

	public AEALEEPCNCO PCNACFNKKLN(uint HCGPJEEKLPB)
	{
		NEHAKAPGHOC.TryGetValue(HCGPJEEKLPB, out var value);
		return value;
	}

	public (uint areaIndex, Vector2Int posIndex) OLLKOCBJJAE(Vector3 GPAMMKPMLML)
	{
		return NFDFLDCFAFE.OLLKOCBJJAE(GPAMMKPMLML);
	}

	private void KPEFLNIIBIF()
	{
		CHGBILFNBCA = new GameObject("[CollectionRoot]").transform;
		CHGBILFNBCA.SetParent(transform);
		CHGBILFNBCA.localPosition = Vector3.zero;
		CHGBILFNBCA.localEulerAngles = Vector3.zero;
	}
}
