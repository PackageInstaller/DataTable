using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class GMHDKGEGAGO : global::ONKMKGKDLOA<object>
{
	[CompilerGenerated]
	private sealed class DDLJDHHKEED
	{
		public GMHDKGEGAGO _003C_003E4__this;

		public uint id;

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.OJEECEJIDFF(id);
		}

		public DDLJDHHKEED()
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

	private List<uint> PHNINEDPFBE = new List<uint>();

	private uint LLJFBGEOGHE;

	private Action<uint> OBCBPFPFOEO;

	private bool LHEJPEGMHBF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController JBOBDDPIHMG;

	public void JCNDOENKMAO()
	{
		for (int i = 0; i < PHNINEDPFBE.Count; i++)
		{
			if (PHNINEDPFBE.get_Item(i) == LLJFBGEOGHE)
			{
				JBOBDDPIHMG.CHMBEHKCGJE(i);
				break;
			}
		}
	}

	public GMHDKGEGAGO(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA as RectTransform, (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void HNLDJPLODJG(List<uint> JPFCMHEDDEJ)
	{
		List<IJPAGDNBOOA> list = LKPKEOCIFAI.DEHLHNGNLDD.GetList();
		int num = (int)Singleton<AFAFONNFOPA>.Instance.BFLCOJIICLO();
		for (int i = 0; i < list.Count; i++)
		{
			IJPAGDNBOOA iJPAGDNBOOA = list.get_Item(i);
			bool flag = HOMJKCMHFCE.LCKCNCHCODK(iJPAGDNBOOA.BJHIGAPDGBP, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHead);
			if ((iJPAGDNBOOA.DJKLINDEHIN != 0) & flag)
			{
				int num2 = -1;
				if (iJPAGDNBOOA.DJKLINDEHIN == 2)
				{
					num2 = num;
				}
				if (num2 == -1 || num2 >= iJPAGDNBOOA.IFNPDCOLLDA)
				{
					JPFCMHEDDEJ.Add(iJPAGDNBOOA.IHCHOJFOAAJ);
				}
			}
		}
		JPFCMHEDDEJ.Sort((uint a, uint b) =>
		{
			IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(a);
			IJPAGDNBOOA dataById2 = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(b);
			int num3 = -(dataById.HDLBLNMJEIF == 9999).CompareTo(dataById2.HDLBLNMJEIF == 9999);
			if (num3 != 0)
			{
				return num3;
			}
			uint num4 = Singleton<AccountNetCmdHandler>.Instance.BFFILEJKGMC();
			num3 = -(a == num4).CompareTo(b == num4);
			if (num3 != 0)
			{
				return num3;
			}
			num3 = -Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(12u, dataById.IHCHOJFOAAJ).CompareTo(Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(12u, dataById2.IHCHOJFOAAJ));
			if (num3 != 0)
			{
				return num3;
			}
			bool flag2 = !Singleton<BJMKLHLNMJL>.Instance.MPMOOGJADEO(a);
			bool value = !Singleton<BJMKLHLNMJL>.Instance.MPMOOGJADEO(b);
			num3 = flag2.CompareTo(value);
			return (num3 != 0) ? num3 : (-dataById.HDLBLNMJEIF.CompareTo(dataById2.HDLBLNMJEIF));
		});
	}

	public override void OOBMAFNFHCM()
	{
		JBOBDDPIHMG.OOBMAFNFHCM();
	}

	public void BIAOPJMJOEO(Action<uint> JJKNCOLEFOO)
	{
		OBCBPFPFOEO = JJKNCOLEFOO;
	}

	private void OJEECEJIDFF(uint IHCHOJFOAAJ)
	{
		FPOCIEBANCK(IHCHOJFOAAJ);
	}

	protected override UniTask ABFGFMNBKDO()
	{
		if (!LHEJPEGMHBF)
		{
			PHNINEDPFBE = new List<uint>();
			HNLDJPLODJG(PHNINEDPFBE);
			JBOBDDPIHMG.FNDPOPNPFMI = GNIFFODEJIG;
			JBOBDDPIHMG.PLPAJEHLGFB = IBKHNIKNMJB;
			LLJFBGEOGHE = Singleton<AccountNetCmdHandler>.Instance.BFFILEJKGMC();
			JBOBDDPIHMG.NDHGHLJMJKB = PHNINEDPFBE.Count;
			LHEJPEGMHBF = true;
		}
		FPOCIEBANCK(LLJFBGEOGHE);
		return UniTask.CompletedTask;
	}

	private void FPOCIEBANCK(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == LLJFBGEOGHE)
		{
			return;
		}
		uint lLJFBGEOGHE = LLJFBGEOGHE;
		LLJFBGEOGHE = IHCHOJFOAAJ;
		for (int i = 0; i < PHNINEDPFBE.Count; i++)
		{
			if (PHNINEDPFBE.get_Item(i) == lLJFBGEOGHE || PHNINEDPFBE.get_Item(i) == IHCHOJFOAAJ)
			{
				JBOBDDPIHMG.GDHKJHHKLAN(i);
			}
		}
		OBCBPFPFOEO?.Invoke(IHCHOJFOAAJ);
	}

	protected override void IBFLLHDMMKE()
	{
		PHNINEDPFBE.Clear();
	}

	public uint BGMAJOGGFJI()
	{
		return LLJFBGEOGHE;
	}

	private void GNIFFODEJIG(LoopGridViewItem BPNAMLNEDMJ)
	{
		OLDEEANKNNL iMBDBDFDNLH = new OLDEEANKNNL(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem MHKAFCPGLBK)
	{
		DDLJDHHKEED CS_0024_003C_003E8__locals9 = new DDLJDHHKEED();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		OLDEEANKNNL obj = MHKAFCPGLBK.DMLAAAJAFLL as OLDEEANKNNL;
		CS_0024_003C_003E8__locals9.id = PHNINEDPFBE.get_Item(LMOJOLOLOCJ);
		obj.ILIHPGHBMPM(CS_0024_003C_003E8__locals9.id, Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1);
		obj.OKDGDDLGOAH(!Singleton<BJMKLHLNMJL>.Instance.MPMOOGJADEO(CS_0024_003C_003E8__locals9.id));
		obj.LIECKMJFODD(Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(12u, CS_0024_003C_003E8__locals9.id));
		obj.BMCMCIJOKPP(CS_0024_003C_003E8__locals9.id == Singleton<AccountNetCmdHandler>.Instance.BFFILEJKGMC());
		obj.OKONGBOKMED(CS_0024_003C_003E8__locals9.id != LLJFBGEOGHE);
		obj.NHICJPKDHFC(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.OJEECEJIDFF(CS_0024_003C_003E8__locals9.id);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
	}
}
