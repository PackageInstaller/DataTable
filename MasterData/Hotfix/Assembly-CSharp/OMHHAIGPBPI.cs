using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OMHHAIGPBPI
{
	private class BAFLHKOIIEE
	{
		[CompilerGenerated]
		private sealed class PCAGBPKKEEC
		{
			public Action<BAFLHKOIIEE> endAction;

			public BAFLHKOIIEE _003C_003E4__this;

			public PCAGBPKKEEC()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			internal void BKCCEEPOPLL(object o)
			{
				endAction?.Invoke(_003C_003E4__this);
				_003C_003E4__this.MHEEICBDOEE();
			}
		}

		private Text BFDBOIFOODE;

		private Animation BLPJDLEKHEC;

		private float EOEAHNJLFNK;

		private Action<BAFLHKOIIEE> IMPLFNMCACC;

		private AJKNCHEJGEA EFHLGPIADLL;

		private GameObject JFBOCEGEODG;

		public BAFLHKOIIEE(Transform KMJIHGABOMM, Action<BAFLHKOIIEE> LEIGMIBJIPM)
		{
			PCAGBPKKEEC CS_0024_003C_003E8__locals6 = new PCAGBPKKEEC();
			CS_0024_003C_003E8__locals6.endAction = LEIGMIBJIPM;
			base._002Ector();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			JFBOCEGEODG = KMJIHGABOMM.gameObject;
			LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
			BFDBOIFOODE = component.GMBACJEEACH<Text>("mText_Des");
			BLPJDLEKHEC = component.GMBACJEEACH<Animation>("mAniComplete");
			EOEAHNJLFNK = BLPJDLEKHEC.clip.length;
			IMPLFNMCACC = CS_0024_003C_003E8__locals6.endAction;
			EFHLGPIADLL = new AJKNCHEJGEA();
			EFHLGPIADLL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EOEAHNJLFNK, (object o) =>
			{
				CS_0024_003C_003E8__locals6.endAction?.Invoke(CS_0024_003C_003E8__locals6._003C_003E4__this);
				CS_0024_003C_003E8__locals6._003C_003E4__this.MHEEICBDOEE();
			});
		}

		public void MHEEICBDOEE()
		{
			EFHLGPIADLL.OFCHJEBIIKP();
			EFHLGPIADLL = null;
			if (JFBOCEGEODG != null)
			{
				UnityEngine.Object.Destroy(JFBOCEGEODG);
			}
		}
	}

	private Transform OFHBODHCILP;

	private Text IEEEIDLJGNL;

	private Text COODDKIEOPL;

	private Transform LNOBFIALOOB;

	private Button OLEMNMDGKEI;

	private Button EABOCLFAKFB;

	private List<BAFLHKOIIEE> HDHOALOKBCL;

	private int CIEBEOFEJBP;

	private void FJKECKDODOE(BAFLHKOIIEE CALAGKJPPDG)
	{
		HDHOALOKBCL.Remove(CALAGKJPPDG);
	}

	public void ENGBHKECAGM()
	{
	}

	public void IOPJMLFAFON()
	{
		IEEEIDLJGNL.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82022L).NHIJNFCHPLL.EFBNCCHMFCE;
		COODDKIEOPL.text = CIEBEOFEJBP.ToString();
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(OFHBODHCILP.gameObject);
		OFHBODHCILP = null;
		foreach (BAFLHKOIIEE item in HDHOALOKBCL)
		{
			item.MHEEICBDOEE();
		}
	}

	public void KEBECBCMBBP()
	{
		COODDKIEOPL.gameObject.SetActive(value: false);
		IEEEIDLJGNL.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82020L).NHIJNFCHPLL.EFBNCCHMFCE;
	}

	public OMHHAIGPBPI(Transform KMJIHGABOMM)
	{
		OFHBODHCILP = KMJIHGABOMM;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		IEEEIDLJGNL = component.GMBACJEEACH<Text>("mText_Des");
		COODDKIEOPL = component.GMBACJEEACH<Text>("mText_Num");
		LNOBFIALOOB = component.GMBACJEEACH<Transform>("mGrpComplete");
		LNOBFIALOOB.gameObject.SetActive(value: false);
		OLEMNMDGKEI = component.GMBACJEEACH<Button>("m_BtnDetail");
		EABOCLFAKFB = component.GMBACJEEACH<Button>("m_BtnScore");
		HDHOALOKBCL = new List<BAFLHKOIIEE>();
	}

	public void KIKPEIIILDC()
	{
		BAFLHKOIIEE item = new BAFLHKOIIEE(UnityEngine.Object.Instantiate(LNOBFIALOOB.gameObject, OFHBODHCILP).transform, FJKECKDODOE);
		HDHOALOKBCL.Add(item);
	}
}
