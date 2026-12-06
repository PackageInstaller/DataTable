using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBBJMJCEKML
{
	private List<PBGIJBFDCGF> NDDKADLIIHM = new List<PBGIJBFDCGF>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild ILFJMIBAGAF;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ILFJMIBAGAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentPart");
	}

	public void MHEEICBDOEE()
	{
	}

	public unsafe void PKBKGFGNFBL(uint GIGHFGPKOEH)
	{
		BEKIHEFNAOA dataById = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(GIGHFGPKOEH);
		DCLHIBHKHKB.text = dataById.OLEONHEBKMF.EFBNCCHMFCE;
		List<uint> list = new List<uint>(dataById.OFHDNCKBNJE);
		list.Sort((uint a, uint b) =>
		{
			//IL_0007: Invalid comparison between I and F4
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Invalid comparison between Unknown and I8
			//IL_000a: Invalid comparison between Unknown and I4
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			//IL_0052: Invalid comparison between I and Unknown
			//IL_005a: Expected F8, but got I4
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Invalid comparison between Unknown and I8
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048->IL0081: Incompatible stack heights: 0 vs 1
			_003F val;
			if (6f != 8.252176E+17f)
			{
				if ((int)/*Error near IL_000c: Stack underflow*/ != (int)checked((uint)/*Error near IL_000a: Stack underflow*/))
				{
					if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
					{
						goto IL_004c;
					}
					if ((int)/*Error near IL_0012: Stack underflow*/ >= 111)
					{
						if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0017: Invalid branch target*/;
					}
				}
				else
				{
					OIJFLKHENML oIJFLKHENML = (OIJFLKHENML)checked((uint)/*Error near IL_0045: Stack underflow*/);
					if (/*Error near IL_0048: Stack underflow*/ >= /*Error near IL_0048: Stack underflow*/)
					{
						goto IL_0081;
					}
				}
				if (/*Error near IL_004a: Stack underflow*/ >= /*Error near IL_004a: Stack underflow*/)
				{
					if ((int)/*Error near IL_005a: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_005d: Stack underflow*/ < ~/*Error near IL_005b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0062: Stack underflow*/ <= /*Error near IL_0062: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0062: Invalid branch target*/;
				}
				if (/*Error near IL_004c: Stack underflow*/ >= /*Error near IL_004c: Stack underflow*/)
				{
					goto IL_004c;
				}
				if ((long)/*Error near IL_007d: Stack underflow*/ > (long)(/*Error near IL_007a: Stack underflow*/ - /*Error near IL_007a: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_007f: Stack underflow*/ != /*Error near IL_007f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0080: Stack underflow*/ = /*Error near IL_0080: Stack underflow*/;
				val = ~/*Error near IL_0081: Stack underflow*/;
			}
			else
			{
				if ((long)/*Error near IL_0063: Stack underflow*/ > (long)(/*Error near IL_0060: Stack underflow*/ - /*Error near IL_0060: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0065: Stack underflow*/ == /*Error near IL_0065: Stack underflow*/)
				{
					return (int)/*Error near IL_0066: Stack underflow*/;
				}
				if (/*Error near IL_0070: Stack underflow*/ == /*Error near IL_0070: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0075: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (8u > 1784231454u)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_007f: Stack underflow*/ != /*Error near IL_007f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0080: Stack underflow*/ = /*Error near IL_0080: Stack underflow*/;
				val = ~/*Error near IL_0081: Stack underflow*/;
			}
			goto IL_0081;
			IL_004c:
			if ((nint)((Array)(/*Error near IL_004f: Stack underflow*/ / /*Error near IL_004c: ldloca 48 (out-of-bounds)*/)).LongLength >= (nint)/*Error near IL_0050: ldarga 49 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(double*)(nint)/*Error near IL_005a: Stack underflow*/ = 63.0;
			if (/*Error near IL_005d: Stack underflow*/ < ~/*Error near IL_005b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0062: Stack underflow*/ <= /*Error near IL_0062: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0062: Invalid branch target*/;
			IL_0081:
			if (/*Error near IL_0086: Stack underflow*/ <= val)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0086: Read out of bounds.*/;
		});
		for (int num = 0; num < list.Count; num++)
		{
			uint num2 = list.get_Item(num);
			PBGIJBFDCGF pBGIJBFDCGF = null;
			if (num < NDDKADLIIHM.Count)
			{
				pBGIJBFDCGF = NDDKADLIIHM.get_Item(num);
			}
			else
			{
				pBGIJBFDCGF = new PBGIJBFDCGF(ILFJMIBAGAF.JBJILGPFMHJ());
				pBGIJBFDCGF.BIAOPJMJOEO(CFHIPHDPNFF);
				NDDKADLIIHM.Add(pBGIJBFDCGF);
			}
			pBGIJBFDCGF.AGHHMENBCAK(IDJOLHPECMD: true);
			pBGIJBFDCGF.BCJNMPEOOHA(num2);
			pBGIJBFDCGF.NEKENOLFAJM(!Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(14u, num2));
			if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(num2).BGCNNINBNOJ != 0)
			{
				pBGIJBFDCGF.LIECKMJFODD(JMIBAFKJDJF: false);
			}
			else
			{
				pBGIJBFDCGF.LIECKMJFODD(Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE(14u, num2));
			}
		}
		for (int num3 = list.Count; num3 < NDDKADLIIHM.Count; num3++)
		{
			NDDKADLIIHM.get_Item(num3).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void HLJGLJDHNLF()
	{
		for (int i = 0; i < NDDKADLIIHM.Count; i++)
		{
			PBGIJBFDCGF pBGIJBFDCGF = NDDKADLIIHM.get_Item(i);
			if (pBGIJBFDCGF.MBOCMGIHOJL != 0)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(pBGIJBFDCGF.MBOCMGIHOJL).BGCNNINBNOJ != 0)
				{
					pBGIJBFDCGF.LIECKMJFODD(JMIBAFKJDJF: false);
				}
				else
				{
					pBGIJBFDCGF.LIECKMJFODD(Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE(14u, pBGIJBFDCGF.MBOCMGIHOJL));
				}
			}
		}
	}

	private void CFHIPHDPNFF(uint IHCHOJFOAAJ)
	{
		if (Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(14u, IHCHOJFOAAJ))
		{
			Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM(14u, IHCHOJFOAAJ);
			HLJGLJDHNLF();
		}
		HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(IHCHOJFOAAJ);
		if (dataById.CICBJAGANKJ != 0)
		{
			NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.CICBJAGANKJ), 1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	public KBBJMJCEKML(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
