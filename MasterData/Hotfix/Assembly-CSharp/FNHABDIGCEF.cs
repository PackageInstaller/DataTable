using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNHABDIGCEF
{
	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private uint IKFDAONOKLM;

	private List<MJHJCPICCOD> NMADCNHILHG = new List<MJHJCPICCOD>();

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Button NMLEDDFACCG;

	private ScrollListChild FAALMOIFKAC;

	private Text LDIMAGLOLCN;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint ALGICAGLJKD, uint DNFIFPEJNHB, uint AANMPNGHHHJ)
	{
		DJNFMGONDPM = ALGICAGLJKD;
		KDABBICNPDJ = DNFIFPEJNHB;
		IKFDAONOKLM = AANMPNGHHHJ;
		MCIHNGKIJOG dataById = LKPKEOCIFAI.MFIHONGNCKB.GetDataById(IKFDAONOKLM);
		if (dataById == null)
		{
			return;
		}
		ALECGJNLLNK.text = dataById.PLBJLNMMDCI.ToString();
		foreach (MJHJCPICCOD item2 in NMADCNHILHG)
		{
			item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		int count = dataById.INKFIDIJJPN.OMLJOLDNBOE.Count;
		RepeatedField<uint> repeatedField = dataById.INKFIDIJJPN.OMLJOLDNBOE;
		RepeatedField<uint> repeatedField2 = dataById.INKFIDIJJPN.DNKINNAGKKE;
		for (int i = 0; i < count; i++)
		{
			if (i >= NMADCNHILHG.Count)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				NMADCNHILHG.Add(item);
			}
			NMADCNHILHG.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: true);
			NMADCNHILHG.get_Item(i).OEFDOBHINHI(repeatedField[i], (int)repeatedField2[i], 0L);
		}
		bool flag = Singleton<FDBHFFLALCK>.Instance.GDMHBEJLJMF(KDABBICNPDJ, dataById.LLHOLOLDGHL);
		bool flag2 = (Singleton<FDBHFFLALCK>.Instance.OOPABIJHGPA(KDABBICNPDJ)?.OOPCDMFNNIE ?? 0) >= dataById.PLBJLNMMDCI;
		bool jMIBAFKJDJF = flag2 && !flag;
		NMLEDDFACCG.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
		BPANIINPJPH.gameObject.KLCJCELOAKB(!flag2);
		GMJGMENDLDL.gameObject.KLCJCELOAKB(flag);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void KPEBPJJLHLN(GameObject PJIBLJBPEAO)
	{
		Singleton<FDBHFFLALCK>.Instance.LJFCCMFAJLK(KDABBICNPDJ, IKFDAONOKLM, (int errorCode) =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	public FNHABDIGCEF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = KPEBPJJLHLN;
	}
}
