using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class JPEAOPCAEDK : Singleton<JPEAOPCAEDK>
{
	private GameObject HDKINLIOLAB;

	private GameObject MEDKMNEDCDI;

	[CompilerGenerated]
	private Camera HILGAKLMMGA__BackingField;

	private global::KNKMJFCBJNF<JPEAOPCAEDK> GOPAPKMFLNG;

	private int PPHPBLJOJPD;

	private GGJBMFCIMLP LKMHFEBFOGP;

	public GameObject KHGHIINIPLL => HDKINLIOLAB;

	public GameObject CBPEJIMOLJK => MEDKMNEDCDI;

	public Camera MAONKJNJICK
	{
		[CompilerGenerated]
		get
		{
			return HILGAKLMMGA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HILGAKLMMGA__BackingField = value;
		}
	}

	public bool JKLDDACAEPH
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void HLLNNKDGONC<T1, T2, T3>(object LCHDHKPOFMB = null) where T1 : ECBEDNOMCAB, LHBIIJOBOCI where T2 : ECBEDNOMCAB, LHBIIJOBOCI where T3 : ECBEDNOMCAB
	{
		if (GOPAPKMFLNG == null)
		{
			return;
		}
		T1 val;
		if ((val = GOPAPKMFLNG.LNIBOOHEIAD as T1) == null)
		{
			val = GOPAPKMFLNG.OBOONDNMPED<T1>();
		}
		if (val != null)
		{
			T2 val2;
			if ((val2 = val.MOFPJJDMELH as T2) == null)
			{
				val2 = val.OBOONDNMPED<T2>();
			}
			val2?.OBOONDNMPED<T3>(LCHDHKPOFMB);
		}
	}

	public void HLLNNKDGONC<T>(object LCHDHKPOFMB = null) where T : global::LKIEDBJHDOG<JPEAOPCAEDK>
	{
		if (GOPAPKMFLNG != null)
		{
			GOPAPKMFLNG.OBOONDNMPED<T>(LCHDHKPOFMB);
		}
	}

	public void OFKAKPDFFAI()
	{
	}

	public bool HPFBENHIMIH<T1, T2>() where T1 : class, LHBIIJOBOCI
	{
		if (!HPFBENHIMIH<T1>())
		{
			return false;
		}
		if (!(GOPAPKMFLNG.LNIBOOHEIAD is T1 val))
		{
			return false;
		}
		return val.PDLJILBFHFP<T2>();
	}

	public void EKKAIMGCOGE()
	{
		Singleton<GAHOKFNCHNN>.Instance.JAGDAPNEEJO<AGGNGLFNONB>();
		if (Singleton<HNODGCDADKL>.Instance.NCOMDIFMKLO == NHEKIOAKAIL.Start)
		{
			FAGMBBLGAGD<BHGAHGDOLMN>();
		}
		else
		{
			FAGMBBLGAGD<MGIHIBCONEF>();
		}
	}

	public void DNNDCKOANNM()
	{
		LKMHFEBFOGP = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as GGJBMFCIMLP;
		HLLNNKDGONC<CDEEGINOFCP>(LKMHFEBFOGP);
	}

	public static void MLMGJKIELBH(string NLJIBGCODFP)
	{
		LoggerHelper.Error("[RichMan]:" + NLJIBGCODFP);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
	}

	public bool HPFBENHIMIH<T1, T2, T3>() where T1 : class, LHBIIJOBOCI where T2 : class, LHBIIJOBOCI where T3 : ECBEDNOMCAB
	{
		return ABANDHNPMCN<T1, T2, T3>() != null;
	}

	public void LPGHBBNLIFA()
	{
		if (MEDKMNEDCDI != null)
		{
			MLMGJKIELBH("RichManWorld 已创建，不能重复初始化");
			return;
		}
		MEDKMNEDCDI = new GameObject("RichManWorld");
		HDKINLIOLAB = new GameObject("ActorRoot");
		HDKINLIOLAB.transform.SetParent(MEDKMNEDCDI.transform, worldPositionStays: false);
	}

	private void FAGMBBLGAGD<T>(object LCHDHKPOFMB = null) where T : global::LKIEDBJHDOG<JPEAOPCAEDK>
	{
		if (GOPAPKMFLNG != null)
		{
			MLMGJKIELBH("游戏状态机不能重复初始化");
			return;
		}
		global::LKIEDBJHDOG<JPEAOPCAEDK>[] bJFADKFHDDO = new global::LKIEDBJHDOG<JPEAOPCAEDK>[10]
		{
			new BHGAHGDOLMN(),
			new MGIHIBCONEF(),
			new EOEOJJOFCKB(),
			new MIBBCAJGEHA(),
			new OOOHJMFMGFB(),
			new CDEEGINOFCP(),
			new AGKFBEKKAEA(),
			new NLEGHAAOCMC(),
			new LJBMJLAJMFD(),
			new CEJCGMAEDGF()
		};
		GOPAPKMFLNG = global::KNKMJFCBJNF<JPEAOPCAEDK>.CPHAJOBJLKL("RichManWorldState", this, new JDDAJPEGFMM(), bJFADKFHDDO);
		GOPAPKMFLNG.Start<T>(LCHDHKPOFMB);
	}

	public unsafe void DAFOBJKFBJG(bool IMBDBDFDNLH)
	{
		//IL_0002: Expected F8, but got I4
		*(double*)(nint)/*Error near IL_0002: Stack underflow*/ = 6.0;
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	public void DBEGKOOKINO()
	{
		Singleton<GAHOKFNCHNN>.Instance.JAGDAPNEEJO<AGGNGLFNONB>();
		GOPAPKMFLNG.OBOONDNMPED<BHGAHGDOLMN>();
	}

	public void HLLNNKDGONC<T1, T2>(object LCHDHKPOFMB = null) where T1 : ECBEDNOMCAB, LHBIIJOBOCI where T2 : ECBEDNOMCAB
	{
		if (GOPAPKMFLNG != null)
		{
			T1 val;
			if ((val = GOPAPKMFLNG.LNIBOOHEIAD as T1) == null)
			{
				val = GOPAPKMFLNG.OBOONDNMPED<T1>();
			}
			val?.OBOONDNMPED<T2>(LCHDHKPOFMB);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (GOPAPKMFLNG != null)
		{
			GOPAPKMFLNG.KDJGOAOGOLM();
			GOPAPKMFLNG = null;
		}
		BKGAECEFKKM();
		HHDHEEPJKHB();
	}

	public void Update()
	{
		float aANEOANGHGB = ((PPHPBLJOJPD == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
		if (GOPAPKMFLNG != null)
		{
			GOPAPKMFLNG.Update(Time.deltaTime, aANEOANGHGB);
		}
		if (PPHPBLJOJPD != Time.frameCount)
		{
			PPHPBLJOJPD = Time.frameCount;
		}
	}

	public ECBEDNOMCAB ABANDHNPMCN()
	{
		return GOPAPKMFLNG.LNIBOOHEIAD as ECBEDNOMCAB;
	}

	public T2 ABANDHNPMCN<T1, T2>() where T1 : class, LHBIIJOBOCI where T2 : ECBEDNOMCAB
	{
		if (!(GOPAPKMFLNG.LNIBOOHEIAD is T1 val))
		{
			return null;
		}
		return val.MOFPJJDMELH as T2;
	}

	public static void HAJCHPBDPMN(string NLJIBGCODFP)
	{
	}

	public T3 ABANDHNPMCN<T1, T2, T3>() where T1 : class, LHBIIJOBOCI where T2 : class, LHBIIJOBOCI where T3 : ECBEDNOMCAB
	{
		if (!(GOPAPKMFLNG.LNIBOOHEIAD is T1 val))
		{
			return null;
		}
		if (!(val.MOFPJJDMELH is T2 val2))
		{
			return null;
		}
		if (val2.MOFPJJDMELH == null)
		{
			return null;
		}
		return val2.MOFPJJDMELH as T3;
	}

	public bool LHFGLAGCFPG()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			_ = /*Error near IL_0002: Stack underflow*/* 3;
			/*Error near IL_0002: Read out of bounds.*/;
		}
	}

	public bool HPFBENHIMIH<T>()
	{
		if (GOPAPKMFLNG == null)
		{
			return false;
		}
		return GOPAPKMFLNG.LNIBOOHEIAD is T;
	}

	public void HNAFAKEHJHJ(uint LCHBIFICKIB = 0u)
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is GGJBMFCIMLP)
		{
			HLLNNKDGONC<MIBBCAJGEHA>();
		}
	}

	public static void EBPLGDHFGAM(string NLJIBGCODFP)
	{
	}

	public void BKGAECEFKKM()
	{
		if (HDKINLIOLAB != null)
		{
			Object.Destroy(HDKINLIOLAB);
		}
		if (LKMHFEBFOGP != null && LKMHFEBFOGP.AEJGELHKGGJ != null)
		{
			MAONKJNJICK = null;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LKMHFEBFOGP.HKCAIJAJLAK);
			LKMHFEBFOGP.HKCAIJAJLAK = null;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LKMHFEBFOGP.AEJGELHKGGJ);
			LKMHFEBFOGP.AEJGELHKGGJ = null;
		}
		if (MEDKMNEDCDI != null)
		{
			Object.Destroy(MEDKMNEDCDI);
		}
		MEDKMNEDCDI = null;
		HDKINLIOLAB = null;
	}
}
