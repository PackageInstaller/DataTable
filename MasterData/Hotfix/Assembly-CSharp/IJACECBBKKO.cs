using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IJACECBBKKO : AAKMOBMEIBK
{
	[CompilerGenerated]
	private sealed class KPGBNNDNHFD
	{
		public IJACECBBKKO _003C_003E4__this;

		public Action callback;

		public KPGBNNDNHFD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void BBKDGBMCINH(object o)
		{
			_003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectRoadEffect, JLDANEKNAAH: false);
			callback?.Invoke();
		}
	}

	private ScrollListChild FAALMOIFKAC;

	private Button EKLHLCICAGO;

	private Button JDLNOFKHOFC;

	private Button LDCNPBDAFHA;

	private Text CLBFILNHHCB;

	private Animator IIELBLPBLKC;

	private Button KJEBIJJCCOK;

	private readonly global::HPDPDBICJFG<MNEFAPFGFGO> MJPGHMECBDF = new global::HPDPDBICJFG<MNEFAPFGFGO>();

	private int PLNDEKDFFBJ = -1;

	private KFJIBJKLGMP JCCKGPCDANN;

	private bool GDEMIDCANNF;

	private void ENDFGAEOONO(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(381133), (object PDHMIFOADMN) =>
		{
			MBGMEJJPDIA();
		}, (object p) =>
		{
		});
	}

	private void MBGMEJJPDIA()
	{
		JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectRoadEffect, JLDANEKNAAH: false);
		OKPECGKGFLA.FPMFEHHMIAP();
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
			RepeatedField<uint> repeatedField = IKNJDCOHGPN.GMBACJEEACH()?.EJCBONLLKJL?.LPILLEPNMCF();
			if (repeatedField == null)
			{
				OBBAHOMKLNP();
				return;
			}
			GDEMIDCANNF = true;
			OKPECGKGFLA.LCJGNLBOMCK(repeatedField[PLNDEKDFFBJ], (int BPHHALPPCME) =>
			{
				GDEMIDCANNF = false;
				if (BPHHALPPCME == -1000001)
				{
					if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.LPILLEPNMCF() != null)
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

	protected override void KEINKKPOJNL()
	{
		base.KEINKKPOJNL();
		GDMIBMCJGKG();
		IPPHGLHMOEI();
	}

	private void OBBAHOMKLNP(Action JJKNCOLEFOO = null)
	{
		KPGBNNDNHFD CS_0024_003C_003E8__locals4 = new KPGBNNDNHFD();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		IIELBLPBLKC.NKHPKKDCCLA("FadeIn");
		IIELBLPBLKC.NPLHKJDDACM("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectRoadEffect, JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4.callback?.Invoke();
		});
	}

	private void IPPHGLHMOEI()
	{
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		PLNDEKDFFBJ = -1;
		foreach (uint item in IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.LPILLEPNMCF())
		{
			MNEFAPFGFGO mNEFAPFGFGO = new MNEFAPFGFGO(FAALMOIFKAC.JBJILGPFMHJ() as RectTransform);
			mNEFAPFGFGO.PKBKGFGNFBL(item);
			mNEFAPFGFGO.OOBMAFNFHCM();
			mNEFAPFGFGO.EKPALGJNNIE();
			MJPGHMECBDF.EFODBKIKGHK(mNEFAPFGFGO);
		}
		uint num = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO();
		LDCNPBDAFHA.transform.parent.gameObject.SetActive(value: false);
		CLBFILNHHCB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381131), num);
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		JDLNOFKHOFC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void LPHHEPENOGO(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.LPILLEPNMCF() != null)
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
	private void HCPALHNOAJH(object PDHMIFOADMN)
	{
		MBGMEJJPDIA();
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		PLNDEKDFFBJ = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM)?.JGHOMMNALCB ?? (-1);
		EKLHLCICAGO.KJKHOEOBEPE(PLNDEKDFFBJ > -1);
	}

	[CompilerGenerated]
	private void JFGINCEOKFP(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			KEINKKPOJNL();
		}
	}

	protected unsafe override void KMOJODPFGFL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 54 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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
		LDCNPBDAFHA.gameObject.GetComponent<LuaBindingNew>().DEEGNNPPAOH<Text>("mText_Name", out CLBFILNHHCB);
		MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = IIPMFMPDKFC;
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
	}

	private void IECCHDGHPPE()
	{
		if (GDEMIDCANNF)
		{
			return;
		}
		GDEMIDCANNF = true;
		MJPGHMECBDF.MLOGMAKDOEA(-1);
		OKPECGKGFLA.NLKFAIHAEAC((int BPHHALPPCME) =>
		{
			GDEMIDCANNF = false;
			if (BPHHALPPCME == -1000001)
			{
				KEINKKPOJNL();
			}
		});
	}

	public override void JCIPJPLKGPA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private void IIPMFMPDKFC(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381158), IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO()), (object PDHMIFOADMN) =>
		{
			IECCHDGHPPE();
		});
	}

	private void GDMIBMCJGKG()
	{
		foreach (MNEFAPFGFGO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.LNHBGBEAHIP)
			{
				item.NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
		}
		MJPGHMECBDF.GCOIBHGFMOC();
		FAALMOIFKAC.PNIJEOPHBEE();
	}

	protected unsafe override void MHEEICBDOEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 54 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public IJACECBBKKO(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JCCKGPCDANN = ICGOGCPECCD;
	}

	[CompilerGenerated]
	private void PEPLGPCEONO(object PDHMIFOADMN)
	{
		IECCHDGHPPE();
	}
}
