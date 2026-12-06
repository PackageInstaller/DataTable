using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBACGOAAOEC
{
	public class NAABCGNJKBK
	{
		[CompilerGenerated]
		private sealed class NMJJEJBNNBE
		{
			public MHJIIPMGNOD.NJCKIIOFOJA data;

			public Action onclickReceive;

			public Action onClickDetail;

			internal void IONALCKIEOG(GameObject go)
			{
				if (data.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
				{
					onclickReceive?.Invoke();
				}
				else
				{
					onClickDetail?.Invoke();
				}
			}

			public NMJJEJBNNBE()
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

		public Transform OCJJGAOBAFC;

		private LuaBindingNew NFMHAIJJHAD;

		private Text ALECGJNLLNK;

		private Animator KNLOEPNJDIK;

		private GFButton FFMKONOGMHJ;

		private const int DMIEIDKPIDI = 0;

		private const int GCBKHMGBKCM = 1;

		private const int BLKMMDIIFPM = 2;

		public void PKBKGFGNFBL(MHJIIPMGNOD.NJCKIIOFOJA DMLAAAJAFLL, Action HECEFCONMEP, Action PLPOKBEGEGP)
		{
			NMJJEJBNNBE CS_0024_003C_003E8__locals8 = new NMJJEJBNNBE();
			CS_0024_003C_003E8__locals8.data = DMLAAAJAFLL;
			CS_0024_003C_003E8__locals8.onclickReceive = HECEFCONMEP;
			CS_0024_003C_003E8__locals8.onClickDetail = PLPOKBEGEGP;
			if (ALECGJNLLNK != null)
			{
				ALECGJNLLNK.text = CS_0024_003C_003E8__locals8.data.FFJNBOFAEKN.ToString();
			}
			int value = CS_0024_003C_003E8__locals8.data.DCNCKLOKFJM switch
			{
				PNJFNFMIEAA.NotComplete => 0, 
				PNJFNFMIEAA.CanReceive => 1, 
				PNJFNFMIEAA.Received => 2, 
				_ => 0, 
			};
			if (KNLOEPNJDIK != null)
			{
				KNLOEPNJDIK.SetInteger("Switch", value);
			}
			FFMKONOGMHJ.HNHNMLLJGOI((GameObject go) =>
			{
				if (CS_0024_003C_003E8__locals8.data.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
				{
					CS_0024_003C_003E8__locals8.onclickReceive?.Invoke();
				}
				else
				{
					CS_0024_003C_003E8__locals8.onClickDetail?.Invoke();
				}
			});
		}

		public NAABCGNJKBK(Transform IIHMKDNGOAA)
		{
			OCJJGAOBAFC = IIHMKDNGOAA;
			NFMHAIJJHAD = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			if (NFMHAIJJHAD != null)
			{
				FFMKONOGMHJ = NFMHAIJJHAD.GMBACJEEACH<GFButton>("mBtn_Root");
				ALECGJNLLNK = NFMHAIJJHAD.GMBACJEEACH<Text>("mText_Num");
				KNLOEPNJDIK = NFMHAIJJHAD.GMBACJEEACH<Animator>("mAnimator_Root");
				KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
			}
		}

		public void JPCKHNBPIOO(float FCOCNDCGFAC)
		{
			if (OCJJGAOBAFC is RectTransform rectTransform)
			{
				float preferredHeight = LayoutUtility.GetPreferredHeight(rectTransform);
				float y = Mathf.Clamp01(FCOCNDCGFAC);
				rectTransform.anchorMin = new Vector2(0f, y);
				rectTransform.anchorMax = new Vector2(1f, y);
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.sizeDelta = new Vector2(0f, preferredHeight);
			}
		}

		public void AGHHMENBCAK(bool IDJOLHPECMD)
		{
			OCJJGAOBAFC.KJKHOEOBEPE(IDJOLHPECMD);
		}
	}

	[CompilerGenerated]
	private sealed class CBCPBCDNOBC
	{
		public int i;

		public LBACGOAAOEC _003C_003E4__this;

		internal bool LOHKMBMOMOA(MHJIIPMGNOD.OOLIBLJFHCB item)
		{
			return item.JIIPEPEMJPO == _003C_003E4__this.GJINJCEMGOD.get_Item(i).JIIPEPEMJPO;
		}

		public CBCPBCDNOBC()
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

	[CompilerGenerated]
	private sealed class LHJMCKMEIME
	{
		public MHJIIPMGNOD.OOLIBLJFHCB quest;

		public LHJMCKMEIME()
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

		internal bool ALIHHEMDAIH(MHJIIPMGNOD.OOLIBLJFHCB item)
		{
			return item.JIIPEPEMJPO == quest.JIIPEPEMJPO;
		}
	}

	[CompilerGenerated]
	private sealed class BFHLHPNILGO
	{
		public uint oldQuestId;

		public BFHLHPNILGO()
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

		internal bool MDOMFGJHOHE(MHJIIPMGNOD.OOLIBLJFHCB quest)
		{
			return quest.JIIPEPEMJPO == oldQuestId;
		}
	}

	[CompilerGenerated]
	private sealed class LEFCIJPKHPD
	{
		public LBACGOAAOEC _003C_003E4__this;

		public MHJIIPMGNOD.OOLIBLJFHCB quest;

		public FPMEMJGMAJF _003C_003E9__4;

		internal void PNHBMDOJKDJ(int errorCode)
		{
			_003C_003E4__this.NELAGANGELA = false;
			if (errorCode == -1000001)
			{
				MBMFMODFPOC();
			}
		}

		public LEFCIJPKHPD()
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

		internal void LLJBMJIAJHD(int errorCode)
		{
			_003C_003E4__this.NELAGANGELA = false;
			if (errorCode == -1000001)
			{
				_003C_003E4__this.OOBMAFNFHCM(GIJPNLNLBAH: false);
			}
		}

		internal void MBMFMODFPOC()
		{
			_003C_003E4__this.NELAGANGELA = true;
			Singleton<MHJIIPMGNOD>.Instance.LKAPLJEPIBA(quest.JIIPEPEMJPO, (int errorCode) =>
			{
				_003C_003E4__this.NELAGANGELA = false;
				if (errorCode == -1000001)
				{
					_003C_003E4__this.OOBMAFNFHCM(GIJPNLNLBAH: false);
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class CANGLMJDCGG
	{
		public uint costItemId;

		public int costItemNum;

		public LEFCIJPKHPD CS_0024_003C_003E8__locals1;

		public CANGLMJDCGG()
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

		internal void HNIDCHNHEGI()
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(costItemId, MDNIILLFDAD: false, 0L);
			if (num < costItemNum)
			{
				FJLFGEIBMJI CS_0024_003C_003E8__locals9 = new FJLFGEIBMJI();
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals2 = this;
				CS_0024_003C_003E8__locals9.diff = costItemNum - num;
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2030001), CS_0024_003C_003E8__locals9.diff), null, (object o1) =>
				{
					if ((double)BNGMAKOMKFF.DLLEKFKKMOH < CS_0024_003C_003E8__locals9.diff)
					{
						IJEJOMCEIAJ.OALOAIOFAPG(CS_0024_003C_003E8__locals9.diff - (double)BNGMAKOMKFF.DLLEKFKKMOH);
					}
					else
					{
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NELAGANGELA = true;
						Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)CS_0024_003C_003E8__locals9.diff, (int errorCode) =>
						{
							CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NELAGANGELA = false;
							if (errorCode == -1000001)
							{
								CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.MBMFMODFPOC();
							}
						});
					}
				}, (object o2) =>
				{
				});
			}
			else
			{
				CS_0024_003C_003E8__locals1.MBMFMODFPOC();
			}
		}
	}

	[CompilerGenerated]
	private sealed class FJLFGEIBMJI
	{
		public double diff;

		public CANGLMJDCGG CS_0024_003C_003E8__locals2;

		internal void HAFCCFPCBHD(object o1)
		{
			if ((double)BNGMAKOMKFF.DLLEKFKKMOH < diff)
			{
				IJEJOMCEIAJ.OALOAIOFAPG(diff - (double)BNGMAKOMKFF.DLLEKFKKMOH);
				return;
			}
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NELAGANGELA = true;
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)diff, (int errorCode) =>
			{
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NELAGANGELA = false;
				if (errorCode == -1000001)
				{
					CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.MBMFMODFPOC();
				}
			});
		}

		public FJLFGEIBMJI()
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

	private List<BIEMLFCIAGI> LOAGGDOCDCM = new List<BIEMLFCIAGI>();

	private List<MHJIIPMGNOD.OOLIBLJFHCB> GJINJCEMGOD = new List<MHJIIPMGNOD.OOLIBLJFHCB>();

	private List<NAABCGNJKBK> KJKCNFKLFIP = new List<NAABCGNJKBK>();

	private bool OEBNFGGDMKO;

	private bool AGJGNLMMCBP;

	private long FPBLBGLOECM;

	private bool NELAGANGELA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CEELPMIOIKL;

	private Image LMOJAIEHJMC;

	private Text ALECGJNLLNK;

	private SmoothMask MDGEMPAAABJ;

	private ScrollListChild ECLEIHIPCCI;

	private GFButton NMLEDDFACCG;

	private RectTransform HEPOHJFLPAH;

	private RectTransform GNMDEMAPHGN;

	private ScrollListChild FAALMOIFKAC;

	private Button FCAHHKIECIO;

	private UICountdown IEDAMBOBOGE;

	[CompilerGenerated]
	private void CMAALGFGPEK(GameObject PJIBLJBPEAO)
	{
		HMHBHJDHNFE();
	}

	[CompilerGenerated]
	private void LEIPJCBFOPO()
	{
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void OBLNOPMPKLO(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				OOBMAFNFHCM();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void NOEGDLCDPDI(MHJIIPMGNOD.OOLIBLJFHCB JBMFNALODFH)
	{
		LEFCIJPKHPD lEFCIJPKHPD = new LEFCIJPKHPD();
		lEFCIJPKHPD._003C_003E4__this = this;
		lEFCIJPKHPD.quest = JBMFNALODFH;
		if (lEFCIJPKHPD.quest.DCNCKLOKFJM != PNJFNFMIEAA.NotComplete)
		{
			return;
		}
		CANGLMJDCGG CS_0024_003C_003E8__locals20 = new CANGLMJDCGG();
		CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = lEFCIJPKHPD;
		if (CPCHHGOFGPK.NADKMOPHAHO() || NELAGANGELA)
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		CS_0024_003C_003E8__locals20.costItemId = 1u;
		CS_0024_003C_003E8__locals20.costItemNum = 10;
		MapField<uint, uint> mapField = LKPKEOCIFAI.PBKDJDIEMAG.FIMLEIHOGLH;
		if (CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.quest.JJDBINEHHEK == 2)
		{
			mapField = LKPKEOCIFAI.PBKDJDIEMAG.IAKPAPHJFIA;
		}
		else if (CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.quest.JJDBINEHHEK == 3)
		{
			mapField = LKPKEOCIFAI.PBKDJDIEMAG.DECBJJBIDJN;
		}
		foreach (KeyValuePair<uint, uint> item2 in mapField)
		{
			CS_0024_003C_003E8__locals20.costItemId = item2.Key;
			CS_0024_003C_003E8__locals20.costItemNum = (int)item2.Value;
		}
		if (CPPNAIMLFBC())
		{
			IList<string> list = new List<string>();
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals20.costItemId);
			string item = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019054), CS_0024_003C_003E8__locals20.costItemNum, dataById.LOFOELMBDBM.EFBNCCHMFCE);
			list.Add(item);
			if (CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.quest.JJDBINEHHEK == 3)
			{
				list.Add(HOMJKCMHFCE.OEFJKLGKDEC(2007064));
			}
			IJNNIDGNELI lCHDHKPOFMB = new IJNNIDGNELI
			{
				BBINMNFNICE = list,
				DMMDHLCMGFG = () =>
				{
					int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CS_0024_003C_003E8__locals20.costItemId, MDNIILLFDAD: false, 0L);
					if (num < CS_0024_003C_003E8__locals20.costItemNum)
					{
						FJLFGEIBMJI CS_0024_003C_003E8__locals26 = new FJLFGEIBMJI();
						CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals20;
						CS_0024_003C_003E8__locals26.diff = CS_0024_003C_003E8__locals20.costItemNum - num;
						MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2030001), CS_0024_003C_003E8__locals26.diff), null, (object o1) =>
						{
							if ((double)BNGMAKOMKFF.DLLEKFKKMOH < CS_0024_003C_003E8__locals26.diff)
							{
								IJEJOMCEIAJ.OALOAIOFAPG(CS_0024_003C_003E8__locals26.diff - (double)BNGMAKOMKFF.DLLEKFKKMOH);
							}
							else
							{
								CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NELAGANGELA = true;
								Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(7u, (uint)CS_0024_003C_003E8__locals26.diff, (int errorCode) =>
								{
									CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.NELAGANGELA = false;
									if (errorCode == -1000001)
									{
										CS_0024_003C_003E8__locals26.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.MBMFMODFPOC();
									}
								});
							}
						}, (object o2) =>
						{
						});
					}
					else
					{
						CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.MBMFMODFPOC();
					}
				},
				FDGCNMPIDFK = EIKPCKDDJJE
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComRefreshHintDialog, lCHDHKPOFMB);
		}
		else
		{
			CS_0024_003C_003E8__locals20.HNIDCHNHEGI();
		}
	}

	private void MOFHKPLDJEI()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSeasonQuestRewardDialog);
	}

	private void DENANBPPPLJ()
	{
		List<MHJIIPMGNOD.OOLIBLJFHCB> list = Singleton<MHJIIPMGNOD>.Instance.HJEIFCACHHG();
		FCAHHKIECIO.KJKHOEOBEPE(list.Exists((MHJIIPMGNOD.OOLIBLJFHCB quest) => quest.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive));
	}

	[CompilerGenerated]
	private void GEIIFDOLMMA(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				OOBMAFNFHCM();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
		if (IDJOLHPECMD && !Singleton<MHJIIPMGNOD>.Instance.GJCPNPKHDFI)
		{
			NNIIEKJKBAJ();
		}
	}

	private bool CPPNAIMLFBC()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(BBBKLGLJFPA()) == 0;
	}

	private void HHHMKPMDAOH()
	{
		long num = Singleton<MHJIIPMGNOD>.Instance.HKDOGJLBAGM();
		if (FPBLBGLOECM != 0L && FPBLBGLOECM != num && !Singleton<MHJIIPMGNOD>.Instance.GJCPNPKHDFI)
		{
			NNIIEKJKBAJ();
		}
		FPBLBGLOECM = num;
		IEDAMBOBOGE.GMBABDPHHIL(num);
		IEDAMBOBOGE.LANABCFKEAD((bool NAPOICNDPCB) =>
		{
			NNIIEKJKBAJ();
		});
	}

	public LBACGOAAOEC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HPEDFOGKOID();
	}

	public void NNIIEKJKBAJ(bool KOIOGLNOFPH = false)
	{
		if (AGJGNLMMCBP || (OEBNFGGDMKO && !KOIOGLNOFPH) || !Singleton<OLOPEGPBALI>.Instance.AAGNOLEPHPC(OLOPEGPBALI.JIIHPOBAENM.Main))
		{
			return;
		}
		OEBNFGGDMKO = true;
		Singleton<MHJIIPMGNOD>.Instance.PAHAEPDGOPE((int JDDALMNFPKL) =>
		{
			OEBNFGGDMKO = false;
			if (JDDALMNFPKL == -1000001 && !AGJGNLMMCBP && IIOABMACGMK != null && IIOABMACGMK.gameObject.activeInHierarchy)
			{
				OOBMAFNFHCM();
			}
		});
		Singleton<FOPPEEBGHKL>.Instance.BJIDIKFBHHG();
	}

	private void HFGAMJGFJBE(List<MHJIIPMGNOD.NJCKIIOFOJA> MJBEIBBKNIN, uint AOEDIDMCNPI, uint PPNNCGDECBD)
	{
		for (int i = MJBEIBBKNIN.Count; i < KJKCNFKLFIP.Count; i++)
		{
			KJKCNFKLFIP.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < MJBEIBBKNIN.Count; j++)
		{
			NAABCGNJKBK nAABCGNJKBK;
			if (j < KJKCNFKLFIP.Count)
			{
				nAABCGNJKBK = KJKCNFKLFIP.get_Item(j);
			}
			else
			{
				nAABCGNJKBK = new NAABCGNJKBK(ECLEIHIPCCI.GHHMGPGKEBD());
				KJKCNFKLFIP.Add(nAABCGNJKBK);
			}
			nAABCGNJKBK.AGHHMENBCAK(IDJOLHPECMD: true);
			nAABCGNJKBK.JPCKHNBPIOO(Mathf.InverseLerp(AOEDIDMCNPI, PPNNCGDECBD, MJBEIBBKNIN.get_Item(j).FFJNBOFAEKN));
			nAABCGNJKBK.PKBKGFGNFBL(MJBEIBBKNIN.get_Item(j), HMHBHJDHNFE, MOFHKPLDJEI);
		}
	}

	public void GPCKJLMLJMF(RectTransform ODKMBEEDKME)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private string MBOKFAKLNCK()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	private void BDNPLLDNCED(bool GIJPNLNLBAH)
	{
		List<MHJIIPMGNOD.OOLIBLJFHCB> list = Singleton<MHJIIPMGNOD>.Instance.HJEIFCACHHG();
		if (GJINJCEMGOD.Count == 0)
		{
			GJINJCEMGOD.AddRange(list);
		}
		else
		{
			MOLEEEMFGCO(list);
		}
		if (GIJPNLNLBAH)
		{
			List<MHJIIPMGNOD.OOLIBLJFHCB> collection = (from quest in GJINJCEMGOD
				orderby (quest.DCNCKLOKFJM != PNJFNFMIEAA.CanReceive) ? ((quest.DCNCKLOKFJM == PNJFNFMIEAA.NotComplete) ? 1 : 2) : 0, quest.JJDBINEHHEK descending
				select quest).ToList();
			GJINJCEMGOD.Clear();
			GJINJCEMGOD.AddRange(collection);
		}
		for (int num = GJINJCEMGOD.Count; num < LOAGGDOCDCM.Count; num++)
		{
			LOAGGDOCDCM.get_Item(num).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num2 = 0; num2 < GJINJCEMGOD.Count; num2++)
		{
			BIEMLFCIAGI bIEMLFCIAGI;
			if (num2 < LOAGGDOCDCM.Count)
			{
				bIEMLFCIAGI = LOAGGDOCDCM.get_Item(num2);
			}
			else
			{
				bIEMLFCIAGI = new BIEMLFCIAGI(FAALMOIFKAC.GHHMGPGKEBD());
				LOAGGDOCDCM.Add(bIEMLFCIAGI);
			}
			bIEMLFCIAGI.PKBKGFGNFBL(GJINJCEMGOD.get_Item(num2), HJJKCCOILLL, NOEGDLCDPDI);
			bIEMLFCIAGI.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	[CompilerGenerated]
	private void KKAPAPLOHOP(bool NAPOICNDPCB)
	{
		NNIIEKJKBAJ();
	}

	[CompilerGenerated]
	private void NCBHFGHOPHC()
	{
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void CHCKBAJECHM(GameObject PJIBLJBPEAO)
	{
		MOFHKPLDJEI();
	}

	private void IICDMMIPMPG()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		List<uint> list = new List<uint>();
		foreach (MHJIIPMGNOD.OOLIBLJFHCB item in Singleton<MHJIIPMGNOD>.Instance.HJEIFCACHHG())
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
			{
				list.Add(item.JIIPEPEMJPO);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		Singleton<FOPPEEBGHKL>.Instance.JBCGHECNOJH(list, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					OOBMAFNFHCM();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	[CompilerGenerated]
	private void KCCECLDKGHI(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				OOBMAFNFHCM();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	[CompilerGenerated]
	private void HFBCNHJIGFP(GameObject PJIBLJBPEAO)
	{
		IICDMMIPMPG();
	}

	[CompilerGenerated]
	private void NCMNDKLOOKH(int JDDALMNFPKL)
	{
		OEBNFGGDMKO = false;
		if (JDDALMNFPKL == -1000001 && !AGJGNLMMCBP && IIOABMACGMK != null && IIOABMACGMK.gameObject.activeInHierarchy)
		{
			OOBMAFNFHCM();
		}
	}

	private void HMHBHJDHNFE()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<MHJIIPMGNOD>.Instance.OPCDIIKCBLI((int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					OOBMAFNFHCM();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void LMKJCHIMMMF()
	{
		uint num = Singleton<MHJIIPMGNOD>.Instance.GDDOJNIIHEH();
		List<MHJIIPMGNOD.NJCKIIOFOJA> list = Singleton<MHJIIPMGNOD>.Instance.OFMMEOABMPN();
		uint num2 = ((list.Count > 0) ? list.get_Item(0).FFJNBOFAEKN : 0u);
		uint num3 = ((list.Count > 0) ? list.get_Item(list.Count - 1).FFJNBOFAEKN : 0u);
		HFGAMJGFJBE(list, num2, num3);
		MHJIIPMGNOD.NJCKIIOFOJA nJCKIIOFOJA = null;
		foreach (MHJIIPMGNOD.NJCKIIOFOJA item in list)
		{
			if (item.DCNCKLOKFJM == PNJFNFMIEAA.NotComplete)
			{
				nJCKIIOFOJA = item;
				break;
			}
		}
		MDGEMPAAABJ.FillAmount = Mathf.InverseLerp(num2, num3, num);
		uint num4 = nJCKIIOFOJA?.FFJNBOFAEKN ?? num3;
		ALECGJNLLNK.text = $"<color=#fe6637>{num}</color>/{num4}";
		bool jLDANEKNAAH = Singleton<MHJIIPMGNOD>.Instance.OJBOENGFADN(out var _);
		HEPOHJFLPAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		GNMDEMAPHGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		NMLEDDFACCG.KJKHOEOBEPE(jLDANEKNAAH);
	}

	[CompilerGenerated]
	private void GGPLCJDHCHE()
	{
		OOBMAFNFHCM();
	}

	private void HPEDFOGKOID()
	{
		CEELPMIOIKL.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			MOFHKPLDJEI();
		});
		NMLEDDFACCG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			HMHBHJDHNFE();
		});
		FCAHHKIECIO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			IICDMMIPMPG();
		});
	}

	public void MBENJHCLPDG(uint ICLIEMBNOEI, MHJIIPMGNOD.OOLIBLJFHCB MEIJIEBGNFE)
	{
		BFHLHPNILGO CS_0024_003C_003E8__locals2 = new BFHLHPNILGO();
		CS_0024_003C_003E8__locals2.oldQuestId = ICLIEMBNOEI;
		if (MEIJIEBGNFE != null)
		{
			int num = GJINJCEMGOD.FindIndex((MHJIIPMGNOD.OOLIBLJFHCB quest) => quest.JIIPEPEMJPO == CS_0024_003C_003E8__locals2.oldQuestId);
			if (num >= 0)
			{
				GJINJCEMGOD.set_Item(num, MEIJIEBGNFE);
			}
		}
	}

	private void MOLEEEMFGCO(List<MHJIIPMGNOD.OOLIBLJFHCB> KLCBNCGKNPH)
	{
		CBCPBCDNOBC CS_0024_003C_003E8__locals12 = new CBCPBCDNOBC();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.i = GJINJCEMGOD.Count - 1;
		while (CS_0024_003C_003E8__locals12.i >= 0)
		{
			MHJIIPMGNOD.OOLIBLJFHCB oOLIBLJFHCB = KLCBNCGKNPH.Find((MHJIIPMGNOD.OOLIBLJFHCB item) => item.JIIPEPEMJPO == CS_0024_003C_003E8__locals12._003C_003E4__this.GJINJCEMGOD.get_Item(CS_0024_003C_003E8__locals12.i).JIIPEPEMJPO);
			if (oOLIBLJFHCB == null)
			{
				GJINJCEMGOD.RemoveAt(CS_0024_003C_003E8__locals12.i);
			}
			else
			{
				oOLIBLJFHCB.OJBDOJMCDLO |= GJINJCEMGOD.get_Item(CS_0024_003C_003E8__locals12.i).OJBDOJMCDLO;
				GJINJCEMGOD.set_Item(CS_0024_003C_003E8__locals12.i, oOLIBLJFHCB);
			}
			CS_0024_003C_003E8__locals12.i--;
		}
		using List<MHJIIPMGNOD.OOLIBLJFHCB>.Enumerator enumerator = KLCBNCGKNPH.GetEnumerator();
		while (enumerator.MoveNext())
		{
			LHJMCKMEIME CS_0024_003C_003E8__locals13 = new LHJMCKMEIME();
			CS_0024_003C_003E8__locals13.quest = enumerator.Current;
			if (!GJINJCEMGOD.Exists((MHJIIPMGNOD.OOLIBLJFHCB item) => item.JIIPEPEMJPO == CS_0024_003C_003E8__locals13.quest.JIIPEPEMJPO))
			{
				GJINJCEMGOD.Add(CS_0024_003C_003E8__locals13.quest);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CEELPMIOIKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RewardIcon");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MDGEMPAAABJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ProgressBar");
		ECLEIHIPCCI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Layout");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnReceive");
		HEPOHJFLPAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotReceive");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FCAHHKIECIO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAllReceive");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
	}

	private void HJJKCCOILLL(MHJIIPMGNOD.OOLIBLJFHCB JBMFNALODFH)
	{
		if (JBMFNALODFH.DCNCKLOKFJM != PNJFNFMIEAA.CanReceive || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<FOPPEEBGHKL>.Instance.LMLCEHKLHEL(JBMFNALODFH.JIIPEPEMJPO, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					OOBMAFNFHCM();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void EIKPCKDDJJE()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(BBBKLGLJFPA(), 1);
	}

	public void MHEEICBDOEE()
	{
		AGJGNLMMCBP = true;
		IEDAMBOBOGE.OEFAIECECGB();
		foreach (BIEMLFCIAGI item in LOAGGDOCDCM)
		{
			item.MHEEICBDOEE();
		}
		LOAGGDOCDCM.Clear();
		GJINJCEMGOD.Clear();
		KJKCNFKLFIP.Clear();
	}

	private string BBBKLGLJFPA()
	{
		return "ESWeeklyQuest_Refresh_" + MBOKFAKLNCK();
	}

	public void OOBMAFNFHCM(bool GIJPNLNLBAH = true)
	{
		if (!AGJGNLMMCBP && !(IIOABMACGMK == null))
		{
			HHHMKPMDAOH();
			LMKJCHIMMMF();
			BDNPLLDNCED(GIJPNLNLBAH);
			DENANBPPPLJ();
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESSeasonQuestRedRoot/ESSeasonQuestWeeklyTab");
		}
	}
}
