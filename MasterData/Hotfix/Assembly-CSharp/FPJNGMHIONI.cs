using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPJNGMHIONI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CEMKPJGKPHI
	{
		public FPJNGMHIONI _003C_003E4__this;

		public uint nodeId;

		public BLADEMAPNJJ targetNode;

		internal void LGHLNBOKGMJ(int code)
		{
			if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueChapterPanel))
			{
				_003C_003E4__this.PEDPKPJBPCM(nodeId, targetNode);
			}
		}

		public CEMKPJGKPHI()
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
	private sealed class GCCJBJCHKCF
	{
		public FPJNGMHIONI _003C_003E4__this;

		public BLADEMAPNJJ targetNode;

		internal void BFBKOEOHHMM()
		{
			_003C_003E4__this.HBCJPJJGNEI(targetNode);
		}

		public GCCJBJCHKCF()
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
	private sealed class KJCNBICNCNJ
	{
		public FPJNGMHIONI _003C_003E4__this;

		public GGAJILOBEHF.MDBDIHECAFK uiBattleDetailDialogParam;

		public KJCNBICNCNJ()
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

		internal void CKCAAAGCKNI(int netRes)
		{
			if (netRes == -1000001 && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueChapterPanel))
			{
				_003C_003E4__this.FBJMDMCBAKJ(uiBattleDetailDialogParam);
			}
		}
	}

	[CompilerGenerated]
	private sealed class ABLNGGBAPME
	{
		public ScrollRect scrollRect;

		internal void NCJLEAKHGAF(float x)
		{
			scrollRect.horizontalNormalizedPosition = x;
		}

		public ABLNGGBAPME()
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

		internal float OPLMKGCMMGM()
		{
			return scrollRect.horizontalNormalizedPosition;
		}
	}

	private Text GDBPLBKAJGP;

	private Text IELDGJEIOAE;

	private Text DFLKALEEGHI;

	private Button FGIJOJMDLFA;

	private GFButton NPMIAKICFEF;

	private GFButton EKIPHJPGPOM;

	private GFButton MMOAIAOANNK;

	private GFButton EHEHFLOKMCG;

	private Button NLHEFBAELJH;

	private Button HKOJPDINBFE;

	private Button MENPFLNEIDJ;

	private RectTransform KDBNCJAEOGF;

	private RectTransform PKKIAENLBKL;

	private RectTransform CEEGGGGLKAD;

	private RectTransform CJBGLKACGDN;

	private ScrollListChild KOGADJBMJAE;

	private ScrollListChild JBMJAMHEENN;

	private ScrollListChild MJMDNIGECFA;

	private ScrollListChild LCAHIOAPOGG;

	private ScrollListChild JKPFIHAHOHG;

	private ScrollListChild JHKJAAEDKIE;

	private ScrollListChild BMPKIGKJFGJ;

	private ScrollListChild BMCJBOPAFMI;

	private ScrollListChild PEJFOCMIBKH;

	private ScrollListChild HNHNKMGCNLH;

	private Animator IIELBLPBLKC;

	private RectTransform FKNLEMMBBID;

	private Dictionary<uint, Text> PDJIEPFLLHO = new Dictionary<uint, Text>(2);

	private bool OFMKFGPJLHN;

	private bool APJCFCEJNGP;

	private uint NMKNLKCCMCB;

	private readonly List<GDLEJDHDABA> KBIBKOEHPIO = new List<GDLEJDHDABA>();

	private bool IOINKIPADBL;

	private static readonly int CAGPABMIOLH = Animator.StringToHash("Bool");

	private readonly Dictionary<(uint, uint), (Transform, Transform, bool)> NJPFGJBLNIP = new Dictionary<(uint, uint), (Transform, Transform, bool)>();

	private readonly Dictionary<uint, BLADEMAPNJJ> HAJHDBEFPCK = new Dictionary<uint, BLADEMAPNJJ>();

	private List<JJODOKDPOFN> FHKODDJFMPF = new List<JJODOKDPOFN>();

	private ELFHGMIKNKC EKPEPGLIMLF;

	private EHHFGOOMNOP MGAFMAJJDGO;

	private readonly Dictionary<(uint, uint), AMNCOLGCLID> CHGMEMAANFC = new Dictionary<(uint, uint), AMNCOLGCLID>();

	private BLADEMAPNJJ FKLHNNDEODL;

	private void KFEGICGBIBO()
	{
		FKLHNNDEODL?.GHFBIPNAGJM(LHAKAMMMCHM: true);
		FKLHNNDEODL = null;
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueMapNodeDetail))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueMapNodeDetail);
		}
		MGAFMAJJDGO = null;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		FKNLEMMBBID.gameObject.SetActive(value: true);
		GLEFANMFEIC();
		PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.CGIKNEKFDOH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ILENHMAEGDI>(AFKDMDMGOAJ.MsgScGetRougeMapInfo, NOJNGHIABMB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41102u, LMCNHGKIGAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41103u, BNNMALFKLGH);
		MMGHNLDDGKD();
		FJIEJJBFKGM();
		EKPEPGLIMLF?.OFCHJEBIIKP();
	}

	private void EADDIKJMCGD()
	{
		LCAHIOAPOGG.PNIJEOPHBEE();
		List<(uint, uint, uint, bool)> list = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GHAMKBHFLFO();
		for (int i = 0; i < 6; i++)
		{
			LuaBindingNew component = LCAHIOAPOGG.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
			Image image = component.GMBACJEEACH<Image>("Img_Icon");
			Text text = component.GMBACJEEACH<Text>("Text_Num");
			Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("Trans_Empty");
			Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("Trans_Normal");
			component.GMBACJEEACH<Transform>("Trans_Num");
			if (list.Count > i)
			{
				(uint, uint, uint, bool) tuple = list.get_Item(i);
				BAKDEEOMEOF dataById = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(tuple.Item1);
				if (dataById != null)
				{
					image.DMDCAAIMKDO(APCFNMEIDEM.LGJEJJEGPKH(dataById.DBCFOPGIJNN));
					bool item = tuple.Item4;
					ColorUtility.TryParseHtmlString("#A9A391", out var color);
					ColorUtility.TryParseHtmlString("#C5AB74", out var color2);
					image.color = (item ? color2 : color);
					text.text = $"{tuple.Item2}/{tuple.Item3}";
				}
				aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
				aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: true);
				aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	private void GMMMBJGGFOM()
	{
		foreach (KeyValuePair<uint, Text> item in PDJIEPFLLHO)
		{
			item.Value.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L).ToString();
		}
	}

	private void NOJNGHIABMB(ILENHMAEGDI DCAPJGFNDFA)
	{
		if (PDOHBMDKNGL)
		{
			if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() is GGAJILOBEHF cHKIGDCEAAL)
			{
				Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(cHKIGDCEAAL);
			}
			BOLMDKLOFOK();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		FKNLEMMBBID.gameObject.SetActive(value: true);
		GLEFANMFEIC();
		PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.CGIKNEKFDOH();
	}

	private void APPALMCAPJG()
	{
		foreach (KeyValuePair<uint, BLADEMAPNJJ> item in HAJHDBEFPCK)
		{
			foreach (uint item2 in LKPKEOCIFAI.NOPJJGEKEKO.GetDataById(item.Key).DDDLFFNACGN)
			{
				if (HAJHDBEFPCK.TryGetValue(item2, out var value) && CHGMEMAANFC.TryGetValue((item.Key, item2), out var value2))
				{
					bool flag = value.MDOEPDEILIN.EENNBBCACIC != OIPECGCKCCB.Lock && item.Value.MDOEPDEILIN.EENNBBCACIC != OIPECGCKCCB.Lock;
					value2.LBLLFFKDNPH(!flag);
				}
			}
		}
		foreach (KeyValuePair<uint, List<FCCPDPAEGNB>> item3 in PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.KLHEOOHKLPE)
		{
			foreach (FCCPDPAEGNB item4 in item3.Value)
			{
				if (HAJHDBEFPCK.TryGetValue(item4.EBGBJJIAFKH.IIAJBGHIJIK, out var value3))
				{
					value3.PKBKGFGNFBL(item4);
					value3.OOBMAFNFHCM();
				}
			}
		}
	}

	private void PBGGEOHGFIJ()
	{
		FOJOOBLJPJM fOJOOBLJPJM = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.IMAHLBHBNAM);
		if (fOJOOBLJPJM == null)
		{
			return;
		}
		if (fOJOOBLJPJM.CHBHOPHEGHL)
		{
			DPIALEGEHPC dPIALEGEHPC = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.MNLNFIAPEGM(fOJOOBLJPJM.BLDJLHNKEBF);
			if (dPIALEGEHPC == null || dPIALEGEHPC.DDDLFFNACGN.Count == 0)
			{
				return;
			}
			uint lCOENBNFJBE = dPIALEGEHPC.DDDLFFNACGN.First();
			fOJOOBLJPJM = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(lCOENBNFJBE);
		}
		if (HAJHDBEFPCK.TryGetValue(fOJOOBLJPJM.IIAJBGHIJIK, out var value))
		{
			HBCJPJJGNEI(value, 0.5f);
		}
	}

	private void HBCJPJJGNEI(BLADEMAPNJJ LEAEBNNIHJC, float HIEIONGJBHK = -1f)
	{
		ABLNGGBAPME CS_0024_003C_003E8__locals6 = new ABLNGGBAPME();
		CS_0024_003C_003E8__locals6.scrollRect = JBMJAMHEENN.GetComponentInParent<ScrollRect>();
		RectTransform component = LEAEBNNIHJC.MEEDMDMIPFM.GetComponent<RectTransform>();
		if (HIEIONGJBHK < 0f)
		{
			HIEIONGJBHK = (float)LKPKEOCIFAI.NFHGNKKDPII.GPDJILMHBLA;
		}
		float width = CS_0024_003C_003E8__locals6.scrollRect.content.rect.width;
		float width2 = CS_0024_003C_003E8__locals6.scrollRect.viewport.rect.width;
		float endValue = Mathf.Clamp(CS_0024_003C_003E8__locals6.scrollRect.content.InverseTransformPoint(component.position).x - width2 * HIEIONGJBHK, 0f, width - width2) / (width - width2);
		DOTween.To(() => CS_0024_003C_003E8__locals6.scrollRect.horizontalNormalizedPosition, (float x) =>
		{
			CS_0024_003C_003E8__locals6.scrollRect.horizontalNormalizedPosition = x;
		}, endValue, 0.2f).SetEase(Ease.InOutQuad);
	}

	private void CDNHILGMBND(BLADEMAPNJJ LEAEBNNIHJC)
	{
		CEMKPJGKPHI CS_0024_003C_003E8__locals11 = new CEMKPJGKPHI();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.targetNode = LEAEBNNIHJC;
		CS_0024_003C_003E8__locals11.nodeId = CS_0024_003C_003E8__locals11.targetNode.MDOEPDEILIN.EBGBJJIAFKH.IIAJBGHIJIK;
		if (CS_0024_003C_003E8__locals11.targetNode.MDOEPDEILIN.EBGBJJIAFKH.BLDJLHNKEBF == 0)
		{
			PBHNNFLPLEH.MBHDFOBCBHE(CS_0024_003C_003E8__locals11.nodeId, (int code) =>
			{
				if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueChapterPanel))
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.PEDPKPJBPCM(CS_0024_003C_003E8__locals11.nodeId, CS_0024_003C_003E8__locals11.targetNode);
				}
			});
		}
		else
		{
			PEDPKPJBPCM(CS_0024_003C_003E8__locals11.nodeId, CS_0024_003C_003E8__locals11.targetNode);
		}
	}

	private void KOEODCJFJFN()
	{
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueMapNodeDetail))
		{
			KFEGICGBIBO();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private async void KGOHEFGEGFL()
	{
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueLoadingDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
		NMKNLKCCMCB = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.DIPFOJBBAKF;
		Task task = Task.Delay(2000);
		await Task.WhenAll(task);
		try
		{
			AOKBIBEHOLI();
			OFMKFGPJLHN = false;
			BOLMDKLOFOK();
			DLCMLIFHFPD();
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueLoadingDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
	}

	public void NHMEKNMPEJK(Action OBCBPFPFOEO, EHHFGOOMNOP FHEJAGBOMGN, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM = null)
	{
		KJCNBICNCNJ CS_0024_003C_003E8__locals5 = new KJCNBICNCNJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (FHEJAGBOMGN == null)
		{
			KFEGICGBIBO();
			return;
		}
		CS_0024_003C_003E8__locals5.uiBattleDetailDialogParam = new GGAJILOBEHF.MDBDIHECAFK
		{
			ICDIKACCIFE = FHEJAGBOMGN,
			OBCBPFPFOEO = OBCBPFPFOEO,
			GABHIJJKEOE = KFEGICGBIBO,
			MLMFBAEMDBM = MLMFBAEMDBM
		};
		if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.IMAHLBHBNAM == FHEJAGBOMGN.GOPPCOKMIDN())
		{
			FBJMDMCBAKJ(CS_0024_003C_003E8__locals5.uiBattleDetailDialogParam);
			return;
		}
		PBHNNFLPLEH.MBHDFOBCBHE(FHEJAGBOMGN.GOPPCOKMIDN(), (int netRes) =>
		{
			if (netRes == -1000001 && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueChapterPanel))
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.FBJMDMCBAKJ(CS_0024_003C_003E8__locals5.uiBattleDetailDialogParam);
			}
		}, this);
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDBPLBKAJGP = componentInChildren.GMBACJEEACH<Text>("mText_ChapterName");
		IELDGJEIOAE = componentInChildren.GMBACJEEACH<Text>("mText_ChipNum");
		DFLKALEEGHI = componentInChildren.GMBACJEEACH<Text>("mText_GunNum");
		FGIJOJMDLFA = componentInChildren.GMBACJEEACH<Button>("mBtn_RankClose");
		NPMIAKICFEF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Chip");
		EKIPHJPGPOM = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Suit");
		MMOAIAOANNK = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Archives");
		EHEHFLOKMCG = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Rank");
		NLHEFBAELJH = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnBack");
		KDBNCJAEOGF = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPointChip");
		PKKIAENLBKL = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPointSuit");
		CEEGGGGLKAD = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPointArchives");
		CJBGLKACGDN = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPointRank");
		KOGADJBMJAE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_RogueCoin");
		JBMJAMHEENN = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListMapNode");
		MJMDNIGECFA = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GunItem");
		LCAHIOAPOGG = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_SuitItemRoot");
		JKPFIHAHOHG = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_MapInfoDetail");
		JHKJAAEDKIE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_OptionNodes");
		BMPKIGKJFGJ = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Store");
		BMCJBOPAFMI = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_SelectChip");
		PEJFOCMIBKH = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GainGun");
		HNHNKMGCNLH = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Stage");
		MENPFLNEIDJ = componentInChildren.GMBACJEEACH<Button>("mBtn_CloseMapNodeDetail");
		IIELBLPBLKC = componentInChildren.GMBACJEEACH<Animator>("mAni_Root");
		FKNLEMMBBID = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Top");
	}

	private void PEDPKPJBPCM(uint LCOENBNFJBE, BLADEMAPNJJ LEAEBNNIHJC)
	{
		GCCJBJCHKCF CS_0024_003C_003E8__locals5 = new GCCJBJCHKCF();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.targetNode = LEAEBNNIHJC;
		EHHFGOOMNOP eHHFGOOMNOP = null;
		switch (CS_0024_003C_003E8__locals5.targetNode.IHAAMANEKNM)
		{
		case FONLMAPHPMB.NormalBattle:
		case FONLMAPHPMB.HardBattle:
		case FONLMAPHPMB.BossBattle:
		case FONLMAPHPMB.FinalBattle:
		case FONLMAPHPMB.SpBattle:
			eHHFGOOMNOP = new DNCCEBHLNDE();
			break;
		case FONLMAPHPMB.Selection:
			eHHFGOOMNOP = new FHJLHJOKDAF();
			break;
		case FONLMAPHPMB.Shop:
			eHHFGOOMNOP = new PDJHFGHMMAG();
			break;
		case FONLMAPHPMB.Gun:
			eHHFGOOMNOP = new EMODNEMIKLG();
			break;
		case FONLMAPHPMB.Supply:
			eHHFGOOMNOP = new GIGAECNALGP();
			break;
		}
		eHHFGOOMNOP?.PKBKGFGNFBL(LCOENBNFJBE, NLEIMLACCMP);
		NHMEKNMPEJK(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.HBCJPJJGNEI(CS_0024_003C_003E8__locals5.targetNode);
		}, eHHFGOOMNOP, NLEIMLACCMP);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILENHMAEGDI>(AFKDMDMGOAJ.MsgScGetRougeMapInfo, NOJNGHIABMB);
		Singleton<MessageSystemEx>.Instance.AddListener(41102u, LMCNHGKIGAO);
		Singleton<MessageSystemEx>.Instance.AddListener(41103u, BNNMALFKLGH);
		HBACGGGLJHI();
		AOKBIBEHOLI();
		IOHJDLGNBJI();
		NMKNLKCCMCB = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.DIPFOJBBAKF;
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, KOEODCJFJFN);
	}

	private void NLEIMLACCMP(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF PKOOLHKPPFB)
	{
		try
		{
			RectTransform component = PKOOLHKPPFB.MLLNNPOCEDM.GetComponent<RectTransform>();
			Vector2 offsetMax = component.offsetMax;
			Vector2 offsetMin = component.offsetMin;
			switch ((LODPNJFOIBN)PKOOLHKPPFB.LLODOHKONNJ.NHKPCEKHMKG)
			{
			case LODPNJFOIBN.UIRogueMapNodeDetail:
				PKOOLHKPPFB.MLLNNPOCEDM.transform.SetParent(JKPFIHAHOHG.transform);
				break;
			case LODPNJFOIBN.UIRogueOptionNodesDialog:
				FKNLEMMBBID.gameObject.SetActive(value: false);
				PKOOLHKPPFB.MLLNNPOCEDM.transform.SetParent(JHKJAAEDKIE.transform);
				break;
			case LODPNJFOIBN.UIRogueStoreDialog:
				FKNLEMMBBID.gameObject.SetActive(value: false);
				PKOOLHKPPFB.MLLNNPOCEDM.transform.SetParent(BMPKIGKJFGJ.transform);
				break;
			case LODPNJFOIBN.UIRogueSelectChipDialog:
				FKNLEMMBBID.gameObject.SetActive(value: false);
				PKOOLHKPPFB.MLLNNPOCEDM.transform.SetParent(BMCJBOPAFMI.transform);
				break;
			case LODPNJFOIBN.UIRogueGainGunDialog:
				FKNLEMMBBID.gameObject.SetActive(value: false);
				PKOOLHKPPFB.MLLNNPOCEDM.transform.SetParent(PEJFOCMIBKH.transform);
				break;
			case LODPNJFOIBN.UIRogueSupplyDialog:
				FKNLEMMBBID.gameObject.SetActive(value: false);
				PKOOLHKPPFB.MLLNNPOCEDM.transform.SetParent(HNHNKMGCNLH.transform);
				break;
			}
			component.ForceUpdateRectTransforms();
			component.offsetMin = offsetMin;
			component.offsetMax = offsetMax;
			LHNGKALMHLN.BBLFBNKGGFJ<GraphicRaycaster>(PKOOLHKPPFB.MLLNNPOCEDM);
			LHNGKALMHLN.BBLFBNKGGFJ<UISortingOrderController>(PKOOLHKPPFB.MLLNNPOCEDM);
			LHNGKALMHLN.BBLFBNKGGFJ<Canvas>(PKOOLHKPPFB.MLLNNPOCEDM);
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
		}
	}

	public void DLCMLIFHFPD()
	{
		IIELBLPBLKC.Rebind();
	}

	private void JPJDKCNKIDP(BLADEMAPNJJ AHKJNCNKCOJ)
	{
		try
		{
			HBCJPJJGNEI(AHKJNCNKCOJ);
			if (FKLHNNDEODL != AHKJNCNKCOJ)
			{
				CDNHILGMBND(AHKJNCNKCOJ);
				FKLHNNDEODL?.GHFBIPNAGJM(LHAKAMMMCHM: true);
				FKLHNNDEODL = AHKJNCNKCOJ;
				FKLHNNDEODL?.GHFBIPNAGJM(LHAKAMMMCHM: false);
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	private void GLEFANMFEIC()
	{
		if (APJCFCEJNGP)
		{
			return;
		}
		APJCFCEJNGP = true;
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
		PBHNNFLPLEH.ANFGIGBKMGF(IHNMOEOLPGL.BBMMCEIGDCP, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				APJCFCEJNGP = false;
				BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
			}
		});
	}

	private void LMCNHGKIGAO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	private void GKHIABNLNHG(uint KOKKEMABOMA)
	{
		Transform transform = KOGADJBMJAE.JBJILGPFMHJ();
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImage_ResourceIcon");
		Text text = component.GMBACJEEACH<Text>("mText_Num");
		aAKDAINNPBB.DMDCAAIMKDO(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		component.GMBACJEEACH<Button>("mBtn_Plus").gameObject.SetActive(value: false);
		text.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L).ToString();
		if (PDJIEPFLLHO.TryGetValue(KOKKEMABOMA, out var _))
		{
			PDJIEPFLLHO.set_Item(KOKKEMABOMA, text);
		}
		else
		{
			PDJIEPFLLHO.Add(KOKKEMABOMA, text);
		}
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(transform.gameObject, dataById, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
	}

	private void AOKBIBEHOLI()
	{
		JAPKPBAGBHN();
		EKPEPGLIMLF = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			HPODONAIKBE();
			PBGGEOHGFIJ();
		});
	}

	private void HPAGKCAOPFN()
	{
		PAAGLMJHEPO.AKHBFBFMEOB lCHDHKPOFMB = new PAAGLMJHEPO.AKHBFBFMEOB(PAAGLMJHEPO.KBIMMDNIDIF.GainChip, CHBOGBJFMKI: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueExploreGainDialog, lCHDHKPOFMB);
	}

	private void AGHCPDBNKMJ()
	{
		BKBCPHOFBOC.LCOCEHEJAMD lCHDHKPOFMB = new BKBCPHOFBOC.LCOCEHEJAMD(LBFCBPMIJCH: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueArchivesPanel, lCHDHKPOFMB);
	}

	public FPJNGMHIONI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void CLBHJBCEECF(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			APJCFCEJNGP = false;
			BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
		}
	}

	private void IOHJDLGNBJI()
	{
		KOGADJBMJAE.PNIJEOPHBEE();
		DJLINFAFMOE dataById = LKPKEOCIFAI.PHJNNGBEDPB.GetDataById(PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE);
		GKHIABNLNHG(dataById.IMAICEODEPA);
		GKHIABNLNHG(dataById.MFEDIPDEJIO);
	}

	private void HBACGGGLJHI()
	{
		FGIJOJMDLFA.onClick.AddListener(MEEHIMBKBGP);
		NPMIAKICFEF.onClick.AddListener(HPAGKCAOPFN);
		EKIPHJPGPOM.onClick.AddListener(AHPNFBBOPCE);
		MMOAIAOANNK.onClick.AddListener(AGHCPDBNKMJ);
		EHEHFLOKMCG.onClick.AddListener(MEEHIMBKBGP);
		NLHEFBAELJH.onClick.AddListener(KOEODCJFJFN);
		MENPFLNEIDJ.onClick.AddListener(KFEGICGBIBO);
	}

	private void BNNMALFKLGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GMMMBJGGFOM();
	}

	private void HPODONAIKBE()
	{
		foreach (KeyValuePair<(uint, uint), AMNCOLGCLID> item in CHGMEMAANFC)
		{
			item.Value.MHEEICBDOEE();
		}
		CHGMEMAANFC.Clear();
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(MLLNNPOCEDM.AJCPPGBMDJO());
		foreach (KeyValuePair<(uint, uint), (Transform, Transform, bool)> item2 in NJPFGJBLNIP)
		{
			KCKMOHCANIL(item2.Key, item2.Value);
		}
	}

	private void MMGHNLDDGKD()
	{
		foreach (KeyValuePair<(uint, uint), AMNCOLGCLID> item in CHGMEMAANFC)
		{
			item.Value.MHEEICBDOEE();
		}
		CHGMEMAANFC.Clear();
	}

	protected override void CGECMKLPJAO()
	{
		if (!OFMKFGPJLHN)
		{
			MKDODIEOEIA();
			EADDIKJMCGD();
			GMMMBJGGFOM();
			KIGAJFGFHCJ kIGAJFGFHCJ = IAGMCJFLOIF.EOBLKPPNHKA(PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.DIAPPOFFABM);
			GDBPLBKAJGP.text = kIGAJFGFHCJ.BDABKPENNAG.EFBNCCHMFCE;
			IELDGJEIOAE.text = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.IIGMKKHABHF().ToString();
			DFLKALEEGHI.text = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.AIHNOHMJAKL.Count.ToString();
			KDBNCJAEOGF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			PKKIAENLBKL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			CEEGGGGLKAD.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			CJBGLKACGDN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
	}

	private void BOLMDKLOFOK()
	{
		if (PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.OCEIDFIFGFO())
		{
			NNPLDPNPILP.PHKBFOHANIE lCHDHKPOFMB = new NNPLDPNPILP.PHKBFOHANIE(NLEIMLACCMP);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueGainGunDialog, lCHDHKPOFMB);
		}
		else
		{
			bool flag = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.PLMKONEIPKK();
			List<POEMABMJIJO.NCKPLNNOKDH.DLBFJMDCCPA> list = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.MKIHGGEICGG();
			OFMKFGPJLHN = OFMKFGPJLHN || PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.DIPFOJBBAKF != NMKNLKCCMCB;
			if (flag)
			{
				if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueSelectChipDialog))
				{
					Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<NLGJMDHPDNC>(LODPNJFOIBN.UIRogueSelectChipDialog).BLNADMDHGNK();
				}
				else
				{
					NLGJMDHPDNC.DPELLCPGPDG lCHDHKPOFMB2 = new NLGJMDHPDNC.DPELLCPGPDG(NLEIMLACCMP);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueSelectChipDialog, lCHDHKPOFMB2);
				}
			}
			else if (OFMKFGPJLHN)
			{
				KGOHEFGEGFL();
			}
			else if (list.Count > 0)
			{
				PDOCNHDPILG.NFNBMOCJFFN();
			}
			else
			{
				APPALMCAPJG();
			}
		}
		CGECMKLPJAO();
	}

	[CompilerGenerated]
	private void GFEMCBALLOG(object BPHHALPPCME)
	{
		HPODONAIKBE();
		PBGGEOHGFIJ();
	}

	private void FBJMDMCBAKJ(GGAJILOBEHF.MDBDIHECAFK BLBAOLKJKLI)
	{
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueMapNodeDetail))
		{
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GGAJILOBEHF>(LODPNJFOIBN.UIRogueMapNodeDetail).OOBMAFNFHCM(BLBAOLKJKLI);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueMapNodeDetail, BLBAOLKJKLI);
		}
	}

	private void FJIEJJBFKGM()
	{
		FGIJOJMDLFA.onClick.RemoveListener(MEEHIMBKBGP);
		NPMIAKICFEF.onClick.RemoveListener(HPAGKCAOPFN);
		EKIPHJPGPOM.onClick.RemoveListener(AHPNFBBOPCE);
		MMOAIAOANNK.onClick.RemoveListener(AGHCPDBNKMJ);
		EHEHFLOKMCG.onClick.RemoveListener(MEEHIMBKBGP);
		NLHEFBAELJH.onClick.RemoveListener(KOEODCJFJFN);
		MENPFLNEIDJ.onClick.RemoveListener(KFEGICGBIBO);
	}

	private void KCKMOHCANIL((uint, uint) JJHIEGJDPCP, (Transform, Transform, bool) JLNLMGOBCAF)
	{
		RectTransform component = JLNLMGOBCAF.Item2.GetChild(0).GetComponent<RectTransform>();
		AMNCOLGCLID aMNCOLGCLID = new AMNCOLGCLID(JLNLMGOBCAF.Item1.GetChild(0));
		RectTransform component2 = aMNCOLGCLID.IIOABMACGMK.GetComponent<RectTransform>();
		Vector3 localPosition = JLNLMGOBCAF.Item1.GetChild(0).localPosition;
		Vector3 lLMIPOFIFOC = JLNLMGOBCAF.Item1.InverseTransformPoint(JLNLMGOBCAF.Item2.GetChild(0).position);
		lLMIPOFIFOC.x -= component.sizeDelta.x;
		aMNCOLGCLID.PDHGAEEHAEC(localPosition, lLMIPOFIFOC);
		aMNCOLGCLID.LBLLFFKDNPH(!JLNLMGOBCAF.Item3);
		if ((double)Mathf.Abs(localPosition.y - lLMIPOFIFOC.y) < 0.1)
		{
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, component.sizeDelta.y);
		}
		CHGMEMAANFC.Add(JJHIEGJDPCP, aMNCOLGCLID);
	}

	protected override void CBNHIAGIGNK()
	{
		KFEGICGBIBO();
		base.CBNHIAGIGNK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		FKNLEMMBBID.gameObject.SetActive(value: true);
		GLEFANMFEIC();
		PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.CGIKNEKFDOH();
	}

	protected override void FGIGFEIJEMG()
	{
		base.FGIGFEIJEMG();
		APJCFCEJNGP = false;
		GLEFANMFEIC();
	}

	private void AHPNFBBOPCE()
	{
		PAAGLMJHEPO.AKHBFBFMEOB lCHDHKPOFMB = new PAAGLMJHEPO.AKHBFBFMEOB(PAAGLMJHEPO.KBIMMDNIDIF.GainSuit, CHBOGBJFMKI: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueExploreGainDialog, lCHDHKPOFMB);
	}

	private void MKDODIEOEIA()
	{
		APPALMCAPJG();
	}

	private void NNHIIEKMBGE()
	{
		if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIRogueMapNodeDetail))
		{
			KFEGICGBIBO();
		}
		else
		{
			KOEODCJFJFN();
		}
	}

	private void JAPKPBAGBHN()
	{
		SortedDictionary<uint, List<FCCPDPAEGNB>> kLHEOOHKLPE = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.KLHEOOHKLPE;
		if (kLHEOOHKLPE == null)
		{
			return;
		}
		foreach (JJODOKDPOFN item2 in FHKODDJFMPF)
		{
			item2.GCOIBHGFMOC();
		}
		HAJHDBEFPCK.Clear();
		FHKODDJFMPF.Clear();
		NJPFGJBLNIP.Clear();
		JBMJAMHEENN.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, List<FCCPDPAEGNB>> item3 in kLHEOOHKLPE)
		{
			List<FCCPDPAEGNB> value = item3.Value;
			JJODOKDPOFN jJODOKDPOFN = new JJODOKDPOFN(JBMJAMHEENN.JBJILGPFMHJ() as RectTransform, in HAJHDBEFPCK);
			jJODOKDPOFN.PKBKGFGNFBL(value);
			jJODOKDPOFN.BAANCKFMIHC(JPJDKCNKIDP);
			jJODOKDPOFN.OOBMAFNFHCM();
			FHKODDJFMPF.Add(jJODOKDPOFN);
		}
		foreach (KeyValuePair<uint, BLADEMAPNJJ> item4 in HAJHDBEFPCK)
		{
			DPIALEGEHPC dataById = LKPKEOCIFAI.NOPJJGEKEKO.GetDataById(item4.Key);
			for (int i = 0; i < dataById.DDDLFFNACGN.Count; i++)
			{
				uint num = dataById.DDDLFFNACGN[i];
				if (item4.Value.KJMBNAFDNBO(i, out var DHFPKICAKHB) && HAJHDBEFPCK.TryGetValue(num, out var value2) && value2.NKJHCBLDKCB(out var DHFPKICAKHB2))
				{
					bool item = value2.MDOEPDEILIN.EENNBBCACIC != OIPECGCKCCB.Lock && item4.Value.MDOEPDEILIN.EENNBBCACIC != OIPECGCKCCB.Lock;
					NJPFGJBLNIP.Add((item4.Key, num), (DHFPKICAKHB, DHFPKICAKHB2, item));
				}
			}
		}
		JBMJAMHEENN.GetComponentInParent<ScrollRect>().horizontalNormalizedPosition = 0f;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		FKNLEMMBBID.gameObject.SetActive(value: true);
		GLEFANMFEIC();
	}

	private void MEEHIMBKBGP()
	{
		if (IOINKIPADBL)
		{
			IOINKIPADBL = false;
			MJMDNIGECFA.PNIJEOPHBEE();
			FGIJOJMDLFA.gameObject.SetActive(value: false);
			EHEHFLOKMCG.GetComponent<Animator>().SetBool(CAGPABMIOLH, value: false);
			return;
		}
		IOINKIPADBL = true;
		foreach (FBGCLIOMHED item in PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.GMGLFCMBJGE.AIHNOHMJAKL)
		{
			GDLEJDHDABA gDLEJDHDABA = new GDLEJDHDABA(MJMDNIGECFA.JBJILGPFMHJ() as RectTransform);
			gDLEJDHDABA.PKBKGFGNFBL(item);
			gDLEJDHDABA.OOBMAFNFHCM();
			KBIBKOEHPIO.Add(gDLEJDHDABA);
		}
		FGIJOJMDLFA.gameObject.SetActive(value: true);
		EHEHFLOKMCG.GetComponent<Animator>().SetBool(CAGPABMIOLH, value: true);
	}
}
