using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ComScreenItemV2GachaGun : ComScreenItemV2Gun
{
	[CompilerGenerated]
	private sealed class ENBEBMPIGOK
	{
		public int weaponMask;

		public ComScreenItemV2GachaGun _003C_003E4__this;

		public ENBEBMPIGOK()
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

		internal bool PHFIPFNJAJB(EOICOPLMKAL d)
		{
			if (_003C_003E4__this.CEONKPCCCBO.ENAIADAGBCM(0, d.GOPBIHCCKAD.IILPPJKCLIO) && _003C_003E4__this.CEONKPCCCBO.ENAIADAGBCM(1, d.GOPBIHCCKAD.LPONIGMCBGN) && _003C_003E4__this.LMEJCIEOPKI(d, weaponMask))
			{
				return _003C_003E4__this.DBLJBCCAKIG(d);
			}
			return false;
		}
	}

	public override string APPKJGCOPBM => "GachaSelUpGunSortType";

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
		FilterId = 0;
		SortId = 0;
		IsReverse = false;
		FMHJHADBLOG = new List<ICGBLNBJGFO>();
		FMHJHADBLOG.Add(new ICGBLNBJGFO
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(101006).EIMFKKINHMG.EFBNCCHMFCE,
			GPCAEFFCAME = "Icon_Professional_ALL"
		});
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			FMHJHADBLOG.Add(new ICGBLNBJGFO
			{
				BJHIGAPDGBP = (int)nJEACMNLNFB.BJHIGAPDGBP,
				MOLMKCBPIAH = nJEACMNLNFB.MOLMKCBPIAH.EFBNCCHMFCE,
				GPCAEFFCAME = nJEACMNLNFB.HJANMMINPGN
			});
		}
		DDBAJHNHHDC = new List<GDHFFAEIJEA>
		{
			new GDHFFAEIJEA
			{
				ECELNMCINFH = ECELNMCINFH.GachaDefault,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(260443).EIMFKKINHMG.EFBNCCHMFCE
			},
			new GDHFFAEIJEA
			{
				ECELNMCINFH = ECELNMCINFH.GachaUpgrade,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(260444).EIMFKKINHMG.EFBNCCHMFCE
			}
		};
		OBIBHNGNHKN();
		AKHPANHMLIF();
	}

	public ComScreenItemV2GachaGun()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xB1*/;
	}

	public override void OBIBHNGNHKN()
	{
		SortId = 260443;
	}

	private bool LMEJCIEOPKI(EOICOPLMKAL GLMFLEDLPEK, int OFEABCDHIMB)
	{
		if (OFEABCDHIMB == 0)
		{
			return true;
		}
		if (GLMFLEDLPEK.GOOJKACKHMK == null || GLMFLEDLPEK.GOOJKACKHMK.JKBFIAPPDKF == null)
		{
			return false;
		}
		return OGPDIFKIJJG(GLMFLEDLPEK.GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM);
	}

	[CompilerGenerated]
	private bool JCEMGJKHLMJ(EOICOPLMKAL GLMFLEDLPEK)
	{
		return GLMFLEDLPEK.GOPBIHCCKAD.LPONIGMCBGN.Equals(FilterId);
	}

	public override void CJEKKEPDMHJ()
	{
		SortId = 260443;
		GDHFFAEIJEA oIAPNLFMIFI = DDBAJHNHHDC.get_Item(0);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
	}

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public override void JEJKPJJHGJB(PDHNMMKJDLN OIAPNLFMIFI)
	{
		if (ComScreenItemState == NNGNPFEBGIL.Sort)
		{
			SortId = OIAPNLFMIFI.HLBEMDFFEFE.BJHIGAPDGBP;
			OIBPFMIJDFM(OIAPNLFMIFI.HLBEMDFFEFE);
			LGCNDICBEGJ();
			GFMEDFCPMEL(MIFDOCHHBBB: true);
			FIJIBCGDPBJ();
		}
		else
		{
			base.JEJKPJJHGJB(OIAPNLFMIFI);
		}
	}

	public override void LGCNDICBEGJ()
	{
		if (HPGJEDJCMNM == null)
		{
			return;
		}
		List<EOICOPLMKAL> list;
		if (CEONKPCCCBO != null)
		{
			ENBEBMPIGOK CS_0024_003C_003E8__locals7 = new ENBEBMPIGOK();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.weaponMask = CEONKPCCCBO.NEIGHNDNDKE(2);
			list = HPGJEDJCMNM.Where((EOICOPLMKAL d) => CS_0024_003C_003E8__locals7._003C_003E4__this.CEONKPCCCBO.ENAIADAGBCM(0, d.GOPBIHCCKAD.IILPPJKCLIO) && CS_0024_003C_003E8__locals7._003C_003E4__this.CEONKPCCCBO.ENAIADAGBCM(1, d.GOPBIHCCKAD.LPONIGMCBGN) && CS_0024_003C_003E8__locals7._003C_003E4__this.LMEJCIEOPKI(d, CS_0024_003C_003E8__locals7.weaponMask) && CS_0024_003C_003E8__locals7._003C_003E4__this.DBLJBCCAKIG(d)).ToList();
		}
		else
		{
			list = ((FilterId == 0) ? HPGJEDJCMNM.ToList() : HPGJEDJCMNM.Where((EOICOPLMKAL GLMFLEDLPEK) => GLMFLEDLPEK.GOPBIHCCKAD.LPONIGMCBGN.Equals(FilterId)).ToList());
		}
		if (SortId == 260444)
		{
			JMLFCJGOOJN = list.OrderBy((EOICOPLMKAL d) => Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(d.OMPKIALFHKL) != null).ThenBy((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) => d.LLAAIHEOMDD)).ThenBy((EOICOPLMKAL d) => d.OMPKIALFHKL)
				.ToList();
		}
		else
		{
			JMLFCJGOOJN = list;
		}
		if (IsReverse)
		{
			JMLFCJGOOJN.Reverse();
		}
	}
}
