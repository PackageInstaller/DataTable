using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLBCPHEONHC
{
	private int GBFDGLCHEBG;

	private Action<int> BGFHOOEIAFJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button PLBFDPHGDCG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PLBFDPHGDCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnChat");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, int KFHKDLHKMLC, Action<int> PHHOBCDNOEI)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		BGFHOOEIAFJ = PHHOBCDNOEI;
		PLBFDPHGDCG.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CLGBNNKPHPH(GameObject PJIBLJBPEAO)
	{
		BGFHOOEIAFJ?.Invoke(GBFDGLCHEBG);
	}

	public KLBCPHEONHC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(PLBFDPHGDCG).onClick = CLGBNNKPHPH;
	}
}
