using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ELJFJDNHIBO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MGMPAIAGDBD
	{
		public ELJFJDNHIBO _003C_003E4__this;

		public int listIndex;

		public int listCount;

		internal void IONALCKIEOG(object o)
		{
			if (_003C_003E4__this.ABLDEGIIBAN)
			{
				for (int i = 0; i < listCount; i++)
				{
					uint num = _003C_003E4__this.LCDHJMAFOOM.get_Item(i);
					if (_003C_003E4__this.AOAEFJLBIMH != 0)
					{
						if (_003C_003E4__this.AOAEFJLBIMH == num)
						{
							listIndex = i;
							break;
						}
					}
					else if (_003C_003E4__this.ICCJCJHGBLH == num)
					{
						listIndex = i;
						break;
					}
				}
			}
			_003C_003E4__this.OGLGIEJGNMM.CHMBEHKCGJE(listIndex);
			_003C_003E4__this.OGLGIEJGNMM.OOBMAFNFHCM();
		}

		public MGMPAIAGDBD()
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
	private sealed class IPFKKMPBIGO
	{
		public ELJFJDNHIBO _003C_003E4__this;

		public OPLBHPJEIDE item;

		public IPFKKMPBIGO()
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

		internal void BICOMKGPMGH(OPLBHPJEIDE i)
		{
			_003C_003E4__this.EGAFBHCLDMI(item, LDMHEHEFKNL: true);
		}
	}

	[CompilerGenerated]
	private sealed class PLNOCHIOPLM
	{
		public ELJFJDNHIBO _003C_003E4__this;

		public OBNDPEFMLBD simCombatData;

		public PLNOCHIOPLM()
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

		internal void LNCIAHAOFIP(int code)
		{
			_003C_003E4__this.EKLHLCICAGO.interactable = true;
			if (code == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(_003C_003E4__this);
				PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}WeaponModWishSelect{simCombatData.ADJBNPIFEKD}", _003C_003E4__this.LDNIOCFFBFC);
				_003C_003E4__this.JJJJFNFNCAI.BHHGAOODPKH();
			}
		}
	}

	private ANCMFFHOLOH JJJJFNFNCAI;

	private bool ABLDEGIIBAN;

	private string[] OPBPNNCFELA;

	private List<uint> LCDHJMAFOOM;

	private int ICCJCJHGBLH;

	private OPLBHPJEIDE EJDBIFLELGF;

	private int LDNIOCFFBFC;

	private int CBEMPNBDGNE;

	private string GPOFOOJCJCF;

	private List<uint> ONDJKEFHIJG = new List<uint>();

	private List<PBLJEEFFPIE> CGNMJEPNIAA = new List<PBLJEEFFPIE>();

	private uint JECPJGJBOKO;

	private uint AOAEFJLBIMH;

	private List<INJBADPHLNC> JHCPFNHDNPD = new List<INJBADPHLNC>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button EBKJPOHGDOK;

	private Animator KNLOEPNJDIK;

	private Button GDAFPBPJKPG;

	private ScrollListChild HHJHDONLOEM;

	private ScrollListChild JOLDAEBMMHO;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private SuperGridScrollerController OGLGIEJGNMM;

	private RectTransform GPODBHLHPDP;

	private ScrollListChild HGOGOGLIAAA;

	private Text KBOMLNAKKAE;

	private RectTransform IOEGJBHDJDP;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HHJHDONLOEM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftContent");
		JOLDAEBMMHO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RightContent");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		OGLGIEJGNMM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mLoopGridView_ItemList");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		HGOGOGLIAAA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Avatar");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
	}

	private void HGAIFLHMMLJ()
	{
		OGLGIEJGNMM.FNDPOPNPFMI = KFPHNKPNIPP;
		OGLGIEJGNMM.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int num = CGNMJEPNIAA.Count - 1; num >= 0; num--)
		{
			CGNMJEPNIAA.get_Item(num).MHEEICBDOEE();
		}
		CGNMJEPNIAA.Clear();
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

	public void NODDLGGDGEK<T>(T[] GNCIPBELLEF, int JFDBEBMJNEE)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and VT
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		T val = default;
		if (Unsafe.As<object, UIntPtr>(ref (object)(/*Error near IL_0008: Stack underflow*/ + /*Error near IL_0008: Stack underflow*/)) >= Unsafe.As<T, UIntPtr>(ref val))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((byte[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/];
		/*Error near IL_000e: Unknown opcode: 0x77*/;
	}

	private void BGHDKLHLGAE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EFPAFAJKLJK();
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MNCKMCIDAGP()
	{
		for (int i = 0; i < CGNMJEPNIAA.Count; i++)
		{
			CGNMJEPNIAA.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < ONDJKEFHIJG.Count; j++)
		{
			uint iNOOHKKLAAB = ONDJKEFHIJG.get_Item(j);
			PBLJEEFFPIE pBLJEEFFPIE;
			if (j < CGNMJEPNIAA.Count)
			{
				pBLJEEFFPIE = CGNMJEPNIAA.get_Item(j);
			}
			else
			{
				pBLJEEFFPIE = new PBLJEEFFPIE(JOLDAEBMMHO.GHHMGPGKEBD());
				CGNMJEPNIAA.Add(pBLJEEFFPIE);
			}
			pBLJEEFFPIE.AGHHMENBCAK(IDJOLHPECMD: true);
			pBLJEEFFPIE.PKBKGFGNFBL(iNOOHKKLAAB);
		}
	}

	[CompilerGenerated]
	private void CMNLLFLEAFG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PKBKGFGNFBL()
	{
		MGMPAIAGDBD CS_0024_003C_003E8__locals15 = new MGMPAIAGDBD();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(JJJJFNFNCAI.BJHIGAPDGBP);
		List<uint> list = new List<uint>();
		string[] array = dataById.EGKLGCFOBFP.EFBNCCHMFCE.Split(',');
		JECPJGJBOKO = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(Singleton<AccountNetCmdHandler>.Instance.LCIGCPDIAJL());
		AOAEFJLBIMH = 0u;
		if (JECPJGJBOKO != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.NHGMELIBPCD.GetDataById(JECPJGJBOKO)?.BJHIGAPDGBP;
			if (repeatedField != null && HOMJKCMHFCE.LCKCNCHCODK(repeatedField[0], HOMJKCMHFCE.AMIMOHLAOML.SuitGun))
			{
				FKIMCGPHGID dataById2 = LKPKEOCIFAI.EMFJMALGIBD.GetDataById(repeatedField[0]);
				AOAEFJLBIMH = dataById2.CILHKKEOMLJ;
				for (int i = 0; i < dataById.FEPOHKFJMDL.Count; i++)
				{
					if (HOMJKCMHFCE.LCKCNCHCODK(dataById.FEPOHKFJMDL[i], HOMJKCMHFCE.AMIMOHLAOML.SuitTab))
					{
						if (dataById.FEPOHKFJMDL[i] != dataById2.CILHKKEOMLJ)
						{
							list.Add(dataById.FEPOHKFJMDL[i]);
							continue;
						}
						list.Insert(0, dataById.FEPOHKFJMDL[i]);
						NODDLGGDGEK(array, i);
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < dataById.FEPOHKFJMDL.Count; j++)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(dataById.FEPOHKFJMDL[j], HOMJKCMHFCE.AMIMOHLAOML.SuitTab))
				{
					list.Add(dataById.FEPOHKFJMDL[j]);
				}
			}
		}
		LCDHJMAFOOM = list;
		OPBPNNCFELA = array;
		ICCJCJHGBLH = PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}WeaponModWishSelect{dataById.ADJBNPIFEKD}", -1);
		CS_0024_003C_003E8__locals15.listCount = LCDHJMAFOOM.Count;
		OGLGIEJGNMM.NDHGHLJMJKB = CS_0024_003C_003E8__locals15.listCount;
		CS_0024_003C_003E8__locals15.listIndex = 0;
		JMNKAHAFJKC(0.01f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals15._003C_003E4__this.ABLDEGIIBAN)
			{
				for (int k = 0; k < CS_0024_003C_003E8__locals15.listCount; k++)
				{
					uint num = CS_0024_003C_003E8__locals15._003C_003E4__this.LCDHJMAFOOM.get_Item(k);
					if (CS_0024_003C_003E8__locals15._003C_003E4__this.AOAEFJLBIMH != 0)
					{
						if (CS_0024_003C_003E8__locals15._003C_003E4__this.AOAEFJLBIMH == num)
						{
							CS_0024_003C_003E8__locals15.listIndex = k;
							break;
						}
					}
					else if (CS_0024_003C_003E8__locals15._003C_003E4__this.ICCJCJHGBLH == num)
					{
						CS_0024_003C_003E8__locals15.listIndex = k;
						break;
					}
				}
			}
			CS_0024_003C_003E8__locals15._003C_003E4__this.OGLGIEJGNMM.CHMBEHKCGJE(CS_0024_003C_003E8__locals15.listIndex);
			CS_0024_003C_003E8__locals15._003C_003E4__this.OGLGIEJGNMM.OOBMAFNFHCM();
		});
	}

	public ELJFJDNHIBO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			JJJJFNFNCAI = (ANCMFFHOLOH)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void EGAFBHCLDMI(OPLBHPJEIDE OIAPNLFMIFI, bool LDMHEHEFKNL = false)
	{
		CBEMPNBDGNE = OIAPNLFMIFI.CKBCDPFIMLH;
		LDNIOCFFBFC = (int)OIAPNLFMIFI.KEAMLOCMGJO;
		GPOFOOJCJCF = OIAPNLFMIFI.MLFJBEOIKBN;
		ONDJKEFHIJG = OIAPNLFMIFI.AIFEJNPCEFH;
		MNCKMCIDAGP();
		if (LDMHEHEFKNL)
		{
			OGLGIEJGNMM.OOBMAFNFHCM();
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PFMMCMNPFMG.GetDataById(LDNIOCFFBFC, ignoreEmpty: true)?.BJHIGAPDGBP;
		List<uint> list = new List<uint>();
		if (repeatedField != null)
		{
			list.AddRange(repeatedField);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (!HOMJKCMHFCE.LCKCNCHCODK(list.get_Item(num), HOMJKCMHFCE.AMIMOHLAOML.SuitGun))
				{
					list.RemoveAt(num);
				}
			}
		}
		if (list == null || list.Count <= 0)
		{
			GPODBHLHPDP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(list.get_Item(i)));
		}
		GPODBHLHPDP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		for (int j = 0; j < JHCPFNHDNPD.Count; j++)
		{
			JHCPFNHDNPD.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int k = 0; k < list2.Count; k++)
		{
			INJBADPHLNC iNJBADPHLNC;
			if (JHCPFNHDNPD.Count <= k)
			{
				iNJBADPHLNC = new INJBADPHLNC(HGOGOGLIAAA.GHHMGPGKEBD());
				JHCPFNHDNPD.Add(iNJBADPHLNC);
			}
			else
			{
				iNJBADPHLNC = JHCPFNHDNPD.get_Item(k);
			}
			iNJBADPHLNC.AGHHMENBCAK(IDJOLHPECMD: true);
			iNJBADPHLNC.PKBKGFGNFBL(list2.get_Item(k));
		}
	}

	private void EFPAFAJKLJK()
	{
		PLNOCHIOPLM CS_0024_003C_003E8__locals7 = new PLNOCHIOPLM();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (JJJJFNFNCAI.AOFAFPJLPLK != null)
		{
			JJJJFNFNCAI.AOFAFPJLPLK(LDNIOCFFBFC);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JJJJFNFNCAI.BJHIGAPDGBP);
		CS_0024_003C_003E8__locals7.simCombatData = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(JJJJFNFNCAI.BJHIGAPDGBP);
		if (!Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(dataById.KLAEPHABIBA))
		{
			return;
		}
		EKLHLCICAGO.interactable = false;
		Singleton<KILGDGPEMBF>.Instance.HKAKNIALLJA(dataById.IHCHOJFOAAJ, (uint)dataById.PAPJDGEPNMB, (uint)LDNIOCFFBFC, (int code) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.EKLHLCICAGO.interactable = true;
			if (code == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(CS_0024_003C_003E8__locals7._003C_003E4__this);
				PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}WeaponModWishSelect{CS_0024_003C_003E8__locals7.simCombatData.ADJBNPIFEKD}", CS_0024_003C_003E8__locals7._003C_003E4__this.LDNIOCFFBFC);
				CS_0024_003C_003E8__locals7._003C_003E4__this.JJJJFNFNCAI.BHHGAOODPKH();
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void NDCJLKFNPLF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ABLDEGIIBAN = true;
		IOEGJBHDJDP.KJKHOEOBEPE(JJJJFNFNCAI.AOFAFPJLPLK == null);
		KBOMLNAKKAE.text = ((JJJJFNFNCAI.AOFAFPJLPLK == null) ? HOMJKCMHFCE.OEFJKLGKDEC(103170) : HOMJKCMHFCE.OEFJKLGKDEC(360061));
		BGHDKLHLGAE();
		HGAIFLHMMLJ();
		PKBKGFGNFBL();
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

	[CompilerGenerated]
	private void JDPMFKOAGAN(GameObject PJIBLJBPEAO)
	{
		EFPAFAJKLJK();
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	[CompilerGenerated]
	private void LBBFKLNJCMD(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		IPFKKMPBIGO CS_0024_003C_003E8__locals15 = new IPFKKMPBIGO();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		uint num = LCDHJMAFOOM.get_Item(AJHOHMNKFJH);
		CS_0024_003C_003E8__locals15.item = (OPLBHPJEIDE)MHKAFCPGLBK.DMLAAAJAFLL;
		CS_0024_003C_003E8__locals15.item.PKBKGFGNFBL(num, AJHOHMNKFJH, ICCJCJHGBLH == num);
		string eFBNCCHMFCE = ((AJHOHMNKFJH >= OPBPNNCFELA.Length) ? string.Empty : OPBPNNCFELA[AJHOHMNKFJH]);
		if (MFOJJCADFLK.FNGCCMMKDEK(eFBNCCHMFCE))
		{
			LoggerHelper.Error("未找到配置");
		}
		CS_0024_003C_003E8__locals15.item.BGNJBNKOFKF(eFBNCCHMFCE);
		CS_0024_003C_003E8__locals15.item.BAIMCHGAJMC((OPLBHPJEIDE i) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.EGAFBHCLDMI(CS_0024_003C_003E8__locals15.item, LDMHEHEFKNL: true);
		});
		CS_0024_003C_003E8__locals15.item.KBHKCIHMBBK(LDNIOCFFBFC);
		CS_0024_003C_003E8__locals15.item.NGFHOCBBLPB(num == AOAEFJLBIMH);
		if (!ABLDEGIIBAN)
		{
			return;
		}
		if (AOAEFJLBIMH != 0)
		{
			if (AOAEFJLBIMH == CS_0024_003C_003E8__locals15.item.KEAMLOCMGJO)
			{
				EJDBIFLELGF = CS_0024_003C_003E8__locals15.item;
				ABLDEGIIBAN = false;
			}
		}
		else if (ICCJCJHGBLH > 0)
		{
			if (ICCJCJHGBLH == CS_0024_003C_003E8__locals15.item.KEAMLOCMGJO)
			{
				EJDBIFLELGF = CS_0024_003C_003E8__locals15.item;
				ABLDEGIIBAN = false;
			}
		}
		else
		{
			EJDBIFLELGF = CS_0024_003C_003E8__locals15.item;
			ABLDEGIIBAN = false;
		}
		if (EJDBIFLELGF != null)
		{
			EGAFBHCLDMI(EJDBIFLELGF);
			CS_0024_003C_003E8__locals15.item.KBHKCIHMBBK(LDNIOCFFBFC);
		}
	}
}
