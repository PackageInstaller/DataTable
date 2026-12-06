using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBIDIDPENFF : HNMNDOCGAKI
{
	[CompilerGenerated]
	private sealed class BJADAJLAEOA
	{
		public JBIDIDPENFF _003C_003E4__this;

		public MDFIIILLOFK item;

		internal void LBPCBMGKOMA(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			foreach (LoopGridViewItem item in _003C_003E4__this.DFJJBDGADEK.MPMPDFCPKKC())
			{
				((MDFIIILLOFK)item.DMLAAAJAFLL).OCJHPGDFPFE(JGOFOKFGDKI: false);
			}
			_003C_003E4__this.NGKLGALJJIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(280037, this.item.FNLJDLKIKKN.MOLMKCBPIAH.EFBNCCHMFCE);
			_003C_003E4__this.HPLJKFPDDLE(this.item);
			_003C_003E4__this.CDKELPHBIEA();
			CGBMGEDJEOK.GIHGGCIHBLK((int)this.item.FNLJDLKIKKN.IGFMMBDNPIB);
		}

		public BJADAJLAEOA()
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

	protected new Dictionary<LDMDBHHNMKH, List<HAAIGCBODJJ>> JOOPFEDOOOO = new Dictionary<LDMDBHHNMKH, List<HAAIGCBODJJ>>();

	protected new List<HAAIGCBODJJ> PLMILFOJBCL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NGKLGALJJIJ;

	private Component PCNBHALHDFO;

	private Text OPMNEIGJPAK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private SuperGridScrollerController DFJJBDGADEK;

	private ScrollRectWrap NKOAPDMPKJL;

	private ScrollListChild FAALMOIFKAC;

	private AutoScrollFade DGCBHFJCAIB;

	private Animator KNLOEPNJDIK;

	protected override void FFBLPCLBGDM()
	{
		FPKKPGFDAFJ = null;
		if (Singleton<EBENCENPCAO>.Instance.DICNNMOBLLA == 0)
		{
			return;
		}
		foreach (KeyValuePair<LDMDBHHNMKH, List<HAAIGCBODJJ>> item in JOOPFEDOOOO)
		{
			foreach (HAAIGCBODJJ item2 in item.Value)
			{
				if (item2.IHCHOJFOAAJ == Singleton<EBENCENPCAO>.Instance.DICNNMOBLLA)
				{
					FPKKPGFDAFJ = item.Key;
					NGKLGALJJIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(280037, item2.MOLMKCBPIAH.EFBNCCHMFCE);
					return;
				}
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		CABFAEFNFJI();
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.EFKBALBLACF();
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NGKLGALJJIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Music");
		PCNBHALHDFO = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_On");
		OPMNEIGJPAK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MusicName");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		DFJJBDGADEK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Music");
		NKOAPDMPKJL = EBPOFLJGDIC.GMBACJEEACH<ScrollRectWrap>("mScrollRectWrap_List");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < PLMILFOJBCL.Count && OIAPNLFMIFI.DMLAAAJAFLL is MDFIIILLOFK mDFIIILLOFK)
		{
			HAAIGCBODJJ hAAIGCBODJJ = PLMILFOJBCL.get_Item(JFDBEBMJNEE);
			mDFIIILLOFK.CNOJEBGJKCK(JFDBEBMJNEE, hAAIGCBODJJ, HEILKBKFABI);
			mDFIIILLOFK.OCJHPGDFPFE(hAAIGCBODJJ.IHCHOJFOAAJ == Singleton<EBENCENPCAO>.Instance.DICNNMOBLLA);
			if (hAAIGCBODJJ.IHCHOJFOAAJ == Singleton<EBENCENPCAO>.Instance.DICNNMOBLLA)
			{
				HPLJKFPDDLE(mDFIIILLOFK);
			}
		}
	}

	public JBIDIDPENFF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void HEILKBKFABI(MDFIIILLOFK OIAPNLFMIFI)
	{
		BJADAJLAEOA CS_0024_003C_003E8__locals10 = new BJADAJLAEOA();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.item = OIAPNLFMIFI;
		Singleton<EBENCENPCAO>.Instance.IPGGKHLEEJG(CS_0024_003C_003E8__locals10.item.FNLJDLKIKKN.IHCHOJFOAAJ, (int ret) =>
		{
			if (ret == -1000001)
			{
				foreach (LoopGridViewItem item in CS_0024_003C_003E8__locals10._003C_003E4__this.DFJJBDGADEK.MPMPDFCPKKC())
				{
					((MDFIIILLOFK)item.DMLAAAJAFLL).OCJHPGDFPFE(JGOFOKFGDKI: false);
				}
				CS_0024_003C_003E8__locals10._003C_003E4__this.NGKLGALJJIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(280037, CS_0024_003C_003E8__locals10.item.FNLJDLKIKKN.MOLMKCBPIAH.EFBNCCHMFCE);
				CS_0024_003C_003E8__locals10._003C_003E4__this.HPLJKFPDDLE(CS_0024_003C_003E8__locals10.item);
				CS_0024_003C_003E8__locals10._003C_003E4__this.CDKELPHBIEA();
				CGBMGEDJEOK.GIHGGCIHBLK((int)CS_0024_003C_003E8__locals10.item.FNLJDLKIKKN.IGFMMBDNPIB);
			}
		});
	}

	protected new HAAIGCBODJJ AHPFKFAPIHL()
	{
		foreach (HAAIGCBODJJ item in PLMILFOJBCL)
		{
			if (item.IHCHOJFOAAJ == Singleton<EBENCENPCAO>.Instance.DICNNMOBLLA)
			{
				return item;
			}
		}
		return null;
	}

	protected override void HECJGGAPOLB()
	{
		if (FPKKPGFDAFJ == null)
		{
			FPKKPGFDAFJ = IECCJONEDCE.get_Item(0);
		}
		PLMILFOJBCL = JOOPFEDOOOO.get_Item(FPKKPGFDAFJ);
		DFJJBDGADEK.NDHGHLJMJKB = PLMILFOJBCL.Count;
		DFJJBDGADEK.OOBMAFNFHCM();
		OPMNEIGJPAK.text = FPKKPGFDAFJ.MOLMKCBPIAH.EFBNCCHMFCE;
		HAAIGCBODJJ hAAIGCBODJJ = AHPFKFAPIHL();
		CDKELPHBIEA();
		if (hAAIGCBODJJ != null)
		{
			int jFDBEBMJNEE = PLMILFOJBCL.IndexOf(hAAIGCBODJJ);
			DFJJBDGADEK.CHMBEHKCGJE(jFDBEBMJNEE, IBNEEGGFFAD: false);
		}
		else
		{
			DFJJBDGADEK.CHMBEHKCGJE(0, IBNEEGGFFAD: false);
		}
	}

	protected override void ANCFMKDKFHO()
	{
		JOOPFEDOOOO.Clear();
		if (LKPKEOCIFAI.OGGABOKINPH.GetDataById(0L) != null)
		{
			foreach (uint item in LKPKEOCIFAI.OGGABOKINPH.GetDataById(0L).BJHIGAPDGBP)
			{
				ODLCLLBGLDH(item);
			}
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		if (LKPKEOCIFAI.OGGABOKINPH.GetDataById(1L, ignoreEmpty: true) != null)
		{
			repeatedField = LKPKEOCIFAI.OGGABOKINPH.GetDataById(1L).BJHIGAPDGBP;
		}
		foreach (uint item2 in repeatedField)
		{
			HAAIGCBODJJ dataById = LKPKEOCIFAI.LNHFEOKDAHH.GetDataById(item2);
			if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.IDHNKHMOEHN))
			{
				ODLCLLBGLDH(item2);
			}
		}
		RepeatedField<uint> repeatedField2 = new RepeatedField<uint>();
		if (LKPKEOCIFAI.OGGABOKINPH.GetDataById(2L, ignoreEmpty: true) != null)
		{
			repeatedField2 = LKPKEOCIFAI.OGGABOKINPH.GetDataById(2L).BJHIGAPDGBP;
		}
		foreach (uint item3 in repeatedField2)
		{
			HAAIGCBODJJ dataById2 = LKPKEOCIFAI.LNHFEOKDAHH.GetDataById(item3);
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById2.IDHNKHMOEHN))
			{
				ODLCLLBGLDH(item3);
			}
		}
		FFBLPCLBGDM();
	}

	protected override void ODLCLLBGLDH(uint IHCHOJFOAAJ)
	{
		HAAIGCBODJJ dataById = LKPKEOCIFAI.LNHFEOKDAHH.GetDataById(IHCHOJFOAAJ);
		LDMDBHHNMKH dataById2 = LKPKEOCIFAI.CPEABNOMAKD.GetDataById(dataById.CEHCLFNIAGB);
		if (!IECCJONEDCE.Contains(dataById2))
		{
			IECCJONEDCE.Add(dataById2);
		}
		if (!JOOPFEDOOOO.ContainsKey(dataById2))
		{
			JOOPFEDOOOO.Add(dataById2, new List<HAAIGCBODJJ>());
		}
		if (!JOOPFEDOOOO.get_Item(dataById2).Contains(dataById))
		{
			JOOPFEDOOOO.get_Item(dataById2).Add(dataById);
		}
	}
}
