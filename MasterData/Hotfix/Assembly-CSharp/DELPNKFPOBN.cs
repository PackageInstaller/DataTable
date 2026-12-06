using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DELPNKFPOBN : AAKMOBMEIBK
{
	[CompilerGenerated]
	private sealed class MOPJBPBIOMJ
	{
		public DELPNKFPOBN _003C_003E4__this;

		public Action callback;

		public MOPJBPBIOMJ()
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
			_003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectGun, JLDANEKNAAH: false);
			callback?.Invoke();
		}
	}

	private Button EKLHLCICAGO;

	private Button JDLNOFKHOFC;

	private Button LDCNPBDAFHA;

	private Text CLBFILNHHCB;

	private Animator IIELBLPBLKC;

	private ScrollListChild OIFCPKPCIFE;

	private readonly global::HPDPDBICJFG<NLNNPCHNAHO> MJPGHMECBDF = new global::HPDPDBICJFG<NLNNPCHNAHO>();

	private int PLNDEKDFFBJ = -1;

	private uint NBEGPDFCIHH;

	private KFJIBJKLGMP JCCKGPCDANN;

	private bool GDEMIDCANNF;

	private void ENDFGAEOONO(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(381133), (object PDHMIFOADMN) =>
		{
			MBGMEJJPDIA();
		});
	}

	[CompilerGenerated]
	private void IIHEFNGJOOJ(object PDHMIFOADMN)
	{
		IECCHDGHPPE();
	}

	private void IECCHDGHPPE()
	{
		if (GDEMIDCANNF)
		{
			return;
		}
		GDEMIDCANNF = true;
		MJPGHMECBDF.MLOGMAKDOEA(-1);
		OKPECGKGFLA.BCLAJJBCLKH((int BPHHALPPCME) =>
		{
			GDEMIDCANNF = false;
			if (BPHHALPPCME == -1000001)
			{
				KEINKKPOJNL();
			}
		});
	}

	private void AKNJPMCADIH(GameObject PJIBLJBPEAO)
	{
		if (PLNDEKDFFBJ < 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381110L).NHIJNFCHPLL.EFBNCCHMFCE);
		}
		else
		{
			if (GDEMIDCANNF)
			{
				return;
			}
			RepeatedField<FBGCLIOMHED> repeatedField = IKNJDCOHGPN.GMBACJEEACH()?.EJCBONLLKJL?.NKCOLPMIOFP();
			if (repeatedField == null)
			{
				OBBAHOMKLNP();
				return;
			}
			GDEMIDCANNF = true;
			OKPECGKGFLA.CCMPPKHNENJ(repeatedField[PLNDEKDFFBJ].OMPKIALFHKL, (int BPHHALPPCME) =>
			{
				GDEMIDCANNF = false;
				if (BPHHALPPCME == -1000001)
				{
					if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NKCOLPMIOFP() != null)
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

	private void IIPMFMPDKFC(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381158), IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO()), (object PDHMIFOADMN) =>
		{
			IECCHDGHPPE();
		});
	}

	protected override void INBCAKGPCNG()
	{
		ScrollListChild component = DBJOIDADKOE.GetComponent<ScrollListChild>();
		component.PNIJEOPHBEE();
		LuaBindingNew componentInChildren = component.JBJILGPFMHJ().GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OIFCPKPCIFE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GunContent");
		EKLHLCICAGO = componentInChildren.GMBACJEEACH<Button>("mBtn_Confirm");
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		JDLNOFKHOFC = componentInChildren.GMBACJEEACH<Button>("mBtn_GiveUp");
		CLBFILNHHCB = componentInChildren.GMBACJEEACH<Text>("mText_Refresh");
		IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
		if (JDLNOFKHOFC != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(JDLNOFKHOFC).onClick = ENDFGAEOONO;
		}
		LDCNPBDAFHA = componentInChildren.GMBACJEEACH<Button>("mBtn_Refresh");
		MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = IIPMFMPDKFC;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = AKNJPMCADIH;
		JDLNOFKHOFC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void ENECLMHOCOJ(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			KEINKKPOJNL();
		}
	}

	protected override void KMOJODPFGFL()
	{
		GDMIBMCJGKG();
	}

	[CompilerGenerated]
	private void DCGJKDLPEFA(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.NKCOLPMIOFP() != null)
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
	private void CNDDMLIAPHC(object PDHMIFOADMN)
	{
		MBGMEJJPDIA();
	}

	private void IPPHGLHMOEI()
	{
		PLNDEKDFFBJ = -1;
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
		RepeatedField<FBGCLIOMHED> repeatedField = kFBGFGGEFOE.NKCOLPMIOFP();
		NBEGPDFCIHH = kFBGFGGEFOE.KCIPEFFOLKN();
		foreach (FBGCLIOMHED item in repeatedField)
		{
			NLNNPCHNAHO nLNNPCHNAHO = new NLNNPCHNAHO(OIFCPKPCIFE.JBJILGPFMHJ().GetComponent<RectTransform>());
			nLNNPCHNAHO.LPGHBBNLIFA(item, NBEGPDFCIHH);
			MJPGHMECBDF.EFODBKIKGHK(nLNNPCHNAHO);
		}
		uint num = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO();
		LDCNPBDAFHA.transform.parent.gameObject.SetActive(num != 0);
		CLBFILNHHCB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381131), num);
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void MBGMEJJPDIA()
	{
		JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectGun, JLDANEKNAAH: false);
		OKPECGKGFLA.FPMFEHHMIAP();
	}

	public DELPNKFPOBN(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JCCKGPCDANN = ICGOGCPECCD;
	}

	private void GDMIBMCJGKG()
	{
		foreach (NLNNPCHNAHO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.LNHBGBEAHIP)
			{
				item.NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
		}
		MJPGHMECBDF.GCOIBHGFMOC();
		OIFCPKPCIFE.PNIJEOPHBEE();
	}

	protected override void KEINKKPOJNL()
	{
		base.KEINKKPOJNL();
		GDMIBMCJGKG();
		IPPHGLHMOEI();
	}

	private void OBBAHOMKLNP(Action JJKNCOLEFOO = null)
	{
		MOPJBPBIOMJ CS_0024_003C_003E8__locals4 = new MOPJBPBIOMJ();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		IIELBLPBLKC.NKHPKKDCCLA("FadeIn");
		IIELBLPBLKC.NPLHKJDDACM("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectGun, JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4.callback?.Invoke();
		});
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		PLNDEKDFFBJ = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM)?.JGHOMMNALCB ?? (-1);
		EKLHLCICAGO.KJKHOEOBEPE(PLNDEKDFFBJ > -1);
	}
}
