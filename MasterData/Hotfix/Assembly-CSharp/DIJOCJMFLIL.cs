using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DIJOCJMFLIL
{
	private uint APNBFCPJJOB;

	private int GBFDGLCHEBG;

	private Action<int> AODEELAGLAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button FFMKONOGMHJ;

	private Text GNEKILMCAMG;

	private Image IDDEGFINOOH;

	public void OHAIOICGFAL(bool IDJOLHPECMD)
	{
		IDDEGFINOOH.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint ACOMAGONNML, int JFDBEBMJNEE, Action<int> MDPIONKCBDI)
	{
		APNBFCPJJOB = ACOMAGONNML;
		GBFDGLCHEBG = JFDBEBMJNEE;
		AODEELAGLAC = MDPIONKCBDI;
		MBODMMLLPAP dataById = LKPKEOCIFAI.CGELICDEEND.GetDataById(ACOMAGONNML);
		if (dataById != null)
		{
			string arg = dataById.LFGKLDPELDJ?.EFBNCCHMFCE ?? $"Season_{ACOMAGONNML}";
			GNEKILMCAMG.text = $"{arg}-{dataById.HMOLKMKFDOI}";
		}
		else
		{
			GNEKILMCAMG.text = $"赛季{ACOMAGONNML} (配置缺失)";
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void EMEDFKPNLHK(GameObject PJIBLJBPEAO)
	{
		AODEELAGLAC?.Invoke(GBFDGLCHEBG);
	}

	public void MHEEICBDOEE()
	{
	}

	public DIJOCJMFLIL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = EMEDFKPNLHK;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Root");
		GNEKILMCAMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText");
		IDDEGFINOOH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage");
	}
}
