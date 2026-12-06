using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JGLPIPCAOGJ
{
	private MJHJCPICCOD KIJBNCELOOG;

	public uint KOKKEMABOMA;

	public int KKNJLNOCKJM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LAMFDHMOEAL;

	private Button JNDKCNPMGOB;

	private Text GCPPOMIMOJE;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LAMFDHMOEAL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DormChrLoveName");
		JNDKCNPMGOB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_DormChrLoveImgItem");
		GCPPOMIMOJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DormChrLoveNum");
	}

	public void PKBKGFGNFBL(OIJFLKHENML OEDJAIAEONJ, int INBEPFFJIJG)
	{
		KOKKEMABOMA = OEDJAIAEONJ.IHCHOJFOAAJ;
		KKNJLNOCKJM = INBEPFFJIJG;
		LAMFDHMOEAL.text = JPKBLHJDOAI.MEKONCAOKFG(OEDJAIAEONJ.LOFOELMBDBM);
		if (KIJBNCELOOG == null)
		{
			KIJBNCELOOG = new MJHJCPICCOD(JNDKCNPMGOB.transform);
		}
		KIJBNCELOOG.AGBIEHDPONB(OEDJAIAEONJ, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: true, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(KOKKEMABOMA, KAFGHMIAFED: true, 0L);
		string arg = $"{num}/{INBEPFFJIJG}";
		if (num < INBEPFFJIJG)
		{
			arg = "<color=#FF5E41>" + num + "</color>/" + INBEPFFJIJG;
		}
		GCPPOMIMOJE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300052), arg);
	}

	public void MHEEICBDOEE()
	{
		if (KIJBNCELOOG != null)
		{
			KIJBNCELOOG.MHEEICBDOEE();
			KIJBNCELOOG = null;
		}
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public JGLPIPCAOGJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
