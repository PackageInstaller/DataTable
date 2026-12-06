using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFJOALPEMAD : AAKMOBMEIBK
{
	[CompilerGenerated]
	private sealed class AHGFEKPDMCP
	{
		public KFJOALPEMAD _003C_003E4__this;

		public Action callback;

		internal void BBKDGBMCINH(object o)
		{
			_003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectPrecious, JLDANEKNAAH: false);
			callback?.Invoke();
		}

		public AHGFEKPDMCP()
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
	}

	private ScrollListChild FAALMOIFKAC;

	private Button EKLHLCICAGO;

	private Button JDLNOFKHOFC;

	private Button LDCNPBDAFHA;

	private Text CLBFILNHHCB;

	private Animator IIELBLPBLKC;

	private Button KJEBIJJCCOK;

	private readonly global::HPDPDBICJFG<HNDDJFAPHDB> MJPGHMECBDF = new global::HPDPDBICJFG<HNDDJFAPHDB>();

	private int PLNDEKDFFBJ = -1;

	private KFJIBJKLGMP JCCKGPCDANN;

	private bool GDEMIDCANNF;

	private void ENDFGAEOONO(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(381133), (object PDHMIFOADMN) =>
		{
			MBGMEJJPDIA();
		});
	}

	private void MBGMEJJPDIA()
	{
		JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectPrecious, JLDANEKNAAH: false);
		OKPECGKGFLA.FPMFEHHMIAP();
	}

	[CompilerGenerated]
	private void PEPLGPCEONO(object PDHMIFOADMN)
	{
		IECCHDGHPPE();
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
		MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = IIPMFMPDKFC;
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
	}

	protected override void MHEEICBDOEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE1*/;
		}
	}

	protected override void KMOJODPFGFL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE1*/;
		}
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
			RepeatedField<uint> repeatedField = IKNJDCOHGPN.GMBACJEEACH()?.EJCBONLLKJL?.PGPPNBHBAGD();
			if (repeatedField == null)
			{
				OBBAHOMKLNP();
				return;
			}
			GDEMIDCANNF = true;
			OKPECGKGFLA.OKEGFLDFOCI(repeatedField[PLNDEKDFFBJ], (int BPHHALPPCME) =>
			{
				GDEMIDCANNF = false;
				if (BPHHALPPCME == -1000001)
				{
					if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.PGPPNBHBAGD() != null)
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

	private void IECCHDGHPPE()
	{
		if (GDEMIDCANNF)
		{
			return;
		}
		GDEMIDCANNF = true;
		MJPGHMECBDF.MLOGMAKDOEA(-1);
		OKPECGKGFLA.BEJKEDOEGDE((int BPHHALPPCME) =>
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

	private void IPPHGLHMOEI()
	{
		PLNDEKDFFBJ = -1;
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		foreach (uint item in IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.PGPPNBHBAGD())
		{
			HNDDJFAPHDB hNDDJFAPHDB = new HNDDJFAPHDB(FAALMOIFKAC.JBJILGPFMHJ() as RectTransform);
			hNDDJFAPHDB.PKBKGFGNFBL(item);
			hNDDJFAPHDB.OOBMAFNFHCM();
			hNDDJFAPHDB.EKPALGJNNIE();
			MJPGHMECBDF.EFODBKIKGHK(hNDDJFAPHDB);
		}
		uint num = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO();
		LDCNPBDAFHA.transform.parent.gameObject.SetActive(num != 0);
		CLBFILNHHCB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381131), num);
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		JDLNOFKHOFC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void GDMIBMCJGKG()
	{
		foreach (HNDDJFAPHDB item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.LNHBGBEAHIP)
			{
				item.NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
		}
		MJPGHMECBDF.GCOIBHGFMOC();
		FAALMOIFKAC.PNIJEOPHBEE();
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		PLNDEKDFFBJ = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM)?.JGHOMMNALCB ?? (-1);
		EKLHLCICAGO.KJKHOEOBEPE(PLNDEKDFFBJ >= 0);
	}

	public KFJOALPEMAD(Transform PPJGFEAOAKE, KFJIBJKLGMP ICGOGCPECCD)
		: base(PPJGFEAOAKE, ICGOGCPECCD)
	{
		JCCKGPCDANN = ICGOGCPECCD;
	}

	private void IIPMFMPDKFC(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381158), IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.DHJKKMCLFOO()), (object PDHMIFOADMN) =>
		{
			IECCHDGHPPE();
		});
	}

	private void OBBAHOMKLNP(Action JJKNCOLEFOO = null)
	{
		AHGFEKPDMCP CS_0024_003C_003E8__locals4 = new AHGFEKPDMCP();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		IIELBLPBLKC.NKHPKKDCCLA("FadeIn");
		IIELBLPBLKC.NPLHKJDDACM("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.JCCKGPCDANN.KHAGAAMPGLA(IOGMOAGOGMP.SelectPrecious, JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4.callback?.Invoke();
		});
	}

	[CompilerGenerated]
	private void HCPALHNOAJH(object PDHMIFOADMN)
	{
		MBGMEJJPDIA();
	}

	[CompilerGenerated]
	private void LPHHEPENOGO(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			if (IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.PGPPNBHBAGD() != null)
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
	private void JFGINCEOKFP(int BPHHALPPCME)
	{
		GDEMIDCANNF = false;
		if (BPHHALPPCME == -1000001)
		{
			KEINKKPOJNL();
		}
	}

	protected override void KEINKKPOJNL()
	{
		base.KEINKKPOJNL();
		GDMIBMCJGKG();
		IPPHGLHMOEI();
	}
}
