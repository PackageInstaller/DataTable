using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Playstation.SDKBridge;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IILNGKLNLFD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MHDAIMFLMFL
	{
		public ANKPCLEFLPB tab;

		public IILNGKLNLFD _003C_003E4__this;

		public MHDAIMFLMFL()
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

		internal void OOAMCCJKFDD(GameObject index)
		{
			_003C_003E4__this.JANJCJEIHJC(tab.JFDBEBMJNEE);
		}
	}

	[CompilerGenerated]
	private sealed class AEAGIMCPNBP
	{
		public ANKPCLEFLPB tab;

		public IILNGKLNLFD _003C_003E4__this;

		internal void HINNFOCDOKD(GameObject index)
		{
			_003C_003E4__this.JANJCJEIHJC(tab.JFDBEBMJNEE);
		}

		public AEAGIMCPNBP()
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
	private sealed class HOMGAMFEDAJ
	{
		public ANKPCLEFLPB tab;

		public IILNGKLNLFD _003C_003E4__this;

		public HOMGAMFEDAJ()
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

		internal void ODBCLNELNIK(GameObject index)
		{
			_003C_003E4__this.JANJCJEIHJC(tab.JFDBEBMJNEE);
		}
	}

	private List<ANKPCLEFLPB> HGIHBCLMEKB = new List<ANKPCLEFLPB>();

	private List<RolePublicCmdData> FHMJHDJEAJL = new List<RolePublicCmdData>();

	private List<RolePublicCmdData> IDMDFFJFBHD = new List<RolePublicCmdData>();

	private List<RolePublicCmdData> NBCJMIIACFA = new List<RolePublicCmdData>();

	private List<RolePublicCmdData> NAOMCEBEPCO = new List<RolePublicCmdData>();

	private ComScreenItemV2Friend JKIOEAEGBAP;

	private int PJEHGANLHDB;

	private int DMDGELBAMNL;

	private ELFHGMIKNKC IGGJIGCDGHA;

	private int KALELNHKEBM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private SuperGridScrollerController MIKLMIPDIFF;

	private RectTransform JJEMJMGNHPB;

	private RectTransform MPIJNJIAOMB;

	private RectTransform PIOAADHLCOE;

	private ScrollListChild ADOFNHKNJLJ;

	private Text NIBLNHGMCBL;

	private Text IIPEONCPGMB;

	private ScrollListChild CNMOCOKDMBL;

	private RectTransform OBOEPKHJEBJ;

	private GFButton LDCNPBDAFHA;

	private InputField MNJNEDFMCBG;

	private Button FGCIOLJEIFF;

	private SuperGridScrollerController ACOJKCBMCCB;

	private Text DJKIADJHBBJ;

	private SuperGridScrollerController PNPBIJABNEM;

	private Component CAEKMBHLAIC;

	private RectTransform FKNLEMMBBID;

	private RectTransform KMAKGPDCOKA;

	private Text FJEAONFIMDO;

	private RectTransform PEKKAKEDDDA;

	private Animator EOBHELMIIEL;

	private RectTransform IBJOCGEIPMH;

	private RectTransform ECFFJPLOACL;

	private void JLHHMOINPHC()
	{
		FHMJHDJEAJL.Clear();
		if (JKIOEAEGBAP.FNOOFEDENDP() is List<RolePublicCmdData> collection)
		{
			FHMJHDJEAJL.AddRange(collection);
		}
		BKMIJMINLOD();
	}

	private void BLJFJJDBHPC()
	{
		if (KALELNHKEBM == 0)
		{
			EOBHELMIIEL.SetTrigger("Tab_FadeIn");
			if (JKIOEAEGBAP != null)
			{
				JKIOEAEGBAP.ELJBEGGFCNM(Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD(KPDHEALJFLN: true));
			}
			JLHHMOINPHC();
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
		}
		else if (KALELNHKEBM == 1)
		{
			if (Singleton<PDAFHONNGIH>.Instance.CFOIBMABPBN == 0L)
			{
				Singleton<PDAFHONNGIH>.Instance.GLKNGEKIANE((int BPHHALPPCME) =>
				{
					EOBHELMIIEL.SetTrigger("Tab_FadeIn");
					MPIJNJIAOMB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
					FIMENJIBJGK();
					IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Not a type handle*/;
					});
				});
				return;
			}
			EOBHELMIIEL.SetTrigger("Tab_FadeIn");
			MPIJNJIAOMB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			FIMENJIBJGK();
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
		}
		else if (KALELNHKEBM == 2)
		{
			EOBHELMIIEL.SetTrigger("Tab_FadeIn");
			JLCHCMBFOIP();
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
		}
		else
		{
			AIGJJEFHGEN();
		}
	}

	[CompilerGenerated]
	private void MGGCGABIBFB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001 && KALELNHKEBM == 1)
		{
			OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
			if (cNGCIHFGPBD != null)
			{
				RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(cNGCIHFGPBD.ELNACDAMPEL, 0L);
				rolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
				BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(rolePublicCmdData);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391019));
			}
		}
	}

	private void LGNCEHCFBIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HGIHBCLMEKB.get_Item(0).LDAEHIJLPDJ(Singleton<PDAFHONNGIH>.Instance.GACMIMEGKLM() != 0);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void AHDHICAMKAC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KALELNHKEBM == 1)
		{
			RolePublicCmdData rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.NIADJDKFAME();
			if (rolePublicCmdData == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391019));
				return;
			}
			BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(rolePublicCmdData);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
		}
	}

	private void CEMMAJJGOAA(GameObject PJIBLJBPEAO)
	{
		if (MNJNEDFMCBG.text == string.Empty)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391018));
			return;
		}
		ulong result = 0uL;
		ulong.TryParse(MNJNEDFMCBG.text, out result);
		if (result == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391019));
			return;
		}
		Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(result, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001 && KALELNHKEBM == 1)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(cNGCIHFGPBD.ELNACDAMPEL, 0L);
					rolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(rolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391019));
				}
			}
		});
	}

	[CompilerGenerated]
	private void FKCMFNDJDBB(object GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	[CompilerGenerated]
	private void IILIHFKPHLC(object GIANBBJADPH)
	{
		ECFFJPLOACL.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public IILNGKLNLFD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void AIGJJEFHGEN()
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			if (KALELNHKEBM == PJEHGANLHDB)
			{
				COEKOGEJOAG();
			}
			else if (KALELNHKEBM == DMDGELBAMNL)
			{
				NNCDPHBEOGH();
			}
		}
	}

	public void FJECLGEPLHE(int INLLLLLKLDA)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			AEAGIMCPNBP CS_0024_003C_003E8__locals15 = new AEAGIMCPNBP();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			Transform iIHMKDNGOAA = ADOFNHKNJLJ.GHHMGPGKEBD();
			CS_0024_003C_003E8__locals15.tab = new ANKPCLEFLPB(iIHMKDNGOAA);
			CS_0024_003C_003E8__locals15.tab.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(100022), INLLLLLKLDA);
			CS_0024_003C_003E8__locals15.tab.LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals15.tab.LGIJLGKEHGO).onClick = (GameObject index) =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals15.tab.JFDBEBMJNEE);
			};
			HGIHBCLMEKB.Add(CS_0024_003C_003E8__locals15.tab);
			PJEHGANLHDB = INLLLLLKLDA;
			HOMGAMFEDAJ CS_0024_003C_003E8__locals17 = new HOMGAMFEDAJ();
			CS_0024_003C_003E8__locals17._003C_003E4__this = this;
			Transform iIHMKDNGOAA2 = ADOFNHKNJLJ.GHHMGPGKEBD();
			CS_0024_003C_003E8__locals17.tab = new ANKPCLEFLPB(iIHMKDNGOAA2);
			CS_0024_003C_003E8__locals17.tab.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(60082), INLLLLLKLDA + 1);
			CS_0024_003C_003E8__locals17.tab.LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals17.tab.LGIJLGKEHGO).onClick = (GameObject index) =>
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals17.tab.JFDBEBMJNEE);
			};
			HGIHBCLMEKB.Add(CS_0024_003C_003E8__locals17.tab);
			DMDGELBAMNL = INLLLLLKLDA + 1;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		PEFEECLIDJG();
		MIKLMIPDIFF.FNDPOPNPFMI = PFNBMONGJLL;
		MIKLMIPDIFF.PLPAJEHLGFB = OCMLGDNHKOB;
		KLCEIJNCGIN();
		NKMKAMAAGBN();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(210001u, AHDHICAMKAC);
		Singleton<MessageSystemEx>.Instance.AddListener(210003u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.AddListener(210004u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.AddListener(210007u, DMOKAJCLFIN);
		Singleton<MessageSystemEx>.Instance.AddListener(210005u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.AddListener(210008u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.AddListener(250000u, LGNCEHCFBIL);
		Singleton<MessageSystemEx>.Instance.AddListener(210009u, MNLOHACMAGJ);
	}

	private void FIMENJIBJGK()
	{
		KOCCDIBIHOI();
		IDMDFFJFBHD = Singleton<PDAFHONNGIH>.Instance.BBADABAHFIK;
		IBJOCGEIPMH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		MIKLMIPDIFF.NDHGHLJMJKB = IDMDFFJFBHD.Count;
		MIKLMIPDIFF.OOBMAFNFHCM();
		MIKLMIPDIFF.ACJOBJIEFBO();
		MIKLMIPDIFF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		MNJNEDFMCBG.text = string.Empty;
	}

	private void NKMKAMAAGBN()
	{
		foreach (ANKPCLEFLPB item in HGIHBCLMEKB)
		{
			item.MHEEICBDOEE();
		}
		HGIHBCLMEKB.Clear();
		List<int> list = new List<int> { 391001, 391002, 391003 };
		int num = 3;
		for (int i = 0; i < num; i++)
		{
			MHDAIMFLMFL CS_0024_003C_003E8__locals8 = new MHDAIMFLMFL();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			Transform iIHMKDNGOAA = ADOFNHKNJLJ.GHHMGPGKEBD();
			CS_0024_003C_003E8__locals8.tab = new ANKPCLEFLPB(iIHMKDNGOAA);
			CS_0024_003C_003E8__locals8.tab.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(list.get_Item(i)), i);
			CS_0024_003C_003E8__locals8.tab.LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals8.tab.LGIJLGKEHGO).onClick = (GameObject index) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals8.tab.JFDBEBMJNEE);
			};
			HGIHBCLMEKB.Add(CS_0024_003C_003E8__locals8.tab);
		}
		HGIHBCLMEKB.get_Item(0).LDAEHIJLPDJ(Singleton<PDAFHONNGIH>.Instance.GACMIMEGKLM() != 0);
		HGIHBCLMEKB.get_Item(2).LDAEHIJLPDJ(Singleton<PDAFHONNGIH>.Instance.LFNBOPJIKAK() != 0);
		FJECLGEPLHE(num);
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			int jFDBEBMJNEE = Convert.ToInt32(MMCIMBBDCPD.CEGOMBCLFEM);
			JANJCJEIHJC(jFDBEBMJNEE);
		}
		else
		{
			JANJCJEIHJC(0);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		MIKLMIPDIFF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Friend");
		JJEMJMGNHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Friend");
		MPIJNJIAOMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Add");
		PIOAADHLCOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Apply");
		ADOFNHKNJLJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Tab");
		NIBLNHGMCBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FriendNum");
		IIPEONCPGMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StarNum");
		CNMOCOKDMBL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Screen");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Refresh");
		MNJNEDFMCBG = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInput_Search");
		FGCIOLJEIFF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Search");
		ACOJKCBMCCB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Add");
		DJKIADJHBBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ApplyNum");
		PNPBIJABNEM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Apply");
		CAEKMBHLAIC = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_NoneApply");
		FKNLEMMBBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Top");
		KMAKGPDCOKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TopAdd");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		PEKKAKEDDDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FriendLine");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		IBJOCGEIPMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bottom");
		ECFFJPLOACL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FriendContent");
	}

	private void KLCEIJNCGIN()
	{
		if (JKIOEAEGBAP != null)
		{
			return;
		}
		FHMJHDJEAJL = Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD(KPDHEALJFLN: true);
		JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.POABCIDENCI(CNMOCOKDMBL.gameObject, FHMJHDJEAJL, () =>
		{
			JLHHMOINPHC();
			ECFFJPLOACL.KJKHOEOBEPE(JLDANEKNAAH: false);
			IGGJIGCDGHA?.OFCHJEBIIKP();
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
			{
				ECFFJPLOACL.KJKHOEOBEPE(JLDANEKNAAH: true);
			});
		}, null, MJFOEKIIKNI: true);
	}

	private void OCMLGDNHKOB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI.DMLAAAJAFLL is MLKGBDBCDLI mLKGBDBCDLI))
		{
			return;
		}
		RolePublicCmdData fOKCCMBPPMC = null;
		MLKGBDBCDLI.JBDLHAKCFEO pAPJDGEPNMB = MLKGBDBCDLI.JBDLHAKCFEO.None;
		if (KALELNHKEBM == 0)
		{
			fOKCCMBPPMC = FHMJHDJEAJL.get_Item(JFDBEBMJNEE);
			pAPJDGEPNMB = MLKGBDBCDLI.JBDLHAKCFEO.Friend;
		}
		else if (KALELNHKEBM == 1)
		{
			fOKCCMBPPMC = IDMDFFJFBHD.get_Item(JFDBEBMJNEE);
			pAPJDGEPNMB = MLKGBDBCDLI.JBDLHAKCFEO.Stranger;
		}
		else if (KALELNHKEBM == 2)
		{
			fOKCCMBPPMC = NBCJMIIACFA.get_Item(JFDBEBMJNEE);
			pAPJDGEPNMB = MLKGBDBCDLI.JBDLHAKCFEO.Applier;
		}
		else if (KALELNHKEBM == PJEHGANLHDB)
		{
			fOKCCMBPPMC = NAOMCEBEPCO.get_Item(JFDBEBMJNEE);
			pAPJDGEPNMB = MLKGBDBCDLI.JBDLHAKCFEO.BlackList;
		}
		else if (DMDGELBAMNL == KALELNHKEBM)
		{
			ulong key = PlaystationSDKBridge.IMEHFOJFKKB.LNOGCGEPFIJ.get_Item(JFDBEBMJNEE);
			if (Singleton<CFJIDOGOJDE>.Instance.OCKACJEAJPL.TryGetValue(key, out var value))
			{
				fOKCCMBPPMC = value;
			}
			pAPJDGEPNMB = MLKGBDBCDLI.JBDLHAKCFEO.PlaystationBlackList;
		}
		mLKGBDBCDLI.CNOJEBGJKCK(JFDBEBMJNEE, fOKCCMBPPMC, pAPJDGEPNMB);
	}

	private void AFGCACKPFID(GameObject PJIBLJBPEAO)
	{
		if (Singleton<PDAFHONNGIH>.Instance.CNMIBNLGAMB(out var EGALDDHOONF))
		{
			Singleton<PDAFHONNGIH>.Instance.GLKNGEKIANE((int BPHHALPPCME) =>
			{
				ECFFJPLOACL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				FIMENJIBJGK();
				ECFFJPLOACL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			});
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(391014), EGALDDHOONF));
		}
	}

	private void HOPAHGNMAHL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KALELNHKEBM == 0)
		{
			if (JKIOEAEGBAP != null)
			{
				JKIOEAEGBAP.ELJBEGGFCNM(Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD(KPDHEALJFLN: true));
			}
			JLHHMOINPHC();
		}
	}

	[CompilerGenerated]
	private void CFEMNHDNNKF(object GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	[CompilerGenerated]
	private void OKBIJCGLOII(int BPHHALPPCME)
	{
		EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		MPIJNJIAOMB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		FIMENJIBJGK();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	private void KOCCDIBIHOI()
	{
		JJEMJMGNHPB.gameObject.KLCJCELOAKB(KALELNHKEBM == 0);
		PEKKAKEDDDA.gameObject.KLCJCELOAKB(KALELNHKEBM == 0);
		MPIJNJIAOMB.gameObject.KLCJCELOAKB(KALELNHKEBM == 1);
		PIOAADHLCOE.gameObject.KLCJCELOAKB(KALELNHKEBM == 2);
		FKNLEMMBBID.gameObject.KLCJCELOAKB(KALELNHKEBM != 0);
		KMAKGPDCOKA.gameObject.KLCJCELOAKB(KALELNHKEBM == 1);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		HGIHBCLMEKB.get_Item(0).LDAEHIJLPDJ(Singleton<PDAFHONNGIH>.Instance.GACMIMEGKLM() != 0);
		foreach (LoopGridViewItem item in MIKLMIPDIFF.MPMPDFCPKKC())
		{
			((MLKGBDBCDLI)item.DMLAAAJAFLL).MAIFJPCNBGP();
		}
	}

	[CompilerGenerated]
	private void FLDOADJKEAG(object GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < HGIHBCLMEKB.Count)
		{
			if (HGIHBCLMEKB.get_Item(KALELNHKEBM) != null)
			{
				HGIHBCLMEKB.get_Item(KALELNHKEBM).NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
			if (HGIHBCLMEKB.get_Item(JFDBEBMJNEE) != null)
			{
				HGIHBCLMEKB.get_Item(JFDBEBMJNEE).NKKEJDKGIKJ(GFDABLKFBKG: true);
			}
			KALELNHKEBM = JFDBEBMJNEE;
			BLJFJJDBHPC();
		}
	}

	private void EHLCBIECOKD()
	{
		KOCCDIBIHOI();
		IBJOCGEIPMH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		MIKLMIPDIFF.NDHGHLJMJKB = PlaystationSDKBridge.IMEHFOJFKKB.LNOGCGEPFIJ.Count;
		MIKLMIPDIFF.OOBMAFNFHCM();
		MIKLMIPDIFF.ACJOBJIEFBO();
		MIKLMIPDIFF.gameObject.KLCJCELOAKB(PlaystationSDKBridge.IMEHFOJFKKB.LNOGCGEPFIJ.Count > 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(PlaystationSDKBridge.IMEHFOJFKKB.LNOGCGEPFIJ.Count == 0);
		FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(100212);
		DJKIADJHBBJ.text = $"{PlaystationSDKBridge.IMEHFOJFKKB.LNOGCGEPFIJ.Count}";
	}

	private void KIEKMIDMBMJ(bool JBDKHIDMFIL = false)
	{
		KOCCDIBIHOI();
		NAOMCEBEPCO = Singleton<CFJIDOGOJDE>.Instance.IPDDLMEFDMH;
		MIKLMIPDIFF.NDHGHLJMJKB = NAOMCEBEPCO.Count;
		MIKLMIPDIFF.OOBMAFNFHCM();
		MIKLMIPDIFF.ACJOBJIEFBO();
		MIKLMIPDIFF.gameObject.KLCJCELOAKB(NAOMCEBEPCO.Count > 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(NAOMCEBEPCO.Count <= 0);
		FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(100212);
		DJKIADJHBBJ.text = $"{NAOMCEBEPCO.Count}/{LKPKEOCIFAI.NFHGNKKDPII.KGOFJFCKDPC}";
		if (!JBDKHIDMFIL)
		{
			Singleton<CFJIDOGOJDE>.Instance.INBCJIDGFJL();
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	[CompilerGenerated]
	private void OBDLIHIOAPF(object GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void PFNBMONGJLL(LoopGridViewItem OIAPNLFMIFI)
	{
		MLKGBDBCDLI iMBDBDFDNLH = new MLKGBDBCDLI(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void COEKOGEJOAG()
	{
		EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		KIEKMIDMBMJ();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	[CompilerGenerated]
	private void IGFAGBEDBOO(object GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		MIKLMIPDIFF.MPMPDFCPKKC()?.ForEach((LoopGridViewItem item) =>
		{
			if (item.DMLAAAJAFLL is MLKGBDBCDLI mLKGBDBCDLI)
			{
				mLKGBDBCDLI?.LKOLLIOIEBI();
			}
		});
	}

	private void DMOKAJCLFIN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HGIHBCLMEKB.get_Item(2).LDAEHIJLPDJ(Singleton<PDAFHONNGIH>.Instance.LFNBOPJIKAK() != 0);
		if (KALELNHKEBM == 2)
		{
			JLCHCMBFOIP();
		}
	}

	[CompilerGenerated]
	private void LANPHAOODHD(object GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = AFGCACKPFID;
		MHCKECCEIAH.DCCGIKDBLPO(FGCIOLJEIFF).onClick = CEMMAJJGOAA;
	}

	[CompilerGenerated]
	private void FCEFONDODBI()
	{
		JLHHMOINPHC();
		ECFFJPLOACL.KJKHOEOBEPE(JLDANEKNAAH: false);
		IGGJIGCDGHA?.OFCHJEBIIKP();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
		{
			ECFFJPLOACL.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
	}

	[CompilerGenerated]
	private void HJGDNIIJJBH(int BPHHALPPCME)
	{
		ECFFJPLOACL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		FIMENJIBJGK();
		ECFFJPLOACL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
	}

	private void JLCHCMBFOIP()
	{
		KOCCDIBIHOI();
		NBCJMIIACFA = Singleton<PDAFHONNGIH>.Instance.CNAHBKLIKJN;
		IBJOCGEIPMH.gameObject.KLCJCELOAKB(NBCJMIIACFA.Count > 0);
		MIKLMIPDIFF.NDHGHLJMJKB = NBCJMIIACFA.Count;
		MIKLMIPDIFF.OOBMAFNFHCM();
		MIKLMIPDIFF.ACJOBJIEFBO();
		MIKLMIPDIFF.gameObject.KLCJCELOAKB(NBCJMIIACFA.Count > 0);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(NBCJMIIACFA.Count == 0);
		FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(391031);
		DJKIADJHBBJ.text = $"{NBCJMIIACFA.Count}/{LKPKEOCIFAI.NFHGNKKDPII.KGOFJFCKDPC}";
	}

	private void MNLOHACMAGJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<RolePublicCmdData> nAOMCEBEPCO = NAOMCEBEPCO;
		if (KALELNHKEBM != PJEHGANLHDB)
		{
			return;
		}
		if (IHIJNGMLPPK.PGLIFEADPLM != null)
		{
			List<RolePublicCmdData> list = Singleton<CFJIDOGOJDE>.Instance.IPDDLMEFDMH;
			if (list.Count == nAOMCEBEPCO.Count)
			{
				HashSet<ulong> hashSet = new HashSet<ulong>();
				foreach (RolePublicCmdData item in nAOMCEBEPCO)
				{
					hashSet.Add(item.FMMHLGLPKKM);
				}
				{
					foreach (RolePublicCmdData item2 in list)
					{
						if (!hashSet.Contains(item2.FMMHLGLPKKM))
						{
							KIEKMIDMBMJ(JBDKHIDMFIL: true);
							break;
						}
					}
					return;
				}
			}
			KIEKMIDMBMJ(JBDKHIDMFIL: true);
		}
		else if (!Singleton<CFJIDOGOJDE>.Instance.BMLLMAJGLNL())
		{
			KIEKMIDMBMJ(JBDKHIDMFIL: true);
		}
	}

	private void NNCDPHBEOGH()
	{
		EOBHELMIIEL.SetTrigger("Tab_FadeIn");
		EHLCBIECOKD();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BKMIJMINLOD()
	{
		KOCCDIBIHOI();
		IBJOCGEIPMH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(FHMJHDJEAJL.Count == 0);
		FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(391012);
		MIKLMIPDIFF.NDHGHLJMJKB = FHMJHDJEAJL.Count;
		MIKLMIPDIFF.OOBMAFNFHCM();
		MIKLMIPDIFF.gameObject.KLCJCELOAKB(FHMJHDJEAJL.Count > 0);
		NIBLNHGMCBL.text = $"{FHMJHDJEAJL.Count}/{LKPKEOCIFAI.NFHGNKKDPII.PNNHILLLLCK}";
		IIPEONCPGMB.text = $"{Singleton<PDAFHONNGIH>.Instance.CMMAHDKKNMI}/{LKPKEOCIFAI.NFHGNKKDPII.BANKBNOPMGL}";
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (ANKPCLEFLPB item in HGIHBCLMEKB)
		{
			item.MHEEICBDOEE();
		}
		HGIHBCLMEKB.Clear();
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.MHEEICBDOEE();
		}
		JKIOEAEGBAP = null;
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(210001u, AHDHICAMKAC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(210003u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(210007u, DMOKAJCLFIN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(210005u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(210008u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(250000u, LGNCEHCFBIL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(210004u, HOPAHGNMAHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(210009u, MNLOHACMAGJ);
	}
}
