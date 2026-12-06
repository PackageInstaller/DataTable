using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOADNCDGBHJ
{
	[CompilerGenerated]
	private sealed class OACKOHAKCID
	{
		public Action callback;

		public NOADNCDGBHJ _003C_003E4__this;

		internal void LDALKPAHKAB(object o)
		{
			callback?.Invoke();
			_003C_003E4__this.HPMKHHBEEJC();
		}

		public OACKOHAKCID()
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
	private sealed class OHBBNJGDONM
	{
		public BBIPLPPPFFN itemData;

		public int index;

		public NOADNCDGBHJ _003C_003E4__this;

		public List<BBIPLPPPFFN> itemDatalist;

		public OHBBNJGDONM()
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

		internal void OBAFELOGCFJ(object o)
		{
			if (itemData.KPLBBCMGMKJ > 0)
			{
				PAOMAOAPLBM pAOMAOAPLBM = new PAOMAOAPLBM();
				pAOMAOAPLBM.CS_0024_003C_003E8__locals1 = this;
				pAOMAOAPLBM.itemTableData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(itemData.CICBJAGANKJ);
				long num = pAOMAOAPLBM.itemTableData.MIBCGNGAJNJ;
				if (num == 0L || (num != 0L && num > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()))
				{
					HJCHECMGPGE CS_0024_003C_003E8__locals18 = new HJCHECMGPGE();
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2 = pAOMAOAPLBM;
					CS_0024_003C_003E8__locals18.item = null;
					if (index + 1 > _003C_003E4__this.FEDBDKKLNEB.Count)
					{
						CS_0024_003C_003E8__locals18.item = new MJHJCPICCOD(_003C_003E4__this.IJHCBDGNDKO, OCGOGGDCOFE: true);
						_003C_003E4__this.FEDBDKKLNEB.Add(CS_0024_003C_003E8__locals18.item);
					}
					else
					{
						CS_0024_003C_003E8__locals18.item = _003C_003E4__this.FEDBDKKLNEB.get_Item(index);
					}
					Action gLJMANKBFFB = null;
					if (_003C_003E4__this.BAKCDFPBOMH != null)
					{
						gLJMANKBFFB = () =>
						{
							CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.BAKCDFPBOMH(CS_0024_003C_003E8__locals18.item);
						};
					}
					else if (CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.itemTableData.PAPJDGEPNMB == 8)
					{
						gLJMANKBFFB = () =>
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryBoxDialog, CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.itemTableData);
						};
					}
					if (CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.itemTableData.PAPJDGEPNMB == 174)
					{
						gLJMANKBFFB = () =>
						{
							CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OGAHGPKODAC?.Invoke(CS_0024_003C_003E8__locals18.item, (uint)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.itemData.BMHINJDDFEM);
						};
						CS_0024_003C_003E8__locals18.item.AJPNHAKJPKP(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.itemTableData.IHCHOJFOAAJ, itemData.BMHINJDDFEM, itemData.KPLBBCMGMKJ, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, gLJMANKBFFB);
					}
					else
					{
						CS_0024_003C_003E8__locals18.item.AGBIEHDPONB(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.itemTableData, itemData.KPLBBCMGMKJ, 0L, NNDHIEINDCA: false, LKPKEOCIFAI.HJEOEEHIBHG.HAPBLGOFMPL == 1, null, gLJMANKBFFB, LOJFBLFMMMJ: true, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
					}
					CS_0024_003C_003E8__locals18.item.FPNPPHIPMGF(JMIBAFKJDJF: true);
				}
			}
			if (index < itemDatalist.Count - 1)
			{
				_003C_003E4__this.PCHJACLDKCP(index + 1, itemDatalist);
			}
		}
	}

	[CompilerGenerated]
	private sealed class PAOMAOAPLBM
	{
		public OIJFLKHENML itemTableData;

		public OHBBNJGDONM CS_0024_003C_003E8__locals1;

		public PAOMAOAPLBM()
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

		internal void MGHACFJLNLA()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryBoxDialog, itemTableData);
		}
	}

	[CompilerGenerated]
	private sealed class HJCHECMGPGE
	{
		public MJHJCPICCOD item;

		public PAOMAOAPLBM CS_0024_003C_003E8__locals2;

		internal void LPMENEOCMNF()
		{
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.BAKCDFPBOMH(item);
		}

		public HJCHECMGPGE()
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

		internal void AEHOLDMEMPH()
		{
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OGAHGPKODAC?.Invoke(item, (uint)CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.itemData.BMHINJDDFEM);
		}
	}

	[CompilerGenerated]
	private sealed class BIOKALNIBBC
	{
		public uint itemId;

		public int index;

		public NOADNCDGBHJ _003C_003E4__this;

		public IList<uint> itemIds;

		public BIOKALNIBBC()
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

		internal void NEHGMGBFAGH(object o)
		{
			NPNLPDKEAMC CS_0024_003C_003E8__locals3 = new NPNLPDKEAMC();
			CS_0024_003C_003E8__locals3.itemTableData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(itemId);
			MJHJCPICCOD mJHJCPICCOD = null;
			if (index + 1 > _003C_003E4__this.FEDBDKKLNEB.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(_003C_003E4__this.IJHCBDGNDKO, OCGOGGDCOFE: true);
				_003C_003E4__this.FEDBDKKLNEB.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = _003C_003E4__this.FEDBDKKLNEB.get_Item(index);
			}
			if (mJHJCPICCOD.JPCDKDEOKMG == null || mJHJCPICCOD.JPCDKDEOKMG.IHCHOJFOAAJ != itemId)
			{
				mJHJCPICCOD.CODEKEIIPJE(CS_0024_003C_003E8__locals3.itemTableData, () =>
				{
					KHKMBAEBCCK lCHDHKPOFMB = new KHKMBAEBCCK
					{
						OEDJAIAEONJ = CS_0024_003C_003E8__locals3.itemTableData
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryComposeDialog, lCHDHKPOFMB);
				});
			}
			else
			{
				HNPDKPBBNJF.BOCNBCKMHOI(mJHJCPICCOD.HOODHEPCCMM, ECACABAAFDJ: true);
			}
			if (index < itemIds.Count - 1)
			{
				_003C_003E4__this.DOBNBPOIPEP(index + 1, itemIds);
			}
		}
	}

	[CompilerGenerated]
	private sealed class NPNLPDKEAMC
	{
		public OIJFLKHENML itemTableData;

		internal void MHEFDDHHKOD()
		{
			KHKMBAEBCCK lCHDHKPOFMB = new KHKMBAEBCCK
			{
				OEDJAIAEONJ = itemTableData
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryComposeDialog, lCHDHKPOFMB);
		}

		public NPNLPDKEAMC()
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

	private ELFHGMIKNKC HHBAFJKCCBI;

	private ELFHGMIKNKC LLOKCLFHPIG;

	private CDLPODLFJMG MCOPLFCMHCA;

	private GFCHEELDFEG FKJAMJCJCIN;

	private List<uint> DFPKLCJFCKE;

	private MGBJACPEEPJ ELEJPNINGGM;

	private int BOOOLOHBCEL;

	private MGGCPEDCKBF.BNJDLOOAEBI EMJDOCOKPOB;

	private List<MJHJCPICCOD> FEDBDKKLNEB = new List<MJHJCPICCOD>();

	private Action<MJHJCPICCOD> BAKCDFPBOMH;

	private Action<MJHJCPICCOD, uint> OGAHGPKODAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private RectTransform IJHCBDGNDKO;

	private Text EDJIKMHPNBM;

	private RectTransform ELDEFCIKAHN;

	private void FJGCKGPFCAG(MGBJACPEEPJ DMLAAAJAFLL)
	{
		DCLHIBHKHKB.gameObject.SetActive(value: false);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.EJOJKKDOKFI(DMLAAAJAFLL.HJANMMINPGN);
	}

	private void HLMEBMNCCLP(CDLPODLFJMG DMLAAAJAFLL)
	{
		DCLHIBHKHKB.text = DMLAAAJAFLL.FGEANDDHBBM.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.EJOJKKDOKFI(DMLAAAJAFLL.HJANMMINPGN);
	}

	public NOADNCDGBHJ(Transform IIHMKDNGOAA, MGGCPEDCKBF.BNJDLOOAEBI JDGFFFGJAPD = MGGCPEDCKBF.BNJDLOOAEBI.RepositoryCategory)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EMJDOCOKPOB = JDGFFFGJAPD;
		ELDEFCIKAHN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, List<uint> BAHKCPDDDGD)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		HNPDKPBBNJF.BOCNBCKMHOI(GCLAMIDCKEG, ECACABAAFDJ: false);
		DFPKLCJFCKE = BAHKCPDDDGD;
	}

	public void PCHJACLDKCP(int CCFNJIAIHMB, Action<int, MJHJCPICCOD> PLPAJEHLGFB)
	{
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i < FEDBDKKLNEB.Count)
			{
				mJHJCPICCOD = FEDBDKKLNEB.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(IJHCBDGNDKO, OCGOGGDCOFE: true);
				FEDBDKKLNEB.Add(mJHJCPICCOD);
			}
			PLPAJEHLGFB?.Invoke(i, mJHJCPICCOD);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
		for (int j = CCFNJIAIHMB; j < FEDBDKKLNEB.Count; j++)
		{
			FEDBDKKLNEB.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HPMKHHBEEJC()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (EMJDOCOKPOB == MGGCPEDCKBF.BNJDLOOAEBI.RepositoryCategory)
		{
			List<BBIPLPPPFFN> eBPINNNIJMF = JNOKONILGEO();
			PCHJACLDKCP(0, eBPINNNIJMF);
		}
		else if (EMJDOCOKPOB == MGGCPEDCKBF.BNJDLOOAEBI.RepositorySouvenir)
		{
			List<BBIPLPPPFFN> eBPINNNIJMF2 = FAPKGJLPOGG();
			PCHJACLDKCP(0, eBPINNNIJMF2);
		}
		else if (EMJDOCOKPOB == MGGCPEDCKBF.BNJDLOOAEBI.ItemCompound)
		{
			List<uint> bICHLBNJLDL = MLMFGMODIAL();
			DOBNBPOIPEP(0, bICHLBNJLDL);
		}
		else if (EMJDOCOKPOB == MGGCPEDCKBF.BNJDLOOAEBI.DarkzoneBag)
		{
			List<BBIPLPPPFFN> list = EIMNMNNIPFM();
			if (list.Count > 0)
			{
				PCHJACLDKCP(0, list, GMIHJFCEJNK: true);
			}
		}
		else if (EMJDOCOKPOB == MGGCPEDCKBF.BNJDLOOAEBI.DarkzoneDish)
		{
			List<BBIPLPPPFFN> list2 = EIMNMNNIPFM();
			if (list2.Count > 0)
			{
				PCHJACLDKCP(0, list2, GMIHJFCEJNK: true);
			}
		}
	}

	public void MOBMOGAPLJK(int INBEPFFJIJG)
	{
		EDJIKMHPNBM.text = INBEPFFJIJG.ToString();
		ELDEFCIKAHN.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void MOBMOGAPLJK(string DOLLMPLBIIJ)
	{
		EDJIKMHPNBM.text = DOLLMPLBIIJ;
		ELDEFCIKAHN.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void DOBNBPOIPEP(int JFDBEBMJNEE, IList<uint> BICHLBNJLDL)
	{
		BIOKALNIBBC CS_0024_003C_003E8__locals22 = new BIOKALNIBBC();
		CS_0024_003C_003E8__locals22.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.itemIds = BICHLBNJLDL;
		CS_0024_003C_003E8__locals22.itemId = CS_0024_003C_003E8__locals22.itemIds.get_Item(CS_0024_003C_003E8__locals22.index);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			NPNLPDKEAMC CS_0024_003C_003E8__locals23 = new NPNLPDKEAMC();
			CS_0024_003C_003E8__locals23.itemTableData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals22.itemId);
			MJHJCPICCOD mJHJCPICCOD = null;
			if (CS_0024_003C_003E8__locals22.index + 1 > CS_0024_003C_003E8__locals22._003C_003E4__this.FEDBDKKLNEB.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(CS_0024_003C_003E8__locals22._003C_003E4__this.IJHCBDGNDKO, OCGOGGDCOFE: true);
				CS_0024_003C_003E8__locals22._003C_003E4__this.FEDBDKKLNEB.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = CS_0024_003C_003E8__locals22._003C_003E4__this.FEDBDKKLNEB.get_Item(CS_0024_003C_003E8__locals22.index);
			}
			if (mJHJCPICCOD.JPCDKDEOKMG == null || mJHJCPICCOD.JPCDKDEOKMG.IHCHOJFOAAJ != CS_0024_003C_003E8__locals22.itemId)
			{
				mJHJCPICCOD.CODEKEIIPJE(CS_0024_003C_003E8__locals23.itemTableData, () =>
				{
					KHKMBAEBCCK lCHDHKPOFMB = new KHKMBAEBCCK
					{
						OEDJAIAEONJ = CS_0024_003C_003E8__locals23.itemTableData
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryComposeDialog, lCHDHKPOFMB);
				});
			}
			else
			{
				HNPDKPBBNJF.BOCNBCKMHOI(mJHJCPICCOD.HOODHEPCCMM, ECACABAAFDJ: true);
			}
			if (CS_0024_003C_003E8__locals22.index < CS_0024_003C_003E8__locals22.itemIds.Count - 1)
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.DOBNBPOIPEP(CS_0024_003C_003E8__locals22.index + 1, CS_0024_003C_003E8__locals22.itemIds);
			}
		});
	}

	private List<BBIPLPPPFFN> FAPKGJLPOGG()
	{
		List<BBIPLPPPFFN> list = Singleton<EEDEOLNDCFF>.Instance.FMENAMAHCJI(FKJAMJCJCIN.GFJBMGCOCDC);
		for (int i = 0; i < FEDBDKKLNEB.Count; i++)
		{
			if (i + 1 > list.Count)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(FEDBDKKLNEB.get_Item(i).HOODHEPCCMM, ECACABAAFDJ: false);
			}
		}
		return list;
	}

	public void KNOKICHNNED()
	{
		PCFANCANBJF();
		FEDBDKKLNEB.Clear();
		JGEJNDODHIP.FEGOPPKBHKH(IJHCBDGNDKO);
	}

	private void CCPJPLBKDMC(GFCHEELDFEG DMLAAAJAFLL)
	{
		DCLHIBHKHKB.text = DMLAAAJAFLL.FGEANDDHBBM.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.EJOJKKDOKFI(DMLAAAJAFLL.HJANMMINPGN);
	}

	public void FNAAPHKPAOI(MGBJACPEEPJ DMLAAAJAFLL, int FFINPINHHGC, Action<MJHJCPICCOD, uint> INHBBDEGHNF, Action<MJHJCPICCOD> KDDNINCFPPE)
	{
		ELEJPNINGGM = DMLAAAJAFLL;
		BOOOLOHBCEL = FFINPINHHGC;
		OGAHGPKODAC = INHBBDEGHNF;
		BAKCDFPBOMH = KDDNINCFPPE;
		if (DMLAAAJAFLL != null)
		{
			FJGCKGPFCAG(DMLAAAJAFLL);
		}
	}

	private void PCHJACLDKCP(int JFDBEBMJNEE, List<BBIPLPPPFFN> EBPINNNIJMF, bool GMIHJFCEJNK = false)
	{
		OHBBNJGDONM CS_0024_003C_003E8__locals37 = new OHBBNJGDONM();
		CS_0024_003C_003E8__locals37.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals37._003C_003E4__this = this;
		CS_0024_003C_003E8__locals37.itemDatalist = EBPINNNIJMF;
		CS_0024_003C_003E8__locals37.itemData = CS_0024_003C_003E8__locals37.itemDatalist.get_Item(CS_0024_003C_003E8__locals37.index);
		LLOKCLFHPIG = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			if (CS_0024_003C_003E8__locals37.itemData.KPLBBCMGMKJ > 0)
			{
				PAOMAOAPLBM pAOMAOAPLBM = new PAOMAOAPLBM();
				pAOMAOAPLBM.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals37;
				pAOMAOAPLBM.itemTableData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals37.itemData.CICBJAGANKJ);
				long num = pAOMAOAPLBM.itemTableData.MIBCGNGAJNJ;
				if (num == 0L || (num != 0L && num > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()))
				{
					HJCHECMGPGE CS_0024_003C_003E8__locals43 = new HJCHECMGPGE();
					CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2 = pAOMAOAPLBM;
					CS_0024_003C_003E8__locals43.item = null;
					if (CS_0024_003C_003E8__locals37.index + 1 > CS_0024_003C_003E8__locals37._003C_003E4__this.FEDBDKKLNEB.Count)
					{
						CS_0024_003C_003E8__locals43.item = new MJHJCPICCOD(CS_0024_003C_003E8__locals37._003C_003E4__this.IJHCBDGNDKO, OCGOGGDCOFE: true);
						CS_0024_003C_003E8__locals37._003C_003E4__this.FEDBDKKLNEB.Add(CS_0024_003C_003E8__locals43.item);
					}
					else
					{
						CS_0024_003C_003E8__locals43.item = CS_0024_003C_003E8__locals37._003C_003E4__this.FEDBDKKLNEB.get_Item(CS_0024_003C_003E8__locals37.index);
					}
					Action gLJMANKBFFB = null;
					if (CS_0024_003C_003E8__locals37._003C_003E4__this.BAKCDFPBOMH != null)
					{
						gLJMANKBFFB = () =>
						{
							CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.BAKCDFPBOMH(CS_0024_003C_003E8__locals43.item);
						};
					}
					else if (CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.itemTableData.PAPJDGEPNMB == 8)
					{
						gLJMANKBFFB = () =>
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryBoxDialog, CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.itemTableData);
						};
					}
					if (CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.itemTableData.PAPJDGEPNMB == 174)
					{
						gLJMANKBFFB = () =>
						{
							CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.OGAHGPKODAC?.Invoke(CS_0024_003C_003E8__locals43.item, (uint)CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.itemData.BMHINJDDFEM);
						};
						CS_0024_003C_003E8__locals43.item.AJPNHAKJPKP(CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.itemTableData.IHCHOJFOAAJ, CS_0024_003C_003E8__locals37.itemData.BMHINJDDFEM, CS_0024_003C_003E8__locals37.itemData.KPLBBCMGMKJ, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, gLJMANKBFFB);
					}
					else
					{
						CS_0024_003C_003E8__locals43.item.AGBIEHDPONB(CS_0024_003C_003E8__locals43.CS_0024_003C_003E8__locals2.itemTableData, CS_0024_003C_003E8__locals37.itemData.KPLBBCMGMKJ, 0L, NNDHIEINDCA: false, LKPKEOCIFAI.HJEOEEHIBHG.HAPBLGOFMPL == 1, null, gLJMANKBFFB, LOJFBLFMMMJ: true, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
					}
					CS_0024_003C_003E8__locals43.item.FPNPPHIPMGF(JMIBAFKJDJF: true);
				}
			}
			if (CS_0024_003C_003E8__locals37.index < CS_0024_003C_003E8__locals37.itemDatalist.Count - 1)
			{
				CS_0024_003C_003E8__locals37._003C_003E4__this.PCHJACLDKCP(CS_0024_003C_003E8__locals37.index + 1, CS_0024_003C_003E8__locals37.itemDatalist);
			}
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IJHCBDGNDKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemList");
		EDJIKMHPNBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemNum");
		ELDEFCIKAHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemNum");
	}

	public void CMDIIBBNADP(string FGEANDDHBBM, Sprite HJANMMINPGN)
	{
		DCLHIBHKHKB.text = FGEANDDHBBM;
		GCLAMIDCKEG.sprite = HJANMMINPGN;
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB = true)
	{
		PCFANCANBJF();
		FEDBDKKLNEB.Clear();
		if (HBBIHLOGEDB)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private List<BBIPLPPPFFN> EIMNMNNIPFM()
	{
		List<ENHANIIMJNA> list = JKPFGPHNHNE.EDOBMDCJEDJ.KFHGMLGBFLK(BOOOLOHBCEL, ELEJPNINGGM.GFJBMGCOCDC);
		List<BBIPLPPPFFN> list2 = new List<BBIPLPPPFFN>();
		foreach (ENHANIIMJNA item in list)
		{
			if (item.INBEPFFJIJG > 0)
			{
				BBIPLPPPFFN bBIPLPPPFFN = new BBIPLPPPFFN();
				bBIPLPPPFFN.KPLBBCMGMKJ = item.INBEPFFJIJG;
				bBIPLPPPFFN.CICBJAGANKJ = item.DOIGOCDGIPI;
				bBIPLPPPFFN.BMHINJDDFEM = (int)item.IILPPJKCLIO;
				list2.Add(bBIPLPPPFFN);
			}
		}
		for (int i = 0; i < FEDBDKKLNEB.Count; i++)
		{
			if (i + 1 > list.Count)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(FEDBDKKLNEB.get_Item(i).HOODHEPCCMM, ECACABAAFDJ: false);
			}
		}
		return list2;
	}

	private List<uint> MLMFGMODIAL()
	{
		for (int i = 0; i < FEDBDKKLNEB.Count; i++)
		{
			if (i > DFPKLCJFCKE.Count - 1)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(FEDBDKKLNEB.get_Item(i).HOODHEPCCMM, ECACABAAFDJ: false);
			}
		}
		return DFPKLCJFCKE;
	}

	public void GFLKJFMLJML(int LDFDKFBCNIF, Action JJKNCOLEFOO = null)
	{
		OACKOHAKCID CS_0024_003C_003E8__locals4 = new OACKOHAKCID();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (LDFDKFBCNIF < 0)
		{
			HPMKHHBEEJC();
			return;
		}
		HHBAFJKCCBI = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(LDFDKFBCNIF, (object o) =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke();
			CS_0024_003C_003E8__locals4._003C_003E4__this.HPMKHHBEEJC();
		});
	}

	private List<BBIPLPPPFFN> JNOKONILGEO()
	{
		List<BBIPLPPPFFN> list = Singleton<EEDEOLNDCFF>.Instance.FMENAMAHCJI(MCOPLFCMHCA.GFJBMGCOCDC);
		for (int i = 0; i < FEDBDKKLNEB.Count; i++)
		{
			if (i + 1 > list.Count)
			{
				HNPDKPBBNJF.BOCNBCKMHOI(FEDBDKKLNEB.get_Item(i).HOODHEPCCMM, ECACABAAFDJ: false);
			}
		}
		return list;
	}

	public void PKBKGFGNFBL(CDLPODLFJMG DMLAAAJAFLL)
	{
		MCOPLFCMHCA = DMLAAAJAFLL;
		if (DMLAAAJAFLL != null)
		{
			HLMEBMNCCLP(DMLAAAJAFLL);
		}
	}

	public void PKBKGFGNFBL(GFCHEELDFEG DMLAAAJAFLL)
	{
		FKJAMJCJCIN = DMLAAAJAFLL;
		if (DMLAAAJAFLL != null)
		{
			CCPJPLBKDMC(DMLAAAJAFLL);
		}
	}

	public void PCFANCANBJF()
	{
		if (HHBAFJKCCBI != null)
		{
			HHBAFJKCCBI.OFCHJEBIIKP();
		}
		if (LLOKCLFHPIG != null)
		{
			LLOKCLFHPIG.OFCHJEBIIKP();
		}
	}
}
