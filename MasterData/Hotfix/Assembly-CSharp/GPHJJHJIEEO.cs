using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPHJJHJIEEO
{
	public class HFLHDDCGLDH
	{
		public uint KEMMIJMOFMM;

		public HFLHDDCGLDH(uint GIGHFGPKOEH)
		{
			KEMMIJMOFMM = GIGHFGPKOEH;
		}
	}

	private HFLHDDCGLDH KIGIJFLEFDB;

	private BEKIHEFNAOA LGEOFKOFHFE;

	private List<GHDMJIHMNCL> NDDKADLIIHM = new List<GHDMJIHMNCL>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild ILFJMIBAGAF;

	private Button CLGCPGOHAND;

	public void PKBKGFGNFBL(HFLHDDCGLDH IDFKEIHHIAN)
	{
		if (IDFKEIHHIAN == null)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		KIGIJFLEFDB = IDFKEIHHIAN;
		LGEOFKOFHFE = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(KIGIJFLEFDB.KEMMIJMOFMM);
		DCLHIBHKHKB.text = LGEOFKOFHFE.OLEONHEBKMF.EFBNCCHMFCE;
		CLGCPGOHAND.transform.parent.KJKHOEOBEPE(LGEOFKOFHFE.NDLKFOIFFAM);
		CLGCPGOHAND.HNHNMLLJGOI(CCJBBKKOEFF);
		CCEOOCADION();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ILFJMIBAGAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentPart");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
	}

	private void CCJBBKKOEFF(GameObject PJIBLJBPEAO)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GPHJJHJIEEO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CCEOOCADION()
	{
		Transform transform = ILFJMIBAGAF.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (uint item in LGEOFKOFHFE.OFHDNCKBNJE)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? ILFJMIBAGAF.GHHMGPGKEBD() : transform.GetChild(num));
			GHDMJIHMNCL gHDMJIHMNCL = null;
			if (num < NDDKADLIIHM.Count)
			{
				gHDMJIHMNCL = NDDKADLIIHM.get_Item(num);
			}
			else
			{
				gHDMJIHMNCL = new GHDMJIHMNCL(transform2);
				NDDKADLIIHM.Add(gHDMJIHMNCL);
			}
			uint num2 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item).HFECNFHCGGM;
			HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(num2);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
			gHDMJIHMNCL.PKBKGFGNFBL(num2, dataById, dataById2);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
