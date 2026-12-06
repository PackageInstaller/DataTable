using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HAMAECMLOOC
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MBMCIEDOFJP;

	private RectTransform LBPCAMJNMLD;

	private Text JDHONFBEKIM;

	private RectTransform KGFAGHIHANG;

	private Text OFCMIEHHHLF;

	private Text JPOLMCGGHGH;

	private Text AAHDOCPCFHA;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void FEFCMDCNIAL(uint GPOJNFLOMPO)
	{
		MJABPNIMNFJ dataById = LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(GPOJNFLOMPO);
		if (dataById != null)
		{
			BAKKLAHOEOB dataById2 = LKPKEOCIFAI.OICDJLDGGPN.GetDataById(dataById.CKKJHFLBMDM);
			if (dataById2 != null)
			{
				JDHONFBEKIM.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				OFCMIEHHHLF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382172), dataById2.BEFOOJGGIOL, dataById2.DCBEIJOKPGM, dataById2.MAEFHGDGFMJ);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		LBPCAMJNMLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Current");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		KGFAGHIHANG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CurrentTag");
		OFCMIEHHHLF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail1");
		JPOLMCGGHGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail2");
		AAHDOCPCFHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail3");
	}

	public HAMAECMLOOC(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		MBMCIEDOFJP.gameObject.SetActive(!AEGBDPPNNHC);
		LBPCAMJNMLD.gameObject.SetActive(AEGBDPPNNHC);
		KGFAGHIHANG.gameObject.SetActive(AEGBDPPNNHC);
	}
}
