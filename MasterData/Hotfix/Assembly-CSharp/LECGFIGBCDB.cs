using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LECGFIGBCDB
{
	private struct IBIHPOMIKPN
	{
		public Transform IIHMKDNGOAA;

		public Button IGFOELMFLOP;

		public Text EPGNAMCNAKN;

		public Text JNAIELCIMNA;

		public Text DFNOLPEKFBA;

		public Image CLCJNNCAIDL;

		public RectTransform ABHEPDKFANH;

		public void MKNALHLACAE(JDJKFDGCPJN JIKMHHMOFHD)
		{
			if (JIKMHHMOFHD == null || !JIKMHHMOFHD.CFACBHFGIJJ)
			{
				IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			if (JIKMHHMOFHD.FPBDBBMMKPM)
			{
				DFNOLPEKFBA.KJKHOEOBEPE(JLDANEKNAAH: true);
				DFNOLPEKFBA.text = JIKMHHMOFHD.PBLEOLLEPFM;
			}
			else
			{
				DFNOLPEKFBA.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			if (!JIKMHHMOFHD.NCKMBNOAKOC)
			{
				ABHEPDKFANH.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (CLCJNNCAIDL != null)
				{
					CLCJNNCAIDL.sprite = APCFNMEIDEM.NKNPPPJIJLH(JIKMHHMOFHD.ODKBAMLOAGJ);
				}
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JIKMHHMOFHD.ODKBAMLOAGJ, 0L) < JIKMHHMOFHD.EPGNAMCNAKN)
				{
					EPGNAMCNAKN.KJKHOEOBEPE(JLDANEKNAAH: false);
					JNAIELCIMNA.KJKHOEOBEPE(JLDANEKNAAH: true);
					JNAIELCIMNA.text = JIKMHHMOFHD.EHEDKCFBMOH;
				}
				else
				{
					EPGNAMCNAKN.KJKHOEOBEPE(JLDANEKNAAH: true);
					JNAIELCIMNA.KJKHOEOBEPE(JLDANEKNAAH: false);
					EPGNAMCNAKN.text = JIKMHHMOFHD.EHEDKCFBMOH;
				}
			}
			else
			{
				CLCJNNCAIDL.KJKHOEOBEPE(JLDANEKNAAH: false);
				EPGNAMCNAKN.text = JIKMHHMOFHD.EHEDKCFBMOH;
				JNAIELCIMNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GKCOCKOMGPI
	{
		public int index;

		public LECGFIGBCDB _003C_003E4__this;

		internal void DKKGOCAMAIC(GameObject _)
		{
			_003C_003E4__this.IGAFELFOOHO(_003C_003E4__this.AJGHEDGAPKJ.get_Item(index).ODKBAMLOAGJ);
			_003C_003E4__this.NIEJAMLCBKM?.Invoke(_003C_003E4__this.AJGHEDGAPKJ.get_Item(index));
		}

		public GKCOCKOMGPI()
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

	private List<IBIHPOMIKPN> BMOEEDNGPMP;

	private List<JDJKFDGCPJN> AJGHEDGAPKJ;

	private uint DCMICNFIHPN;

	private Action<JDJKFDGCPJN> NIEJAMLCBKM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CPPLHFALBFJ;

	private GFButton IPIAEEMKMFK;

	private Text NLHPALCGMKM;

	private Text GBKGJEAAHND;

	private Image NHEDFFHFEIO;

	private Text JAOCPCNNNCN;

	private Text PFPGLPJAJFH;

	private RectTransform NHDAJCBJKOM;

	private RectTransform BGBNNFODLCG;

	private RectTransform FHMMJKLFBAI;

	private Image LAIJPGFCIMP;

	private RectTransform AAEOLLODDCL;

	private Text KOOOIKINJFO;

	private Text ODABCBNHLJK;

	public LECGFIGBCDB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BMOEEDNGPMP = new List<IBIHPOMIKPN>(2);
		BMOEEDNGPMP.Add(new IBIHPOMIKPN
		{
			IIHMKDNGOAA = NHDAJCBJKOM,
			IGFOELMFLOP = CPPLHFALBFJ,
			EPGNAMCNAKN = NLHPALCGMKM,
			DFNOLPEKFBA = GBKGJEAAHND,
			CLCJNNCAIDL = LAIJPGFCIMP,
			ABHEPDKFANH = FHMMJKLFBAI,
			JNAIELCIMNA = KOOOIKINJFO
		});
		BMOEEDNGPMP.Add(new IBIHPOMIKPN
		{
			IIHMKDNGOAA = BGBNNFODLCG,
			IGFOELMFLOP = IPIAEEMKMFK,
			EPGNAMCNAKN = JAOCPCNNNCN,
			DFNOLPEKFBA = PFPGLPJAJFH,
			CLCJNNCAIDL = NHEDFFHFEIO,
			ABHEPDKFANH = AAEOLLODDCL,
			JNAIELCIMNA = ODABCBNHLJK
		});
		BAPLPIKFMKH();
	}

	public void IGAFELFOOHO(uint ODKBAMLOAGJ)
	{
		DCMICNFIHPN = ODKBAMLOAGJ;
		IKBGEJPHFIH();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CPPLHFALBFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LeftPrice");
		IPIAEEMKMFK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RightPrice");
		NLHPALCGMKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftCostNum");
		GBKGJEAAHND = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftCostNumBefore");
		NHEDFFHFEIO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RightIcon");
		JAOCPCNNNCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RightCostNum");
		PFPGLPJAJFH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RightCostNumBefore");
		NHDAJCBJKOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftPrice");
		BGBNNFODLCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightPrice");
		FHMMJKLFBAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftIcon");
		LAIJPGFCIMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LeftIcon");
		AAEOLLODDCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightIcon");
		KOOOIKINJFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LeftInsufficientNum");
		ODABCBNHLJK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RightInsufficientNum");
	}

	private void BAPLPIKFMKH()
	{
		for (int i = 0; i < BMOEEDNGPMP.Count; i++)
		{
			GKCOCKOMGPI CS_0024_003C_003E8__locals8 = new GKCOCKOMGPI();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.index = i;
			MHCKECCEIAH.DCCGIKDBLPO(BMOEEDNGPMP.get_Item(i).IGFOELMFLOP).onClick = (GameObject _) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.IGAFELFOOHO(CS_0024_003C_003E8__locals8._003C_003E4__this.AJGHEDGAPKJ.get_Item(CS_0024_003C_003E8__locals8.index).ODKBAMLOAGJ);
				CS_0024_003C_003E8__locals8._003C_003E4__this.NIEJAMLCBKM?.Invoke(CS_0024_003C_003E8__locals8._003C_003E4__this.AJGHEDGAPKJ.get_Item(CS_0024_003C_003E8__locals8.index));
			};
		}
	}

	public void AAEGCLLPGBJ(Action<JDJKFDGCPJN> JJKNCOLEFOO)
	{
		NIEJAMLCBKM = JJKNCOLEFOO;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void GIJKHKOKNJF()
	{
		for (int i = 0; i < BMOEEDNGPMP.Count; i++)
		{
			MHCKECCEIAH.DCCGIKDBLPO(BMOEEDNGPMP.get_Item(i).IGFOELMFLOP).onClick = null;
		}
	}

	public void GNGHLFKHJDN(List<JDJKFDGCPJN> INHGPNGIDIA)
	{
		AJGHEDGAPKJ = INHGPNGIDIA;
		IKBGEJPHFIH();
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
	}

	private void IKBGEJPHFIH()
	{
		for (int i = 0; i < BMOEEDNGPMP.Count; i++)
		{
			if (i < AJGHEDGAPKJ.Count)
			{
				JDJKFDGCPJN jDJKFDGCPJN = AJGHEDGAPKJ.get_Item(i);
				BMOEEDNGPMP.get_Item(i).MKNALHLACAE(jDJKFDGCPJN);
				BMOEEDNGPMP.get_Item(i).IGFOELMFLOP.interactable = DCMICNFIHPN != jDJKFDGCPJN.ODKBAMLOAGJ;
			}
			else
			{
				BMOEEDNGPMP.get_Item(i).IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}
}
