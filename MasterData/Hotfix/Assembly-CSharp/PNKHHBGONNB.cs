using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PNKHHBGONNB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class COOOCAPCDFL
	{
		public ESEndgameProtocolSelectionData selection;

		internal bool ABCAIGHAOCJ(MKGFCAGOKMA option)
		{
			return option.GIJACPNFDLI == selection.EffectId;
		}

		public COOOCAPCDFL()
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
	private sealed class GPNOJCKCMHC
	{
		public uint protocolId;

		public GPNOJCKCMHC()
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

		internal bool LLCENNOLPAC(NLMBNNKCAJH protocol)
		{
			return protocol.IMEGLDFKOOA == protocolId;
		}
	}

	private readonly List<NLMBNNKCAJH> MPKDNPIBIJO = new List<NLMBNNKCAJH>();

	private readonly List<HOOOPLKAEEA> ONHDECJHCPF = new List<HOOOPLKAEEA>();

	private readonly Dictionary<uint, uint> PJMFCLHAJLB = new Dictionary<uint, uint>();

	private readonly PHOLGLFPJLJ NKMFKDOKDIB;

	private RectTransform HDMEBIDCICF;

	private uint? DBEDMFJPCIN;

	private bool COINDHDCLDA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button GFKJCDIECBK;

	private GFButton HILCJOFGADC;

	private GFButton NAOJIKOGCMD;

	private GFButton CDCKIKHFBAJ;

	private GFButton LPNAKJEFIHA;

	private GFButton OFCPMPMGPIP;

	private Button HHMDHDMIDAE;

	private Button KFAEDOGGEPL;

	private ScrollListChild GKNIOJLJLJL;

	private ScrollListChild LOHCOKELDOO;

	private UICountdown AAJPKKIHOFP;

	private Text NDPBHLDMBKM;

	private Image EGLBICAGOIF;

	private Text GCBHJNEJPBP;

	private Text AEAEMNGPIFA;

	private Image AIAAIEDJJII;

	private Animator KNLOEPNJDIK;

	protected override void FALCDMCOLAO()
	{
		AAJPKKIHOFP?.OEFAIECECGB();
		DDKJCPIOLLE();
		LOHCOKELDOO?.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		MLNMFCMDKMC();
		KBGGBFKIKIG();
		IKMCNDGGHBN();
		FKBDANAGJNN();
	}

	private void DDKJCPIOLLE()
	{
		foreach (HOOOPLKAEEA item in ONHDECJHCPF)
		{
			item.MHEEICBDOEE();
		}
		ONHDECJHCPF.Clear();
		GKNIOJLJLJL?.PNIJEOPHBEE();
	}

	private void IKMCNDGGHBN()
	{
		if (AEAEMNGPIFA != null)
		{
			string text = MHJIIPMGNOD.PIDGDOOLADI(Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC)?.LOFOELMBDBM?.EFBNCCHMFCE ?? string.Empty;
			AEAEMNGPIFA.text = text + "  " + MHJIIPMGNOD.LEOLMKJOLIN(Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC);
		}
		if (AIAAIEDJJII == null)
		{
			return;
		}
		GMPCEBHIIIA gMPCEBHIIIA = ((NKMFKDOKDIB == null) ? null : Singleton<MHJIIPMGNOD>.Instance.EKDPDIHDOJH(NKMFKDOKDIB.GICFPAGICGE));
		BBEOHKGEHIK bBEOHKGEHIK = ((gMPCEBHIIIA == null) ? null : LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(gMPCEBHIIIA.HJAJDIOHKIK));
		AIAAIEDJJII.KJKHOEOBEPE(bBEOHKGEHIK != null);
		if (bBEOHKGEHIK != null && !string.IsNullOrEmpty(bBEOHKGEHIK.HJANMMINPGN))
		{
			Sprite sprite = APCFNMEIDEM.EBHDBNMGPPG(bBEOHKGEHIK.HJANMMINPGN);
			if (sprite != null)
			{
				AIAAIEDJJII.sprite = sprite;
			}
		}
	}

	public PNKHHBGONNB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NKMFKDOKDIB = BLBAOLKJKLI.CEGOMBCLFEM as PHOLGLFPJLJ;
	}

	[CompilerGenerated]
	private Dictionary<uint, uint> HBDDADLBPNJ()
	{
		return new Dictionary<uint, uint>(PJMFCLHAJLB);
	}

	private void DOGIMGPAMGA(GameObject PJIBLJBPEAO)
	{
		if (NKMFKDOKDIB != null)
		{
			COINDHDCLDA = true;
			if (Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMapSelTaskDialog, new LAMFLJIHGDC(NKMFKDOKDIB, FNIBMMBAGDP: true, (MKGFCAGOKMA GMIPMGAEFIL) =>
			{
				FFDEKLLDJMF(GMIPMGAEFIL, CAHNGHENMPE: false);
			}, () => new Dictionary<uint, uint>(PJMFCLHAJLB))) == null)
			{
				COINDHDCLDA = false;
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		NAOJIKOGCMD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Target");
		CDCKIKHFBAJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LvReward");
		LPNAKJEFIHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Overview");
		OFCPMPMGPIP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSel");
		HHMDHDMIDAE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Storage");
		KFAEDOGGEPL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Task");
		GKNIOJLJLJL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ProtocolList");
		LOHCOKELDOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_HeadList");
		AAJPKKIHOFP = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountDown_ProtocolUnlockTime");
		NDPBHLDMBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProtocolScore");
		EGLBICAGOIF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RatingIcon");
		GCBHJNEJPBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RatingName");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		AIAAIEDJJII = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weather");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private List<uint> LMJINCEEGEP()
	{
		List<uint> list = new List<uint>();
		foreach (NLMBNNKCAJH item in MPKDNPIBIJO)
		{
			if (PJMFCLHAJLB.TryGetValue(item.IMEGLDFKOOA, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	private void KIKGMCFNCCN(bool CAHNGHENMPE = true)
	{
		foreach (HOOOPLKAEEA item in ONHDECJHCPF)
		{
			item.OCNBCIADBHH(PJMFCLHAJLB);
		}
		List<uint> hMCKGIABEOB = LMJINCEEGEP();
		uint kPFLPOFNGKO = Singleton<MHJIIPMGNOD>.Instance.OAPODAMGPEK(hMCKGIABEOB);
		NDPBHLDMBKM.text = kPFLPOFNGKO.ToString();
		MPHIDDEJKGE mPHIDDEJKGE = Singleton<MHJIIPMGNOD>.Instance.BIFEJCGDEGK(kPFLPOFNGKO);
		GCBHJNEJPBP.text = mPHIDDEJKGE?.DDBGCAIMJOJ ?? string.Empty;
		EGLBICAGOIF.sprite = null;
		if (mPHIDDEJKGE != null && !string.IsNullOrEmpty(mPHIDDEJKGE.GPCAEFFCAME))
		{
			Sprite sprite = APCFNMEIDEM.CJNGONEAOEM("End", mPHIDDEJKGE.GPCAEFFCAME);
			if (sprite != null)
			{
				EGLBICAGOIF.sprite = sprite;
			}
		}
		if (CAHNGHENMPE && !COINDHDCLDA)
		{
			uint num = mPHIDDEJKGE?.DDNHJMHGBNL ?? 0;
			if (DBEDMFJPCIN.HasValue && DBEDMFJPCIN.Value != num)
			{
				KNLOEPNJDIK.SetTrigger("Switch");
			}
			DBEDMFJPCIN = num;
		}
	}

	private void OLIJPEFJIIG()
	{
		if (NKMFKDOKDIB == null)
		{
			return;
		}
		List<ESEndgameProtocolSelectionData> list = new List<ESEndgameProtocolSelectionData>();
		foreach (NLMBNNKCAJH item in MPKDNPIBIJO)
		{
			if (PJMFCLHAJLB.TryGetValue(item.IMEGLDFKOOA, out var value))
			{
				list.Add(new ESEndgameProtocolSelectionData
				{
					ProtocolId = item.IMEGLDFKOOA,
					EffectId = value
				});
			}
		}
		Singleton<MHJIIPMGNOD>.Instance.FPBGBBLLDMO(NKMFKDOKDIB.NEHAAJCANMG, NKMFKDOKDIB.PLICOCCGIGE, list);
	}

	private void FFDEKLLDJMF(MKGFCAGOKMA GMIPMGAEFIL, bool CAHNGHENMPE)
	{
		if (GMIPMGAEFIL == null)
		{
			return;
		}
		if (PJMFCLHAJLB.TryGetValue(GMIPMGAEFIL.IMEGLDFKOOA, out var value) && value == GMIPMGAEFIL.GIJACPNFDLI)
		{
			PJMFCLHAJLB.Remove(GMIPMGAEFIL.IMEGLDFKOOA);
		}
		else
		{
			NLMBNNKCAJH nLMBNNKCAJH = EIGEOGABFCG(GMIPMGAEFIL.IMEGLDFKOOA);
			if (nLMBNNKCAJH == null)
			{
				return;
			}
			string text = null;
			if (nLMBNNKCAJH.HKAONPKOOLC != 0)
			{
				foreach (NLMBNNKCAJH item in MPKDNPIBIJO)
				{
					if (item.IMEGLDFKOOA != nLMBNNKCAJH.IMEGLDFKOOA && item.HKAONPKOOLC == nLMBNNKCAJH.HKAONPKOOLC && PJMFCLHAJLB.Remove(item.IMEGLDFKOOA) && text == null)
					{
						text = item.MOLMKCBPIAH;
					}
				}
			}
			PJMFCLHAJLB.set_Item(GMIPMGAEFIL.IMEGLDFKOOA, GMIPMGAEFIL.GIJACPNFDLI);
			if (text != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2025018, text, text));
			}
		}
		OLIJPEFJIIG();
		KIKGMCFNCCN(CAHNGHENMPE);
	}

	private NLMBNNKCAJH EIGEOGABFCG(uint BABCFHJNDPB)
	{
		GPNOJCKCMHC CS_0024_003C_003E8__locals2 = new GPNOJCKCMHC();
		CS_0024_003C_003E8__locals2.protocolId = BABCFHJNDPB;
		return MPKDNPIBIJO.Find((NLMBNNKCAJH protocol) => protocol.IMEGLDFKOOA == CS_0024_003C_003E8__locals2.protocolId);
	}

	private void FKBDANAGJNN()
	{
		if (HDMEBIDCICF == null && KFAEDOGGEPL != null)
		{
			Transform transform = KFAEDOGGEPL.transform.Find("Root/Trans_RedPoint");
			if (transform == null)
			{
				transform = KFAEDOGGEPL.transform.Find("Trans_RedPoint");
			}
			HDMEBIDCICF = transform as RectTransform;
		}
		HDMEBIDCICF.KJKHOEOBEPE(NKMFKDOKDIB != null && Singleton<MHJIIPMGNOD>.Instance.GOMGLAECLGF(NKMFKDOKDIB.OPDLOFANENP));
	}

	private void JMNMINPMCAD(GameObject PJIBLJBPEAO)
	{
		if (NKMFKDOKDIB != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMapSelProtocolOverviewDialog, new MBHFHFKPLFE
			{
				BHHGAOODPKH = NKMFKDOKDIB,
				FLIDBOPDCLF = LMJINCEEGEP()
			});
		}
	}

	private void NABFBPHDIDG(GameObject PJIBLJBPEAO)
	{
		PJMFCLHAJLB.Clear();
		OLIJPEFJIIG();
		KIKGMCFNCCN();
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(2025027));
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		OLIJPEFJIIG();
		if (NKMFKDOKDIB != null)
		{
			LGCMJAFPENO lGCMJAFPENO = Singleton<MHJIIPMGNOD>.Instance.JNFHFKHBFNE(NKMFKDOKDIB.NEHAAJCANMG);
			if (!Singleton<MHJIIPMGNOD>.Instance.NEJBDBNDGDJ() && lGCMJAFPENO != null && lGCMJAFPENO.MNLCHFBMCBC.Count > 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMapSelActionStatementDialog, new OBGFFANMBEL.PGIAEOPNBLP
				{
					BMNDAIPEMIP = lGCMJAFPENO.MNLCHFBMCBC,
					ICEBJNJNENE = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() + 5,
					IAHHPJOPKEJ = LJDGHNADKCK
				});
			}
			else
			{
				LJDGHNADKCK();
			}
		}
	}

	[CompilerGenerated]
	private void MMCJBLCGBHP(MKGFCAGOKMA GMIPMGAEFIL)
	{
		FFDEKLLDJMF(GMIPMGAEFIL, CAHNGHENMPE: false);
	}

	private void LJDGHNADKCK()
	{
		if (NKMFKDOKDIB != null)
		{
			KCFANEKNEHK kCFANEKNEHK = Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO;
			if (kCFANEKNEHK?.NNLNCDFHMCM != null)
			{
				MLNLDKKCBGJ bLBAOLKJKLI = MLNLDKKCBGJ.KJBNPGBHPKG(NKMFKDOKDIB.GICFPAGICGE, kCFANEKNEHK.NNLNCDFHMCM, 0u, LMJINCEEGEP(), NKMFKDOKDIB.PLICOCCGIGE);
				DMAIBPDOCDD.MHLBKMBMMJI.IMLKELKHNCB(bLBAOLKJKLI, GJAIBGFACOO: true);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MLMKNPCIAIB(1146u, OGFEGNKKDCD);
		NLHEFBAELJH.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		GFKJCDIECBK.HNHNMLLJGOI(FACEKGCKGEN);
		HILCJOFGADC.HNHNMLLJGOI(NABFBPHDIDG);
		OFCPMPMGPIP.HNHNMLLJGOI(DMNHAMLEPJD);
		NAOJIKOGCMD.HNHNMLLJGOI(JFBLEINCGDP);
		CDCKIKHFBAJ.HNHNMLLJGOI(ALDOMOLCKHA);
		LPNAKJEFIHA.HNHNMLLJGOI(JMNMINPMCAD);
		HHMDHDMIDAE.HNHNMLLJGOI(BOEGDLBGHLI);
		KFAEDOGGEPL.HNHNMLLJGOI(DOGIMGPAMGA);
		LOHCOKELDOO.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLNMFCMDKMC();
		KBGGBFKIKIG();
		IKMCNDGGHBN();
		FKBDANAGJNN();
	}

	private bool NMDNMBNMFDE(uint AAEMADCIAOG)
	{
		foreach (NLMBNNKCAJH item in MPKDNPIBIJO)
		{
			if (item.HKAONPKOOLC == AAEMADCIAOG && PJMFCLHAJLB.ContainsKey(item.IMEGLDFKOOA))
			{
				return true;
			}
		}
		return false;
	}

	private void FFDEKLLDJMF(MKGFCAGOKMA GMIPMGAEFIL)
	{
		FFDEKLLDJMF(GMIPMGAEFIL, CAHNGHENMPE: true);
	}

	private void JFBLEINCGDP(GameObject PJIBLJBPEAO)
	{
		if (NKMFKDOKDIB != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMapSelTargetDialog, NKMFKDOKDIB);
		}
	}

	private void KBGGBFKIKIG()
	{
		LOHCOKELDOO?.PNIJEOPHBEE();
		if (LOHCOKELDOO == null || Singleton<LOFJLNJOJHC>.Instance == null)
		{
			return;
		}
		KCFANEKNEHK kCFANEKNEHK = Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO;
		if (kCFANEKNEHK == null || kCFANEKNEHK.NNLNCDFHMCM == null)
		{
			return;
		}
		foreach (uint item in kCFANEKNEHK.NNLNCDFHMCM)
		{
			if (item == 0)
			{
				continue;
			}
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			Transform transform = LOHCOKELDOO.DADLGCOOECC();
			if (!(transform == null))
			{
				Image image = transform.Find("GrpMask/Icon_Head")?.GetComponent<Image>();
				if (image != null)
				{
					image.sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Head", dataById.IHCHOJFOAAJ, dataById.OKKOOLHAJIJ);
				}
				Image image2 = transform.Find("GrpQuality/Img_QualityColor")?.GetComponent<Image>();
				if (image2 != null)
				{
					image2.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
				}
			}
		}
	}

	private void FLDHLDIPPEF(bool DMABCFMOFHP)
	{
		if (DMABCFMOFHP)
		{
			MLNMFCMDKMC();
		}
	}

	private void LOFBHPBLNOP()
	{
		PJMFCLHAJLB.Clear();
		if (NKMFKDOKDIB == null)
		{
			return;
		}
		using (List<ESEndgameProtocolSelectionData>.Enumerator enumerator = Singleton<MHJIIPMGNOD>.Instance.JCIMDIPECGO(NKMFKDOKDIB.NEHAAJCANMG, NKMFKDOKDIB.PLICOCCGIGE).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				COOOCAPCDFL CS_0024_003C_003E8__locals6 = new COOOCAPCDFL();
				CS_0024_003C_003E8__locals6.selection = enumerator.Current;
				NLMBNNKCAJH nLMBNNKCAJH = EIGEOGABFCG(CS_0024_003C_003E8__locals6.selection.ProtocolId);
				if (nLMBNNKCAJH != null && !PJMFCLHAJLB.ContainsKey(CS_0024_003C_003E8__locals6.selection.ProtocolId) && nLMBNNKCAJH.NNJELAHPNIH.Find((MKGFCAGOKMA option) => option.GIJACPNFDLI == CS_0024_003C_003E8__locals6.selection.EffectId) != null && (nLMBNNKCAJH.HKAONPKOOLC == 0 || !NMDNMBNMFDE(nLMBNNKCAJH.HKAONPKOOLC)))
				{
					PJMFCLHAJLB.Add(CS_0024_003C_003E8__locals6.selection.ProtocolId, CS_0024_003C_003E8__locals6.selection.EffectId);
				}
			}
		}
		OLIJPEFJIIG();
	}

	private void ALDOMOLCKHA(GameObject PJIBLJBPEAO)
	{
		if (NKMFKDOKDIB != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMapSelLvRewardDialog, new BOIFGJEPIPJ
			{
				BHHGAOODPKH = NKMFKDOKDIB,
				OOPCDMFNNIE = Singleton<MHJIIPMGNOD>.Instance.OAPODAMGPEK(LMJINCEEGEP())
			});
		}
	}

	private void OGFEGNKKDCD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (COINDHDCLDA && IHIJNGMLPPK.PGLIFEADPLM is HHGHACNEFLC)
		{
			COINDHDCLDA = false;
			KIKGMCFNCCN();
		}
	}

	protected override bool ADOODEMNNML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void DMNHAMLEPJD(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	[CompilerGenerated]
	private void NPAENCKBFOE(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BOEGDLBGHLI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESPlayerRepositoryPanel);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		MLNMFCMDKMC();
		KBGGBFKIKIG();
		IKMCNDGGHBN();
		FKBDANAGJNN();
	}

	private void MLNMFCMDKMC()
	{
		AAJPKKIHOFP?.OEFAIECECGB();
		DDKJCPIOLLE();
		MPKDNPIBIJO.Clear();
		long NPGNEPCLDJB = 0L;
		if (NKMFKDOKDIB != null)
		{
			MPKDNPIBIJO.AddRange(Singleton<MHJIIPMGNOD>.Instance.PEDEECDGIAE(NKMFKDOKDIB.APAOOIPBMEJ, out NPGNEPCLDJB));
		}
		LOFBHPBLNOP();
		for (int i = 0; i < MPKDNPIBIJO.Count; i++)
		{
			NLMBNNKCAJH nLMBNNKCAJH = MPKDNPIBIJO.get_Item(i);
			bool jOIOEPNLEOB = nLMBNNKCAJH.HKAONPKOOLC != 0 && (i == 0 || MPKDNPIBIJO.get_Item(i - 1).HKAONPKOOLC != nLMBNNKCAJH.HKAONPKOOLC);
			Transform transform = GKNIOJLJLJL.DADLGCOOECC();
			if (!(transform == null))
			{
				HOOOPLKAEEA hOOOPLKAEEA = new HOOOPLKAEEA(transform);
				hOOOPLKAEEA.PKBKGFGNFBL(nLMBNNKCAJH, jOIOEPNLEOB, FFDEKLLDJMF);
				hOOOPLKAEEA.AGHHMENBCAK(IDJOLHPECMD: true);
				ONHDECJHCPF.Add(hOOOPLKAEEA);
			}
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool flag = NPGNEPCLDJB > num;
		AAJPKKIHOFP.KJKHOEOBEPE(flag);
		if (flag)
		{
			AAJPKKIHOFP.ONOAKCNHNOI(2025021);
			AAJPKKIHOFP.LANABCFKEAD(FLDHLDIPPEF);
			AAJPKKIHOFP.GMBABDPHHIL(NPGNEPCLDJB);
		}
		KIKGMCFNCCN();
		FKBDANAGJNN();
	}
}
