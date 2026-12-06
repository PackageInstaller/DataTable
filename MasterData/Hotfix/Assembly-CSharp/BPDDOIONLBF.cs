using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BPDDOIONLBF
{
	private readonly string IMAOGANIEHN = "Buff";

	private readonly string MPGKJADEGBL = "Debuff";

	private LuaBindingNew CHGDHFKLIFB;

	private GameObject EHINKEJEODJ;

	private Image BKOIDJAIBMC;

	private Text BDGJGGPDHKM;

	private Animator EOBHELMIIEL;

	public FPJOLKOMCBK LIFGOCHAACI;

	private GameObject JLLEDMMCBMD;

	public BPDDOIONLBF(Transform NMMILDIJDLE, Transform OIAPNLFMIFI = null)
	{
		JLLEDMMCBMD = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/ComBatBtnSkillBuffItemV2.prefab", MOAEJIFDJCF: false);
		EHINKEJEODJ = Object.Instantiate(JLLEDMMCBMD, NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
		BKOIDJAIBMC = CHGDHFKLIFB.GMBACJEEACH<Image>("mImgIcon");
		BDGJGGPDHKM = CHGDHFKLIFB.GMBACJEEACH<Text>("mTransText");
		EOBHELMIIEL = CHGDHFKLIFB.GMBACJEEACH<Animator>("mAnimator");
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	public void NIJCKENBIHJ()
	{
		if (EHINKEJEODJ != null)
		{
			Object.Destroy(EHINKEJEODJ);
		}
		LIFGOCHAACI = null;
		if (JLLEDMMCBMD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JLLEDMMCBMD);
		}
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (EHINKEJEODJ.activeSelf != ECACABAAFDJ)
		{
			EHINKEJEODJ.SetActive(ECACABAAFDJ);
		}
	}

	public bool GJAIFEECEMC()
	{
		if (LIFGOCHAACI == null)
		{
			return true;
		}
		if (LIFGOCHAACI.LADOMFNPHAO)
		{
			return true;
		}
		return false;
	}

	public void Update(FPJOLKOMCBK OCHPJOOGPJG)
	{
		int num = OCHPJOOGPJG.NGPABPFGPOL;
		if (num == -1 || num == 1)
		{
			BDGJGGPDHKM.text = "";
		}
		else
		{
			BDGJGGPDHKM.text = num.ToString();
			BDGJGGPDHKM.gameObject.SetActive(value: true);
		}
		BKOIDJAIBMC.sprite = APCFNMEIDEM.EDNEPIAHFOO(OCHPJOOGPJG.KGHCBLOMOJM.LOKLNIFDLHI);
		LIFGOCHAACI = OCHPJOOGPJG;
		FPNPPHIPMGF(ECACABAAFDJ: true);
	}

	public bool IIKFPIEABKG(FPJOLKOMCBK OCHPJOOGPJG)
	{
		if (LIFGOCHAACI == OCHPJOOGPJG)
		{
			return true;
		}
		return false;
	}

	public void CNOFNEEHNGM()
	{
		if (LIFGOCHAACI != null)
		{
			EHINKEJEODJ.SetActive(value: true);
			ulong num = LIFGOCHAACI.OOFNHKBPKHK.NPHIFIMDPEA;
			if ((num & 2) != 0L)
			{
				EOBHELMIIEL.NPLHKJDDACM(MPGKJADEGBL);
			}
			else if ((num & 1) != 0L)
			{
				EOBHELMIIEL.NPLHKJDDACM(IMAOGANIEHN);
			}
			else
			{
				EOBHELMIIEL.NPLHKJDDACM(IMAOGANIEHN);
			}
		}
	}

	public void HOBBKMCICFI(int JFDBEBMJNEE)
	{
		EHINKEJEODJ.transform.SetSiblingIndex(JFDBEBMJNEE);
	}

	public void ICNEAHCIBDP()
	{
		FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	public int PDLIAEGFLLI()
	{
		if (LIFGOCHAACI != null)
		{
			return LIFGOCHAACI.MCECGOJNAPA;
		}
		return 0;
	}
}
