using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI._3DModel.CollectionRoom;
using UnityEngine;
using UnityEngine.Rendering;

public class AEALEEPCNCO
{
	[CompilerGenerated]
	private GameObject LLBNMFLNBOG__BackingField;

	private const string EPHBDBNKHLC = "EFF_Command_Handmade_put";

	private const string PKNCPFIDILG = "EFF_Command_Handmade_choose";

	private GameObject DGJBBBPDIGC;

	private GameObject LAGKBGGNLGA;

	public GPDKGJNAOKO GPDKGJNAOKO;

	private LODCustomGroup MCJFBKBCHEO;

	private BoxCollider LNFLCFGAHHB;

	[CompilerGenerated]
	private Vector2Int CIBPALFMHEG__BackingField;

	private CNMMKFNGAMN NIFKPJELMNL;

	private CollectionRoomObjManager HMFIOOJGPPE;

	public GameObject LLFPEJHNBOJ
	{
		[CompilerGenerated]
		get
		{
			return LLBNMFLNBOG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LLBNMFLNBOG__BackingField = value;
		}
	}

	public uint KGKGMBEKGAO => GPDKGJNAOKO.KGKGMBEKGAO;

	public uint MMABGJHKGAM => GPDKGJNAOKO.MMABGJHKGAM;

	public Vector2Int DJKPAMKMLEG
	{
		[CompilerGenerated]
		get
		{
			return CIBPALFMHEG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CIBPALFMHEG__BackingField = value;
		}
	}

	public AEALEEPCNCO(CollectionRoomObjManager OMMAHNFIILP)
	{
		HMFIOOJGPPE = OMMAHNFIILP;
	}

	public Vector3 BDGNICEOMKN()
	{
		return LNFLCFGAHHB.size;
	}

	public void HPNLDOOJKCA(Vector3 PIPLDJMDKLJ, bool PENPOOIIFLP = false)
	{
		if (!(PIPLDJMDKLJ == default(Vector3)))
		{
			Vector3 position = PIPLDJMDKLJ;
			if (PENPOOIIFLP)
			{
				float num = LNFLCFGAHHB.size.x * LLFPEJHNBOJ.transform.localScale.x;
				position = PIPLDJMDKLJ - num / 2f * LLFPEJHNBOJ.transform.right;
			}
			LLFPEJHNBOJ.transform.position = position;
		}
	}

	private void BCJDKNNHBBK()
	{
		if (!(null == LLFPEJHNBOJ))
		{
			LNFLCFGAHHB = LLFPEJHNBOJ.GetComponent<BoxCollider>();
			if (null == LNFLCFGAHHB)
			{
				Debug.LogError("mylog:没有配置包围盒");
				LNFLCFGAHHB = LLFPEJHNBOJ.GGIKAPJFCNL<BoxCollider>();
			}
			DJKPAMKMLEG = new Vector2Int(Mathf.FloorToInt(LLFPEJHNBOJ.transform.localScale.x * LNFLCFGAHHB.size.x / 0.2f), Mathf.FloorToInt(LLFPEJHNBOJ.transform.localScale.y * LNFLCFGAHHB.size.y / 0.2f));
			KBEBLHEANKM.CKHENGIOEJI(LLFPEJHNBOJ.transform, HMFIOOJGPPE.ObjLayer);
		}
	}

	public void GCOIBHGFMOC()
	{
		PLNDGPBBFBG();
		if (null != LLFPEJHNBOJ)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLFPEJHNBOJ);
		}
		if (null != LAGKBGGNLGA)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LAGKBGGNLGA);
		}
		if (null != DGJBBBPDIGC)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DGJBBBPDIGC);
		}
	}

	private void CPJNBNDNJJM()
	{
		if (!(LAGKBGGNLGA != null))
		{
			LAGKBGGNLGA = Singleton<JIHMNDGPNMF>.Instance.HDMGJNCJKKA("EFF_Command_Handmade_choose");
			if (null != LAGKBGGNLGA)
			{
				LAGKBGGNLGA.transform.SetParent(LLFPEJHNBOJ.transform, worldPositionStays: false);
				Vector3 localScale = new Vector3(DJKPAMKMLEG.x, DJKPAMKMLEG.y, 1f);
				LAGKBGGNLGA.KJKHOEOBEPE(JLDANEKNAAH: false);
				LAGKBGGNLGA.transform.localScale = localScale;
			}
		}
	}

	public void BALPIEBDPNB()
	{
		if (null == LAGKBGGNLGA)
		{
			BIGIKEOLAED();
		}
		if (null != DGJBBBPDIGC)
		{
			DGJBBBPDIGC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void JHAPJPNFOML()
	{
		Vector3 pIPLDJMDKLJ = HMFIOOJGPPE.JPFBCEEIMMM(GPDKGJNAOKO.IPEKHAONMNO, GPDKGJNAOKO.CBGMJKOMMPB);
		HPNLDOOJKCA(pIPLDJMDKLJ, PENPOOIIFLP: true);
	}

	private void MAHCHBMPLNL()
	{
		if (null != MCJFBKBCHEO)
		{
			MCJFBKBCHEO.MLMEEEDKBPA(DEGIKJNDPNE: true);
			MCJFBKBCHEO.FOILKELLMPC(1, EEHMCOEDBDI: true, COCPLDFPOOD: true);
		}
	}

	public void MHEECDNELNJ(uint HCGPJEEKLPB)
	{
		GPDKGJNAOKO = new GPDKGJNAOKO(HCGPJEEKLPB);
		NIFKPJELMNL = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(GPDKGJNAOKO.MMABGJHKGAM);
		BCJJOAILKGM();
		FBDPGDOINDK();
	}

	private void BCJJOAILKGM()
	{
		if (LLFPEJHNBOJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLFPEJHNBOJ);
		}
		string cLPIBAHMDDP = NIFKPJELMNL.DMLMEKCKICG;
		LLFPEJHNBOJ = Singleton<JIHMNDGPNMF>.Instance.NHPFPPALJGE(cLPIBAHMDDP);
		LLFPEJHNBOJ.transform.SetParent(HMFIOOJGPPE.DJDGLCJLEIH, worldPositionStays: false);
		GOLNJJEECFN();
		BCJDKNNHBBK();
	}

	public void PFCMEJCNCJO(uint HBEALIHDADG, uint FDFDMHAIGAM)
	{
		uint kGKGMBEKGAO = GPDKGJNAOKO.KGKGMBEKGAO;
		uint hCGPJEEKLPB = GPDKGJNAOKO.GMLPDEGJOFB(GPDKGJNAOKO.MMABGJHKGAM, HBEALIHDADG, FDFDMHAIGAM);
		GPDKGJNAOKO = new GPDKGJNAOKO(hCGPJEEKLPB);
		HMFIOOJGPPE.LAOLKEMMNML(this, kGKGMBEKGAO);
	}

	public void OCFIFJOMCOH(uint CEBGMKEMANG)
	{
		NIFKPJELMNL = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(CEBGMKEMANG);
		uint pCBGAALPLEI = 255u;
		uint hBEALIHDADG = 255u;
		uint hCGPJEEKLPB = GPDKGJNAOKO.GMLPDEGJOFB(NIFKPJELMNL.IHCHOJFOAAJ, pCBGAALPLEI, hBEALIHDADG);
		GPDKGJNAOKO = new GPDKGJNAOKO(hCGPJEEKLPB);
		BCJJOAILKGM();
	}

	public void KKEFJLAOCCH(bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA && null == LAGKBGGNLGA)
		{
			CPJNBNDNJJM();
		}
		if (null != LAGKBGGNLGA)
		{
			LAGKBGGNLGA.KJKHOEOBEPE(HAGLNLAFGNA);
		}
	}

	public void FBDPGDOINDK()
	{
		PLNDGPBBFBG();
		HMFIOOJGPPE.DPFICIBAILK(GPDKGJNAOKO.IPEKHAONMNO, GPDKGJNAOKO.CBGMJKOMMPB, DJKPAMKMLEG);
		JHAPJPNFOML();
	}

	private void BIGIKEOLAED()
	{
		if (!(DGJBBBPDIGC != null))
		{
			DGJBBBPDIGC = Singleton<JIHMNDGPNMF>.Instance.HDMGJNCJKKA("EFF_Command_Handmade_put");
			DGJBBBPDIGC.AddComponent<AutoCloseParticle>();
			if (null != DGJBBBPDIGC)
			{
				DGJBBBPDIGC.transform.SetParent(LLFPEJHNBOJ.transform, worldPositionStays: false);
				Vector3 localScale = new Vector3(DJKPAMKMLEG.x, DJKPAMKMLEG.y, 1f);
				DGJBBBPDIGC.KJKHOEOBEPE(JLDANEKNAAH: false);
				DGJBBBPDIGC.transform.localScale = localScale;
			}
		}
	}

	public void PLNDGPBBFBG()
	{
		if (!(null == MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB) && !(null == HMFIOOJGPPE))
		{
			HMFIOOJGPPE.PLNDGPBBFBG(GPDKGJNAOKO.IPEKHAONMNO, GPDKGJNAOKO.CBGMJKOMMPB, DJKPAMKMLEG);
		}
	}

	private void GOLNJJEECFN()
	{
		SkinnedMeshRenderer[] componentsInChildren = LLFPEJHNBOJ.GetComponentsInChildren<SkinnedMeshRenderer>();
		MeshRenderer[] componentsInChildren2 = LLFPEJHNBOJ.GetComponentsInChildren<MeshRenderer>();
		SkinnedMeshRenderer[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].shadowCastingMode = ShadowCastingMode.Off;
		}
		MeshRenderer[] array2 = componentsInChildren2;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].shadowCastingMode = ShadowCastingMode.Off;
		}
	}

	public bool NJICNNAFOCG(uint DIFPDBHBDAA)
	{
		NIFKPJELMNL = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(DIFPDBHBDAA);
		string cLPIBAHMDDP = NIFKPJELMNL.DMLMEKCKICG;
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EIPMELHPOAE(cLPIBAHMDDP);
		if (null == gameObject)
		{
			return false;
		}
		BoxCollider component = gameObject.GetComponent<BoxCollider>();
		DJKPAMKMLEG = new Vector2Int(Mathf.FloorToInt(gameObject.transform.localScale.x * component.size.x / 0.2f), Mathf.FloorToInt(gameObject.transform.localScale.y * component.size.y / 0.2f));
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(gameObject);
		return true;
	}
}
