using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AOFDOHMMIIG
{
	[CompilerGenerated]
	private sealed class MHPPLELFNCD
	{
		public uint day;

		internal void EMPJLPPBAHF(object param)
		{
			Singleton<AccountNetCmdHandler>.Instance.IFBNBGIHGBC(day, (int ret) =>
			{
				if (ret.PDGJBGCPCDD())
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonBirthModifyPanel);
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(480004));
					Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
				}
			});
		}

		public MHPPLELFNCD()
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

	private LBOIMNHJOBI PHCJCGCABNA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BONFHIPMKBP;

	private GFButton CICDKCLDDIJ;

	private unsafe void LMMKDCMKCCE(GameObject PJIBLJBPEAO)
	{
		if (PHCJCGCABNA == null || !PHCJCGCABNA.DDNEBKNOAPK)
		{
			return;
		}
		MEPKHAPINJC.LCKCLOLFOPE((int)PHCJCGCABNA.IBNKKCGBOPB, (uint NPFIMMGKEMM) =>
		{
			MHPPLELFNCD CS_0024_003C_003E8__locals3 = new MHPPLELFNCD();
			CS_0024_003C_003E8__locals3.day = NPFIMMGKEMM;
			if (PHCJCGCABNA.IBNKKCGBOPB == CS_0024_003C_003E8__locals3.day)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(480005));
			}
			else
			{
				string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
				string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(480008);
				MessageBox.DAMHDGAOLMP(fGEANDDHBBM, fCMKJABEDAA, null, (object param) =>
				{
					Singleton<AccountNetCmdHandler>.Instance.IFBNBGIHGBC(CS_0024_003C_003E8__locals3.day, (int ret) =>
					{
						if (ret.PDGJBGCPCDD())
						{
							Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonBirthModifyPanel);
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(480004));
							Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
						}
					});
				}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
			}
		}, KOOODOBOGBA.OFPKOLFGBEM.Default, PHCJCGCABNA.PCAAEPIJLKM, (bool isHide) =>
		{
			//IL_0002: Expected I8, but got I4
			//IL_000a: Invalid comparison between Unknown and F8
			*(long*)(nint)/*Error near IL_0002: Stack underflow*/ = 4L;
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_000c: Stack underflow*/ <= ((double[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		});
	}

	public AOFDOHMMIIG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(CICDKCLDDIJ).onClick = LMMKDCMKCCE;
	}

	public void OOBMAFNFHCM()
	{
		if (PHCJCGCABNA != null)
		{
			if (!PHCJCGCABNA.COLCLFFJDDI && PHCJCGCABNA.PCAAEPIJLKM)
			{
				IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			BONFHIPMKBP.text = PHCJCGCABNA.HGFOGNLENJN;
			CICDKCLDDIJ.KJKHOEOBEPE(PHCJCGCABNA.DDNEBKNOAPK);
		}
	}

	[CompilerGenerated]
	private void AEMALLGGKNG(uint NPFIMMGKEMM)
	{
		MHPPLELFNCD CS_0024_003C_003E8__locals3 = new MHPPLELFNCD();
		CS_0024_003C_003E8__locals3.day = NPFIMMGKEMM;
		if (PHCJCGCABNA.IBNKKCGBOPB == CS_0024_003C_003E8__locals3.day)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(480005));
			return;
		}
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(480008);
		MessageBox.DAMHDGAOLMP(fGEANDDHBBM, fCMKJABEDAA, null, (object param) =>
		{
			Singleton<AccountNetCmdHandler>.Instance.IFBNBGIHGBC(CS_0024_003C_003E8__locals3.day, (int ret) =>
			{
				if (ret.PDGJBGCPCDD())
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonBirthModifyPanel);
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(480004));
					Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
				}
			});
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	public void PKBKGFGNFBL(LBOIMNHJOBI DMLAAAJAFLL)
	{
		PHCJCGCABNA = DMLAAAJAFLL;
		OOBMAFNFHCM();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BONFHIPMKBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Birthday");
		CICDKCLDDIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BirthDay");
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CICDKCLDDIJ).onClick = null;
	}
}
