using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMDMDMMKIBM
{
	private int IHCHOJFOAAJ;

	private Action<int> PCFDOOKIFOA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IDOACKAACNL;

	private Text EHCMNFFFKPK;

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(IDOACKAACNL).onClick = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IDOACKAACNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Interactive");
		EHCMNFFFKPK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Option");
	}

	public void GNPENCOKIBG(int IHCHOJFOAAJ, string FCMKJABEDAA)
	{
		this.IHCHOJFOAAJ = IHCHOJFOAAJ;
		EHCMNFFFKPK.text = FCMKJABEDAA;
	}

	public void BIAOPJMJOEO(Action<int> JJKNCOLEFOO)
	{
		PCFDOOKIFOA = JJKNCOLEFOO;
	}

	public IMDMDMMKIBM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IDOACKAACNL).onClick = EOMCDHBNGEH;
	}

	private void EOMCDHBNGEH(GameObject ILBHDFODPJI)
	{
		PCFDOOKIFOA?.Invoke(IHCHOJFOAAJ);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
