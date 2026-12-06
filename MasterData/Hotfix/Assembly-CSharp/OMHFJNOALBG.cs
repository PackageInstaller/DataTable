using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OMHFJNOALBG : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> MOLLBAIAKEA = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private Button CLGCPGOHAND;

	private ScrollRect LEOHCLKBGBB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform CFHHCJPAGIG;

	public void PHLDJPJEFPJ()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
			BGLOMPPCOBC(dataById);
		}
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void BGLOMPPCOBC(IONLBPFBHCB OHOBGIGFMNL)
	{
		string[] array = OHOBGIGFMNL.BJCLDOAMCNB.Split(',');
		int num = 0;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(':');
			int result = 0;
			uint.TryParse(array3[0], out var result2);
			if (array3.Length > 1)
			{
				int.TryParse(array3[0], out result);
			}
			if (num >= MOLLBAIAKEA.Count)
			{
				MOLLBAIAKEA.Add(new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			MJHJCPICCOD mJHJCPICCOD = MOLLBAIAKEA.get_Item(num);
			mJHJCPICCOD.OEFDOBHINHI(result2, result, 0L);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			num++;
		}
		for (int j = num; j < MOLLBAIAKEA.Count; j++)
		{
			MOLLBAIAKEA.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		JPKKALLAKHJ();
		PHLDJPJEFPJ();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		LEOHCLKBGBB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpRewardList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CFHHCJPAGIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Detail");
	}

	public void JPKKALLAKHJ()
	{
		long num = JJCPCAMCGPJ.ONICPOLHFEP;
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < num)
		{
			AEAEMNGPIFA.GMBABDPHHIL(num);
		}
	}

	public void PPFJLPBPNIJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(CLGCPGOHAND).onClick = (GameObject BPHHALPPCME) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and F4
			if (/*Error near IL_0004: Stack underflow*/ >= checked(/*Error near IL_0002: Stack underflow*/ * 6))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/) >= 2.6461957E-09f)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6f;
			/*Error near IL_001a: Unknown opcode: 0xA8*/;
		};
		CFHHCJPAGIG.KJKHOEOBEPE(JLDANEKNAAH: false);
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN).onClick = (GameObject o) =>
		{
			CBLHNAADKHA.ONABOELMJHO();
		};
	}

	[CompilerGenerated]
	private void KHFIDEAJFCC(GameObject BPHHALPPCME)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and F4
		if (/*Error near IL_0004: Stack underflow*/ >= checked(/*Error near IL_0002: Stack underflow*/ * 6))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/) >= 2.6461957E-09f)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6f;
		/*Error near IL_001a: Unknown opcode: 0xA8*/;
	}

	public OMHFJNOALBG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PPFJLPBPNIJ();
	}
}
