using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPLKIDPMHMN : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private Dictionary<uint, GameObject> FEFBGNBGFHF = new Dictionary<uint, GameObject>();

	private uint GCCFIMGDEAC;

	private bool EOIDMNGPBFJ;

	private Transform PFHLCLHDGAA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild MLFEFOEBGHP;

	private ScrollRect JANNAICKDJP;

	private Button MFOACPGPPMN;

	private Text JLANDIPLNBF;

	private ScrollListChild ECPCOGMFEPE;

	private ScrollListChild BMIHFJGEIMG;

	private RectTransform OOIAHJJJGDH;

	private RectTransform FOCFJHAFIMD;

	private void OKJJCGGEGPE()
	{
		if (EOIDMNGPBFJ)
		{
			return;
		}
		EOIDMNGPBFJ = true;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		for (int i = 0; i < OOIAHJJJGDH.childCount; i++)
		{
			OOIAHJJJGDH.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint.TryParse(dataById.NEFPHCKAMHC, out var result);
		GameObject value = null;
		if (GCCFIMGDEAC != result)
		{
			if (result != 0)
			{
				GCCFIMGDEAC = result;
				if (!FEFBGNBGFHF.TryGetValue(result, out value))
				{
					string oICLNGFHCKK = $"Activity/ActivityRebate/ActivityRebateItemBg_{result}.prefab";
					value = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(oICLNGFHCKK, OOIAHJJJGDH);
					FEFBGNBGFHF.set_Item(result, value);
				}
			}
			else
			{
				LoggerHelper.Info($"[汇聚页] 没有找到背景相关参数配置（=0?）, ActivityId={FNGJOOCFPDL}");
			}
		}
		else
		{
			FEFBGNBGFHF.TryGetValue(GCCFIMGDEAC, out value);
		}
		value.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		HPEKGOLDKMC();
	}

	private void HPEKGOLDKMC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = JOAAALMNCKA;
		KLDAOGCNJIG();
		LPMLGGLNLLO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		HNPDKPBBNJF.FPNPPHIPMGF(MFOACPGPPMN, !MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC));
		OKJJCGGEGPE();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void FALCDMCOLAO()
	{
		foreach (KeyValuePair<uint, GameObject> item in FEFBGNBGFHF)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		foreach (MJHJCPICCOD item2 in JHDGFPINPLC)
		{
			item2.MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		base.FALCDMCOLAO();
	}

	private void LPMLGGLNLLO()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		int num = array?.Length ?? 0;
		FOCFJHAFIMD.KJKHOEOBEPE(num > 0);
		for (int i = 0; i < num; i++)
		{
			if (i >= JHDGFPINPLC.Count)
			{
				JHDGFPINPLC.Add(new MJHJCPICCOD(MLFEFOEBGHP.transform, OCGOGGDCOFE: true));
			}
			JHDGFPINPLC.get_Item(i).GIPDDBFAEND(HOMJKCMHFCE.OMFPOKKFHHO(array[i]));
		}
	}

	public OPLKIDPMHMN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void KLDAOGCNJIG()
	{
		if (PFHLCLHDGAA == null)
		{
			PFHLCLHDGAA = MFOACPGPPMN.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTran_RedPoint");
		}
		PFHLCLHDGAA.KJKHOEOBEPE(Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(FNGJOOCFPDL));
	}

	private void JOAAALMNCKA(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		int.TryParse(dataById.BIHHIMKLKGC, out var result);
		if (result > 0)
		{
			if (uint.TryParse(dataById.IMIEEMKCOIF, out var result2) && result2 != 0)
			{
				OIIOOCMHDAO.AMFGFCBLEDG(result2, FNGJOOCFPDL);
			}
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(result);
		}
		Singleton<GDBHHGIPIMC>.Instance.AIGAGFFKNFP(FNGJOOCFPDL);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(Singleton<GDBHHGIPIMC>.Instance.JCMFDADMGFG());
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_RewardList");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Reward");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		ECPCOGMFEPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content1");
		BMIHFJGEIMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content2");
		OOIAHJJJGDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentRoot");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
	}
}
