using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using UI.MultiPlatform;
using UnityEngine;
using XLua.LuaUiBind;

public class ANGKDLMGFID : global::ONKMKGKDLOA<ECKPDENBBGO>
{
	private ELFHGMIKNKC KMPKOHMBMDN;

	private List<NOADNCDGBHJ> FJFDHKGBFEF = new List<NOADNCDGBHJ>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild HKBALBGAEGG;

	private RectTransform KLLKFNFDPAL;

	private RectTransform MJNMOABIPNP;

	private RectTransform GHPFPPDGMOF;

	[CompilerGenerated]
	private void DLBOKIAMLOF(object BPHHALPPCME)
	{
		MJCNDPFNFAC();
	}

	protected override UniTask HAPIHHEIADM()
	{
		for (int i = 0; i < FJFDHKGBFEF.Count; i++)
		{
			FJFDHKGBFEF.get_Item(i).PCFANCANBJF();
		}
		if (KMPKOHMBMDN != null)
		{
			KMPKOHMBMDN.OFCHJEBIIKP();
		}
		for (int j = 0; j < FJFDHKGBFEF.Count; j++)
		{
			FJFDHKGBFEF.get_Item(j).MHEEICBDOEE();
		}
		FJFDHKGBFEF.Clear();
		if (CIKOMNEDFOD is ECKPDENBBGO)
		{
			UIElementSwitch.GDGBBEMKABF(KLLKFNFDPAL.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
			UIElementSwitch.GDGBBEMKABF(MJNMOABIPNP.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
			UIElementSwitch.GDGBBEMKABF(GHPFPPDGMOF.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		}
		return base.HAPIHHEIADM();
	}

	private void BKLDALJCLOM()
	{
		StcTableDataMap<APIBJBIEHPH> stcTableDataMap = LKPKEOCIFAI.BBNLCBCONGA;
		for (int i = 0; i < stcTableDataMap.Count; i++)
		{
			List<uint> list = new List<uint>();
			APIBJBIEHPH aPIBJBIEHPH = stcTableDataMap[i];
			for (int j = 0; j < aPIBJBIEHPH.JPFCMHEDDEJ.Count; j++)
			{
				uint num = aPIBJBIEHPH.JPFCMHEDDEJ[j];
				if (HOMJKCMHFCE.NDOHMJFCIEA(num))
				{
					list.Add(num);
				}
			}
			if (list.Count > 0)
			{
				NOADNCDGBHJ nOADNCDGBHJ = new NOADNCDGBHJ(HKBALBGAEGG.JBJILGPFMHJ(), MGGCPEDCKBF.BNJDLOOAEBI.ItemCompound);
				nOADNCDGBHJ.PKBKGFGNFBL(aPIBJBIEHPH.LOFOELMBDBM.EFBNCCHMFCE, list);
				FJFDHKGBFEF.Add(nOADNCDGBHJ);
			}
		}
	}

	private void MJCNDPFNFAC()
	{
		for (int i = 0; i < FJFDHKGBFEF.Count; i++)
		{
			FJFDHKGBFEF.get_Item(i).GFLKJFMLJML(i);
		}
	}

	protected override UniTask ABFGFMNBKDO()
	{
		if (FJFDHKGBFEF.Count == 0)
		{
			BKLDALJCLOM();
			KMPKOHMBMDN = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				MJCNDPFNFAC();
			});
		}
		else
		{
			MJCNDPFNFAC();
		}
		if (CIKOMNEDFOD is ECKPDENBBGO eCKPDENBBGO)
		{
			UIElementSwitch.IIPEHNHLNBH(KLLKFNFDPAL.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile, eCKPDENBBGO.HBLHNNFHPGA().transform.parent.gameObject);
			UIElementSwitch.IIPEHNHLNBH(MJNMOABIPNP.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile, eCKPDENBBGO.MBCBGHCIIBE().transform.parent.gameObject);
			UIElementSwitch.IIPEHNHLNBH(GHPFPPDGMOF.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.Mobile, eCKPDENBBGO.BKPCCPOCJGE().transform.parent.gameObject);
		}
		return base.ABFGFMNBKDO();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HKBALBGAEGG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_ComposeContent");
		KLLKFNFDPAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHome_PS");
		MJNMOABIPNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDescription_PS");
		GHPFPPDGMOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBack_PS");
	}

	public ANGKDLMGFID(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
