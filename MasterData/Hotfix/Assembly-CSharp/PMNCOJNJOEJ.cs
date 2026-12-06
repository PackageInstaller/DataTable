using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMNCOJNJOEJ : LCJIEFKDFPH
{
	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	private uint ACDDCOKNILO;

	private bool CBFHBHPLPFB;

	private JDENBPILABA IKJBIKDDPOH;

	private FJCGPAFIHFP IJMNAOGKDDL;

	private HNOIJIAPLAD BCLLBPDOHJD;

	private PCOILLAMMGA GJCFHMCCNIF;

	private List<CILHCFLAFHC> DLDLINMNGEO = new List<CILHCFLAFHC>();

	private List<EIKPLIGCALO> DDHJEPMNDPH = new List<EIKPLIGCALO>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild MMCDJHLPEJH;

	private ScrollListChild CNFJILJPCEN;

	private ScrollListChild PJHIAJCAMFA;

	private RectTransform NFKIDPLLFGA;

	private RectTransform NJGNHCGEENO;

	private RectTransform GFKAKJMGIHB;

	private RectTransform HLKMAJFALIP;

	private RectTransform PLJBPGHCCPJ;

	private RectTransform NFECINPEELI;

	private Text KBPFKMHOBHA;

	private Text CAEFBEBBAOC;

	private RectTransform OIPHLABNBDB;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public new Transform FKFHHJJDFIM => NFECINPEELI;

	public new Transform OEABMBOGEFB => PLJBPGHCCPJ;

	public new Transform HHACCHJFOGN => PJHIAJCAMFA.transform;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public Text NGBOOCLACOF => KBPFKMHOBHA;

	private void EPALCMDLALG()
	{
		CNFJILJPCEN.gameObject.SetActive(value: false);
		CNFJILJPCEN.gameObject.SetActive(value: true);
		List<uint> list = GJCFHMCCNIF.HANLLKICLBO.Unite.FLAMOBEPOGN.ToList();
		uint num = 0u;
		for (int i = 0; i < list.Count; i++)
		{
			EIKPLIGCALO eIKPLIGCALO = new EIKPLIGCALO(CNFJILJPCEN.transform);
			eIKPLIGCALO.LPGHBBNLIFA(list.get_Item(i), GJCFHMCCNIF);
			num += eIKPLIGCALO.PFPBEGABOAJ();
			DDHJEPMNDPH.Add(eIKPLIGCALO);
		}
		HLKMAJFALIP.KJKHOEOBEPE(JLDANEKNAAH: true);
		CAEFBEBBAOC.text = num.ToString();
		OIPHLABNBDB.KJKHOEOBEPE(list.Count == 0);
		if (IJMNAOGKDDL != null && IKJBIKDDPOH != null)
		{
			CBFHBHPLPFB = IKJBIKDDPOH.MDDPNHHJHFK >= IJMNAOGKDDL.DKCJECGOOKP;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public bool JLHKKAIANMG()
	{
		if (IJMNAOGKDDL == null)
		{
			return false;
		}
		foreach (uint item in IJMNAOGKDDL.LFDIBLKCBNJ)
		{
			IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(item);
			if (dataById != null && dataById.MKFKIGOPDGB == BCLLBPDOHJD.BJHIGAPDGBP)
			{
				return dataById.ANPOOLOPBPL;
			}
		}
		return false;
	}

	public bool HDABEHPCAME()
	{
		return CBFHBHPLPFB;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MMCDJHLPEJH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_Normal");
		CNFJILJPCEN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_Extra");
		PJHIAJCAMFA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content_Item");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		NJGNHCGEENO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalRoot");
		GFKAKJMGIHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRoot");
		HLKMAJFALIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtraRoot");
		PLJBPGHCCPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemList");
		NFECINPEELI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTextGet");
		KBPFKMHOBHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpEmpty");
		CAEFBEBBAOC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_Extra");
		OIPHLABNBDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttributeEmpty");
	}

	public PMNCOJNJOEJ(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementUniteInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DINGIBIDNNF = NMMILDIJDLE;
		CABFAEFNFJI(KMJIHGABOMM);
		NJGNHCGEENO.KJKHOEOBEPE(JLDANEKNAAH: false);
		HLKMAJFALIP.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void JLGNPKDGEKC()
	{
		MMCDJHLPEJH.gameObject.SetActive(value: false);
		MMCDJHLPEJH.gameObject.SetActive(value: true);
		for (int i = 0; i < BCLLBPDOHJD.EODFAJBFABI.Count; i++)
		{
			CILHCFLAFHC cILHCFLAFHC = new CILHCFLAFHC(MMCDJHLPEJH.transform);
			cILHCFLAFHC.LPGHBBNLIFA(BCLLBPDOHJD.EODFAJBFABI[i], GJCFHMCCNIF, i);
			DLDLINMNGEO.Add(cILHCFLAFHC);
		}
		NJGNHCGEENO.KJKHOEOBEPE(BCLLBPDOHJD.EODFAJBFABI.Count != 0);
	}

	public override void MHEEICBDOEE()
	{
		foreach (CILHCFLAFHC item in DLDLINMNGEO)
		{
			item.MHEEICBDOEE();
		}
		DLDLINMNGEO.Clear();
		if (IIOABMACGMK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
		}
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		BCLLBPDOHJD = PLIAKPIMEOB;
		GJCFHMCCNIF = OONDKLOOFHB;
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		if (lOADBBADNNB.DMLAAAJAFLL.JOKJKBCBJAG("ExpandMissionID") != null)
		{
			ACDDCOKNILO = (uint)lOADBBADNNB.DMLAAAJAFLL.JOKJKBCBJAG("ExpandMissionID");
			Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(ACDDCOKNILO, out IKJBIKDDPOH);
			if (IKJBIKDDPOH == null)
			{
				IJMNAOGKDDL = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(ACDDCOKNILO);
			}
			else
			{
				IJMNAOGKDDL = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(IKJBIKDDPOH.PHFCPKNENHD);
			}
		}
		if (JLHKKAIANMG())
		{
			EPALCMDLALG();
		}
		else
		{
			JLGNPKDGEKC();
		}
		if (HHACCHJFOGN.childCount == 0)
		{
			if (JLHKKAIANMG() && !HDABEHPCAME())
			{
				NGBOOCLACOF.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(393021L).EIMFKKINHMG.EFBNCCHMFCE;
			}
			else
			{
				NGBOOCLACOF.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80138L).EIMFKKINHMG.EFBNCCHMFCE;
			}
		}
	}
}
