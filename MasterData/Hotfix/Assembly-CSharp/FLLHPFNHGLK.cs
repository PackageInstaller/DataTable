using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLLHPFNHGLK
{
	private readonly List<MOMGDJENKGC> ONHDECJHCPF = new List<MOMGDJENKGC>();

	private Action<uint> OIHGPCNAPKK;

	private Action<MKGFCAGOKMA> NALMKBHDLNE;

	private bool EDCAELGFJPI;

	[CompilerGenerated]
	private uint EGCDHJPHLHD__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JNIFLDMOINM;

	private RectTransform JHDCMNKNMNF;

	private Button HHLCCPMCHCB;

	private RectTransform EPMPLPGCNAN;

	private RectTransform GMJGMENDLDL;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EJBAFIEOODL;

	public uint NCJEBBJBGDG
	{
		[CompilerGenerated]
		get
		{
			return EGCDHJPHLHD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EGCDHJPHLHD__BackingField = value;
		}
	}

	private void BGLOMPPCOBC(LLBHOPHKGKI DMLAAAJAFLL)
	{
		EJBAFIEOODL?.PNIJEOPHBEE();
		if (DMLAAAJAFLL == null || DMLAAAJAFLL.CDLGLPAMBLK == null || EJBAFIEOODL == null)
		{
			return;
		}
		List<uint> list = new List<uint>(DMLAAAJAFLL.CDLGLPAMBLK.Keys);
		list.Sort();
		foreach (uint item in list)
		{
			uint num = DMLAAAJAFLL.CDLGLPAMBLK.get_Item(item);
			if (item != 0 && num != 0)
			{
				Transform transform = EJBAFIEOODL.DADLGCOOECC();
				if (!(transform == null))
				{
					new CBCGPNPIKAL(transform).PKBKGFGNFBL(item, num, CLAJAFLEIKJ: true, EOONOMEMGFM: true, DCPGPOMFNNA: false);
				}
			}
		}
	}

	public FLLHPFNHGLK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void FMLOJIJGJJI(PNJFNFMIEAA DCNCKLOKFJM)
	{
		JHDCMNKNMNF.KJKHOEOBEPE(JLDANEKNAAH: true);
		HHLCCPMCHCB.KJKHOEOBEPE(DCNCKLOKFJM == PNJFNFMIEAA.CanReceive);
		EPMPLPGCNAN.KJKHOEOBEPE(DCNCKLOKFJM == PNJFNFMIEAA.NotComplete);
		GMJGMENDLDL.KJKHOEOBEPE(DCNCKLOKFJM == PNJFNFMIEAA.Received);
		HHLCCPMCHCB.HNHNMLLJGOI(null);
		if (DCNCKLOKFJM == PNJFNFMIEAA.CanReceive)
		{
			HHLCCPMCHCB.HNHNMLLJGOI(OJCCDAKGFGH);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
	}

	public void PKBKGFGNFBL(LLBHOPHKGKI DMLAAAJAFLL, PNJFNFMIEAA DCNCKLOKFJM, Action<uint> PDKHPNJPKJH, bool FDODBBPIDLN, IDictionary<uint, uint> NFLEDIJOBDA, Action<MKGFCAGOKMA> EIOBNJNACOE)
	{
		NCJEBBJBGDG = DMLAAAJAFLL?.NCJEBBJBGDG ?? 0;
		OIHGPCNAPKK = PDKHPNJPKJH;
		EDCAELGFJPI = FDODBBPIDLN;
		NALMKBHDLNE = EIOBNJNACOE;
		Text jNIFLDMOINM = JNIFLDMOINM;
		string text;
		if (DMLAAAJAFLL == null)
		{
			text = string.Empty;
		}
		else if (string.IsNullOrEmpty(DMLAAAJAFLL.MOLMKCBPIAH))
		{
			text = DMLAAAJAFLL.CBKAMNBKFLA;
		}
		else
		{
			text = (string.IsNullOrEmpty(DMLAAAJAFLL.CBKAMNBKFLA) ? DMLAAAJAFLL.MOLMKCBPIAH : $"{DMLAAAJAFLL.MOLMKCBPIAH}\n{DMLAAAJAFLL.CBKAMNBKFLA}");
		}
		jNIFLDMOINM.text = text;
		FMLOJIJGJJI(DCNCKLOKFJM);
		BFBDHPINLJF(DMLAAAJAFLL?.NCJEBBJBGDG ?? 0, NFLEDIJOBDA);
		BGLOMPPCOBC(DMLAAAJAFLL);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		HHLCCPMCHCB.HNHNMLLJGOI(null);
		OIHGPCNAPKK = null;
		EJBAFIEOODL?.PNIJEOPHBEE();
		foreach (MOMGDJENKGC item in ONHDECJHCPF)
		{
			item.MHEEICBDOEE();
		}
		FAALMOIFKAC?.PNIJEOPHBEE();
		ScrollListChild fAALMOIFKAC = FAALMOIFKAC;
		if ((object)fAALMOIFKAC != null)
		{
			fAALMOIFKAC.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		ONHDECJHCPF.Clear();
		NALMKBHDLNE = null;
		EDCAELGFJPI = false;
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		if (NCJEBBJBGDG != 0)
		{
			OIHGPCNAPKK?.Invoke(NCJEBBJBGDG);
		}
	}

	private void BFBDHPINLJF(uint HNPMAKOFEGO, IDictionary<uint, uint> NFLEDIJOBDA)
	{
		if (FAALMOIFKAC == null)
		{
			return;
		}
		foreach (MOMGDJENKGC item in ONHDECJHCPF)
		{
			item.MHEEICBDOEE();
		}
		ONHDECJHCPF.Clear();
		FAALMOIFKAC.PNIJEOPHBEE();
		FAALMOIFKAC.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (HNPMAKOFEGO == 0)
		{
			return;
		}
		BIFCLHKFPCP bIFCLHKFPCP = Singleton<MHJIIPMGNOD>.Instance.CFLALOKCIJH(HNPMAKOFEGO);
		if (bIFCLHKFPCP == null || bIFCLHKFPCP.JKCJOPHJBNE == null)
		{
			return;
		}
		int num = 0;
		foreach (uint item2 in bIFCLHKFPCP.JKCJOPHJBNE)
		{
			MKGFCAGOKMA mKGFCAGOKMA = Singleton<MHJIIPMGNOD>.Instance.KPBMLNLBHOJ(item2);
			if (mKGFCAGOKMA != null)
			{
				Transform transform = FAALMOIFKAC.DADLGCOOECC();
				if (!(transform == null))
				{
					MOMGDJENKGC mOMGDJENKGC = new MOMGDJENKGC(transform);
					NLMBNNKCAJH nLMBNNKCAJH = Singleton<MHJIIPMGNOD>.Instance.NMMGNCPCNAG(mKGFCAGOKMA.IMEGLDFKOOA);
					bool iICBGLHGPFA = nLMBNNKCAJH != null && nLMBNNKCAJH.HKAONPKOOLC != 0;
					mOMGDJENKGC.PKBKGFGNFBL(mKGFCAGOKMA, iICBGLHGPFA, EDCAELGFJPI ? NALMKBHDLNE : null);
					mOMGDJENKGC.LDOCJHKOHBC(EDCAELGFJPI);
					mOMGDJENKGC.OCJHPGDFPFE(NFLEDIJOBDA != null && NFLEDIJOBDA.TryGetValue(mKGFCAGOKMA.IMEGLDFKOOA, out var value) && value == mKGFCAGOKMA.GIJACPNFDLI);
					mOMGDJENKGC.AGHHMENBCAK(IDJOLHPECMD: true);
					ONHDECJHCPF.Add(mOMGDJENKGC);
					num++;
				}
			}
		}
		FAALMOIFKAC.gameObject.KJKHOEOBEPE(num > 0);
	}

	public void KABIDMAFIBB(IDictionary<uint, uint> NFLEDIJOBDA)
	{
		foreach (MOMGDJENKGC item in ONHDECJHCPF)
		{
			bool aEGBDPPNNHC = NFLEDIJOBDA != null && NFLEDIJOBDA.TryGetValue(item.HILHMKMPPIO.IMEGLDFKOOA, out var value) && value == item.HILHMKMPPIO.GIJACPNFDLI;
			item.OCJHPGDFPFE(aEGBDPPNNHC);
		}
	}
}
