using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class ALDKDNFEOAP
{
	[CompilerGenerated]
	private sealed class JPNMCDNPLEI
	{
		public ALDKDNFEOAP _003C_003E4__this;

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

		public JPNMCDNPLEI()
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
	private sealed class AKFLFAFEPBB
	{
		public ALDKDNFEOAP _003C_003E4__this;

		public OPLBHPJEIDE item;

		internal void GPBKMEBHAED(OPLBHPJEIDE i)
		{
			_003C_003E4__this.EGAFBHCLDMI(item, LDMHEHEFKNL: true);
		}

		public AKFLFAFEPBB()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild HHJHDONLOEM;

	private ScrollListChild JOLDAEBMMHO;

	private SuperGridScrollerController OGLGIEJGNMM;

	private RectTransform GPODBHLHPDP;

	private ScrollListChild HGOGOGLIAAA;

	private OBNDPEFMLBD LHMCIPBBGFB;

	private List<uint> LCDHJMAFOOM;

	private string[] OPBPNNCFELA;

	private int ICCJCJHGBLH;

	private bool ABLDEGIIBAN = true;

	public int KKBOBDLEKAD;

	public OPLBHPJEIDE BLBGOJIOJPL;

	private int CBEMPNBDGNE;

	public string OCGPLEIDKBE;

	public List<uint> BGNHOODJMBA = new List<uint>();

	private List<PBLJEEFFPIE> CGNMJEPNIAA = new List<PBLJEEFFPIE>();

	private uint JECPJGJBOKO;

	private uint AOAEFJLBIMH;

	private List<INJBADPHLNC> JHCPFNHDNPD = new List<INJBADPHLNC>();

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HHJHDONLOEM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftContent");
		JOLDAEBMMHO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RightContent");
		OGLGIEJGNMM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mLoopGridView_ItemList");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		HGOGOGLIAAA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Avatar");
	}

	private void MNCKMCIDAGP()
	{
		for (int i = 0; i < CGNMJEPNIAA.Count; i++)
		{
			CGNMJEPNIAA.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < BGNHOODJMBA.Count; j++)
		{
			uint iNOOHKKLAAB = BGNHOODJMBA.get_Item(j);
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

	public ALDKDNFEOAP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void NODDLGGDGEK<T>(T[] GNCIPBELLEF, int JFDBEBMJNEE)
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

	public void MHEEICBDOEE()
	{
		for (int num = CGNMJEPNIAA.Count - 1; num >= 0; num--)
		{
			CGNMJEPNIAA.get_Item(num).MHEEICBDOEE();
		}
		CGNMJEPNIAA.Clear();
	}

	private void EGAFBHCLDMI(OPLBHPJEIDE OIAPNLFMIFI, bool LDMHEHEFKNL = false)
	{
		CBEMPNBDGNE = OIAPNLFMIFI.CKBCDPFIMLH;
		KKBOBDLEKAD = (int)OIAPNLFMIFI.KEAMLOCMGJO;
		OCGPLEIDKBE = OIAPNLFMIFI.MLFJBEOIKBN;
		BGNHOODJMBA = OIAPNLFMIFI.AIFEJNPCEFH;
		MNCKMCIDAGP();
		if (LDMHEHEFKNL)
		{
			OGLGIEJGNMM.OOBMAFNFHCM();
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PFMMCMNPFMG.GetDataById(KKBOBDLEKAD)?.BJHIGAPDGBP;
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

	private void LONFKADMIAH(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		AKFLFAFEPBB CS_0024_003C_003E8__locals15 = new AKFLFAFEPBB();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		uint num = LCDHJMAFOOM.get_Item(AJHOHMNKFJH);
		CS_0024_003C_003E8__locals15.item = (OPLBHPJEIDE)MHKAFCPGLBK.DMLAAAJAFLL;
		CS_0024_003C_003E8__locals15.item.PKBKGFGNFBL(num, AJHOHMNKFJH, ICCJCJHGBLH == num);
		string eFBNCCHMFCE = ((AJHOHMNKFJH >= OPBPNNCFELA.Length) ? "无配置" : OPBPNNCFELA[AJHOHMNKFJH]);
		CS_0024_003C_003E8__locals15.item.BGNJBNKOFKF(eFBNCCHMFCE);
		CS_0024_003C_003E8__locals15.item.BAIMCHGAJMC((OPLBHPJEIDE i) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.EGAFBHCLDMI(CS_0024_003C_003E8__locals15.item, LDMHEHEFKNL: true);
		});
		CS_0024_003C_003E8__locals15.item.KBHKCIHMBBK(KKBOBDLEKAD);
		CS_0024_003C_003E8__locals15.item.NGFHOCBBLPB(num == AOAEFJLBIMH);
		if (!ABLDEGIIBAN)
		{
			return;
		}
		if (AOAEFJLBIMH != 0)
		{
			if (AOAEFJLBIMH == CS_0024_003C_003E8__locals15.item.KEAMLOCMGJO)
			{
				BLBGOJIOJPL = CS_0024_003C_003E8__locals15.item;
				ABLDEGIIBAN = false;
			}
		}
		else if (ICCJCJHGBLH > 0)
		{
			if (ICCJCJHGBLH == CS_0024_003C_003E8__locals15.item.KEAMLOCMGJO)
			{
				BLBGOJIOJPL = CS_0024_003C_003E8__locals15.item;
				ABLDEGIIBAN = false;
			}
		}
		else
		{
			BLBGOJIOJPL = CS_0024_003C_003E8__locals15.item;
			ABLDEGIIBAN = false;
		}
		if (BLBGOJIOJPL != null)
		{
			EGAFBHCLDMI(BLBGOJIOJPL);
			CS_0024_003C_003E8__locals15.item.KBHKCIHMBBK(KKBOBDLEKAD);
		}
	}

	public void PKBKGFGNFBL(OBNDPEFMLBD DMLAAAJAFLL)
	{
		JPNMCDNPLEI CS_0024_003C_003E8__locals15 = new JPNMCDNPLEI();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		OGLGIEJGNMM.FNDPOPNPFMI = GKLOCCJHCMN;
		OGLGIEJGNMM.PLPAJEHLGFB = LONFKADMIAH;
		LHMCIPBBGFB = DMLAAAJAFLL;
		List<uint> list = new List<uint>();
		string[] array = DMLAAAJAFLL.EGKLGCFOBFP.EFBNCCHMFCE.Split(',');
		JECPJGJBOKO = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(Singleton<AccountNetCmdHandler>.Instance.LCIGCPDIAJL());
		AOAEFJLBIMH = 0u;
		if (JECPJGJBOKO != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.NHGMELIBPCD.GetDataById(JECPJGJBOKO)?.BJHIGAPDGBP;
			if (repeatedField != null && HOMJKCMHFCE.LCKCNCHCODK(repeatedField[0], HOMJKCMHFCE.AMIMOHLAOML.SuitGun))
			{
				FKIMCGPHGID dataById = LKPKEOCIFAI.EMFJMALGIBD.GetDataById(repeatedField[0]);
				AOAEFJLBIMH = dataById.CILHKKEOMLJ;
				for (int i = 0; i < LHMCIPBBGFB.FEPOHKFJMDL.Count; i++)
				{
					if (HOMJKCMHFCE.LCKCNCHCODK(LHMCIPBBGFB.FEPOHKFJMDL[i], HOMJKCMHFCE.AMIMOHLAOML.SuitTab))
					{
						if (LHMCIPBBGFB.FEPOHKFJMDL[i] != dataById.CILHKKEOMLJ)
						{
							list.Add(LHMCIPBBGFB.FEPOHKFJMDL[i]);
							continue;
						}
						list.Insert(0, LHMCIPBBGFB.FEPOHKFJMDL[i]);
						NODDLGGDGEK(array, i);
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < LHMCIPBBGFB.FEPOHKFJMDL.Count; j++)
			{
				if (HOMJKCMHFCE.LCKCNCHCODK(LHMCIPBBGFB.FEPOHKFJMDL[j], HOMJKCMHFCE.AMIMOHLAOML.SuitTab))
				{
					list.Add(LHMCIPBBGFB.FEPOHKFJMDL[j]);
				}
			}
		}
		LCDHJMAFOOM = list;
		OPBPNNCFELA = array;
		ICCJCJHGBLH = PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}WeaponModWishSelect{DMLAAAJAFLL.ADJBNPIFEKD}", -1);
		CS_0024_003C_003E8__locals15.listCount = LCDHJMAFOOM.Count;
		OGLGIEJGNMM.NDHGHLJMJKB = CS_0024_003C_003E8__locals15.listCount;
		CS_0024_003C_003E8__locals15.listIndex = 0;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object o) =>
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
}
