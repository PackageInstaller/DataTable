using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPDHCABKDLA : AAKMOBMEIBK
{
	private Button ENIHGNMFCMH;

	private ScrollListChild FAALMOIFKAC;

	private Button EKLHLCICAGO;

	private Button JDLNOFKHOFC;

	private Button LDCNPBDAFHA;

	private Text CLBFILNHHCB;

	private Animator IIELBLPBLKC;

	private Button KJEBIJJCCOK;

	private readonly global::HPDPDBICJFG<IMOBPDCLABK> MJPGHMECBDF = new global::HPDPDBICJFG<IMOBPDCLABK>();

	private int PLNDEKDFFBJ = -1;

	private KFJIBJKLGMP JCCKGPCDANN;

	private bool GDEMIDCANNF;

	[CompilerGenerated]
	private void FHKJDNEGGCO(object PDHMIFOADMN)
	{
		MBGMEJJPDIA();
	}

	public NPDHCABKDLA(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JCCKGPCDANN = ICGOGCPECCD;
	}

	protected override void KMOJODPFGFL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0003: Stack underflow*/;
		}
	}

	private void MBGMEJJPDIA()
	{
		JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectChip, JLDANEKNAAH: false);
		OKPECGKGFLA.FPMFEHHMIAP();
	}

	private void OBBAHOMKLNP()
	{
		IIELBLPBLKC.NKHPKKDCCLA("FadeIn");
		IIELBLPBLKC.NPLHKJDDACM("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectChip, JLDANEKNAAH: false);
		});
	}

	protected override void INBCAKGPCNG()
	{
		ScrollListChild component = DBJOIDADKOE.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		LuaBindingNew componentInChildren = component.JBJILGPFMHJ().GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EKLHLCICAGO = componentInChildren.GMBACJEEACH<Button>("mBtn_Confirm");
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = JMDFOEAKDPO;
		JDLNOFKHOFC = componentInChildren.GMBACJEEACH<Button>("mBtn_GiveUp");
		MHCKECCEIAH.DCCGIKDBLPO(JDLNOFKHOFC).onClick = ENDFGAEOONO;
		LDCNPBDAFHA = componentInChildren.GMBACJEEACH<Button>("mBtn_Refresh");
		CLBFILNHHCB = componentInChildren.GMBACJEEACH<Text>("mText_Refresh");
		IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
		MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = IIPMFMPDKFC;
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		JDLNOFKHOFC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void ALJKJDMAHIL(object PDHMIFOADMN)
	{
		IECCHDGHPPE();
	}

	public override void JCIPJPLKGPA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private void IPPHGLHMOEI()
	{
		PLNDEKDFFBJ = -1;
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		foreach (uint item in IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.GJANEEINOBA())
		{
			IMOBPDCLABK iMOBPDCLABK = new IMOBPDCLABK(FAALMOIFKAC.JBJILGPFMHJ() as RectTransform);
			iMOBPDCLABK.LPGHBBNLIFA(item, IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.KCIPEFFOLKN());
			iMOBPDCLABK.OOBMAFNFHCM();
			MJPGHMECBDF.EFODBKIKGHK(iMOBPDCLABK);
		}
		uint num = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO();
		LDCNPBDAFHA.transform.parent.gameObject.SetActive(num != 0);
		CLBFILNHHCB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381131), num);
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void GDMIBMCJGKG()
	{
		foreach (IMOBPDCLABK item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.LNHBGBEAHIP)
			{
				item.NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
		}
		MJPGHMECBDF.GCOIBHGFMOC();
		FAALMOIFKAC.PNIJEOPHBEE();
	}

	protected override void KEINKKPOJNL()
	{
		base.KEINKKPOJNL();
		GDMIBMCJGKG();
		IPPHGLHMOEI();
	}

	protected override void MHEEICBDOEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0003: Stack underflow*/;
		}
	}

	[CompilerGenerated]
	private void ELDPDFANKFK(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.GJANEEINOBA() != null)
			{
				IIELBLPBLKC.NKHPKKDCCLA("FadeOut");
				IIELBLPBLKC.NPLHKJDDACM("FadeIn");
				KEINKKPOJNL();
			}
			else
			{
				OBBAHOMKLNP();
			}
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	[CompilerGenerated]
	private void GDGKLCPCBPL(object BPHHALPPCME)
	{
		JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectChip, JLDANEKNAAH: false);
	}

	private void IIPMFMPDKFC(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381158), IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO()), (object PDHMIFOADMN) =>
		{
			IECCHDGHPPE();
		});
	}

	private void JMDFOEAKDPO(GameObject PJIBLJBPEAO)
	{
		if (PLNDEKDFFBJ < 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381057L).NHIJNFCHPLL.EFBNCCHMFCE);
		}
		else
		{
			if (GDEMIDCANNF)
			{
				return;
			}
			RepeatedField<uint> repeatedField = IKNJDCOHGPN.GMBACJEEACH()?.EJCBONLLKJL?.GJANEEINOBA();
			if (repeatedField == null)
			{
				OBBAHOMKLNP();
				return;
			}
			GDEMIDCANNF = true;
			OKPECGKGFLA.MDEIAGGDCLG(repeatedField[PLNDEKDFFBJ], (int BPHHALPPCME) =>
			{
				GDEMIDCANNF = false;
				if (BPHHALPPCME == -1000001)
				{
					if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.GJANEEINOBA() != null)
					{
						IIELBLPBLKC.NKHPKKDCCLA("FadeOut");
						IIELBLPBLKC.NPLHKJDDACM("FadeIn");
						KEINKKPOJNL();
					}
					else
					{
						OBBAHOMKLNP();
					}
				}
				else
				{
					OBBAHOMKLNP();
				}
			});
		}
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		PLNDEKDFFBJ = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM)?.JGHOMMNALCB ?? (-1);
		EKLHLCICAGO.KJKHOEOBEPE(PLNDEKDFFBJ >= 0);
	}

	[CompilerGenerated]
	private void CDAGEGJANFK(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			KEINKKPOJNL();
		}
	}

	private void ENDFGAEOONO(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(381133), (object PDHMIFOADMN) =>
		{
			MBGMEJJPDIA();
		});
	}

	private void IECCHDGHPPE()
	{
		if (GDEMIDCANNF)
		{
			return;
		}
		GDEMIDCANNF = true;
		MJPGHMECBDF.MLOGMAKDOEA(-1);
		OKPECGKGFLA.IFFJAJLFHPI((int BPHHALPPCME) =>
		{
			GDEMIDCANNF = false;
			if (BPHHALPPCME == -1000001)
			{
				KEINKKPOJNL();
			}
		});
	}
}
