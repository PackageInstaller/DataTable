using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class PCPJKCFPMMP : global::ONKMKGKDLOA<object>
{
	[CompilerGenerated]
	private sealed class KHBCHGOLHNK
	{
		public PCPJKCFPMMP _003C_003E4__this;

		public uint id;

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.OJEECEJIDFF(id);
		}

		public KHBCHGOLHNK()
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

	private List<uint> HAFIEMMBLNF = new List<uint>();

	private uint LLJFBGEOGHE;

	private Action<uint> OBCBPFPFOEO;

	private bool LHEJPEGMHBF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController JBOBDDPIHMG;

	private void HNLDJPLODJG(List<uint> JPFCMHEDDEJ)
	{
		List<ILEOMOLBNLL> list = LKPKEOCIFAI.IGOODPMMKDI.GetList();
		int num = (int)Singleton<AFAFONNFOPA>.Instance.BFLCOJIICLO();
		for (int i = 0; i < list.Count; i++)
		{
			ILEOMOLBNLL iLEOMOLBNLL = list.get_Item(i);
			bool flag = HOMJKCMHFCE.LCKCNCHCODK(iLEOMOLBNLL.BJHIGAPDGBP, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHeadFrame);
			if ((iLEOMOLBNLL.DJKLINDEHIN != 0) & flag)
			{
				int num2 = -1;
				if (iLEOMOLBNLL.DJKLINDEHIN == 2)
				{
					num2 = num;
				}
				if (num2 == -1 || num2 >= iLEOMOLBNLL.IFNPDCOLLDA)
				{
					JPFCMHEDDEJ.Add(iLEOMOLBNLL.IHCHOJFOAAJ);
				}
			}
		}
		JPFCMHEDDEJ.Sort((uint a, uint b) =>
		{
			ILEOMOLBNLL dataById = LKPKEOCIFAI.IGOODPMMKDI.GetDataById(a);
			ILEOMOLBNLL dataById2 = LKPKEOCIFAI.IGOODPMMKDI.GetDataById(b);
			int num3 = -(dataById.HDLBLNMJEIF == 9999).CompareTo(dataById2.HDLBLNMJEIF == 9999);
			if (num3 != 0)
			{
				return num3;
			}
			uint num4 = Singleton<AccountNetCmdHandler>.Instance.HBKAIPKJONM();
			num3 = -(a == num4).CompareTo(b == num4);
			if (num3 != 0)
			{
				return num3;
			}
			num3 = -Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(39u, a).CompareTo(Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(39u, b));
			if (num3 != 0)
			{
				return num3;
			}
			bool flag2 = !Singleton<BJMKLHLNMJL>.Instance.BJFINKKKFNP(a);
			bool value = !Singleton<BJMKLHLNMJL>.Instance.BJFINKKKFNP(b);
			num3 = flag2.CompareTo(value);
			return (num3 != 0) ? num3 : (-dataById.HDLBLNMJEIF.CompareTo(dataById2.HDLBLNMJEIF));
		});
	}

	public PCPJKCFPMMP(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA as RectTransform, (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void OOBMAFNFHCM()
	{
		JBOBDDPIHMG.OOBMAFNFHCM();
	}

	private void OJEECEJIDFF(uint IHCHOJFOAAJ)
	{
		JAGNOMGPHPD(IHCHOJFOAAJ);
	}

	protected override UniTask ABFGFMNBKDO()
	{
		if (!LHEJPEGMHBF)
		{
			HAFIEMMBLNF = new List<uint>();
			HNLDJPLODJG(HAFIEMMBLNF);
			JBOBDDPIHMG.FNDPOPNPFMI = GNIFFODEJIG;
			JBOBDDPIHMG.PLPAJEHLGFB = IBKHNIKNMJB;
			LLJFBGEOGHE = Singleton<AccountNetCmdHandler>.Instance.HBKAIPKJONM();
			if (LLJFBGEOGHE == 0)
			{
				LLJFBGEOGHE = HAFIEMMBLNF.get_Item(0);
			}
			JBOBDDPIHMG.NDHGHLJMJKB = HAFIEMMBLNF.Count;
			LHEJPEGMHBF = true;
		}
		JAGNOMGPHPD(LLJFBGEOGHE);
		return UniTask.CompletedTask;
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem MHKAFCPGLBK)
	{
		KHBCHGOLHNK CS_0024_003C_003E8__locals9 = new KHBCHGOLHNK();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		ECGIODLKIBP obj = MHKAFCPGLBK.DMLAAAJAFLL as ECGIODLKIBP;
		CS_0024_003C_003E8__locals9.id = HAFIEMMBLNF.get_Item(LMOJOLOLOCJ);
		obj.LPIAEEAFBBO(CS_0024_003C_003E8__locals9.id);
		obj.OKDGDDLGOAH(!Singleton<BJMKLHLNMJL>.Instance.BJFINKKKFNP(CS_0024_003C_003E8__locals9.id));
		obj.LIECKMJFODD(Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(39u, CS_0024_003C_003E8__locals9.id));
		obj.BMCMCIJOKPP(CS_0024_003C_003E8__locals9.id == Singleton<AccountNetCmdHandler>.Instance.HBKAIPKJONM());
		obj.OKONGBOKMED(CS_0024_003C_003E8__locals9.id == LLJFBGEOGHE);
		obj.BIAOPJMJOEO(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.OJEECEJIDFF(CS_0024_003C_003E8__locals9.id);
		});
	}

	public uint BGMAJOGGFJI()
	{
		return LLJFBGEOGHE;
	}

	public void BIAOPJMJOEO(Action<uint> JJKNCOLEFOO)
	{
		OBCBPFPFOEO = JJKNCOLEFOO;
	}

	protected override void IBFLLHDMMKE()
	{
		HAFIEMMBLNF.Clear();
	}

	public void JCNDOENKMAO()
	{
		for (int i = 0; i < HAFIEMMBLNF.Count; i++)
		{
			if (HAFIEMMBLNF.get_Item(i) == LLJFBGEOGHE)
			{
				JBOBDDPIHMG.CHMBEHKCGJE(i);
				break;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
	}

	private void JAGNOMGPHPD(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == LLJFBGEOGHE)
		{
			return;
		}
		uint lLJFBGEOGHE = LLJFBGEOGHE;
		LLJFBGEOGHE = IHCHOJFOAAJ;
		for (int i = 0; i < HAFIEMMBLNF.Count; i++)
		{
			if (HAFIEMMBLNF.get_Item(i) == lLJFBGEOGHE || HAFIEMMBLNF.get_Item(i) == IHCHOJFOAAJ)
			{
				JBOBDDPIHMG.GDHKJHHKLAN(i);
			}
		}
		OBCBPFPFOEO?.Invoke(IHCHOJFOAAJ);
	}

	private void GNIFFODEJIG(LoopGridViewItem BPNAMLNEDMJ)
	{
		ECGIODLKIBP iMBDBDFDNLH = new ECGIODLKIBP(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
