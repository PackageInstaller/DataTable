using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EIKPLIGCALO
{
	private Transform KMJIHGABOMM;

	private JCCMMKKEOCC MPOFJECLLJN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private UIRichText JNIFLDMOINM;

	private Text GAJLPFPHIAM;

	public uint PFPBEGABOAJ()
	{
		if (MPOFJECLLJN == null)
		{
			return 0u;
		}
		return MPOFJECLLJN.CBLHHMLLKCE;
	}

	public void MHEEICBDOEE()
	{
	}

	public void LPGHBBNLIFA(uint IHCHOJFOAAJ, PCOILLAMMGA JOFKDJEAKKC)
	{
		if (KMJIHGABOMM != null)
		{
			KMJIHGABOMM.gameObject.SetActive(value: true);
		}
		MPOFJECLLJN = LKPKEOCIFAI.DFOKJLDEGBM.GetDataById(IHCHOJFOAAJ);
		if (MPOFJECLLJN != null)
		{
			JNIFLDMOINM.text = FKMFKJHEBJL.HILLBIENGDC(MPOFJECLLJN.BJHIGAPDGBP, NBADOACPLGH.BGKJEOKCGDO(MPOFJECLLJN.JKHLOJHBMDD.EFBNCCHMFCE), MPOFJECLLJN.EKLCJLPPFLD);
			JNIFLDMOINM.GetComponent<UIRichText>()?.EDGMLECEGOB(null);
			GAJLPFPHIAM.text = MPOFJECLLJN.CBLHHMLLKCE.ToString();
		}
	}

	public EIKPLIGCALO(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementUniteEnemyAttributeItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CABFAEFNFJI(KMJIHGABOMM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Description");
		GAJLPFPHIAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExLv");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
