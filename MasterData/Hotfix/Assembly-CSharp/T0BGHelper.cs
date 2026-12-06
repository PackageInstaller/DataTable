using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class T0BGHelper : MonoBehaviour
{
	public static uint T0BGId;

	[CompilerGenerated]
	private static T0BGHelper DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private static T0BGInteractManager NHBLCMPILEA__BackingField;

	[CompilerGenerated]
	private static T0TimelineTransition FLJNOAJNGKH__BackingField;

	private Camera IGDNDKGPKKB;

	public static OOEDOMCFFAM T0BGClothesData = null;

	public bool isGachaModel;

	public static bool CurrActive = false;

	private static bool DJMKJIOICPJ = true;

	public static T0BGHelper IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public static T0BGInteractManager NGEGBPHNAND
	{
		[CompilerGenerated]
		get
		{
			return NHBLCMPILEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHBLCMPILEA__BackingField = value;
		}
	}

	public static T0TimelineTransition BADPPCHNNMM
	{
		[CompilerGenerated]
		get
		{
			return FLJNOAJNGKH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLJNOAJNGKH__BackingField = value;
		}
	}

	public Camera CHOEKEBCMEL
	{
		get
		{
			if (null == IGDNDKGPKKB)
			{
				IGDNDKGPKKB = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<HLGPCIGKCPK>()?.INFLLHBPEHE();
			}
			return IGDNDKGPKKB;
		}
	}

	public static bool KHPDGIENGMN => DJMKJIOICPJ;

	public void NKPIPLNDBDI(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		ABDJHMBFMBN((mCCHHLJGDBF != null && CLGELBDAINI.NENMFGPMHPB.Contains(mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG)) & !KECMOMBLHJL.DDKKIEHMBEG);
	}

	public void JMKDGKFAHAE(bool GMEHMEEPBBI)
	{
		isGachaModel = GMEHMEEPBBI;
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, NKPIPLNDBDI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1424u, NKPIPLNDBDI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301068u, NKPIPLNDBDI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301059u, NKPIPLNDBDI);
		NGEGBPHNAND.GCOIBHGFMOC();
		BADPPCHNNMM.BDFHPABDAFO();
	}

	public static bool HAMHEKNPDMP()
	{
		if (T0BGId == 0)
		{
			return false;
		}
		if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM != T0BGId)
		{
			return false;
		}
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(T0BGId);
		if (dataById != null)
		{
			return dataById.NLCEOGLCJCH == 6;
		}
		return false;
	}

	private T DCIFEIOGPOC<T>() where T : MonoBehaviour
	{
		T val = new GameObject(typeof(T).Name).AddComponent<T>();
		val.transform.SetParent(transform);
		return val;
	}

	public static void DOIPLOAABBE(uint EEIHGBCNPPA, OOEDOMCFFAM OKOHJMONMDH = null, Action<IMHOCDOPHBO> LMHELDDNCCD = null)
	{
		if (EEIHGBCNPPA == 0)
		{
			return;
		}
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(EEIHGBCNPPA);
		if (dataById == null || dataById.NLCEOGLCJCH != 6)
		{
			return;
		}
		if (OKOHJMONMDH == null)
		{
			if (dataById.LCGJGHODNLB != 0)
			{
				T0BGClothesData = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.LCGJGHODNLB);
			}
		}
		else
		{
			T0BGClothesData = OKOHJMONMDH;
		}
		if (T0BGId != EEIHGBCNPPA || IMEHFOJFKKB == null || !IMEHFOJFKKB.isGachaModel)
		{
			if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<HLGPCIGKCPK>() != null)
			{
				Singleton<FBMILMFLJFI>.Instance.MPDANKKLJFC(OPAIOHOAACK.T0BG);
			}
			HLGPCIGKCPK.CNKJIAKFACG(EEIHGBCNPPA);
			Singleton<FBMILMFLJFI>.Instance.MKPBNFCJKJA(LMHELDDNCCD);
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.MKPBNFCJKJA(LMHELDDNCCD);
			NMGBCEGBDHD(HAGLNLAFGNA: true);
		}
	}

	public static void NDOKAFPIALO()
	{
		if (!(null == IMEHFOJFKKB) && HAMHEKNPDMP())
		{
			ABDJHMBFMBN(HAGLNLAFGNA: true);
			NGEGBPHNAND.NDOKAFPIALO();
		}
	}

	public static void NMGBCEGBDHD(bool HAGLNLAFGNA)
	{
		if (!(null == IMEHFOJFKKB))
		{
			IMEHFOJFKKB.gameObject.KJKHOEOBEPE(HAGLNLAFGNA);
			OEIOEHBGOPM(HAGLNLAFGNA);
			NGEGBPHNAND.NDOKAFPIALO();
		}
	}

	public T0BGHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void ABDJHMBFMBN(bool HAGLNLAFGNA)
	{
		CurrActive = HAGLNLAFGNA;
		if (!(null == IMEHFOJFKKB) && HAMHEKNPDMP())
		{
			bool flag = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<HLGPCIGKCPK>()?.NFPCBJLKFBL ?? false;
			IMEHFOJFKKB.gameObject.KJKHOEOBEPE(HAGLNLAFGNA & flag);
			OEIOEHBGOPM(HAGLNLAFGNA);
			if (!NGEGBPHNAND.GCKEKIHDCJN())
			{
				NGEGBPHNAND.NDOKAFPIALO();
			}
		}
	}

	public void NHFFLPFCGJD(bool HAGLNLAFGNA)
	{
		if (null != CHOEKEBCMEL)
		{
			CHOEKEBCMEL.enabled = HAGLNLAFGNA;
		}
	}

	private void Awake()
	{
		NGEGBPHNAND = DCIFEIOGPOC<T0BGInteractManager>();
		BADPPCHNNMM = DCIFEIOGPOC<T0TimelineTransition>();
		IMEHFOJFKKB = this;
		NKPIPLNDBDI();
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, NKPIPLNDBDI);
		Singleton<MessageSystemEx>.Instance.AddListener(1301u, NKPIPLNDBDI);
		Singleton<MessageSystemEx>.Instance.AddListener(301068u, NKPIPLNDBDI);
		Singleton<MessageSystemEx>.Instance.AddListener(301059u, NKPIPLNDBDI);
	}

	public static void OEIOEHBGOPM(bool HAGLNLAFGNA)
	{
		DJMKJIOICPJ = HAGLNLAFGNA;
	}
}
