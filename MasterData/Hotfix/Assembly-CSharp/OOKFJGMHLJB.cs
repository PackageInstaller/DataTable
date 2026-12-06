using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using GF2.SDK;
using Google.Protobuf.Collections;
using Lobby.World;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOKFJGMHLJB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, EDIICGIBCKP.JNOIBDOLKEE
{
	public class NIJFPKFILIB
	{
		[CompilerGenerated]
		private RolePublicCmdData KEILJOHFBGL__BackingField;

		[CompilerGenerated]
		private JGOFFJBHLNJ.KANKMOKFEMF NEEGCNDJIDK__BackingField;

		public BLCCFHPAEGE.EEHDMHBCHJB FKFCBLDGDBG;

		public DNPKFIHHJJF LOCPAEIAEGL;

		public RolePublicCmdData NABHKIKNLIL
		{
			[CompilerGenerated]
			get
			{
				return KEILJOHFBGL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KEILJOHFBGL__BackingField = value;
			}
		}

		public JGOFFJBHLNJ.KANKMOKFEMF DGPCEFJHGBL
		{
			[CompilerGenerated]
			get
			{
				return NEEGCNDJIDK__BackingField;
			}
			[CompilerGenerated]
			set
			{
				NEEGCNDJIDK__BackingField = value;
			}
		}

		public NIJFPKFILIB(RolePublicCmdData IJADJAEMHJE)
		{
			NABHKIKNLIL = IJADJAEMHJE;
		}
	}

	private class CKNNOPBNPNF : global::ILIPKMFINDP<JGOFFJBHLNJ.KANKMOKFEMF>
	{
		private RectTransform HDNOCBKKKCH;

		private Animator OAAMMLGBMBH;

		private RectTransform NGAHDLCHJLE;

		private RectTransform CEACJAMMAJJ;

		private Text MDPHBEDHNFI;

		private UIReplaceSkin PHCECPODPJA;

		private Text GEBFCFMGDKM;

		public void MEGBENKDIPG(string EFAOABPGIJN)
		{
			Text gEBFCFMGDKM = GEBFCFMGDKM;
			string text = (MDPHBEDHNFI.text = EFAOABPGIJN);
			gEBFCFMGDKM.text = text;
		}

		public CKNNOPBNPNF(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
			HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			OAAMMLGBMBH = componentInChildren.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterRecordTopItemV2");
			NGAHDLCHJLE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Locked");
			CEACJAMMAJJ = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_LockIcon");
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			PHCECPODPJA = componentInChildren.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
			GEBFCFMGDKM = componentInChildren.GMBACJEEACH<Text>("mText_SelectText");
			NGAHDLCHJLE.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		}

		public void AKCGLEODELE(uint LCHBIFICKIB)
		{
			JFEDNJNHILL.AKCGLEODELE(PHCECPODPJA, LCHBIFICKIB);
		}

		public void FNHOIPPPNIL(string JOKMLKMJMFD)
		{
			UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, JOKMLKMJMFD);
		}
	}

	public class GANNIOGMPGP : global::ONKMKGKDLOA<object>
	{
		private class BEPICJMNGFB : global::ONKMKGKDLOA<object>
		{
			private class MPBHJABKFDP : global::IEHFMHJIOKH<(FAKAOGGEFPN user, GANMEJNIFLK avatar)>
			{
				private GFButton FFMKONOGMHJ;

				private ScrollListChild HNHNKMGCNLH;

				private RectTransform MPIJNJIAOMB;

				private RectTransform OBOEPKHJEBJ;

				private RectTransform HFIPFIJPNDL;

				private Image POCPEMLBGHD;

				private LuaBindingNew OPNJPCNLMGK;

				private RectTransform LGLAGJDIDFC;

				private Action<MPBHJABKFDP> DALNIJFAHFB;

				private bool OKEGABHMGBD;

				public override void OOBMAFNFHCM()
				{
					if (JPCDKDEOKMG.Item1 == null)
					{
						return;
					}
					MPIJNJIAOMB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					OBOEPKHJEBJ.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					HFIPFIJPNDL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					LGLAGJDIDFC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					FFMKONOGMHJ.interactable = OKEGABHMGBD && JPCDKDEOKMG.Item1.GMDCNGCFFBD();
					if (JPCDKDEOKMG.Item2 == null)
					{
						if (OKEGABHMGBD && JPCDKDEOKMG.Item1.GMDCNGCFFBD())
						{
							MPIJNJIAOMB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
						}
						else
						{
							OBOEPKHJEBJ.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
						}
						return;
					}
					HFIPFIJPNDL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					LGLAGJDIDFC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					uint num = JPCDKDEOKMG.Item2.FJFJHNBDGDA.BJHIGAPDGBP;
					uint gLMELCHINHI = JPCDKDEOKMG.Item2.FJFJHNBDGDA.OKKOOLHAJIJ;
					uint num2 = JPCDKDEOKMG.Item2.FJFJHNBDGDA.GEHDGIPELJC;
					if (JPCDKDEOKMG.Item1.GMDCNGCFFBD())
					{
						num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(num);
						EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
						num2 = eOICOPLMKAL.LLAAIHEOMDD;
						gLMELCHINHI = eOICOPLMKAL.BOHJCMEPBHO;
					}
					POCPEMLBGHD.sprite = APCFNMEIDEM.NNFENNMHJME("Awatar", "Gacha", num, gLMELCHINHI);
					RectTransform rectTransform = OPNJPCNLMGK.GMBACJEEACH<RectTransform>("mTrans_None");
					if ((bool)rectTransform)
					{
						rectTransform.gameObject.BOCNBCKMHOI(num2 == 0);
					}
					Text text = OPNJPCNLMGK.GMBACJEEACH<Text>("mText_Num");
					if ((bool)text)
					{
						text.gameObject.BOCNBCKMHOI(num2 != 0);
						text.text = num2.ToString();
					}
				}

				private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
				{
					DALNIJFAHFB?.Invoke(this);
				}

				protected override void IBFLLHDMMKE()
				{
					UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
					base.IBFLLHDMMKE();
				}

				public void JHFBPLPLKDN(bool OKEGABHMGBD)
				{
					this.OKEGABHMGBD = OKEGABHMGBD;
				}

				public MPBHJABKFDP(RectTransform IIHMKDNGOAA)
					: base(IIHMKDNGOAA)
				{
					LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
					FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
					HNHNKMGCNLH = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Stage");
					MPIJNJIAOMB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Add");
					OBOEPKHJEBJ = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_None");
					HFIPFIJPNDL = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Avatar");
					POCPEMLBGHD = componentInChildren.GMBACJEEACH<Image>("mImage_Avatar");
					MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = PHKMMPGAKNC;
					LGLAGJDIDFC = HNHNKMGCNLH.AGKMMNILDEP();
					OPNJPCNLMGK = LGLAGJDIDFC.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
				}

				public void KFEHMMKEJLO(Action<MPBHJABKFDP> JJKNCOLEFOO)
				{
					DALNIJFAHFB = JJKNCOLEFOO;
				}
			}

			public class GIJCEKFBCIH
			{
				public FAKAOGGEFPN ELNACDAMPEL;

				public bool OKEGABHMGBD;

				public GIJCEKFBCIH()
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

			private ScrollListChild KLBACLOPOLP;

			private GIJCEKFBCIH AHNMOEFAFFN;

			private readonly List<MPBHJABKFDP> AKMCENJKBCC = new List<MPBHJABKFDP>();

			protected override void IBFLLHDMMKE()
			{
				AKMCENJKBCC.HIBOLFFMMNI();
				base.IBFLLHDMMKE();
			}

			[CompilerGenerated]
			private async void CEIHGHNJLAN(IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC)
			{
				if (EGEPAPIPAOE != null)
				{
					CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
					global::GCIKIDGGLHL<MLENBFBIHLE> gCIKIDGGLHL = await Singleton<JGOFFJBHLNJ>.Instance.CNBAKJNNDGB(EGEPAPIPAOE);
					CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
					if (gCIKIDGGLHL.FFLPOHGNOJL())
					{
						OOBMAFNFHCM();
					}
				}
			}

			protected override UniTask ABFGFMNBKDO()
			{
				OOBMAFNFHCM();
				return base.ABFGFMNBKDO();
			}

			public BEPICJMNGFB(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
				: base(IIHMKDNGOAA, NMMILDIJDLE)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
				KLBACLOPOLP = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpShowAvatar");
			}

			protected override UniTask HAPIHHEIADM()
			{
				return base.HAPIHHEIADM();
			}

			private void JEKDMGLINHG(MPBHJABKFDP BPNAMLNEDMJ)
			{
				FAKAOGGEFPN item = BPNAMLNEDMJ.MDOEPDEILIN.user;
				if (item == null || !AHNMOEFAFFN.OKEGABHMGBD || !item.GMDCNGCFFBD())
				{
					return;
				}
				List<uint> list = new List<uint>();
				foreach (MPBHJABKFDP item2 in AKMCENJKBCC)
				{
					if (item2.MDOEPDEILIN.avatar != null)
					{
						list.Add(Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(item2.MDOEPDEILIN.avatar.FJFJHNBDGDA.BJHIGAPDGBP));
					}
				}
				AMENCPODOPH.FBKOAPDFICO lCHDHKPOFMB = new AMENCPODOPH.FBKOAPDFICO(MMJNLDEKKJH: false, list, null, async (IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC) =>
				{
					if (EGEPAPIPAOE != null)
					{
						CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
						global::GCIKIDGGLHL<MLENBFBIHLE> gCIKIDGGLHL = await Singleton<JGOFFJBHLNJ>.Instance.CNBAKJNNDGB(EGEPAPIPAOE);
						CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
						if (gCIKIDGGLHL.FFLPOHGNOJL())
						{
							OOBMAFNFHCM();
						}
					}
				}, 5u, HOMJKCMHFCE.OEFJKLGKDEC(391088));
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMultiAssistChrDialog, lCHDHKPOFMB);
			}

			protected override void JCIJBBHKLCP()
			{
				if (JPCDKDEOKMG is GIJCEKFBCIH aHNMOEFAFFN)
				{
					AHNMOEFAFFN = aHNMOEFAFFN;
				}
			}

			public override void OOBMAFNFHCM()
			{
				if (AHNMOEFAFFN == null)
				{
					return;
				}
				FAKAOGGEFPN eLNACDAMPEL = AHNMOEFAFFN.ELNACDAMPEL;
				IList<GANMEJNIFLK> list = Singleton<JGOFFJBHLNJ>.Instance.GMGFEHPCGML(eLNACDAMPEL);
				if (list != null)
				{
					AKMCENJKBCC.HIBOLFFMMNI();
					for (int i = 0; i < 5; i++)
					{
						GANMEJNIFLK item = list.PIDHLKAKPIE(i);
						MPBHJABKFDP mPBHJABKFDP = new MPBHJABKFDP(KLBACLOPOLP.AGKMMNILDEP());
						mPBHJABKFDP.PKBKGFGNFBL((AHNMOEFAFFN.ELNACDAMPEL, item));
						mPBHJABKFDP.JHFBPLPLKDN(AHNMOEFAFFN.OKEGABHMGBD);
						mPBHJABKFDP.OOBMAFNFHCM();
						mPBHJABKFDP.KFEHMMKEJLO(JEKDMGLINHG);
						AKMCENJKBCC.Add(mPBHJABKFDP);
					}
				}
			}
		}

		private class AGJEKADAJHJ : global::ONKMKGKDLOA<object>
		{
			public class DHDLLIOOLMI
			{
				public FAKAOGGEFPN ELNACDAMPEL;

				public bool OKEGABHMGBD;

				public DHDLLIOOLMI()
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

			private LuaBindingNew EBPOFLJGDIC;

			private Text DCLHIBHKHKB;

			private Text EGGFMCMCMOK;

			private GFButton ENKGPNDIGAF;

			private RectTransform HCCCMKBBEIF;

			private RectTransform ODNBEEMCBEE;

			private RectTransform MPIJNJIAOMB;

			private Image KBOMECPGLAN;

			private RectTransform JIJLMMLGKLI;

			private RectTransform ENDPNGAIIKP;

			private RectTransform KEHGLNKGCKO;

			private RectTransform OFCBCPLJACP;

			private RectTransform KOEPMCAHDIM;

			private FAKAOGGEFPN OOOGHJHIOOK;

			private bool OKEGABHMGBD;

			[CompilerGenerated]
			private void GEKIGBCCMOG(int FBALCCPOKGO)
			{
				if (FBALCCPOKGO.PDGJBGCPCDD())
				{
					OOBMAFNFHCM();
				}
			}

			protected override UniTask HAPIHHEIADM()
			{
				return base.HAPIHHEIADM();
			}

			private void MKHADMCDEGJ()
			{
				if (OOOGHJHIOOK == null)
				{
					return;
				}
				uint num = Singleton<AccountNetCmdHandler>.Instance.IMLADKEHKMC();
				for (int i = 0; i < ODNBEEMCBEE.childCount; i++)
				{
					Transform child = ODNBEEMCBEE.GetChild(i);
					Transform aAKDAINNPBB = child.Find("Trans_No");
					Transform transform = child.Find("Trans_Img_Icon");
					AOIKLDHDCKF dataById = LKPKEOCIFAI.DCJPLGCDMPG.GetDataById(OOOGHJHIOOK.IJDGGJOLAAM.PIDHLKAKPIE(i, 0u), ignoreEmpty: true);
					if (dataById == null || dataById.BJHIGAPDGBP == num)
					{
						aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: true);
						transform.KJKHOEOBEPE(JLDANEKNAAH: false);
						continue;
					}
					Image component = transform.GetComponent<Image>();
					if (!string.IsNullOrWhiteSpace(dataById.HJANMMINPGN))
					{
						component.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById.HJANMMINPGN);
					}
					aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
					transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}

			public AGJEKADAJHJ(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
				: base(IIHMKDNGOAA, NMMILDIJDLE)
			{
				EBPOFLJGDIC = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
				DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
				EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
				ENKGPNDIGAF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BadgeIcon");
				HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
				ODNBEEMCBEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BottomGrpBadge");
				MPIJNJIAOMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Add");
				KBOMECPGLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_TopIcon");
				JIJLMMLGKLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotConnected");
				ENDPNGAIIKP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Badge");
				KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
				OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
				KOEPMCAHDIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mInput_Badge");
				MHCKECCEIAH.DCCGIKDBLPO(ENKGPNDIGAF).onClick = ADLLGNHHPHB;
			}

			[CompilerGenerated]
			private void GFNIIJECEAC(string BELCNPIMCGB)
			{
				Singleton<AccountNetCmdHandler>.Instance.BIJLLHAGPGP(uint.Parse(BELCNPIMCGB), (int FBALCCPOKGO) =>
				{
					if (FBALCCPOKGO.PDGJBGCPCDD())
					{
						OOBMAFNFHCM();
					}
				});
				MHCKECCEIAH.MEHAAEBGLAJ(180014);
			}

			protected override UniTask ABFGFMNBKDO()
			{
				OOBMAFNFHCM();
				return base.ABFGFMNBKDO();
			}

			public override void OOBMAFNFHCM()
			{
				if (OOOGHJHIOOK != null)
				{
					MPIJNJIAOMB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					ENDPNGAIIKP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					JIJLMMLGKLI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					KEHGLNKGCKO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					OFCBCPLJACP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
					if (OKEGABHMGBD && OOOGHJHIOOK.GMDCNGCFFBD())
					{
						ENKGPNDIGAF.NPHPGCCJMMO(JLDANEKNAAH: true);
						EBPOFLJGDIC.NPKPGKBHBGG(KOEPMCAHDIM);
					}
					else
					{
						ENKGPNDIGAF.NPHPGCCJMMO(JLDANEKNAAH: false);
						EBPOFLJGDIC.PDAHHMNDOGJ(KOEPMCAHDIM);
					}
					uint num = Singleton<AccountNetCmdHandler>.Instance.IMLADKEHKMC();
					if (OOOGHJHIOOK.CKENMDODMMH != 0 && OOOGHJHIOOK.CKENMDODMMH != num)
					{
						ENDPNGAIIKP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
						OFCBCPLJACP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					}
					else if (OKEGABHMGBD && OOOGHJHIOOK.GMDCNGCFFBD())
					{
						MPIJNJIAOMB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
						KEHGLNKGCKO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					}
					else
					{
						JIJLMMLGKLI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					}
					if (OKEGABHMGBD && OOOGHJHIOOK.CKENMDODMMH != 0 && OOOGHJHIOOK.GMDCNGCFFBD() && Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.PlayerInfo))
					{
						HCCCMKBBEIF.transform.parent.gameObject.SetActive(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(36u) != 0);
					}
					else
					{
						HCCCMKBBEIF.transform.parent.gameObject.SetActive(value: false);
					}
					HFKFMFLFOEL();
					MKHADMCDEGJ();
				}
			}

			private void ADLLGNHHPHB(GameObject PJIBLJBPEAO)
			{
				if (OOOGHJHIOOK == null)
				{
					return;
				}
				uint aEKPKNMDGKC = OOOGHJHIOOK.CKENMDODMMH;
				if (OOOGHJHIOOK.CKENMDODMMH == 0)
				{
					aEKPKNMDGKC = Singleton<AccountNetCmdHandler>.Instance.IMLADKEHKMC();
				}
				FPHIBFOFFFH.MGMOAIGJEJK lCHDHKPOFMB = new FPHIBFOFFFH.MGMOAIGJEJK
				{
					NJJGBKBEEOJ = (string BELCNPIMCGB) =>
					{
						Singleton<AccountNetCmdHandler>.Instance.BIJLLHAGPGP(uint.Parse(BELCNPIMCGB), (int FBALCCPOKGO) =>
						{
							if (FBALCCPOKGO.PDGJBGCPCDD())
							{
								OOBMAFNFHCM();
							}
						});
						MHCKECCEIAH.MEHAAEBGLAJ(180014);
					},
					AEKPKNMDGKC = aEKPKNMDGKC
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonMedalModifyPanel, lCHDHKPOFMB);
			}

			protected override void JCIJBBHKLCP()
			{
				if (JPCDKDEOKMG is DHDLLIOOLMI dHDLLIOOLMI)
				{
					OOOGHJHIOOK = dHDLLIOOLMI.ELNACDAMPEL;
					OKEGABHMGBD = dHDLLIOOLMI.OKEGABHMGBD;
				}
			}

			private void HFKFMFLFOEL()
			{
				if (OOOGHJHIOOK != null)
				{
					AOIKLDHDCKF dataById = LKPKEOCIFAI.DCJPLGCDMPG.GetDataById(OOOGHJHIOOK.CKENMDODMMH);
					DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
					KBOMECPGLAN.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", dataById.HJANMMINPGN);
					OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.IHCHOJFOAAJ);
					if (dataById2 != null)
					{
						EGGFMCMCMOK.text = dataById2.HPIFBBHAPHL.EFBNCCHMFCE;
					}
				}
			}
		}

		private enum PMAKAKCHGND
		{
			GunList,
			Badge
		}

		private class PGDODAFIJMI : global::IEHFMHJIOKH<(FAKAOGGEFPN user, JNGHCLDEGDI elem)>
		{
			private readonly PJNPACGBAKN MDBIHKKILOB;

			private Action<PGDODAFIJMI> DALNIJFAHFB;

			public override void OOBMAFNFHCM()
			{
				if (JPCDKDEOKMG.Item2 == null || JPCDKDEOKMG.Item2.LKOCAJICBBD == null)
				{
					MDBIHKKILOB.ODFPNIBMLGC(JCKLKPMBLED: true);
					return;
				}
				GBFPBLJIDCP gBFPBLJIDCP = JPCDKDEOKMG.Item2.LKOCAJICBBD;
				uint num = gBFPBLJIDCP.BJHIGAPDGBP;
				uint jJDBINEHHEK = gBFPBLJIDCP.CBLHHMLLKCE;
				uint gLMELCHINHI = gBFPBLJIDCP.OKKOOLHAJIJ;
				if (JPCDKDEOKMG.Item1.GMDCNGCFFBD())
				{
					if (!Singleton<JPNCPBHPNLA>.Instance.ABGIKLLMCNP(num))
					{
						num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(num);
						EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
						jJDBINEHHEK = eOICOPLMKAL.JJDBINEHHEK;
						gLMELCHINHI = eOICOPLMKAL.BOHJCMEPBHO;
					}
					else if (gBFPBLJIDCP.BOFNDDFNGMD == 0)
					{
						num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(num);
						EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
						jJDBINEHHEK = eOICOPLMKAL2.JJDBINEHHEK;
						gLMELCHINHI = eOICOPLMKAL2.BOHJCMEPBHO;
					}
					else
					{
						EOICOPLMKAL eOICOPLMKAL3 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
						jJDBINEHHEK = eOICOPLMKAL3.JJDBINEHHEK;
						gLMELCHINHI = eOICOPLMKAL3.BOHJCMEPBHO;
					}
				}
				MDBIHKKILOB.ODFPNIBMLGC(JCKLKPMBLED: false);
				MDBIHKKILOB.PKBKGFGNFBL(num, jJDBINEHHEK, gLMELCHINHI);
			}

			private void LFOBCGNGCPB()
			{
				DALNIJFAHFB?.Invoke(this);
			}

			protected override void IBFLLHDMMKE()
			{
				UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
				base.IBFLLHDMMKE();
			}

			public void KFEHMMKEJLO(Action<PGDODAFIJMI> JJKNCOLEFOO)
			{
				DALNIJFAHFB = JJKNCOLEFOO;
			}

			public PGDODAFIJMI(RectTransform IIHMKDNGOAA)
				: base(IIHMKDNGOAA)
			{
				MDBIHKKILOB = new PJNPACGBAKN(IIHMKDNGOAA);
				MDBIHKKILOB.FKMOPLFDHKC(LFOBCGNGCPB);
			}
		}

		private class CGBONIBEAMJ : global::HOPHDNMHBOE<FAKAOGGEFPN>
		{
			private GFButton EEIHFOFFODA;

			private RectTransform MPIJNJIAOMB;

			private RectTransform JIJLMMLGKLI;

			private Action<CGBONIBEAMJ> DALNIJFAHFB;

			private bool OKEGABHMGBD;

			protected override void IBFLLHDMMKE()
			{
				UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
				base.IBFLLHDMMKE();
			}

			[CompilerGenerated]
			private void GANEDFLGDCF(GameObject PJIBLJBPEAO)
			{
				LFOBCGNGCPB();
			}

			public void JHFBPLPLKDN(bool OKEGABHMGBD)
			{
				this.OKEGABHMGBD = OKEGABHMGBD;
			}

			public override void OOBMAFNFHCM()
			{
				JIJLMMLGKLI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				MPIJNJIAOMB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
				if (JPCDKDEOKMG != null)
				{
					if (OKEGABHMGBD && JPCDKDEOKMG.GMDCNGCFFBD())
					{
						MPIJNJIAOMB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					}
					else
					{
						JIJLMMLGKLI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
					}
					EEIHFOFFODA.interactable = OKEGABHMGBD && JPCDKDEOKMG.GMDCNGCFFBD();
				}
			}

			private void LFOBCGNGCPB()
			{
				DALNIJFAHFB?.Invoke(this);
			}

			public void KFEHMMKEJLO(Action<CGBONIBEAMJ> JJKNCOLEFOO)
			{
				DALNIJFAHFB = JJKNCOLEFOO;
			}

			public CGBONIBEAMJ(RectTransform IIHMKDNGOAA)
				: base(IIHMKDNGOAA)
			{
				LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
				EEIHFOFFODA = componentInChildren.GMBACJEEACH<GFButton>("mBtn_AssistAvatarState");
				MPIJNJIAOMB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Add");
				JIJLMMLGKLI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_NotConnected");
				MHCKECCEIAH.DCCGIKDBLPO(EEIHFOFFODA).onClick = (GameObject PJIBLJBPEAO) =>
				{
					LFOBCGNGCPB();
				};
			}
		}

		[CompilerGenerated]
		private sealed class APJNFHPKAGF
		{
			public uint day;

			public GANNIOGMPGP _003C_003E4__this;

			public APJNFHPKAGF()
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

			internal void IKNEACJCAJD(object param)
			{
				_003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
				if (_003C_003E4__this.GKNHDPAPOPK.IBNKKCGBOPB == day)
				{
					_003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(480005));
					return;
				}
				Singleton<AccountNetCmdHandler>.Instance.IFBNBGIHGBC(day, (int FBALCCPOKGO) =>
				{
					_003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
					if (FBALCCPOKGO.PDGJBGCPCDD())
					{
						if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UICommonBirthModifyPanel))
						{
							Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonBirthModifyPanel);
						}
						_003C_003E4__this.BONFHIPMKBP.text = _003C_003E4__this.GKNHDPAPOPK.HGFOGNLENJN;
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(480004));
						Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
					}
				});
			}
		}

		[CompilerGenerated]
		private sealed class CDLPOCECJAK
		{
			public string nickName;

			public GANNIOGMPGP _003C_003E4__this;

			public CDLPOCECJAK()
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

			internal void ENINHBFENII(int ret)
			{
				if (ret == -1000001)
				{
					if (string.IsNullOrEmpty(nickName))
					{
						_003C_003E4__this.KHGHOLHKKCM.text = _003C_003E4__this.GKNHDPAPOPK.MOLMKCBPIAH;
						return;
					}
					_003C_003E4__this.KHGHOLHKKCM.text = "<color=#317FAB>" + nickName + "</color>(" + _003C_003E4__this.GKNHDPAPOPK.MOLMKCBPIAH + ")";
				}
			}
		}

		[CompilerGenerated]
		private sealed class FLHFIFEIJCM
		{
			public GANNIOGMPGP _003C_003E4__this;

			public DOIIAGHEEMJ.HCPFKKDOMCF type;

			internal void HCGDNKAIAJB(int ret)
			{
				_003C_003E4__this.BNLLKIMMOEI(ret, (int)type);
			}

			public FLHFIFEIJCM()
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

		private LuaBindingNew EBPOFLJGDIC;

		private Text CDOMPHMGAAG;

		private Text HKGEAEODPCE;

		private Text KHGHOLHKKCM;

		private Text INHJIBPFNFH;

		private Text ALECGJNLLNK;

		private Text MDPHBEDHNFI;

		private Text JIPMHEBILAI;

		private GFButton IMMJGMBKNAO;

		private GFButton DGOHFECENBN;

		private RectTransform DMPDKEKGHHN;

		private GFButton BBFLFFAIFLJ;

		private GFButton MGFBBOHDJHF;

		private GFButton GOGCHMMACAI;

		private GFButton EEFLDIIPHGP;

		private GFButton FEHCKGIIEDH;

		private RectTransform HCCCMKBBEIF;

		private ScrollListChild NPOKMAKLLFI;

		private ScrollListChild OEOABNGPAHJ;

		private ScrollListChild MDCAACKOMGO;

		private RectTransform MEANAFGDPHG;

		private RectTransform DGFDIIBPONP;

		private RectTransform JIEEHKMIFKB;

		private RectTransform GGINKFLEAFM;

		private RectTransform KMKDAAMDCAD;

		private RectTransform LLGDBAECAJF;

		private RectTransform HBNAAACHOMF;

		private Text BONFHIPMKBP;

		private GFButton CICDKCLDDIJ;

		private RectTransform JJGICLFADDA;

		private ScrollListChild CCAFADHOAGH;

		private ScrollListChild DLMFKKCCHIK;

		private Text OJELFINIIEG;

		private Text KJNEGEKADLI;

		private GFButton EIDEMCNCNAI;

		private Animator EOBHELMIIEL;

		private RectTransform GELIECPAKPP;

		private RectTransform IAPPMOJIJJG;

		private RectTransform INOOECPJHDK;

		private RectTransform MBMCIEDOFJP;

		private RectTransform ENJNKKJMMBN;

		private Text OAEBBFIHMBP;

		private Text KBGAOJCGPIG;

		private RectTransform MEPDEMDMCID;

		private Image FDDLDACIDGD;

		private Image MOHKCLFLJLD;

		private Image DMDLIIKKNOC;

		private CanvasGroup MDNNNDGCABI;

		private RectTransform JEEBKGDBFLK;

		private Text DPPFIJDJEGD;

		private RectTransform GJOIGHIPMMB;

		private RectTransform HDLKAGDGIDC;

		private ScrollListChild BNMHIDIPLCJ;

		private RectTransform EDKEEJDENEL;

		private Text DLLAPLAFEGB;

		private RectTransform LCNEBJEJALH;

		private RectTransform PCPPMIJBDJJ;

		private Image AHCBHNIGGPA;

		private Text FHOFOCLMMOA;

		private RectTransform JDKDPGPBBDI;

		private readonly global::FDLHGNGBFGG<FCIOAMHJMGM, PMAKAKCHGND, object> EMFOPHCGEEF = new global::FDLHGNGBFGG<FCIOAMHJMGM, PMAKAKCHGND, object>();

		private readonly List<PGDODAFIJMI> KDKLBAHOOJH = new List<PGDODAFIJMI>();

		private readonly List<CGBONIBEAMJ> GCKGENBENDP = new List<CGBONIBEAMJ>();

		private readonly OLDEEANKNNL KAPPPNFJGGM;

		private readonly HGCHPJOHMAA BDJGNACBIFC;

		private readonly List<BOFNPIFOCII> AANHPAKHNBN = new List<BOFNPIFOCII>();

		private RolePublicCmdData GKNHDPAPOPK;

		private bool OKEGABHMGBD;

		private readonly Color EAHKBKGCABO = new Color(OGHFECDKBND.KOEGBLJCBEI.r, OGHFECDKBND.KOEGBLJCBEI.g, OGHFECDKBND.KOEGBLJCBEI.b, 0.423f);

		private readonly Transform NFHALMMMLNB;

		private LJGLOPFEINF DICJINLHDHM;

		private uint BINOGPENJGJ => Singleton<AccountNetCmdHandler>.Instance.NIKEECHJPLN();

		private uint ABLGBKCNDAO => Singleton<AccountNetCmdHandler>.Instance.LPJBPGMHPIG();

		private uint AFBAFAKPKBD => Singleton<AccountNetCmdHandler>.Instance.AFHPCPOLGHK();

		public void JHFBPLPLKDN(bool OKEGABHMGBD)
		{
			this.OKEGABHMGBD = OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD();
		}

		public override void AKPGFBCHOBE()
		{
			EOBHELMIIEL.ResetTrigger("FadeIn");
			EOBHELMIIEL.SetTrigger("FadeOut");
		}

		private void OOBLBIHLJJB()
		{
			if (GKNHDPAPOPK != null)
			{
				BNMHIDIPLCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint jJDBINEHHEK = KFFABGLBALF.PKEDMIHHDJI(GKNHDPAPOPK.LGCGKHFJGIK);
				DICJINLHDHM.DLLKBLONLCE(jJDBINEHHEK);
			}
		}

		public GANNIOGMPGP(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			EBPOFLJGDIC = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
			CDOMPHMGAAG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UID");
			HKGEAEODPCE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_RemarksName");
			KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
			INHJIBPFNFH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvNum");
			ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
			MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
			JIPMHEBILAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign");
			IMMJGMBKNAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Copy");
			DGOHFECENBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Btn_Remark");
			BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
			MGFBBOHDJHF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sign");
			GOGCHMMACAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RootAvatar");
			EEFLDIIPHGP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RootBadge");
			FEHCKGIIEDH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Query");
			NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
			OEOABNGPAHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReputationTitle");
			MDCAACKOMGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSetDay");
			HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			MEANAFGDPHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpGunList");
			JIEEHKMIFKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointGunList");
			DGFDIIBPONP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBadge");
			GGINKFLEAFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointBadge");
			KMKDAAMDCAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_Follow");
			LLGDBAECAJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_MonthCard");
			HBNAAACHOMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReputationNo");
			BONFHIPMKBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Birthday");
			CICDKCLDDIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BirthDay");
			JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
			DMPDKEKGHHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SignIcon");
			EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
			GELIECPAKPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoReputation");
			IAPPMOJIJJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReputationTitle");
			INOOECPJHDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unite");
			MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
			ENJNKKJMMBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ex");
			MEANAFGDPHG.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			DGFDIIBPONP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			CCAFADHOAGH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChildItem_AssistAvatar");
			DLMFKKCCHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AssistAdd");
			OJELFINIIEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemHave");
			KJNEGEKADLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemCost");
			OAEBBFIHMBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UniteNum");
			KBGAOJCGPIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HeroModeProgress");
			MEPDEMDMCID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HeroModeIcon");
			EIDEMCNCNAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AssistReceive");
			FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
			MOHKCLFLJLD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BackgroundL");
			DMDLIIKKNOC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BackgroundR");
			MDNNNDGCABI = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mGroup_Root");
			JEEBKGDBFLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MythicHard");
			DPPFIJDJEGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MythicStar");
			GJOIGHIPMMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MythicEmpty");
			HDLKAGDGIDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MythicLv");
			BNMHIDIPLCJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_OutfitCollection");
			LCNEBJEJALH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mInput_Avatar");
			AHCBHNIGGPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EndlessTower");
			FHOFOCLMMOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EndlessTowerRank");
			PCPPMIJBDJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EndlessTower");
			JDKDPGPBBDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBirthday");
			EDKEEJDENEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPSN");
			DLLAPLAFEGB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PSNId");
			NFHALMMMLNB = EIDEMCNCNAI.transform.Find("Root/Trans_RedPoint");
			MHCKECCEIAH.DCCGIKDBLPO(GOGCHMMACAI).onClick = KJHLAAMEKBL;
			MHCKECCEIAH.DCCGIKDBLPO(EEFLDIIPHGP).onClick = CKAMKIDAMIB;
			MHCKECCEIAH.DCCGIKDBLPO(IMMJGMBKNAO).onClick = DNCKFFFFBIO;
			MHCKECCEIAH.DCCGIKDBLPO(DGOHFECENBN).onClick = LFEPPKIDEAF;
			MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = PFAOCBKONBI;
			MHCKECCEIAH.DCCGIKDBLPO(MGFBBOHDJHF).onClick = KDNIKPGAAEF;
			MHCKECCEIAH.DCCGIKDBLPO(EIDEMCNCNAI).onClick = FIDFCPPFDPF;
			MHCKECCEIAH.DCCGIKDBLPO(CICDKCLDDIJ).onClick = LFGEIJMDJKE;
			MHCKECCEIAH.DCCGIKDBLPO(FEHCKGIIEDH).onClick = CNJEBLFBKNB;
			EMFOPHCGEEF.LPJIKLHNGFA(BCFICEBDKGB, OAHHLCAIPAH);
			EMFOPHCGEEF.EKOJJODBGMG(FHPCMIODCGH);
			RectTransform iIHMKDNGOAA = NPOKMAKLLFI.AGKMMNILDEP();
			KAPPPNFJGGM = new OLDEEANKNNL(iIHMKDNGOAA);
			KAPPPNFJGGM.OFGHPEHAJFA(NIAEDPLPIOK);
			RectTransform iIHMKDNGOAA2 = OEOABNGPAHJ.AGKMMNILDEP();
			BDJGNACBIFC = new HGCHPJOHMAA();
			BDJGNACBIFC.AEDKECELCOJ(iIHMKDNGOAA2);
			BDJGNACBIFC.AEODKCAPBCM(NMBFAHLNFFF: false);
			DICJINLHDHM = new LJGLOPFEINF(BNMHIDIPLCJ.JBJILGPFMHJ());
			Singleton<MessageSystemEx>.Instance.AddListener(9011u, DLONKJNNIJF);
		}

		[CompilerGenerated]
		private void KEOGKFJDNEA(string BELCNPIMCGB)
		{
			DHKANLEIBBF(BELCNPIMCGB, DOIIAGHEEMJ.HCPFKKDOMCF.Sign);
		}

		private void NJFKBFIMNLP()
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.ACLCABNIBIL;
			if (repeatedField.Count == 2)
			{
				uint num = repeatedField[0];
				uint num2 = repeatedField[1];
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
				if (dataById == null)
				{
					return;
				}
				FDDLDACIDGD.sprite = APCFNMEIDEM.JJGIPFFFDLA(dataById.HJANMMINPGN);
				uint num3 = Singleton<JGOFFJBHLNJ>.Instance.PGLEBAJPLKF * num2;
				long num4 = LKPKEOCIFAI.NFHGNKKDPII.MEOCOOJJPJI * num2;
				OJELFINIIEG.text = num3.ToString();
				KJNEGEKADLI.text = "/" + num4;
			}
			bool eCACABAAFDJ = Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.PlayerInfo) && Singleton<JGOFFJBHLNJ>.Instance.DCJCLCLFKEO();
			NFHALMMMLNB.gameObject.BOCNBCKMHOI(eCACABAAFDJ);
		}

		private void LFEPPKIDEAF(GameObject PJIBLJBPEAO)
		{
			if (GKNHDPAPOPK == null || !Singleton<AccountNetCmdHandler>.Instance.KCMCEAAIPKH(DPEHEKJACDO.ModName, HOCFLLMOHIJ: true))
			{
				return;
			}
			if (OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD())
			{
				string aEKPKNMDGKC = "";
				if (!string.IsNullOrEmpty(GKNHDPAPOPK.MOLMKCBPIAH))
				{
					aEKPKNMDGKC = GKNHDPAPOPK.MOLMKCBPIAH;
				}
				PIHFLPPAFDM.GAPNAOCHGIF gAPNAOCHGIF = new PIHFLPPAFDM.GAPNAOCHGIF();
				gAPNAOCHGIF.AEKPKNMDGKC = aEKPKNMDGKC;
				gAPNAOCHGIF.NJJGBKBEEOJ = (string BELCNPIMCGB) =>
				{
					DHKANLEIBBF(BELCNPIMCGB, DOIIAGHEEMJ.HCPFKKDOMCF.Name);
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSelfModifyPanel, gAPNAOCHGIF);
			}
			else
			{
				IIHFPFHDLIN iIHFPFHDLIN = new IIHFPFHDLIN();
				iIHFPFHDLIN.ELFGOJGEBLJ = (int)LKPKEOCIFAI.LLICJMKAENC.GHEPALAHGDK;
				iIHFPFHDLIN.HPNJLGMHKAB = LPAEFPEIOOO;
				iIHFPFHDLIN.FPPBIBCLBAP = GKNHDPAPOPK.IOAGMPDHOMG;
				iIHFPFHDLIN.KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(391046);
				iIHFPFHDLIN.LOHCILLPBHG = false;
				iIHFPFHDLIN.JAFNBAJNEPD = true;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderNameModifyDialogV2, iIHFPFHDLIN);
			}
		}

		private void LJJKLFEHJHL()
		{
			KDKLBAHOOJH.HIBOLFFMMNI();
			GCKGENBENDP.HIBOLFFMMNI();
			FAKAOGGEFPN fAKAOGGEFPN = GKNHDPAPOPK.OJMMBKNFBDC;
			IList<JNGHCLDEGDI> list = Singleton<JGOFFJBHLNJ>.Instance.PDHAFFCEFHD(fAKAOGGEFPN);
			if (list == null || Singleton<JGOFFJBHLNJ>.Instance.GMGFEHPCGML(fAKAOGGEFPN) == null)
			{
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				JNGHCLDEGDI jNGHCLDEGDI = list.PIDHLKAKPIE(i);
				if (jNGHCLDEGDI == null)
				{
					RectTransform rectTransform = DLMFKKCCHIK.AGKMMNILDEP();
					rectTransform.gameObject.SetActive(value: true);
					CGBONIBEAMJ cGBONIBEAMJ = new CGBONIBEAMJ(rectTransform);
					cGBONIBEAMJ.PKBKGFGNFBL(fAKAOGGEFPN);
					cGBONIBEAMJ.JHFBPLPLKDN(OKEGABHMGBD);
					cGBONIBEAMJ.OOBMAFNFHCM();
					cGBONIBEAMJ.KFEHMMKEJLO(GCNDHOJKEOH);
					GCKGENBENDP.Add(cGBONIBEAMJ);
				}
				else
				{
					PGDODAFIJMI pGDODAFIJMI = new PGDODAFIJMI(CCAFADHOAGH.AGKMMNILDEP());
					pGDODAFIJMI.PKBKGFGNFBL((fAKAOGGEFPN, jNGHCLDEGDI));
					pGDODAFIJMI.OOBMAFNFHCM();
					pGDODAFIJMI.KFEHMMKEJLO(CGCKOJPMMEJ);
					pGDODAFIJMI.FCHGPGONDMM(KGLHBNLBMMA: true);
					KDKLBAHOOJH.Add(pGDODAFIJMI);
				}
			}
			NJFKBFIMNLP();
			FEHCKGIIEDH.gameObject.BOCNBCKMHOI(OKEGABHMGBD && fAKAOGGEFPN.GMDCNGCFFBD());
		}

		protected override void JCIJBBHKLCP()
		{
			GKNHDPAPOPK = (RolePublicCmdData)JPCDKDEOKMG;
			OKEGABHMGBD = GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD();
			if (GKNHDPAPOPK.KAPPEHLAOFG == 0)
			{
				GKNHDPAPOPK.KAPPEHLAOFG = AFBAFAKPKBD;
			}
			OADGOGNLLFG();
		}

		private void BCIGLPDPGCI()
		{
			if (GKNHDPAPOPK == null)
			{
				return;
			}
			string text = GKNHDPAPOPK.PDHMHNHKIIP;
			if (!string.IsNullOrEmpty(text))
			{
				text = Regex.Replace(text, "<quad[^>]*", " ");
			}
			if (string.IsNullOrEmpty(text))
			{
				JIPMHEBILAI.text = HOMJKCMHFCE.OEFJKLGKDEC(100013);
				JIPMHEBILAI.color = EAHKBKGCABO;
				return;
			}
			try
			{
				JIPMHEBILAI.text = text;
				JIPMHEBILAI.color = OGHFECDKBND.AEGHICAGGAE;
			}
			catch (Exception message)
			{
				Debug.LogError(message);
				JIPMHEBILAI.text = HOMJKCMHFCE.OEFJKLGKDEC(100013);
				JIPMHEBILAI.color = EAHKBKGCABO;
			}
		}

		private void PJMONLBEIME()
		{
			if (GKNHDPAPOPK.OJMMBKNFBDC.KMBKBHEANKH == null || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= GKNHDPAPOPK.OJMMBKNFBDC.KMBKBHEANKH.CMOLOLMDHBF)
			{
				MEPDEMDMCID.KJKHOEOBEPE(JLDANEKNAAH: false);
				KBGAOJCGPIG.text = "-";
			}
			else
			{
				MEPDEMDMCID.KJKHOEOBEPE(JLDANEKNAAH: true);
				KBGAOJCGPIG.text = $"{Mathf.RoundToInt(GKNHDPAPOPK.OJMMBKNFBDC.KMBKBHEANKH.NAEJIDJEDKH * 100f)}%";
			}
		}

		public void PJOKFJAKDKA()
		{
			EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		}

		private void KOBCIPOBGEE()
		{
			JDENBPILABA jDENBPILABA = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO();
			uint num = 0u;
			if (jDENBPILABA != null)
			{
				num = jDENBPILABA.PHFCPKNENHD;
			}
			if (!GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD())
			{
				if (GKNHDPAPOPK.OJMMBKNFBDC.ACGDJJFPCCH != null)
				{
					uint num2 = GKNHDPAPOPK.OJMMBKNFBDC.ACGDJJFPCCH.PHFCPKNENHD;
					uint num3 = GKNHDPAPOPK.OJMMBKNFBDC.ACGDJJFPCCH.CEMLMEJLBMA;
					if (num3 == 0 || num != num2)
					{
						ENJNKKJMMBN.KJKHOEOBEPE(JLDANEKNAAH: false);
						MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: false);
						OAEBBFIHMBP.text = "-";
					}
					else
					{
						ENJNKKJMMBN.KJKHOEOBEPE(GKNHDPAPOPK.OJMMBKNFBDC.ACGDJJFPCCH.OEEANKAJDLH);
						MBMCIEDOFJP.KJKHOEOBEPE(!GKNHDPAPOPK.OJMMBKNFBDC.ACGDJJFPCCH.OEEANKAJDLH);
						OAEBBFIHMBP.text = num3.ToString();
					}
				}
				return;
			}
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.UniteBattle);
			int num4 = Singleton<KILGDGPEMBF>.Instance.KHKMMMPFIJG();
			if (!flag || num4 == 0)
			{
				ENJNKKJMMBN.KJKHOEOBEPE(JLDANEKNAAH: false);
				MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: false);
				OAEBBFIHMBP.text = "-";
				return;
			}
			int num5 = Singleton<KILGDGPEMBF>.Instance.LKKCGHJFOKJ();
			if (Singleton<KILGDGPEMBF>.Instance.PLCOCACAEEC() && num5 > 0)
			{
				OAEBBFIHMBP.text = num5.ToString();
				ENJNKKJMMBN.KJKHOEOBEPE(JLDANEKNAAH: true);
				MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				OAEBBFIHMBP.text = num4.ToString();
				ENJNKKJMMBN.KJKHOEOBEPE(JLDANEKNAAH: false);
				MBMCIEDOFJP.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}

		private void DLONKJNNIJF(DNJBEJGCEKM DKMPBDOFJNA)
		{
			HBHNKIMMHJF(Singleton<JEPOOGBMJDN>.Instance.HGNOIPHKEGH());
		}

		public void CLNOLDBJLKN()
		{
			GGINKFLEAFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			KAPPPNFJGGM.LIECKMJFODD(BLMAOJBOADE: false);
			NFHALMMMLNB.KJKHOEOBEPE(JLDANEKNAAH: false);
			HCCCMKBBEIF.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private global::ONKMKGKDLOA<object> BCFICEBDKGB(PMAKAKCHGND IEILGMKCPBD)
		{
			return IEILGMKCPBD switch
			{
				PMAKAKCHGND.GunList => (global::ONKMKGKDLOA<object>)new BEPICJMNGFB(MEANAFGDPHG, CIKOMNEDFOD), 
				PMAKAKCHGND.Badge => new AGJEKADAJHJ(DGFDIIBPONP, CIKOMNEDFOD), 
				_ => throw new ArgumentOutOfRangeException("tab", IEILGMKCPBD, null), 
			};
		}

		private void JANLHDPAOBM()
		{
			for (int i = 0; i <= 4; i++)
			{
				BOFNPIFOCII bOFNPIFOCII = null;
				if (i >= AANHPAKHNBN.Count)
				{
					bOFNPIFOCII = new BOFNPIFOCII();
					RectTransform iIHMKDNGOAA = MDCAACKOMGO.AGKMMNILDEP();
					bOFNPIFOCII.JFMPBAPKJHD(iIHMKDNGOAA);
					AANHPAKHNBN.Add(bOFNPIFOCII);
				}
				else
				{
					bOFNPIFOCII = AANHPAKHNBN.get_Item(i);
				}
				int num = 0;
				string hJANMMINPGN = LKPKEOCIFAI.CBJLLPDEMMA.GetDataById(i + 1).HJANMMINPGN;
				num = (int)GKNHDPAPOPK.AFNFAGEHPKM.PIDHLKAKPIE(i, 0u);
				bOFNPIFOCII.PKBKGFGNFBL(num, hJANMMINPGN);
			}
		}

		private void CKAMKIDAMIB(GameObject PJIBLJBPEAO)
		{
			if (EMFOPHCGEEF.MEHMEIGAFLP != PMAKAKCHGND.Badge)
			{
				EMFOPHCGEEF.CPOEGDGBKNB(PMAKAKCHGND.Badge);
			}
		}

		private void PFAOCBKONBI(GameObject PJIBLJBPEAO)
		{
			if (GKNHDPAPOPK != null)
			{
				uint aEKPKNMDGKC = GKNHDPAPOPK.MDEGFOMNGGA;
				if (GKNHDPAPOPK.MDEGFOMNGGA == 0)
				{
					aEKPKNMDGKC = BINOGPENJGJ;
				}
				BOMJICLFGNB.OIEHENHOGHG oIEHENHOGHG = new BOMJICLFGNB.OIEHENHOGHG();
				oIEHENHOGHG.NJJGBKBEEOJ = (string BELCNPIMCGB) =>
				{
					DHKANLEIBBF(BELCNPIMCGB, DOIIAGHEEMJ.HCPFKKDOMCF.Reputation);
					MHCKECCEIAH.MEHAAEBGLAJ(180014);
				};
				oIEHENHOGHG.AEKPKNMDGKC = aEKPKNMDGKC;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonReputationModifyPanel, oIEHENHOGHG);
			}
		}

		protected override void IBFLLHDMMKE()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(9011u, DLONKJNNIJF);
			KDKLBAHOOJH.HIBOLFFMMNI();
			GCKGENBENDP.HIBOLFFMMNI();
			EMFOPHCGEEF.GCOIBHGFMOC();
			BDJGNACBIFC.MHEEICBDOEE();
			KAPPPNFJGGM.MHEEICBDOEE();
			DICJINLHDHM.MHEEICBDOEE();
			base.IBFLLHDMMKE();
		}

		private void PFMPNIFFDAE()
		{
			if (GKNHDPAPOPK != null)
			{
				GGINKFLEAFM.gameObject.KLCJCELOAKB(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(36u) != 0 && OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD() && Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.PlayerInfo));
			}
		}

		private void OADGOGNLLFG()
		{
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				if (!MFOJJCADFLK.FNGCCMMKDEK(GKNHDPAPOPK.OJMMBKNFBDC.AEHFGJIIJBL))
				{
					EDKEEJDENEL.KJKHOEOBEPE(JLDANEKNAAH: true);
					DLLAPLAFEGB.text = "PSN: " + GKNHDPAPOPK.OJMMBKNFBDC.AEHFGJIIJBL;
				}
				else
				{
					EDKEEJDENEL.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			else
			{
				EDKEEJDENEL.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}

		[CompilerGenerated]
		private async void HMAIOHOBAKF(IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC)
		{
			if (EGEPAPIPAOE != null && NDIKEFMDNGC != null)
			{
				CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
				global::GCIKIDGGLHL<GJIHLIAMOJE> gCIKIDGGLHL = await Singleton<JGOFFJBHLNJ>.Instance.CBHPMFIBHOE(EGEPAPIPAOE, NDIKEFMDNGC);
				CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
				if (gCIKIDGGLHL.FFLPOHGNOJL())
				{
					OOBMAFNFHCM();
				}
			}
		}

		private void DHKANLEIBBF(string BELCNPIMCGB, DOIIAGHEEMJ.HCPFKKDOMCF PAPJDGEPNMB)
		{
			FLHFIFEIJCM fLHFIFEIJCM = new FLHFIFEIJCM();
			fLHFIFEIJCM._003C_003E4__this = this;
			fLHFIFEIJCM.type = PAPJDGEPNMB;
			FPMEMJGMAJF jJKNCOLEFOO = (int ret) =>
			{
				fLHFIFEIJCM._003C_003E4__this.BNLLKIMMOEI(ret, (int)fLHFIFEIJCM.type);
			};
			switch (fLHFIFEIJCM.type)
			{
			case DOIIAGHEEMJ.HCPFKKDOMCF.Name:
				Singleton<AccountNetCmdHandler>.Instance.JBFMDLCHDPJ(BELCNPIMCGB, jJKNCOLEFOO);
				break;
			case DOIIAGHEEMJ.HCPFKKDOMCF.Sign:
				Singleton<AccountNetCmdHandler>.Instance.BLOEFEILKOC(BELCNPIMCGB, jJKNCOLEFOO);
				break;
			case DOIIAGHEEMJ.HCPFKKDOMCF.Avatar:
				Singleton<AccountNetCmdHandler>.Instance.FONHMGIIMGH(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
				break;
			case DOIIAGHEEMJ.HCPFKKDOMCF.AvatarFrame:
				Singleton<AccountNetCmdHandler>.Instance.AACCNKHKJNC(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
				break;
			case DOIIAGHEEMJ.HCPFKKDOMCF.Reputation:
				Singleton<AccountNetCmdHandler>.Instance.HOEIOHJNNIN(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
				break;
			case DOIIAGHEEMJ.HCPFKKDOMCF.Medal:
				Singleton<AccountNetCmdHandler>.Instance.BIJLLHAGPGP(uint.Parse(BELCNPIMCGB), jJKNCOLEFOO);
				break;
			default:
				Debug.LogError("Invalid ModifyType");
				break;
			}
		}

		private void CNJEBLFBKNB(GameObject PJIBLJBPEAO)
		{
			/*Error near IL_0002: Not a type handle*/;
		}

		public void BNLLKIMMOEI(int FBALCCPOKGO, int PAPJDGEPNMB)
		{
			if (FBALCCPOKGO != -1000001)
			{
				return;
			}
			switch (PAPJDGEPNMB)
			{
			case 1:
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(7001));
				AHGCKBIKGOK();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSelfModifyPanel);
				break;
			case 4:
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(7001));
				BCIGLPDPGCI();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSignModifyPanel);
				break;
			case 2:
				if (GKNHDPAPOPK != null)
				{
					KAPPPNFJGGM.ILIHPGHBMPM(GKNHDPAPOPK.GDCAAELMKBE, GKNHDPAPOPK.FNECFFMCLPM == CKAPHICAFCE.Female);
				}
				break;
			case 8:
				if (GKNHDPAPOPK != null)
				{
					KAPPPNFJGGM.LPIAEEAFBBO(GKNHDPAPOPK.KAPPEHLAOFG);
				}
				break;
			case 6:
				OCNNDHFIKMC();
				break;
			}
		}

		private void IJHINKCHHOJ()
		{
			PCPPMIJBDJJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
			FHOFOCLMMOA.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
			if (GKNHDPAPOPK == null || GKNHDPAPOPK.OJMMBKNFBDC == null)
			{
				return;
			}
			JKEGHMGGLNJ jKEGHMGGLNJ = GKNHDPAPOPK.ILFMAOACBAK;
			FAKAOGGEFPN.CGIHJFDIONO.JGCJKKBPNEB jGCJKKBPNEB = GKNHDPAPOPK.OJMMBKNFBDC.KKNPGKGLPOJ;
			if (jKEGHMGGLNJ == null && jGCJKKBPNEB == null)
			{
				return;
			}
			uint num = 0u;
			uint num2 = 0u;
			uint num3 = 0u;
			if (jKEGHMGGLNJ != null && !jKEGHMGGLNJ.KFMAPGBEBPE)
			{
				if (jKEGHMGGLNJ.AHAIAHBEMPK != 0)
				{
					num = EFEPLNMFCBB.AFIOFMDLEAJ(jKEGHMGGLNJ.KPHCPDGPJBC, 2u, jKEGHMGGLNJ.AHAIAHBEMPK);
				}
				num2 = jKEGHMGGLNJ.AKNKPAIBMKE;
			}
			if (num == 0 && jGCJKKBPNEB != null && !jGCJKKBPNEB.KFMAPGBEBPE)
			{
				if (jGCJKKBPNEB.JHKAPJMIBFK != 0)
				{
					num = EFEPLNMFCBB.AFIOFMDLEAJ(jGCJKKBPNEB.KPHCPDGPJBC, 1u, jGCJKKBPNEB.JHKAPJMIBFK);
				}
				if (num == 0)
				{
					num = EFEPLNMFCBB.AFIOFMDLEAJ(jGCJKKBPNEB.KPHCPDGPJBC, 2u, jGCJKKBPNEB.BDCJPCCFAEL);
				}
				num3 = jGCJKKBPNEB.PHFCPKNENHD;
			}
			if (num == 0)
			{
				return;
			}
			HBNPBKKNGHC dataById = LKPKEOCIFAI.KOGFOBNODLE.GetDataById(num);
			if (dataById != null)
			{
				PCPPMIJBDJJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
				AHCBHNIGGPA.DMDCAAIMKDO(APCFNMEIDEM.OOIALDOLBOF(dataById.GPCAEFFCAME));
				FHOFOCLMMOA.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
				if (num2 == 0 && num3 != 0)
				{
					num2 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num3)?.INBEPFFJIJG ?? 0;
				}
				FHOFOCLMMOA.text = HOMJKCMHFCE.OEFJKLGKDEC(597113, num2);
			}
		}

		public void AHGCKBIKGOK()
		{
			if (GKNHDPAPOPK == null)
			{
				return;
			}
			CDOMPHMGAAG.text = GKNHDPAPOPK.FMMHLGLPKKM.ToString();
			if (!GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD() && GKNHDPAPOPK.OJMMBKNFBDC.KKAJFOJECPK)
			{
				JDKDPGPBBDI.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
				BONFHIPMKBP.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				JDKDPGPBBDI.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
				BONFHIPMKBP.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
				BONFHIPMKBP.text = GKNHDPAPOPK.HGFOGNLENJN;
			}
			CICDKCLDDIJ.gameObject.BOCNBCKMHOI(OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD());
			BBFLFFAIFLJ.gameObject.BOCNBCKMHOI(OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD());
			JJGICLFADDA.gameObject.BOCNBCKMHOI(OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD());
			DMPDKEKGHHN.gameObject.BOCNBCKMHOI(OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD());
			MGFBBOHDJHF.interactable = OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD();
			DGOHFECENBN.gameObject.BOCNBCKMHOI((OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD()) || GKNHDPAPOPK.OJMMBKNFBDC.GJKJMMODDDK());
			if (GKNHDPAPOPK.CBLHHMLLKCE < Singleton<AccountNetCmdHandler>.Instance.FJJKMLCPGFP())
			{
				OMFMIFFICBG dataById = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(GKNHDPAPOPK.CBLHHMLLKCE + 1);
				if (dataById != null)
				{
					ALECGJNLLNK.text = GKNHDPAPOPK.LDGIGHCJCIM + "/" + dataById.GOLBJICPKEE;
				}
			}
			else
			{
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(111045);
			}
			INHJIBPFNFH.text = MJIJPLDACEL(GKNHDPAPOPK.CBLHHMLLKCE);
			HKGEAEODPCE.text = "mText_Text_RemarksName";
			if (string.IsNullOrEmpty(GKNHDPAPOPK.IOAGMPDHOMG))
			{
				KHGHOLHKKCM.text = GKNHDPAPOPK.MOLMKCBPIAH;
			}
			else
			{
				KHGHOLHKKCM.text = "<color=#317FAB>" + GKNHDPAPOPK.IOAGMPDHOMG + "</color>(" + GKNHDPAPOPK.MOLMKCBPIAH + ")";
			}
			LLGDBAECAJF.KJKHOEOBEPE(GKNHDPAPOPK.KNKHBGHONKN());
			bool jLDANEKNAAH = Singleton<PDAFHONNGIH>.Instance.BKHNKLLMEEC(GKNHDPAPOPK.OJMMBKNFBDC.EEKPIJAHOFK);
			KMKDAAMDCAD.KJKHOEOBEPE(jLDANEKNAAH);
			bool flag = Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(12u) != 0 || Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(39u) != 0;
			KAPPPNFJGGM.LIECKMJFODD((OKEGABHMGBD & flag) && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD() && Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.PlayerInfo));
			KAPPPNFJGGM.ILIHPGHBMPM(GKNHDPAPOPK.GDCAAELMKBE, GKNHDPAPOPK.FNECFFMCLPM == CKAPHICAFCE.Female);
			KAPPPNFJGGM.LPIAEEAFBBO(GKNHDPAPOPK.KAPPEHLAOFG);
			KAPPPNFJGGM.AEODKCAPBCM(OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD());
			if (OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD())
			{
				EBPOFLJGDIC.NPKPGKBHBGG(LCNEBJEJALH);
			}
			else
			{
				EBPOFLJGDIC.PDAHHMNDOGJ(LCNEBJEJALH);
			}
			HBHNKIMMHJF(Singleton<JEPOOGBMJDN>.Instance.HGNOIPHKEGH());
			LCNDODPFMJK dataById2 = LKPKEOCIFAI.PGCEGBCHNLE.GetDataById(GKNHDPAPOPK.MDEGFOMNGGA);
			BDJGNACBIFC.JDICMDMNGHK(GKNHDPAPOPK);
			GELIECPAKPP.gameObject.BOCNBCKMHOI(string.IsNullOrEmpty(dataById2.HJANMMINPGN));
			IAPPMOJIJJG.gameObject.BOCNBCKMHOI(!string.IsNullOrEmpty(dataById2.HJANMMINPGN));
			HCCCMKBBEIF.transform.parent.gameObject.SetActive(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(37u) != 0 && OKEGABHMGBD && GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD());
			EIDEMCNCNAI.NPHPGCCJMMO(Singleton<JGOFFJBHLNJ>.Instance.DCJCLCLFKEO());
			BCIGLPDPGCI();
			OCNNDHFIKMC();
			OOBLBIHLJJB();
			IJHINKCHHOJ();
		}

		[CompilerGenerated]
		private async void AMEJHJBDCNA(IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC)
		{
			if (EGEPAPIPAOE != null && NDIKEFMDNGC != null)
			{
				CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
				global::GCIKIDGGLHL<GJIHLIAMOJE> gCIKIDGGLHL = await Singleton<JGOFFJBHLNJ>.Instance.CBHPMFIBHOE(EGEPAPIPAOE, NDIKEFMDNGC);
				CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
				if (gCIKIDGGLHL.FFLPOHGNOJL())
				{
					OOBMAFNFHCM();
				}
			}
		}

		private void NIAEDPLPIOK()
		{
			if (GKNHDPAPOPK != null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonAvatarModifyPanel);
			}
		}

		public override void OOBMAFNFHCM()
		{
			AHGCKBIKGOK();
			JANLHDPAOBM();
			LJJKLFEHJHL();
			PFMPNIFFDAE();
			KOBCIPOBGEE();
			FCDGDNANILK();
			PJMONLBEIME();
			EMFOPHCGEEF.MBIMCDNKBDI?.OOBMAFNFHCM();
			if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.PlayerInfo))
			{
				CLNOLDBJLKN();
			}
		}

		[CompilerGenerated]
		private void LNGEIDBIKCF(int FBALCCPOKGO)
		{
			CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UICommonBirthModifyPanel))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonBirthModifyPanel);
				}
				BONFHIPMKBP.text = GKNHDPAPOPK.HGFOGNLENJN;
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(480004));
				Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
			}
		}

		public override void CCCEDIBMMAM()
		{
			EOBHELMIIEL.ResetTrigger("FadeOut");
			EOBHELMIIEL.SetTrigger("FadeIn");
		}

		protected override UniTask ABFGFMNBKDO()
		{
			if (EMFOPHCGEEF.MBIMCDNKBDI == null)
			{
				EMFOPHCGEEF.CPOEGDGBKNB(PMAKAKCHGND.GunList);
			}
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		protected override UniTask HAPIHHEIADM()
		{
			return base.HAPIHHEIADM();
		}

		private void GCNDHOJKEOH()
		{
			List<uint> list = new List<uint>();
			List<uint> list2 = new List<uint>();
			foreach (PGDODAFIJMI item in KDKLBAHOOJH)
			{
				if (item.MDOEPDEILIN.elem != null)
				{
					list.Add(item.MDOEPDEILIN.elem.LKOCAJICBBD.BJHIGAPDGBP);
					list2.Add(item.MDOEPDEILIN.elem.LKOCAJICBBD.BOFNDDFNGMD);
				}
			}
			AMENCPODOPH.FBKOAPDFICO lCHDHKPOFMB = new AMENCPODOPH.FBKOAPDFICO(MMJNLDEKKJH: true, list, list2, async (IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC) =>
			{
				if (EGEPAPIPAOE != null && NDIKEFMDNGC != null)
				{
					CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
					global::GCIKIDGGLHL<GJIHLIAMOJE> gCIKIDGGLHL = await Singleton<JGOFFJBHLNJ>.Instance.CBHPMFIBHOE(EGEPAPIPAOE, NDIKEFMDNGC);
					CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
					if (gCIKIDGGLHL.FFLPOHGNOJL())
					{
						OOBMAFNFHCM();
					}
				}
			}, 3u, HOMJKCMHFCE.OEFJKLGKDEC(391089));
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMultiAssistChrDialog, lCHDHKPOFMB);
		}

		private void KJHLAAMEKBL(GameObject PJIBLJBPEAO)
		{
			if (EMFOPHCGEEF.MEHMEIGAFLP != PMAKAKCHGND.GunList)
			{
				EMFOPHCGEEF.CPOEGDGBKNB(PMAKAKCHGND.GunList);
			}
		}

		private void GCNDHOJKEOH(CGBONIBEAMJ BPNAMLNEDMJ)
		{
			FAKAOGGEFPN fAKAOGGEFPN = GKNHDPAPOPK.OJMMBKNFBDC;
			if (fAKAOGGEFPN != null && OKEGABHMGBD && fAKAOGGEFPN.GMDCNGCFFBD())
			{
				GCNDHOJKEOH();
			}
		}

		private void DNCKFFFFBIO(GameObject PJIBLJBPEAO)
		{
			GUIUtility.systemCopyBuffer = GKNHDPAPOPK.FMMHLGLPKKM.ToString();
			MHCKECCEIAH.MEHAAEBGLAJ(7002);
		}

		private void CGCKOJPMMEJ(PGDODAFIJMI BPNAMLNEDMJ)
		{
			FAKAOGGEFPN item = BPNAMLNEDMJ.MDOEPDEILIN.user;
			if (item == null)
			{
				return;
			}
			JNGHCLDEGDI item2 = BPNAMLNEDMJ.MDOEPDEILIN.elem;
			if (item2 == null)
			{
				GCNDHOJKEOH();
			}
			else if (OKEGABHMGBD && item.GMDCNGCFFBD())
			{
				List<uint> list = new List<uint>();
				List<uint> list2 = new List<uint>();
				foreach (PGDODAFIJMI item3 in KDKLBAHOOJH)
				{
					if (item3.MDOEPDEILIN.elem != null)
					{
						list.Add(item3.MDOEPDEILIN.elem.LKOCAJICBBD.BJHIGAPDGBP);
						list2.Add(item3.MDOEPDEILIN.elem.LKOCAJICBBD.BOFNDDFNGMD);
					}
				}
				AMENCPODOPH.FBKOAPDFICO lCHDHKPOFMB = new AMENCPODOPH.FBKOAPDFICO(MMJNLDEKKJH: true, list, list2, async (IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC) =>
				{
					if (EGEPAPIPAOE != null && NDIKEFMDNGC != null)
					{
						CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
						global::GCIKIDGGLHL<GJIHLIAMOJE> gCIKIDGGLHL = await Singleton<JGOFFJBHLNJ>.Instance.CBHPMFIBHOE(EGEPAPIPAOE, NDIKEFMDNGC);
						CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
						if (gCIKIDGGLHL.FFLPOHGNOJL())
						{
							OOBMAFNFHCM();
						}
					}
				}, 3u, HOMJKCMHFCE.OEFJKLGKDEC(391089));
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMultiAssistChrDialog, lCHDHKPOFMB);
			}
			else
			{
				uint iHCHOJFOAAJ = item2.LKOCAJICBBD.BJHIGAPDGBP;
				uint mMCPMPPMPFD = item2.LKOCAJICBBD.BOFNDDFNGMD;
				Singleton<JGOFFJBHLNJ>.Instance.ABHOEMAOEBL(item.EEKPIJAHOFK, iHCHOJFOAAJ, mMCPMPPMPFD);
			}
		}

		[CompilerGenerated]
		private void NFBGFGDDAEI(string BELCNPIMCGB)
		{
			DHKANLEIBBF(BELCNPIMCGB, DOIIAGHEEMJ.HCPFKKDOMCF.Reputation);
			MHCKECCEIAH.MEHAAEBGLAJ(180014);
		}

		public void HBHNKIMMHJF(uint IACBOPKHPAB)
		{
			MIAIMAGMJID dataById = LKPKEOCIFAI.IICMKHHPNLC.GetDataById(IACBOPKHPAB);
			if (dataById != null)
			{
				MOHKCLFLJLD.sprite = APCFNMEIDEM.NIJPKPFLBDL(dataById.DHFDLIIJLKP);
				DMDLIIKKNOC.sprite = APCFNMEIDEM.BEHJJDCOBGI(dataById.DHFDLIIJLKP);
			}
		}

		private void OCNNDHFIKMC()
		{
			if (GKNHDPAPOPK != null)
			{
				if (LKPKEOCIFAI.PGCEGBCHNLE.GetDataById(GKNHDPAPOPK.MDEGFOMNGGA) != null)
				{
					BDJGNACBIFC.JDICMDMNGHK(GKNHDPAPOPK);
				}
				if (GKNHDPAPOPK.MDEGFOMNGGA != 0 && GKNHDPAPOPK.MDEGFOMNGGA != BINOGPENJGJ)
				{
					HBNAAACHOMF.KJKHOEOBEPE(JLDANEKNAAH: false);
					BDJGNACBIFC.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				else
				{
					HBNAAACHOMF.KJKHOEOBEPE(JLDANEKNAAH: true);
					BDJGNACBIFC.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}

		private void LPAEFPEIOOO(string KFCEMNAICEF)
		{
			CDLPOCECJAK CS_0024_003C_003E8__locals11 = new CDLPOCECJAK();
			CS_0024_003C_003E8__locals11.nickName = KFCEMNAICEF;
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			CS_0024_003C_003E8__locals11.nickName = CS_0024_003C_003E8__locals11.nickName ?? string.Empty;
			Singleton<PDAFHONNGIH>.Instance.DENIIDMALBA(GKNHDPAPOPK.FMMHLGLPKKM, CS_0024_003C_003E8__locals11.nickName, (int ret) =>
			{
				if (ret == -1000001)
				{
					if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals11.nickName))
					{
						CS_0024_003C_003E8__locals11._003C_003E4__this.KHGHOLHKKCM.text = CS_0024_003C_003E8__locals11._003C_003E4__this.GKNHDPAPOPK.MOLMKCBPIAH;
					}
					else
					{
						CS_0024_003C_003E8__locals11._003C_003E4__this.KHGHOLHKKCM.text = "<color=#317FAB>" + CS_0024_003C_003E8__locals11.nickName + "</color>(" + CS_0024_003C_003E8__locals11._003C_003E4__this.GKNHDPAPOPK.MOLMKCBPIAH + ")";
					}
				}
			});
		}

		private object OAHHLCAIPAH(PMAKAKCHGND IEILGMKCPBD)
		{
			return IEILGMKCPBD switch
			{
				PMAKAKCHGND.GunList => (object)new BEPICJMNGFB.GIJCEKFBCIH
				{
					ELNACDAMPEL = GKNHDPAPOPK.OJMMBKNFBDC,
					OKEGABHMGBD = OKEGABHMGBD
				}, 
				PMAKAKCHGND.Badge => new AGJEKADAJHJ.DHDLLIOOLMI
				{
					ELNACDAMPEL = GKNHDPAPOPK.OJMMBKNFBDC,
					OKEGABHMGBD = OKEGABHMGBD
				}, 
				_ => throw new ArgumentOutOfRangeException("tab", IEILGMKCPBD, null), 
			};
		}

		private void FHPCMIODCGH(PMAKAKCHGND NLAPLMOGJLC, PMAKAKCHGND MBJFDNPFFDM)
		{
			switch (MBJFDNPFFDM)
			{
			case PMAKAKCHGND.GunList:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(391020);
				GOGCHMMACAI.interactable = false;
				EEFLDIIPHGP.interactable = true;
				break;
			case PMAKAKCHGND.Badge:
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(391050);
				GOGCHMMACAI.interactable = true;
				EEFLDIIPHGP.interactable = false;
				break;
			default:
				throw new ArgumentOutOfRangeException("curr", MBJFDNPFFDM, null);
			}
			EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		}

		[CompilerGenerated]
		private void GPGELBCGDKN(string BELCNPIMCGB)
		{
			DHKANLEIBBF(BELCNPIMCGB, DOIIAGHEEMJ.HCPFKKDOMCF.Name);
		}

		private void KDNIKPGAAEF(GameObject PJIBLJBPEAO)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.KCMCEAAIPKH(DPEHEKJACDO.ModMotto, HOCFLLMOHIJ: true))
			{
				string aEKPKNMDGKC = "";
				if (!string.IsNullOrEmpty(GKNHDPAPOPK.PDHMHNHKIIP))
				{
					aEKPKNMDGKC = GKNHDPAPOPK.PDHMHNHKIIP;
				}
				Action<string> nJJGBKBEEOJ = (string BELCNPIMCGB) =>
				{
					DHKANLEIBBF(BELCNPIMCGB, DOIIAGHEEMJ.HCPFKKDOMCF.Sign);
				};
				JKKBMDDFBFH.LOFCBCMDFHI lOFCBCMDFHI = new JKKBMDDFBFH.LOFCBCMDFHI();
				lOFCBCMDFHI.NJJGBKBEEOJ = nJJGBKBEEOJ;
				lOFCBCMDFHI.AEKPKNMDGKC = aEKPKNMDGKC;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSignModifyPanel, lOFCBCMDFHI);
			}
		}

		private string MJIJPLDACEL(uint JJDBINEHHEK)
		{
			/*Error: stloc 142 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 56 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (float)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xA8*/;
		}

		[CompilerGenerated]
		private void MJCPFMGDKLH()
		{
			if (CIKOMNEDFOD != null && !(CIKOMNEDFOD.MLLNNPOCEDM == null))
			{
				NJFKBFIMNLP();
				CIKOMNEDFOD.OOBMAFNFHCM();
			}
		}

		private async void FIDFCPPFDPF(GameObject PJIBLJBPEAO)
		{
			if (!Singleton<JGOFFJBHLNJ>.Instance.DCJCLCLFKEO())
			{
				return;
			}
			CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
			global::GCIKIDGGLHL<IGOMDDCJPOG> gCIKIDGGLHL = await Singleton<JGOFFJBHLNJ>.Instance.BLGNOCKKDMJ();
			CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
			if (!gCIKIDGGLHL.FFLPOHGNOJL())
			{
				return;
			}
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				if (CIKOMNEDFOD != null && !(CIKOMNEDFOD.MLLNNPOCEDM == null))
				{
					NJFKBFIMNLP();
					CIKOMNEDFOD.OOBMAFNFHCM();
				}
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}

		[CompilerGenerated]
		private void CCMEMFJBHBK(uint NPFIMMGKEMM)
		{
			APJNFHPKAGF CS_0024_003C_003E8__locals10 = new APJNFHPKAGF();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			CS_0024_003C_003E8__locals10.day = NPFIMMGKEMM;
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(480008);
			MessageBox.DAMHDGAOLMP(fGEANDDHBBM, fCMKJABEDAA, null, (object param) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
				if (CS_0024_003C_003E8__locals10._003C_003E4__this.GKNHDPAPOPK.IBNKKCGBOPB == CS_0024_003C_003E8__locals10.day)
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(480005));
				}
				else
				{
					Singleton<AccountNetCmdHandler>.Instance.IFBNBGIHGBC(CS_0024_003C_003E8__locals10.day, (int FBALCCPOKGO) =>
					{
						CS_0024_003C_003E8__locals10._003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
						if (FBALCCPOKGO.PDGJBGCPCDD())
						{
							if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UICommonBirthModifyPanel))
							{
								Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonBirthModifyPanel);
							}
							CS_0024_003C_003E8__locals10._003C_003E4__this.BONFHIPMKBP.text = CS_0024_003C_003E8__locals10._003C_003E4__this.GKNHDPAPOPK.HGFOGNLENJN;
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(480004));
							Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
						}
					});
				}
			}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}

		private unsafe void LFGEIJMDJKE(GameObject PJIBLJBPEAO)
		{
			if (GKNHDPAPOPK == null)
			{
				return;
			}
			MEPKHAPINJC.LCKCLOLFOPE((int)GKNHDPAPOPK.IBNKKCGBOPB, (uint NPFIMMGKEMM) =>
			{
				APJNFHPKAGF CS_0024_003C_003E8__locals10 = new APJNFHPKAGF();
				CS_0024_003C_003E8__locals10._003C_003E4__this = this;
				CS_0024_003C_003E8__locals10.day = NPFIMMGKEMM;
				string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
				string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(480008);
				MessageBox.DAMHDGAOLMP(fGEANDDHBBM, fCMKJABEDAA, null, (object param) =>
				{
					CS_0024_003C_003E8__locals10._003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: false);
					if (CS_0024_003C_003E8__locals10._003C_003E4__this.GKNHDPAPOPK.IBNKKCGBOPB == CS_0024_003C_003E8__locals10.day)
					{
						CS_0024_003C_003E8__locals10._003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(480005));
					}
					else
					{
						Singleton<AccountNetCmdHandler>.Instance.IFBNBGIHGBC(CS_0024_003C_003E8__locals10.day, (int FBALCCPOKGO) =>
						{
							CS_0024_003C_003E8__locals10._003C_003E4__this.CIKOMNEDFOD.DLODMMBEMDK(NGADOECMJMP: true);
							if (FBALCCPOKGO.PDGJBGCPCDD())
							{
								if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UICommonBirthModifyPanel))
								{
									Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonBirthModifyPanel);
								}
								CS_0024_003C_003E8__locals10._003C_003E4__this.BONFHIPMKBP.text = CS_0024_003C_003E8__locals10._003C_003E4__this.GKNHDPAPOPK.HGFOGNLENJN;
								PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(480004));
								Singleton<FKFBKLPKHDB>.Instance.LAENPEDPEMM();
							}
						});
					}
				}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
			}, KOOODOBOGBA.OFPKOLFGBEM.Default, GKNHDPAPOPK.PCAAEPIJLKM, (bool isHide) =>
			{
				//IL_0002: Expected I8, but got I4
				//IL_000a: Invalid comparison between Unknown and F8
				*(long*)(nint)/*Error near IL_0002: Stack underflow*/ = 4L;
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_000c: Stack underflow*/ <= ((double[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			});
		}

		private void FCDGDNANILK()
		{
			if (!Singleton<LMKIDGKIIJK>.Instance.BIJEDLEMBHF())
			{
				JEEBKGDBFLK.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			JEEBKGDBFLK.KJKHOEOBEPE(JLDANEKNAAH: true);
			GJOIGHIPMMB.KJKHOEOBEPE(JLDANEKNAAH: true);
			HDLKAGDGIDC.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (!Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
			{
				return;
			}
			uint num = Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP();
			if (!GKNHDPAPOPK.OJMMBKNFBDC.GMDCNGCFFBD())
			{
				if (GKNHDPAPOPK.OJMMBKNFBDC.FFHPLHJBIJE != null)
				{
					uint num2 = GKNHDPAPOPK.OJMMBKNFBDC.FFHPLHJBIJE.LMCKFHOGJDO;
					uint num3 = GKNHDPAPOPK.OJMMBKNFBDC.FFHPLHJBIJE.CEMLMEJLBMA;
					if (num3 == 0 || num != num2)
					{
						GJOIGHIPMMB.KJKHOEOBEPE(JLDANEKNAAH: true);
						HDLKAGDGIDC.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					else
					{
						GJOIGHIPMMB.KJKHOEOBEPE(JLDANEKNAAH: false);
						HDLKAGDGIDC.KJKHOEOBEPE(JLDANEKNAAH: true);
						DPPFIJDJEGD.text = num3.ToString();
					}
				}
			}
			else
			{
				uint num4 = Singleton<LMKIDGKIIJK>.Instance.CLAMAMILAMP();
				if (num4 == 0)
				{
					GJOIGHIPMMB.KJKHOEOBEPE(JLDANEKNAAH: true);
					HDLKAGDGIDC.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				else
				{
					GJOIGHIPMMB.KJKHOEOBEPE(JLDANEKNAAH: false);
					HDLKAGDGIDC.KJKHOEOBEPE(JLDANEKNAAH: true);
					DPPFIJDJEGD.text = num4.ToString();
				}
			}
		}
	}

	public class ILIPKHBIGHJ : global::ONKMKGKDLOA<object>
	{
		private GFButton FFMKONOGMHJ;

		private RectTransform HCCCMKBBEIF;

		private ScrollListChild OOIPMKOBOMB;

		private GANNIOGMPGP NOECPECCGBA;

		private RolePublicCmdData GKNHDPAPOPK;

		private GFButton IMPDCJHKHPD;

		private RectTransform KFFJHHCDKIP;

		protected override UniTask ABFGFMNBKDO()
		{
			KFFJHHCDKIP.KJKHOEOBEPE(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(40u) != 0);
			NOECPECCGBA.FJCKNDEFDKB();
			return base.ABFGFMNBKDO();
		}

		protected override void IBFLLHDMMKE()
		{
			NOECPECCGBA.GCOIBHGFMOC();
			base.IBFLLHDMMKE();
		}

		private void ICGOEOEANBH()
		{
			bool flag = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100030) == 1;
			if (HNPDKPBBNJF.HCFFOKPHEBK())
			{
				FFMKONOGMHJ.transform.parent.gameObject.SetActive(!HHAPOIFGEMN.NCICHELCNFC() & flag);
			}
			else
			{
				FFMKONOGMHJ.transform.parent.gameObject.SetActive(flag);
			}
		}

		protected override void FLIIGJBBNIH()
		{
			NOECPECCGBA.HEKGDJBHLCE();
			base.FLIIGJBBNIH();
		}

		public void PJOKFJAKDKA()
		{
			NOECPECCGBA.PJOKFJAKDKA();
		}

		public override void CCCEDIBMMAM()
		{
			NOECPECCGBA.CCCEDIBMMAM();
		}

		public ILIPKHBIGHJ(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
			FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
			HCCCMKBBEIF = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			OOIPMKOBOMB = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpContent");
			IMPDCJHKHPD = componentInChildren.GMBACJEEACH<GFButton>("mBtn_ChangeBg");
			KFFJHHCDKIP = componentInChildren.GMBACJEEACH<RectTransform>("mObj_BgRedPoint");
			MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = OCLGAGPIJJM;
			MHCKECCEIAH.DCCGIKDBLPO(IMPDCJHKHPD).onClick = BAIPLJLCEEJ;
			RectTransform iIHMKDNGOAA = OOIPMKOBOMB.AGKMMNILDEP();
			NOECPECCGBA = new GANNIOGMPGP(iIHMKDNGOAA, CIKOMNEDFOD);
		}

		public override void AKPGFBCHOBE()
		{
			NOECPECCGBA.AKPGFBCHOBE();
		}

		private void OCLGAGPIJJM(GameObject PJIBLJBPEAO)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderExchangeDialog, GKNHDPAPOPK);
		}

		protected override void JCIJBBHKLCP()
		{
			GKNHDPAPOPK = (RolePublicCmdData)JPCDKDEOKMG;
			NOECPECCGBA.PKBKGFGNFBL(JPCDKDEOKMG);
			ICGOEOEANBH();
		}

		private void BAIPLJLCEEJ(GameObject PJIBLJBPEAO)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoSkinChangeDialog, JPCDKDEOKMG);
		}

		protected override UniTask HAPIHHEIADM()
		{
			NOECPECCGBA.BNMIMODLHDJ();
			return base.HAPIHHEIADM();
		}

		public override void OOBMAFNFHCM()
		{
			KFFJHHCDKIP.KJKHOEOBEPE(Singleton<BJMKLHLNMJL>.Instance.OPBICAHNPGK(40u) != 0);
			ICGOEOEANBH();
			NOECPECCGBA.OOBMAFNFHCM();
		}
	}

	public class BLCCFHPAEGE : global::ONKMKGKDLOA<object>
	{
		public enum EEHDMHBCHJB
		{
			Language,
			Sound,
			Graphic,
			Others,
			KeyBoard
		}

		private MFDMNDHHKHL MPAEEPBKAFK;

		private readonly global::EPGIOMOOBAK<EEHDMHBCHJB, object> BKHJBFEHBGD = new global::EPGIOMOOBAK<EEHDMHBCHJB, object>();

		private List<global::KMKBDEOCMGL<EEHDMHBCHJB>> HGIHBCLMEKB = new List<global::KMKBDEOCMGL<EEHDMHBCHJB>>();

		private bool LDPHCIMFFMB = true;

		private bool JGFBIMOLNDJ = true;

		private bool LJHHAHOHCCG = true;

		private AJKNCHEJGEA IGGJIGCDGHA;

		private DNPKFIHHJJF LMIHKEFONGP;

		private Text DCLHIBHKHKB => MPAEEPBKAFK.CPCHOLCOLLK;

		private GFButton AGPLEHHNMDL => MPAEEPBKAFK.NHFEFEBLOMO;

		private Button PMHBGGCGBEF => MPAEEPBKAFK.CAPIFGGBNBA;

		private Button FBAAAHJCOJD => MPAEEPBKAFK.JKIMOFLPBBN;

		private Button ADPCKCGICII => MPAEEPBKAFK.GGGGAJDBJEF;

		private Button OBBAGPIMCII => MPAEEPBKAFK.BAMPNEAOMPD;

		private Button JHAJEGHDFBP => MPAEEPBKAFK.LIGJABGOBFI;

		private ScrollListChild FAALMOIFKAC => MPAEEPBKAFK.BPFIEJPMONJ;

		private RectTransform JEDCPFPIGPG => MPAEEPBKAFK.JIHJDLBGCCL;

		private RectTransform NIOIPALIGFG => MPAEEPBKAFK.GMDIBOFGBKO;

		private RectTransform ABAIOIJMAJA => MPAEEPBKAFK.KEALKJKFNEH;

		private RectTransform BHOLABKJBIG => MPAEEPBKAFK.OLHGEGDKIDC;

		private RectTransform NHJLONNDGLA => MPAEEPBKAFK.MBKOIPPCNID;

		private RectTransform MFANGJGOKGJ => MPAEEPBKAFK.KFFAKCJHBGA;

		public void NNGOFICJPIM(bool NMBFAHLNFFF)
		{
			global::ONKMKGKDLOA<object> oNKMKGKDLOA = BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI;
			if (oNKMKGKDLOA is DEKMCPFEJHP dEKMCPFEJHP)
			{
				dEKMCPFEJHP.LIBJFNOMMCE(NMBFAHLNFFF);
			}
			else if (oNKMKGKDLOA is GMGPIFHMCDA gMGPIFHMCDA)
			{
				gMGPIFHMCDA.LIBJFNOMMCE(NMBFAHLNFFF);
			}
			else if (oNKMKGKDLOA is FEHDOMPIKGO fEHDOMPIKGO)
			{
				fEHDOMPIKGO.LIBJFNOMMCE(NMBFAHLNFFF);
			}
		}

		private void BMBGKHPGBAM(DNJBEJGCEKM KLEKEKBHFIK)
		{
			if (KLEKEKBHFIK != null && KLEKEKBHFIK.PGLIFEADPLM != null && (bool)KLEKEKBHFIK.PGLIFEADPLM)
			{
				PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + GGKFJFGJJOD.EMLDGDEMDLC, 1);
			}
			Singleton<BJMKLHLNMJL>.Instance.PENLFIBNPCG();
		}

		protected override void IBFLLHDMMKE()
		{
			BKHJBFEHBGD.GCOIBHGFMOC();
			base.IBFLLHDMMKE();
		}

		private void GIJKHKOKNJF()
		{
			MHCKECCEIAH.DCCGIKDBLPO(AGPLEHHNMDL).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(PMHBGGCGBEF).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(FBAAAHJCOJD).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(ADPCKCGICII).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(OBBAGPIMCII).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(JHAJEGHDFBP).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.HIGCODAFBCK).onClick = null;
			Singleton<MessageSystemEx>.Instance.RemoveListener(4013u, BMBGKHPGBAM);
		}

		private void OJNMGGAGDAO(GameObject PJIBLJBPEAO)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderExchangeDialog, Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO);
		}

		private void MALDCMAGMNB(EEHDMHBCHJB NLAPLMOGJLC, EEHDMHBCHJB MBJFDNPFFDM)
		{
			switch (MBJFDNPFFDM)
			{
			default:
				throw new ArgumentOutOfRangeException("curr", MBJFDNPFFDM, null);
			case EEHDMHBCHJB.Language:
			case EEHDMHBCHJB.Sound:
			case EEHDMHBCHJB.Graphic:
			case EEHDMHBCHJB.Others:
			case EEHDMHBCHJB.KeyBoard:
				if (LDPHCIMFFMB && !KBEBLHEANKM.OKNPILEHHAG() && !KBEBLHEANKM.BAJCCPMCAIN())
				{
					Singlet<PlatformLoginManager>.Instance.CheckCustomNewMsg();
				}
				break;
			}
		}

		public override void OOBMAFNFHCM()
		{
			DCLHIBHKHKB.text = "mText_Name";
			bool flag = Singleton<ANOHKGCHPHH>.Instance.IOKAJPAMCMD;
			PMHBGGCGBEF.interactable = !flag;
			PMHBGGCGBEF.transform.parent.gameObject.EJIOKCJNFOL(Singleton<ANOHKGCHPHH>.Instance.FBLIKIPELPP);
		}

		public void CPOEGDGBKNB(EEHDMHBCHJB MBJFDNPFFDM)
		{
			BKHJBFEHBGD.MLOGMAKDOEA(MBJFDNPFFDM);
		}

		protected override UniTask ABFGFMNBKDO()
		{
			MPAEEPBKAFK.NHFEFEBLOMO.transform.parent.EJIOKCJNFOL(!KBEBLHEANKM.JMCMDBIOGOP());
			for (int i = 0; i < HGIHBCLMEKB.Count; i++)
			{
				HGIHBCLMEKB.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: true);
			}
			BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI?.FJCKNDEFDKB();
			FBAAAHJCOJD.transform.parent.gameObject.EJIOKCJNFOL(GameRoot.Instance.GGIIACFLIEG());
			OBBAGPIMCII.transform.parent.gameObject.EJIOKCJNFOL(!GameRoot.Instance.GAOLCFKIABL());
			bool jMIBAFKJDJF = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100031) == 1 && !GameRoot.Instance.GAOLCFKIABL();
			JHAJEGHDFBP.transform.parent.gameObject.EJIOKCJNFOL(jMIBAFKJDJF);
			PMHBGGCGBEF.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
			ADPCKCGICII.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MPAEEPBKAFK.JKKDMOLJCLJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MPAEEPBKAFK.MIICAGCKKPB.KJKHOEOBEPE(Singleton<FKDAJOKPBHC>.Instance.LDLAKDAGEPP());
			if (AGPLEHHNMDL != null)
			{
				AGPLEHHNMDL.transform.parent.EJIOKCJNFOL(!KBEBLHEANKM.JMCMDBIOGOP());
			}
			BAPLPIKFMKH();
			OOBMAFNFHCM();
			return base.ABFGFMNBKDO();
		}

		[CompilerGenerated]
		private void JFKNGPHIFKG(object BPHHALPPCME)
		{
			LDPHCIMFFMB = false;
			if (JGFBIMOLNDJ)
			{
				Singleton<MessageSystemEx>.Instance.RemoveListener(4013u, BMBGKHPGBAM);
				JGFBIMOLNDJ = false;
			}
			Singleton<AccountNetCmdHandler>.Instance.PNIIGKDJKCO();
		}

		private object OAHHLCAIPAH(EEHDMHBCHJB PAPJDGEPNMB)
		{
			return PAPJDGEPNMB switch
			{
				EEHDMHBCHJB.Language => (object)null, 
				EEHDMHBCHJB.Sound => null, 
				EEHDMHBCHJB.Graphic => null, 
				EEHDMHBCHJB.Others => null, 
				EEHDMHBCHJB.KeyBoard => null, 
				_ => throw new ArgumentOutOfRangeException("type", PAPJDGEPNMB, null), 
			};
		}

		private void FFONKPHGMCD(GameObject PJIBLJBPEAO)
		{
			Singlet<PlatformLoginManager>.Instance.UserCenter();
		}

		private void FACHHPNOHBF(GameObject PJIBLJBPEAO)
		{
			_ = 4;
			/*Error near IL_0001: Invalid branch target*/;
		}

		private void BAPLPIKFMKH()
		{
			MHCKECCEIAH.DCCGIKDBLPO(AGPLEHHNMDL).onClick = FACHHPNOHBF;
			MHCKECCEIAH.DCCGIKDBLPO(PMHBGGCGBEF).onClick = AKEAIFKBDPM;
			MHCKECCEIAH.DCCGIKDBLPO(FBAAAHJCOJD).onClick = EFHKHLFMKMN;
			MHCKECCEIAH.DCCGIKDBLPO(ADPCKCGICII).onClick = PCPIBILEHOF;
			MHCKECCEIAH.DCCGIKDBLPO(OBBAGPIMCII).onClick = FFONKPHGMCD;
			MHCKECCEIAH.DCCGIKDBLPO(JHAJEGHDFBP).onClick = BGGICDBDDDD;
			MHCKECCEIAH.DCCGIKDBLPO(MPAEEPBKAFK.HIGCODAFBCK).onClick = OJNMGGAGDAO;
			Singleton<MessageSystemEx>.Instance.AddListener(4013u, BMBGKHPGBAM);
		}

		protected override UniTask HAPIHHEIADM()
		{
			IGGJIGCDGHA?.OFCHJEBIIKP();
			for (int i = 0; i < HGIHBCLMEKB.Count; i++)
			{
				HGIHBCLMEKB.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: false);
			}
			BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI?.BNMIMODLHDJ();
			PMHBGGCGBEF.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
			FBAAAHJCOJD.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
			ADPCKCGICII.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
			MPAEEPBKAFK.JKKDMOLJCLJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
			OBBAGPIMCII.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
			JHAJEGHDFBP.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GIJKHKOKNJF();
			return base.HAPIHHEIADM();
		}

		public void KBKMNFKLIMC(DNPKFIHHJJF HJCOFMELEGA)
		{
			LMIHKEFONGP = HJCOFMELEGA;
			if (BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI is FEHDOMPIKGO fEHDOMPIKGO)
			{
				fEHDOMPIKGO.PHJNOONAKID(LMIHKEFONGP);
			}
		}

		public BLCCFHPAEGE(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
			: base(IIHMKDNGOAA, NMMILDIJDLE)
		{
			MPAEEPBKAFK = new MFDMNDHHKHL(IIHMKDNGOAA);
			BKHJBFEHBGD.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, OAHHLCAIPAH, MALDCMAGMNB);
			BKHJBFEHBGD.MLOGMAKDOEA(EEHDMHBCHJB.Language);
		}

		private void PCPIBILEHOF(GameObject PJIBLJBPEAO)
		{
			Singleton<BJMKLHLNMJL>.Instance.NGNMNNJEEIP();
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(108), null, (object BPHHALPPCME) =>
			{
				LDPHCIMFFMB = false;
				if (JGFBIMOLNDJ)
				{
					Singleton<MessageSystemEx>.Instance.RemoveListener(4013u, BMBGKHPGBAM);
					JGFBIMOLNDJ = false;
				}
				Singleton<AccountNetCmdHandler>.Instance.PNIIGKDJKCO();
			});
		}

		[CompilerGenerated]
		private void FOBCFBCJBIJ(object BPHHALPPCME)
		{
			LJHHAHOHCCG = true;
		}

		private global::ONKMKGKDLOA<object> PAJLEMDGHCA(EEHDMHBCHJB PAPJDGEPNMB)
		{
			CJJDIKOABOG cJJDIKOABOG = PAPJDGEPNMB switch
			{
				EEHDMHBCHJB.Language => (CJJDIKOABOG)new LOACOFPFBDA(NIOIPALIGFG, CIKOMNEDFOD), 
				EEHDMHBCHJB.Sound => new DEKMCPFEJHP(ABAIOIJMAJA, CIKOMNEDFOD), 
				EEHDMHBCHJB.Graphic => new GMGPIFHMCDA(BHOLABKJBIG, CIKOMNEDFOD), 
				EEHDMHBCHJB.Others => new FEHDOMPIKGO(NHJLONNDGLA, CIKOMNEDFOD), 
				EEHDMHBCHJB.KeyBoard => new KMPAEIJOONB(MFANGJGOKGJ, CIKOMNEDFOD), 
				_ => throw new ArgumentOutOfRangeException("type", PAPJDGEPNMB, null), 
			};
			cJJDIKOABOG.PHJNOONAKID(LMIHKEFONGP);
			return cJJDIKOABOG;
		}

		private void BGGICDBDDDD(GameObject PJIBLJBPEAO)
		{
			if (LJHHAHOHCCG)
			{
				LJHHAHOHCCG = false;
				IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
				{
					LJHHAHOHCCG = true;
				});
				PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + GGKFJFGJJOD.EMLDGDEMDLC, 0);
				BMBGKHPGBAM(null);
				Singlet<PlatformLoginManager>.Instance.CustomerCenter();
			}
		}

		private void AKEAIFKBDPM(GameObject PJIBLJBPEAO)
		{
			if (PMHBGGCGBEF.interactable)
			{
				Singleton<ANOHKGCHPHH>.Instance.AIFCIHCOGPE();
			}
		}

		private void EFHKHLFMKMN(GameObject PJIBLJBPEAO)
		{
			_ = 4;
			/*Error near IL_0001: Not a type handle*/;
		}

		private global::ILIPKMFINDP<EEHDMHBCHJB> LEDMDHLNKCJ(EEHDMHBCHJB PAPJDGEPNMB)
		{
			if (PAPJDGEPNMB == EEHDMHBCHJB.KeyBoard && GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
			{
				return null;
			}
			global::KMKBDEOCMGL<EEHDMHBCHJB> kMKBDEOCMGL = new global::KMKBDEOCMGL<EEHDMHBCHJB>(FAALMOIFKAC.AGKMMNILDEP());
			switch (PAPJDGEPNMB)
			{
			case EEHDMHBCHJB.Language:
				kMKBDEOCMGL.FEHDHJECLIB(HOMJKCMHFCE.OEFJKLGKDEC(104079));
				break;
			case EEHDMHBCHJB.Sound:
				kMKBDEOCMGL.FEHDHJECLIB(HOMJKCMHFCE.OEFJKLGKDEC(104001));
				break;
			case EEHDMHBCHJB.Graphic:
				kMKBDEOCMGL.FEHDHJECLIB(HOMJKCMHFCE.OEFJKLGKDEC(104002));
				break;
			case EEHDMHBCHJB.Others:
				kMKBDEOCMGL.FEHDHJECLIB(HOMJKCMHFCE.OEFJKLGKDEC(104004));
				break;
			case EEHDMHBCHJB.KeyBoard:
				kMKBDEOCMGL.FEHDHJECLIB(HOMJKCMHFCE.OEFJKLGKDEC(104078));
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			HGIHBCLMEKB.Add(kMKBDEOCMGL);
			return kMKBDEOCMGL;
		}
	}

	private Button OMBLGEKENFA;

	private Button JPILKHHMAJK;

	private ScrollListChild EGDLMFKGAEN;

	private RectTransform BDGMAJFHHKD;

	private RectTransform AFOLFGEKABB;

	private Animator EOBHELMIIEL;

	private RectTransform KFDEIFFHHHG;

	private RectTransform BCBOHDEAIIA;

	private Button BNOPPBJFFCM;

	private UIReplaceSkin PHCECPODPJA;

	private readonly global::GCIBBJCGLOA<JGOFFJBHLNJ.KANKMOKFEMF> BKHJBFEHBGD = new global::GCIBBJCGLOA<JGOFFJBHLNJ.KANKMOKFEMF>();

	private List<CKNNOPBNPNF> HGIHBCLMEKB = new List<CKNNOPBNPNF>();

	private RolePublicCmdData IJADJAEMHJE;

	private int MMENDLKIPGM;

	private global::ILIPKMFINDP<JGOFFJBHLNJ.KANKMOKFEMF> LEDMDHLNKCJ(JGOFFJBHLNJ.KANKMOKFEMF PAPJDGEPNMB)
	{
		CKNNOPBNPNF cKNNOPBNPNF = new CKNNOPBNPNF(EGDLMFKGAEN.AGKMMNILDEP());
		switch (PAPJDGEPNMB)
		{
		case JGOFFJBHLNJ.KANKMOKFEMF.PlayerInfo:
			cKNNOPBNPNF.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(900016));
			cKNNOPBNPNF.FNHOIPPPNIL("Main/NameCardDetail");
			break;
		case JGOFFJBHLNJ.KANKMOKFEMF.Settings:
			cKNNOPBNPNF.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(900018));
			break;
		case JGOFFJBHLNJ.KANKMOKFEMF.ResourceSetting:
			cKNNOPBNPNF.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(104308));
			break;
		}
		HGIHBCLMEKB.Add(cKNNOPBNPNF);
		return cKNNOPBNPNF;
	}

	private void BMBGKHPGBAM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 0 - /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI.AKPGFBCHOBE();
	}

	private void BHCIFAKBNFI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MAIFJPCNBGP();
	}

	private void MAIFJPCNBGP()
	{
		BKHJBFEHBGD.DPBOFHKMDAJ();
		BKHJBFEHBGD.PPLJNFLDJLE();
	}

	public OOKFJGMHLJB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void IPEAIHMKNBB()
	{
		BKHJBFEHBGD.DKBKLDLGDNG();
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommanderInfoPanel);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		MAIFJPCNBGP();
	}

	private void KBIFPHDKPAB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (BKHJBFEHBGD.CNMPMJAMKAG.MEHMEIGAFLP == JGOFFJBHLNJ.KANKMOKFEMF.PlayerInfo)
		{
			BGGHMCBKMGM(Singleton<JEPOOGBMJDN>.Instance.LJGMLMNMDFN());
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		NIJFPKFILIB nIJFPKFILIB = (NIJFPKFILIB)MMCIMBBDCPD.CEGOMBCLFEM;
		IJADJAEMHJE = nIJFPKFILIB.NABHKIKNLIL;
		BKHJBFEHBGD.MLOGMAKDOEA(nIJFPKFILIB.DGPCEFJHGBL);
		if (nIJFPKFILIB.DGPCEFJHGBL == JGOFFJBHLNJ.KANKMOKFEMF.Settings)
		{
			BLCCFHPAEGE bLCCFHPAEGE = BKHJBFEHBGD.NAFEKOCCLMC<BLCCFHPAEGE>(JGOFFJBHLNJ.KANKMOKFEMF.Settings);
			bLCCFHPAEGE.KBKMNFKLIMC(nIJFPKFILIB.LOCPAEIAEGL);
			bLCCFHPAEGE.CPOEGDGBKNB(nIJFPKFILIB.FKFCBLDGDBG);
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1608u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.AddListener(1150u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.AddListener(1607u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.AddListener(1610u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.AddListener(4013u, BMBGKHPGBAM);
		Singleton<MessageSystemEx>.Instance.AddListener(42404u, KBIFPHDKPAB);
		MMENDLKIPGM = DOIAAKIFOEE.IMGCCKBNKIG(11u);
	}

	public void NNGOFICJPIM(bool NMBFAHLNFFF)
	{
		BKHJBFEHBGD.NAFEKOCCLMC<BLCCFHPAEGE>(JGOFFJBHLNJ.KANKMOKFEMF.Settings).NNGOFICJPIM(NMBFAHLNFFF);
	}

	private void OFFHNOLIHAF(GameObject PJIBLJBPEAO)
	{
		Singleton<FKDAJOKPBHC>.Instance.OPENIHFCBKD();
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>();
		OMBLGEKENFA = componentInChildren.GMBACJEEACH<Button>("mBtn_Back");
		JPILKHHMAJK = componentInChildren.GMBACJEEACH<Button>("mBtnHome");
		EGDLMFKGAEN = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollChild_Tab");
		BDGMAJFHHKD = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_PlayerInfo");
		AFOLFGEKABB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Settings");
		EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
		KFDEIFFHHHG = componentInChildren.GMBACJEEACH<RectTransform>("mInput_TopTabL");
		BCBOHDEAIIA = componentInChildren.GMBACJEEACH<RectTransform>("mInput_TopTabR");
		BNOPPBJFFCM = componentInChildren.GMBACJEEACH<Button>("mBtn_Google");
		PHCECPODPJA = componentInChildren.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
		BDGMAJFHHKD.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		AFOLFGEKABB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(JPILKHHMAJK).onClick = AEEILKBIADE;
		MHCKECCEIAH.DCCGIKDBLPO(BNOPPBJFFCM).onClick = OFFHNOLIHAF;
		BKHJBFEHBGD.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, OAHHLCAIPAH, MALDCMAGMNB);
		componentInChildren.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB, KFDEIFFHHHG, IPEAIHMKNBB);
		componentInChildren.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, BCBOHDEAIIA, EDOPDJNMJHN);
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1608u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1150u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1607u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1610u, BHCIFAKBNFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4013u, BMBGKHPGBAM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42404u, KBIFPHDKPAB);
		DOIAAKIFOEE.MFMMLCGFOJB();
		Singleton<BJMKLHLNMJL>.Instance.NGNMNNJEEIP();
		BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI?.BNMIMODLHDJ();
		BKHJBFEHBGD.GCOIBHGFMOC();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>();
		if (componentInChildren != null)
		{
			componentInChildren.BOMPAAMLPKN();
		}
		base.FALCDMCOLAO();
		if (!LobbyHelper.CPNLJKGNMAK())
		{
			return;
		}
		int num = DOIAAKIFOEE.IMGCCKBNKIG(11u);
		if (MMENDLKIPGM == num)
		{
			return;
		}
		bool flag = LobbyHelper.ELPMFBDPLID();
		if (num == 0)
		{
			if (flag != LobbyHelper.AAAPJLAGHMA())
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
				{
					Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<CLGELBDAINI>()?.MPGEJDDJMON();
					return;
				}
				LobbyHelper.EGGCOLENKMM(-1);
				Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: true, CBNCMFIAABF: true);
			}
		}
		else if ((flag && num != 1) || (!flag && num != 2))
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<CLGELBDAINI>()?.MPGEJDDJMON();
				return;
			}
			LobbyHelper.EGGCOLENKMM(-1);
			Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: true, CBNCMFIAABF: true);
		}
	}

	private void MALDCMAGMNB(JGOFFJBHLNJ.KANKMOKFEMF NLAPLMOGJLC, JGOFFJBHLNJ.KANKMOKFEMF MBJFDNPFFDM)
	{
		EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		if (MBJFDNPFFDM == JGOFFJBHLNJ.KANKMOKFEMF.PlayerInfo)
		{
			BKHJBFEHBGD.NAFEKOCCLMC<ILIPKHBIGHJ>(JGOFFJBHLNJ.KANKMOKFEMF.PlayerInfo)?.PJOKFJAKDKA();
			BGGHMCBKMGM(Singleton<JEPOOGBMJDN>.Instance.LJGMLMNMDFN());
		}
		else
		{
			BGGHMCBKMGM(JFEDNJNHILL.KEEFBDCJBCN());
		}
	}

	private object OAHHLCAIPAH(JGOFFJBHLNJ.KANKMOKFEMF PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			JGOFFJBHLNJ.KANKMOKFEMF.PlayerInfo => (object)IJADJAEMHJE, 
			JGOFFJBHLNJ.KANKMOKFEMF.Settings => null, 
			JGOFFJBHLNJ.KANKMOKFEMF.ResourceSetting => null, 
			_ => throw new ArgumentOutOfRangeException("type", PAPJDGEPNMB, null), 
		};
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!KBEBLHEANKM.OKNPILEHHAG())
		{
			Singlet<PlatformLoginManager>.Instance?.CheckCustomNewMsg();
		}
		CGECMKLPJAO();
		BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI?.CCCEDIBMMAM();
	}

	private void BGGHMCBKMGM(uint LCHBIFICKIB)
	{
		JFEDNJNHILL.AKCGLEODELE(PHCECPODPJA, LCHBIFICKIB);
		JFEDNJNHILL.JBCNALADBHC(OMBLGEKENFA.transform, LCHBIFICKIB);
		JFEDNJNHILL.JBCNALADBHC(JPILKHHMAJK.transform, LCHBIFICKIB);
		for (int i = 0; i < HGIHBCLMEKB.Count; i++)
		{
			HGIHBCLMEKB.get_Item(i).AKCGLEODELE(LCHBIFICKIB);
		}
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		/*Error near IL_0001: Not a type handle*/;
	}

	protected override void CGECMKLPJAO()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 0 - /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}

	private global::ONKMKGKDLOA<object> PAJLEMDGHCA(JGOFFJBHLNJ.KANKMOKFEMF PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			JGOFFJBHLNJ.KANKMOKFEMF.PlayerInfo => (global::ONKMKGKDLOA<object>)new IOJGHIEKDKK(BDGMAJFHHKD, this), 
			JGOFFJBHLNJ.KANKMOKFEMF.Settings => new BLCCFHPAEGE(AFOLFGEKABB, this), 
			JGOFFJBHLNJ.KANKMOKFEMF.ResourceSetting => new CCHHLHPJNIN(AFOLFGEKABB, this), 
			_ => throw new ArgumentOutOfRangeException("type", PAPJDGEPNMB, null), 
		};
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		MAIFJPCNBGP();
		BKHJBFEHBGD.CNMPMJAMKAG.MBIMCDNKBDI?.CCCEDIBMMAM();
	}

	private void EDOPDJNMJHN()
	{
		BKHJBFEHBGD.BABDJPIMKML();
	}
}
