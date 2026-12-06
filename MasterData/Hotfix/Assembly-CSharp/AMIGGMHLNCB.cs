using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AMIGGMHLNCB
{
	private AJKNCHEJGEA DIDKOCFPCGN;

	private EFKMOICAEIN INMMBHLEJKA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	public void MHEEICBDOEE()
	{
		PCFANCANBJF();
	}

	public AMIGGMHLNCB(Transform IIHMKDNGOAA, EFKMOICAEIN EBCPIOGLCMP)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		INMMBHLEJKA = EBCPIOGLCMP;
	}

	private void PCFANCANBJF()
	{
		DIDKOCFPCGN?.OFCHJEBIIKP();
		DIDKOCFPCGN = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	[CompilerGenerated]
	private void GLMPGOKIAJH(object BPHHALPPCME)
	{
		GKHIABNLNHG();
	}

	public void GKHIABNLNHG()
	{
		PCFANCANBJF();
		DIDKOCFPCGN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			GKHIABNLNHG();
		}, null, -1);
		if (INMMBHLEJKA == EFKMOICAEIN.Stamina)
		{
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(400112);
			APCFNMEIDEM.KCDPEBICDPI(101, GCLAMIDCKEG);
			int num = (int)Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP();
			int a = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
			a = Mathf.Min(a, num);
			ALECGJNLLNK.text = $"<color=#f26c1c>{a}</color>/{num}";
		}
		else if (INMMBHLEJKA == EFKMOICAEIN.Resource)
		{
			uint key = Singleton<MAIACLPCDLN>.Instance.MMMLBKGCNDO.Key;
			AGHHMENBCAK(key != 0);
			if (key != 0)
			{
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(400113) + JPKBLHJDOAI.MEKONCAOKFG(HOMJKCMHFCE.OMFPOKKFHHO(key).LOFOELMBDBM);
				JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(key);
				uint num2 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
				long num3 = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
				num3 = (long)Mathf.Min(num3, num2);
				ALECGJNLLNK.text = $"<color=#f26c1c>{num3}</color>/{num2}";
				APCFNMEIDEM.KCDPEBICDPI((int)key, GCLAMIDCKEG);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
