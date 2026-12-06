using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOAALCPDPGM
{
	private const float OALCNPHDLGP = 2.5f;

	private const int OKMOFMIBEGJ = 0;

	private const int AGGFAGLGBJA = 2;

	private const int MNAEICAENJG = 5;

	private const int KPLBGLNDPED = 6;

	private const int JJJMAIDLELO = 2007056;

	private const int GILGKHEPPHG = 2007015;

	private static readonly int FBPKKOMEGMF = Animator.StringToHash("Switch");

	private AJKNCHEJGEA PNNPKKKDJLO;

	private AJKNCHEJGEA DIFHNEBPHGC;

	private long GACMGMEAAOI;

	private long OHPGEKHPOJH;

	private uint HPDBPFICNBO;

	private bool MKJFAABNBBN;

	private bool JJNENHLPPJO;

	private CanvasGroup HAOCGPINMDI;

	private bool HFGLDAJHFJA;

	private bool EPNGPIBEECL;

	private bool HJKDMIGKAHM;

	private bool IFFOBHBIEOI;

	private bool PIAGBGMDKLB;

	private string GIKEMOHIDMP = string.Empty;

	private uint KOIFBAIMBPN;

	private BAFGDOHJGHK GDLEOKDBOJD;

	public Action IIJEKMBCPEG;

	private Action BKHONOJIMHD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IOJBJAMMPDH;

	private Animator JEHMEDOLNCA;

	private Text HJPLKGDMCBN;

	public uint AEBGIGLHENM => KOIFBAIMBPN;

	public bool KEGNIGCLIEJ
	{
		get
		{
			if (HFGLDAJHFJA && GDLEOKDBOJD != null && GDLEOKDBOJD.CHBHOPHEGHL)
			{
				return !HJKDMIGKAHM;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private void KGILFLCBOIJ(object NAPOICNDPCB)
	{
		PHENDNHAHNG();
	}

	private void EPELFHPPNCA()
	{
		DIFHNEBPHGC?.OFCHJEBIIKP();
		DIFHNEBPHGC = null;
		MKJFAABNBBN = false;
		JJNENHLPPJO = false;
	}

	private void PEHJNAHJJEB()
	{
		if (GDLEOKDBOJD != null && GDLEOKDBOJD.EBCOLLOBEGN && !GDLEOKDBOJD.CHBHOPHEGHL)
		{
			GIDIGKIHHHH(GDLEOKDBOJD);
			if (GDLEOKDBOJD.ECOLHPDDCMJ && !PIAGBGMDKLB)
			{
				PIAGBGMDKLB = true;
				JEHMEDOLNCA.SetInteger(FBPKKOMEGMF, 6);
				IIJEKMBCPEG?.Invoke();
			}
		}
	}

	private void GEDMEDGPEDJ()
	{
		PNNPKKKDJLO?.OFCHJEBIIKP();
		PNNPKKKDJLO = null;
		BKHONOJIMHD = null;
	}

	private void DIDABGDMLNL()
	{
		GEDMEDGPEDJ();
		EPNGPIBEECL = false;
		HJKDMIGKAHM = false;
	}

	private void GKKCHNAEOGN(Action HNLPNIFPNNG = null)
	{
		EPELFHPPNCA();
		GEDMEDGPEDJ();
		GIKEMOHIDMP = BJHKILEHAFE.HNPOAPFMKFL(GDLEOKDBOJD);
		GIDIGKIHHHH(GDLEOKDBOJD);
		EPNGPIBEECL = true;
		IFFOBHBIEOI = true;
		BKHONOJIMHD = HNLPNIFPNNG;
		CGBMGEDJEOK.GIHGGCIHBLK(9705020);
		JEHMEDOLNCA.SetInteger(FBPKKOMEGMF, 2);
		JEHMEDOLNCA.Play("Switch.Done_2", JEHMEDOLNCA.GetLayerIndex("Switch"), 0f);
		JEHMEDOLNCA.Update(0f);
		PNNPKKKDJLO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.5f, (object NAPOICNDPCB) =>
		{
			PNNPKKKDJLO = null;
			EPNGPIBEECL = false;
			HJKDMIGKAHM = true;
			AGHHMENBCAK(IDJOLHPECMD: false);
			Action bKHONOJIMHD = BKHONOJIMHD;
			BKHONOJIMHD = null;
			bKHONOJIMHD?.Invoke();
		});
	}

	public void MHEEICBDOEE()
	{
		EPELFHPPNCA();
		BAEPGLHIDKG();
	}

	private void GIDIGKIHHHH(BAFGDOHJGHK IEELGIJIDAL)
	{
		string text = ((IEELGIJIDAL != null && IEELGIJIDAL.BFCPKCNHCAK) ? (HOMJKCMHFCE.OEFJKLGKDEC(2007015) + " " + GIKEMOHIDMP) : GIKEMOHIDMP);
		if (IEELGIJIDAL != null && IEELGIJIDAL.EBCOLLOBEGN && !IEELGIJIDAL.CHBHOPHEGHL)
		{
			string arg = DKPKAKAEJLO.HKILLNDBBMP(IEELGIJIDAL.HAICJICEAGG());
			IOJBJAMMPDH.IADCEMBKBHK(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2007056), arg) + text);
		}
		else
		{
			IOJBJAMMPDH.IADCEMBKBHK(text);
		}
	}

	public bool KDEBDICFKIE(Action HNLPNIFPNNG = null)
	{
		if (!KEGNIGCLIEJ)
		{
			HNLPNIFPNNG?.Invoke();
			return false;
		}
		if (EPNGPIBEECL)
		{
			BKHONOJIMHD = (Action)Delegate.Combine(BKHONOJIMHD, HNLPNIFPNNG);
			return true;
		}
		GKKCHNAEOGN(HNLPNIFPNNG);
		return true;
	}

	private void IONIKOEELCN(float NCAKKBGLALN)
	{
		if (HAOCGPINMDI != null)
		{
			HAOCGPINMDI.alpha = NCAKKBGLALN;
		}
	}

	private void EPJPHNLMHMP()
	{
		if (HFGLDAJHFJA && GDLEOKDBOJD != null && !GDLEOKDBOJD.CHBHOPHEGHL)
		{
			JEHMEDOLNCA.SetInteger(FBPKKOMEGMF, 5);
			JEHMEDOLNCA.Play("Switch.NewIn_5", JEHMEDOLNCA.GetLayerIndex("Switch"), 0f);
			JEHMEDOLNCA.Update(0f);
			IONIKOEELCN(1f);
		}
	}

	[CompilerGenerated]
	private void EGNIKGMPNPN(object NAPOICNDPCB)
	{
		PNNPKKKDJLO = null;
		EPNGPIBEECL = false;
		HJKDMIGKAHM = true;
		AGHHMENBCAK(IDJOLHPECMD: false);
		Action bKHONOJIMHD = BKHONOJIMHD;
		BKHONOJIMHD = null;
		bKHONOJIMHD?.Invoke();
	}

	public void PKBKGFGNFBL(BAFGDOHJGHK IEELGIJIDAL, bool EOPABLPPNFD = false)
	{
		if (IEELGIJIDAL == null)
		{
			NBOILJEKBNC();
			return;
		}
		int num;
		int num2;
		if (HFGLDAJHFJA)
		{
			num = ((KOIFBAIMBPN == IEELGIJIDAL.AEBGIGLHENM) ? 1 : 0);
			if (num != 0)
			{
				num2 = (IFFOBHBIEOI ? 1 : 0);
				goto IL_002f;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 1;
		goto IL_002f;
		IL_002f:
		bool flag = (byte)num2 != 0;
		if (num == 0)
		{
			EPELFHPPNCA();
			DIDABGDMLNL();
			PIAGBGMDKLB = false;
			IONIKOEELCN(0f);
		}
		HFGLDAJHFJA = true;
		KOIFBAIMBPN = IEELGIJIDAL.AEBGIGLHENM;
		GDLEOKDBOJD = IEELGIJIDAL;
		AGHHMENBCAK(IDJOLHPECMD: true);
		GIKEMOHIDMP = BJHKILEHAFE.HNPOAPFMKFL(IEELGIJIDAL);
		PHENDNHAHNG(LGDNHIGLBJC: true);
		GIDIGKIHHHH(IEELGIJIDAL);
		if (HJPLKGDMCBN != null)
		{
			HJPLKGDMCBN.text = string.Empty;
		}
		if (IEELGIJIDAL.CHBHOPHEGHL)
		{
			IFFOBHBIEOI = true;
			if (!EPNGPIBEECL)
			{
				GEDMEDGPEDJ();
				HJKDMIGKAHM = true;
				JEHMEDOLNCA.SetInteger(FBPKKOMEGMF, 0);
				IONIKOEELCN(1f);
				AGHHMENBCAK(IDJOLHPECMD: false);
			}
			return;
		}
		if (EOPABLPPNFD)
		{
			DIDABGDMLNL();
			EPJPHNLMHMP();
		}
		else if (flag)
		{
			DIDABGDMLNL();
			JEHMEDOLNCA.SetInteger(FBPKKOMEGMF, PIAGBGMDKLB ? 6 : 0);
			JEHMEDOLNCA.Update(0f);
			IONIKOEELCN(1f);
		}
		IFFOBHBIEOI = false;
		PEHJNAHJJEB();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (!IDJOLHPECMD)
		{
			IONIKOEELCN(1f);
		}
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NOAALCPDPGM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HAOCGPINMDI = ((IIOABMACGMK != null) ? IIOABMACGMK.GetComponent<CanvasGroup>() : null);
	}

	public void NBOILJEKBNC()
	{
		EPELFHPPNCA();
		DIDABGDMLNL();
		HFGLDAJHFJA = false;
		KOIFBAIMBPN = 0u;
		GDLEOKDBOJD = null;
		IFFOBHBIEOI = false;
		PIAGBGMDKLB = false;
		IONIKOEELCN(1f);
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void BAEPGLHIDKG()
	{
		GEDMEDGPEDJ();
		EPNGPIBEECL = false;
		if (!HFGLDAJHFJA || GDLEOKDBOJD == null)
		{
			IONIKOEELCN(1f);
		}
		else if (GDLEOKDBOJD.CHBHOPHEGHL)
		{
			HJKDMIGKAHM = true;
			JEHMEDOLNCA.SetInteger(FBPKKOMEGMF, 0);
			AGHHMENBCAK(IDJOLHPECMD: false);
		}
		else
		{
			HJKDMIGKAHM = false;
			JEHMEDOLNCA.SetInteger(FBPKKOMEGMF, PIAGBGMDKLB ? 6 : 0);
			IONIKOEELCN(1f);
			AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void PHENDNHAHNG(bool LGDNHIGLBJC = false)
	{
		POLFKFKIBFK pOLFKFKIBFK = GDLEOKDBOJD.AMAINBNGKAK;
		if (pOLFKFKIBFK == null || pOLFKFKIBFK.NLCEOGLCJCH != MKHGICGKFKH.EsTargetTimeCountdown || GDLEOKDBOJD.CHBHOPHEGHL)
		{
			EPELFHPPNCA();
			return;
		}
		long num = IHBGNKGIPJF.EAOHMLGKOBF();
		bool flag = ANONFFFAHIH.IJPHMELIOHJ;
		uint num2 = GDLEOKDBOJD.JNJADJHHPID;
		long num3 = GACMGMEAAOI / 1000;
		bool flag2 = MKJFAABNBBN && !flag;
		if (((DIFHNEBPHGC == null) | flag2) || num2 < HPDBPFICNBO || (JJNENHLPPJO && !flag && num2 != HPDBPFICNBO))
		{
			GACMGMEAAOI = num2;
			JJNENHLPPJO = flag2 && num2 == HPDBPFICNBO;
		}
		else if (!flag && !MKJFAABNBBN)
		{
			GACMGMEAAOI += Math.Max(0L, num - OHPGEKHPOJH);
		}
		OHPGEKHPOJH = num;
		HPDBPFICNBO = num2;
		MKJFAABNBBN = flag;
		GACMGMEAAOI = Math.Min(GACMGMEAAOI, GDLEOKDBOJD.NAEJIDJEDKH.HDHPJINHOMO);
		if (LGDNHIGLBJC || num3 != GACMGMEAAOI / 1000)
		{
			ulong num4 = (ulong)((long)GDLEOKDBOJD.NAEJIDJEDKH.HDHPJINHOMO + 999L) / 1000uL;
			GIKEMOHIDMP = $"{GDLEOKDBOJD.MOLMKCBPIAH}({GACMGMEAAOI / 1000}s/{num4}s)";
			GIDIGKIHHHH(GDLEOKDBOJD);
		}
		if (DIFHNEBPHGC == null)
		{
			DIFHNEBPHGC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(0f, (object NAPOICNDPCB) =>
			{
				PHENDNHAHNG();
			}, null, -1);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		JEHMEDOLNCA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyMainQuestItem");
		HJPLKGDMCBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetNun");
	}
}
