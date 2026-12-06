using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HEJPPLECNFB : LJHCHBPDCDA
{
	private bool MBLFOJACEEN = true;

	public List<OJCKAPJJMJO> BFOFIAPBMME = new List<OJCKAPJJMJO>();

	private List<RectTransform> IMKBOEADOKB = new List<RectTransform>();

	private AJKNCHEJGEA FGJPELGFIEI;

	private List<NLGDJKKOALP> LPJNLKELFGP = new List<NLGDJKKOALP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Slider FDFENBKFLKN;

	private RectTransform BPHFDKHMCAP;

	private RectTransform GBHNIGDIFJE;

	private RectTransform MFJFMNPODGO;

	private RectTransform JLEBOFHJCLG;

	private RectTransform PFLACCMOCNA;

	private RectTransform HNNMFLMICDO;

	private Button CLGCPGOHAND;

	private Text ALECGJNLLNK;

	private SuperGridScrollerController FNNELNAHGFN;

	private RectTransform AEJKHIPKDNJ;

	private Button HHLCCPMCHCB;

	private Text DAEMOJPENEF;

	private SuperGridScrollerController IGBLNABFKPG;

	private TextImgColorList LDNLLCPKNFA;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void KKMBABEBJBA(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as BHEFNGIJNID).PKBKGFGNFBL(JFDBEBMJNEE, LPJNLKELFGP.get_Item(JFDBEBMJNEE), DPPLMCHMJPC);
	}

	private void JOACFLLIMAN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FGJPELGFIEI?.OFCHJEBIIKP();
		FGJPELGFIEI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC4*/;
		});
	}

	[CompilerGenerated]
	private void CGKGGJCKHGB()
	{
		MBLFOJACEEN = true;
	}

	private void OJGJKDGPGGH(LoopGridViewItem BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ.DMLAAAJAFLL = new BHEFNGIJNID(BPNAMLNEDMJ.HEBBAPGFALO);
	}

	[CompilerGenerated]
	private void MBCEJCDOKOM(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Bar");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		GBHNIGDIFJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot1");
		MFJFMNPODGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot2");
		JLEBOFHJCLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot3");
		PFLACCMOCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot4");
		HNNMFLMICDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot5");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FNNELNAHGFN = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSGSController_Left");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		DAEMOJPENEF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_Right");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		LDNLLCPKNFA = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mImg_BgColor");
	}

	private void IEIJMLEOECL(GameObject PJIBLJBPEAO)
	{
		_ = null;
		/*Error near IL_0001: Invalid branch target*/;
	}

	private void POHAOLHHBGC(GameObject PJIBLJBPEAO)
	{
		MBLFOJACEEN = false;
		Singleton<BNBBMLJDNKF>.Instance.KHBCIGLABGJ((int JENJHNLHGFO) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				MBLFOJACEEN = true;
			});
			Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ);
			Singleton<MessageSystemEx>.Instance.SendMessage(301100u, null);
		});
	}

	public void IPPHGLHMOEI()
	{
		FNNELNAHGFN.NDHGHLJMJKB = BFOFIAPBMME.Count;
		FNNELNAHGFN.OOBMAFNFHCM();
		IGBLNABFKPG.NDHGHLJMJKB = LPJNLKELFGP.Count;
		IGBLNABFKPG.OOBMAFNFHCM();
		List<uint> list = new List<uint>();
		for (int i = 0; i < LPJNLKELFGP.Count; i++)
		{
			if (LPJNLKELFGP.get_Item(i).ANBLLJCOING)
			{
				list.Add(LPJNLKELFGP.get_Item(i).BJHIGAPDGBP);
			}
		}
		if (list.Count > 0)
		{
			Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyDailyHeat, list, (int ONIFPOFFDEJ) =>
			{
				if (ONIFPOFFDEJ == -1000001)
				{
					for (int j = 0; j < LPJNLKELFGP.Count; j++)
					{
						LPJNLKELFGP.get_Item(j).ANBLLJCOING = false;
					}
				}
			});
		}
		EEJALGCBDKB();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ.DMLAAAJAFLL = new JKANDNDBLEI(BPNAMLNEDMJ.HEBBAPGFALO);
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as JKANDNDBLEI).PKBKGFGNFBL(JFDBEBMJNEE, BFOFIAPBMME.get_Item(JFDBEBMJNEE), FKKHFNPNKLA);
	}

	private void BGLBOEBEJMO()
	{
		NJLJGIPKOMP.DPNHHMCGAOC(NJLJGIPKOMP.PHBHBGLDNPB(LKPKEOCIFAI.NMFNAFAPICH.GetDataById(24L, ignoreEmpty: true)));
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	private void FKKHFNPNKLA(int JFDBEBMJNEE, OJCKAPJJMJO ILIEJECHCID)
	{
		if (Singleton<BNBBMLJDNKF>.Instance.DGDGFEGHLPG(ILIEJECHCID) != GDANBLNFMNO.CanReceive)
		{
			return;
		}
		Singleton<BNBBMLJDNKF>.Instance.ODNPKJJGEEE(ILIEJECHCID.IHCHOJFOAAJ, (int errorCode) =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void OCNNJDAGFNM()
	{
		IMKBOEADOKB.Clear();
		IMKBOEADOKB.Add(GBHNIGDIFJE);
		IMKBOEADOKB.Add(MFJFMNPODGO);
		IMKBOEADOKB.Add(JLEBOFHJCLG);
		IMKBOEADOKB.Add(PFLACCMOCNA);
		IMKBOEADOKB.Add(HNNMFLMICDO);
		ALECGJNLLNK.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF}";
		DAEMOJPENEF.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM}";
		if (Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN >= LKPKEOCIFAI.IHMIGPPBMCB.KMJHGPLBNNM)
		{
			LDNLLCPKNFA.GetComponent<Image>().color = LDNLLCPKNFA.TextColor.get_Item(1);
		}
		else
		{
			LDNLLCPKNFA.GetComponent<Image>().color = LDNLLCPKNFA.TextColor.get_Item(0);
		}
		float value = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF != 0)
		{
			value = (float)Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF;
		}
		FDFENBKFLKN.value = value;
		float num = FDFENBKFLKN.gameObject.AJCPPGBMDJO().rect.width * FDFENBKFLKN.value;
		float num2 = 6f;
		BPHFDKHMCAP.anchoredPosition = new Vector2(num - num2, 0f);
		BPHFDKHMCAP.KJKHOEOBEPE(Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ != 0 && Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ < LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF);
		BGLBOEBEJMO();
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41307u, JOACFLLIMAN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41306u, JDOCBLCNHHN);
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41307u, JOACFLLIMAN);
		Singleton<MessageSystemEx>.Instance.AddListener(41306u, JDOCBLCNHHN);
	}

	public HEJPPLECNFB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FNNELNAHGFN.FNDPOPNPFMI = GKLOCCJHCMN;
		FNNELNAHGFN.PLPAJEHLGFB = LONFKADMIAH;
		IGBLNABFKPG.FNDPOPNPFMI = OJGJKDGPGGH;
		IGBLNABFKPG.PLPAJEHLGFB = KKMBABEBJBA;
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = IEIJMLEOECL;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = POHAOLHHBGC;
		MPCNKJNKGOL();
		OCNNJDAGFNM();
		BKLNOBHICGJ();
	}

	public bool LHPABCIBBJJ()
	{
		return MBLFOJACEEN;
	}

	private void EEJALGCBDKB()
	{
		bool jLDANEKNAAH = false;
		for (int i = 0; i < BFOFIAPBMME.Count; i++)
		{
			GDANBLNFMNO gDANBLNFMNO = Singleton<BNBBMLJDNKF>.Instance.DGDGFEGHLPG(BFOFIAPBMME.get_Item(i));
			if (gDANBLNFMNO == GDANBLNFMNO.CanReceive)
			{
				jLDANEKNAAH = true;
			}
			bool jLDANEKNAAH2 = gDANBLNFMNO == GDANBLNFMNO.CanReceive || gDANBLNFMNO == GDANBLNFMNO.Received;
			if (IMKBOEADOKB.Count > i)
			{
				IMKBOEADOKB.get_Item(i).KJKHOEOBEPE(jLDANEKNAAH2);
			}
		}
		AEJKHIPKDNJ.KJKHOEOBEPE(jLDANEKNAAH);
		HHLCCPMCHCB.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void DPPLMCHMJPC(int JFDBEBMJNEE, NLGDJKKOALP DMLAAAJAFLL)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, null, null);
		NNIAJFAHOHP dataById = LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(DMLAAAJAFLL.BJHIGAPDGBP);
		if (dataById.PAPJDGEPNMB == 2)
		{
			switch (dataById.KIMMPFJAFIM)
			{
			case 99006u:
			{
				if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyFurnitureAllEdit))
				{
					break;
				}
				uint fGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
				bool flag = Singleton<ELCLECKEIGP>.Instance.LFAAEDIHGDG(fGGOFDJBDKM);
				bool flag2 = Singleton<ELCLECKEIGP>.Instance.IKGEFCKIADF(fGGOFDJBDKM);
				bool flag3 = Singleton<ELCLECKEIGP>.Instance.ICBIBALHGNM(fGGOFDJBDKM);
				if (!Singleton<ELCLECKEIGP>.Instance.HJKDEAHPGOO(fGGOFDJBDKM) || (!flag && !flag2 && !flag3))
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810104));
					break;
				}
				if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH))
				{
					CEEHLFGIPHO.FOCOBLLLNMG fOCOBLLLNMG = new CEEHLFGIPHO.FOCOBLLLNMG();
					fOCOBLLLNMG.FGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyEditPanelV2, fOCOBLLLNMG);
					break;
				}
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(810124), null, (object obj) =>
				{
					if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0008: Unknown opcode: 0x24*/;
				});
				break;
			}
			case 99007u:
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyChrEditPanelV2);
				break;
			case 99015u:
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyBuild))
				{
					CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA2 = new CJEECKCOALA.GIFIECIOHNA
					{
						JFFHGMLMFFD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA2);
				}
				break;
			case 99016u:
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyBuild))
				{
					CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
					{
						JFFHGMLMFFD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA);
				}
				break;
			}
		}
		else
		{
			if (dataById.PAPJDGEPNMB != 1)
			{
				return;
			}
			if (DMLAAAJAFLL.GEHOGGPABCP.Count > 0 && !DMLAAAJAFLL.GEHOGGPABCP.Contains(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH))
			{
				int index = Random.Range(0, DMLAAAJAFLL.GEHOGGPABCP.Count);
				uint num = DMLAAAJAFLL.GEHOGGPABCP.get_Item(index);
				List<uint> value;
				if (dataById.ELICMKOKKFL == 623)
				{
					num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId;
				}
				else if (dataById.ELICMKOKKFL == 601 && Singleton<BNBBMLJDNKF>.Instance.FKLOFIFPNCB.TryGetValue(dataById.ELICMKOKKFL, out value))
				{
					List<uint> list = new List<uint>();
					for (int num2 = 0; num2 < value.Count; num2++)
					{
						if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HBEJLFBHLGG(value.get_Item(num2)))
						{
							continue;
						}
						List<uint> list2 = BMJJNJKOHMM.DFHBADPIPPG(LKPKEOCIFAI.GCCFAOAADKO.GetDataById(value.get_Item(num2)));
						for (int num3 = 0; num3 < list2.Count; num3++)
						{
							NOIEPNFADMM dataById2 = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(list2.get_Item(num3));
							bool flag4 = dataById2.PKKACPLBJDE != 0;
							bool flag5 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById2.PFGFLECNPJF) != null;
							bool flag6 = Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(dataById2.OPCDNGHFMDE) || !flag4;
							bool flag7 = Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(dataById2.NONLFBHJEGI);
							if (flag5 & flag6 & flag7)
							{
								list.Add(value.get_Item(num2));
							}
						}
					}
					if (list.Count > 0)
					{
						uint gHBFIPLHELO = list.get_Item(Random.Range(0, list.Count));
						num = Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(gHBFIPLHELO);
					}
				}
				Singleton<BKEHAFOPMIA>.Instance.KGNAIHHKFDI(EECCAIEJDDD.Vitality, DMLAAAJAFLL.BJHIGAPDGBP, 0u, num);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(num, FHLHNHNONFG: true, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_DailyQuestStart, null, null);
				});
			}
			else
			{
				Singleton<BKEHAFOPMIA>.Instance.KGNAIHHKFDI(EECCAIEJDDD.Vitality, DMLAAAJAFLL.BJHIGAPDGBP, 0u, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_CloseMainUI, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_DailyQuestStart, null, null);
			}
		}
	}

	[CompilerGenerated]
	private void CPDIINHJKKE(int JENJHNLHGFO)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
		{
			MBLFOJACEEN = true;
		});
		Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ);
		Singleton<MessageSystemEx>.Instance.SendMessage(301100u, null);
	}

	private void JDOCBLCNHHN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	private void MPCNKJNKGOL()
	{
		BFOFIAPBMME.Clear();
		foreach (OJCKAPJJMJO item in LKPKEOCIFAI.NICFBNOONBK.GetList())
		{
			BFOFIAPBMME.Add(LKPKEOCIFAI.NICFBNOONBK.GetDataById(item.BJHIGAPDGBP));
		}
		KCPNHEOEHBD();
		LPJNLKELFGP = Singleton<BNBBMLJDNKF>.Instance.NMMACBGPABC();
	}

	private void KCPNHEOEHBD()
	{
		BFOFIAPBMME.Sort((OJCKAPJJMJO x, OJCKAPJJMJO y) =>
		{
			int num = Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(x.BJHIGAPDGBP).CompareTo(Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(y.BJHIGAPDGBP));
			return (num != 0) ? num : x.BJHIGAPDGBP.CompareTo(y.BJHIGAPDGBP);
		});
	}

	[CompilerGenerated]
	private void CGEELCHIHIH(int ONIFPOFFDEJ)
	{
		if (ONIFPOFFDEJ == -1000001)
		{
			for (int i = 0; i < LPJNLKELFGP.Count; i++)
			{
				LPJNLKELFGP.get_Item(i).ANBLLJCOING = false;
			}
		}
	}
}
