using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOMJOKLFMFC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<Transform> GENOFKMJMDH = new List<Transform>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text AGJPLNGDACD;

	private Button LNBCPIMEHFM;

	private ScrollListChild JJOBINFGDPI;

	private Text KPPJMBJHOID;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AGJPLNGDACD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LNBCPIMEHFM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JJOBINFGDPI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProp");
		KPPJMBJHOID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	private void EOFKLKBFAPK()
	{
		Singleton<JIMGANIOJPP>.Instance.MNMNMKHIGML(out var NDFDOOJLPEO);
		if (GENOFKMJMDH.Count == 0)
		{
			for (int i = 0; i < NDFDOOJLPEO; i++)
			{
				Transform transform = JJOBINFGDPI.GHHMGPGKEBD();
				transform.GetChild(0).gameObject.SetActive(value: true);
				transform.GetChild(1).gameObject.SetActive(value: true);
				GENOFKMJMDH.Add(transform);
			}
		}
		else
		{
			for (int j = 0; j < NDFDOOJLPEO; j++)
			{
				Transform transform2 = GENOFKMJMDH.get_Item(j);
				transform2.GetChild(0).gameObject.SetActive(value: true);
				transform2.GetChild(1).gameObject.SetActive(value: true);
			}
		}
	}

	private string NFFHEBFHABD(int MKLGCENPBKL, int CHBGFJICCJB)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, MKLGCENPBKL);
		string text = "";
		if (timeSpan.Minutes > 0 || timeSpan.Hours > 0)
		{
			text = ((timeSpan.Hours * 60 + timeSpan.Minutes <= 99) ? ($"{Math.Min(99, timeSpan.Hours * 60 + timeSpan.Minutes):00}" + ":" + $"{timeSpan.Seconds:00}") : ($"{Math.Min(99, timeSpan.Hours * 60 + timeSpan.Minutes):00}" + ":" + $"{59:00}"));
		}
		if (timeSpan.Hours == 0 && timeSpan.Minutes == 0)
		{
			text = "00:" + $"{timeSpan.Seconds:00}";
		}
		if (timeSpan.Hours * 60 + timeSpan.Minutes > 99)
		{
			CHBGFJICCJB = 99;
		}
		return text + "." + $"{CHBGFJICCJB:00}";
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		for (int i = 0; i < GENOFKMJMDH.Count; i++)
		{
			UnityEngine.Object.Destroy(GENOFKMJMDH.get_Item(i).gameObject);
		}
		GENOFKMJMDH.Clear();
		base.FALCDMCOLAO();
	}

	private void NCEBJJFAGIA()
	{
		int num = Singleton<JIMGANIOJPP>.Instance.MNMNMKHIGML(out var NDFDOOJLPEO);
		if (GENOFKMJMDH.Count == 0)
		{
			for (int i = 0; i < NDFDOOJLPEO; i++)
			{
				Transform transform = JJOBINFGDPI.GHHMGPGKEBD();
				transform.GetChild(0).gameObject.SetActive(value: true);
				transform.GetChild(1).gameObject.SetActive(value: true);
				transform.GetChild(2).gameObject.SetActive(i < num);
				if (i < num)
				{
					transform.GetChild(2).gameObject.GetComponent<Animation>().Play();
				}
				GENOFKMJMDH.Add(transform);
			}
			return;
		}
		for (int j = 0; j < NDFDOOJLPEO; j++)
		{
			Transform transform2 = GENOFKMJMDH.get_Item(j);
			transform2.GetChild(0).gameObject.SetActive(value: true);
			transform2.GetChild(1).gameObject.SetActive(value: true);
			transform2.GetChild(2).gameObject.SetActive(j < num);
			if (j < num)
			{
				transform2.GetChild(2).gameObject.GetComponent<Animation>().Play();
			}
		}
	}

	public NOMJOKLFMFC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
	}

	private unsafe void HELHKJFLKKB(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I8
		if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		NCEBJJFAGIA();
	}

	protected override void INBCAKGPCNG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MHCKECCEIAH.DCCGIKDBLPO(LNBCPIMEHFM).onClick = HELHKJFLKKB;
		FKIAFGDFLOC fKIAFGDFLOC = Singleton<JIMGANIOJPP>.Instance.FKNHIKGJHIP();
		if (fKIAFGDFLOC != null)
		{
			KPPJMBJHOID.text = fKIAFGDFLOC.LEPCOFHGCIJ;
		}
		EOFKLKBFAPK();
		NMGFOLJGMHO();
	}

	private void NMGFOLJGMHO()
	{
		MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.DHDBKGLOPBB(out var GNBNPIEHJCC, out var CHBGFJICCJB);
		AGJPLNGDACD.text = NFFHEBFHABD(GNBNPIEHJCC, CHBGFJICCJB);
	}
}
