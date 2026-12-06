using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIBKFOHGGHB : OHHIHILEOGG
{
	private class MFGGHOHGGFD
	{
		public Text JNIFLDMOINM;

		public Animator EOBHELMIIEL;

		public Image FJBKMDIBBIJ;

		public MFGGHOHGGFD(GameObject LLJMDMEOLKJ)
		{
			LuaBindingNew componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			JNIFLDMOINM = componentInChildren.GMBACJEEACH<Text>("mText_Description");
			EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
			FJBKMDIBBIJ = componentInChildren.GMBACJEEACH<Image>("mImage_Rating");
		}
	}

	private NGKADABBKCO IOLBOAEPLOK;

	private KJGOIADBFBH BMLCOPOMFGN;

	private uint PAPNJOHELJJ;

	private int JFDBEBMJNEE;

	private bool PKNEINLCNNN;

	private MFGGHOHGGFD BBMNEBPFMPL;

	private static readonly int IDHNLKIIHLM = Animator.StringToHash("Finish");

	public void PKBKGFGNFBL(NGKADABBKCO IOLBOAEPLOK, uint PAPNJOHELJJ, int JFDBEBMJNEE)
	{
		this.IOLBOAEPLOK = IOLBOAEPLOK;
		this.PAPNJOHELJJ = PAPNJOHELJJ;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		PKNEINLCNNN = true;
	}

	public bool HMCAMIAPLCE()
	{
		return PKNEINLCNNN;
	}

	public override void GCOIBHGFMOC()
	{
		IOLBOAEPLOK = null;
		PAPNJOHELJJ = 0u;
		JFDBEBMJNEE = 0;
	}

	public void CADMIGPKNIM()
	{
	}

	public void HEKGDJBHLCE()
	{
	}

	public int MGPAOBNNDEO(uint LGIPMLAJBOC)
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_PopupSliderPoint_" + IOLBOAEPLOK.BJHIGAPDGBP;
		int num = PlayerPrefs.GetInt(key, 0);
		if (LGIPMLAJBOC > num && LGIPMLAJBOC >= IOLBOAEPLOK.DNFOLBANAFI && num < IOLBOAEPLOK.DNFOLBANAFI)
		{
			PlayerPrefs.SetInt(key, (int)LGIPMLAJBOC);
			return 1;
		}
		if (num >= IOLBOAEPLOK.DNFOLBANAFI)
		{
			return 2;
		}
		return 0;
	}

	public void HIEEPMPIBJD()
	{
		IOLBOAEPLOK = null;
		PAPNJOHELJJ = 0u;
		JFDBEBMJNEE = 0;
		PKNEINLCNNN = false;
	}

	public FIBKFOHGGHB(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		BBMNEBPFMPL = new MFGGHOHGGFD(IIHMKDNGOAA.gameObject);
	}

	public override void OOBMAFNFHCM()
	{
		bool flag = Singleton<KCNFHMGJJHM>.Instance.PCJHHKOCGDF(PAPNJOHELJJ) >= IOLBOAEPLOK.DNFOLBANAFI;
		uint num = IOLBOAEPLOK.DNFOLBANAFI;
		BMLCOPOMFGN = LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(IOLBOAEPLOK.HBAJGBJBAAD);
		string text = HOMJKCMHFCE.OEFJKLGKDEC(103151, BMLCOPOMFGN.LBAHFFPMGPP.EFBNCCHMFCE);
		if (flag)
		{
			string text2 = null;
			if (JFDBEBMJNEE < LKPKEOCIFAI.HJEOEEHIBHG.GJFOEGHPKOL.Count)
			{
				text2 = LKPKEOCIFAI.HJEOEEHIBHG.GJFOEGHPKOL[JFDBEBMJNEE];
			}
			if (text2 != null)
			{
				text = HOMJKCMHFCE.IJPKCGHDAFL(text2, text);
			}
		}
		BBMNEBPFMPL.JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(103148, text, num);
		BBMNEBPFMPL.FJBKMDIBBIJ.sprite = APCFNMEIDEM.DEAANHECEMI(IOLBOAEPLOK.HBAJGBJBAAD);
		BBMNEBPFMPL.EOBHELMIIEL.SetBool(IDHNLKIIHLM, flag);
	}

	public void HOBJOPKIAIN()
	{
		uint num = IOLBOAEPLOK.DNFOLBANAFI;
		string text = HOMJKCMHFCE.OEFJKLGKDEC(103151, BMLCOPOMFGN.LBAHFFPMGPP.EFBNCCHMFCE);
		string text2 = null;
		if (JFDBEBMJNEE < LKPKEOCIFAI.HJEOEEHIBHG.GJFOEGHPKOL.Count)
		{
			text2 = LKPKEOCIFAI.HJEOEEHIBHG.GJFOEGHPKOL[JFDBEBMJNEE];
		}
		if (text2 != null)
		{
			text = HOMJKCMHFCE.IJPKCGHDAFL(text2, text);
		}
		BBMNEBPFMPL.JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC(103148, text, num);
	}
}
