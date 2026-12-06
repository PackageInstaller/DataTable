using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNCDLKIHGDC
{
	private int GBFDGLCHEBG;

	private uint AANMPNGHHHJ;

	private Action<int, uint> LKABPMLEGBO;

	private List<MJHJCPICCOD> HKHDFAGOPLN = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild FAALMOIFKAC;

	private Button NMLEDDFACCG;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint IKFDAONOKLM, Action<int, uint> LFPKAMKDNLC, uint AMBEGJFIDFJ)
	{
		uint num = Singleton<DJPFBGFCPHG>.Instance.KFFPALMPDGA(AMBEGJFIDFJ);
		RepeatedField<uint> repeatedField = Singleton<DJPFBGFCPHG>.Instance.DOHAABGHFML(AMBEGJFIDFJ);
		GBFDGLCHEBG = JFDBEBMJNEE;
		AANMPNGHHHJ = IKFDAONOKLM;
		LKABPMLEGBO = LFPKAMKDNLC;
		JHGHDCBOGME dataById = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(AANMPNGHHHJ);
		ALECGJNLLNK.text = dataById.CFPDINLKEEA.ToString();
		for (int i = 0; i < HKHDFAGOPLN.Count; i++)
		{
			HKHDFAGOPLN.get_Item(i).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < dataById.LIPOMOGFIOP.OMLJOLDNBOE.Count; j++)
		{
			if (j >= HKHDFAGOPLN.Count)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				HKHDFAGOPLN.Add(item);
			}
			HKHDFAGOPLN.get_Item(j).OEFDOBHINHI(dataById.LIPOMOGFIOP.OMLJOLDNBOE[j], (int)dataById.LIPOMOGFIOP.DNKINNAGKKE[j], 0L);
			HKHDFAGOPLN.get_Item(j).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
			HKHDFAGOPLN.get_Item(j).FJMNGEOGJKF(repeatedField.Contains(IKFDAONOKLM));
		}
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPANIINPJPH.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		GMJGMENDLDL.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (num < dataById.CFPDINLKEEA)
		{
			BPANIINPJPH.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (repeatedField.Contains(IKFDAONOKLM))
		{
			GMJGMENDLDL.transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			NMLEDDFACCG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GNCDLKIHGDC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = BBBDNDNIHNJ;
	}

	private void BBBDNDNIHNJ(GameObject PJIBLJBPEAO)
	{
		LKABPMLEGBO?.Invoke(GBFDGLCHEBG, AANMPNGHHHJ);
	}
}
