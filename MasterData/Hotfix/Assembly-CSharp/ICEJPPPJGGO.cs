using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ICEJPPPJGGO
{
	private enum LNNIEICOJJF
	{
		None,
		Common,
		CanReceive,
		Complete
	}

	[CompilerGenerated]
	private sealed class EKIMBJADIGN
	{
		public PPJNCJJBCOI taskData;

		internal void IONALCKIEOG(GameObject o)
		{
			if (taskData.HDJGHIGNODI != "")
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(taskData.HDJGHIGNODI));
			}
		}

		public EKIMBJADIGN()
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

		internal void AHJGIHDPLNG(GameObject o)
		{
			Singleton<JGFHCLCHJPI>.Instance.GDMBPKGLCEJ(taskData.IHCHOJFOAAJ);
		}
	}

	private PPJNCJJBCOI OMHKNCEOJCI;

	private LNNIEICOJJF HOEPENOLMLG;

	private MJHJCPICCOD GLDNHPMNLLD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private RectTransform HJACHMMDFAL;

	private RectTransform GKDDENBLEGI;

	private Button KFGNJDOPHKP;

	private Button HALLABBNHJO;

	public ICEJPPPJGGO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void DNAPAKMOOCN()
	{
		switch (Singleton<JGFHCLCHJPI>.Instance.MHGFFEGFPMA(OMHKNCEOJCI.IHCHOJFOAAJ))
		{
		case 0:
			HOEPENOLMLG = LNNIEICOJJF.Common;
			break;
		case 1:
			HOEPENOLMLG = LNNIEICOJJF.CanReceive;
			break;
		case 2:
			HOEPENOLMLG = LNNIEICOJJF.Complete;
			break;
		}
		KFGNJDOPHKP.gameObject.KLCJCELOAKB(HOEPENOLMLG == LNNIEICOJJF.Common);
		HALLABBNHJO.gameObject.KLCJCELOAKB(HOEPENOLMLG == LNNIEICOJJF.CanReceive);
		GKDDENBLEGI.gameObject.KLCJCELOAKB(HOEPENOLMLG == LNNIEICOJJF.Complete);
		if (GLDNHPMNLLD != null)
		{
			GLDNHPMNLLD.OEHACFHOMIH(HOEPENOLMLG == LNNIEICOJJF.Complete);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		KFGNJDOPHKP = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_Go");
		HALLABBNHJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_Can");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(PPJNCJJBCOI OMHKNCEOJCI, int NPFIMMGKEMM)
	{
		EKIMBJADIGN CS_0024_003C_003E8__locals7 = new EKIMBJADIGN();
		CS_0024_003C_003E8__locals7.taskData = OMHKNCEOJCI;
		this.OMHKNCEOJCI = CS_0024_003C_003E8__locals7.taskData;
		EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals7.taskData.LOFOELMBDBM);
		ScrollListChild component = HJACHMMDFAL.gameObject.GetComponent<ScrollListChild>();
		if (component != null)
		{
			Transform iIHMKDNGOAA = component.GHHMGPGKEBD();
			GLDNHPMNLLD = new MJHJCPICCOD(iIHMKDNGOAA);
			foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals7.taskData.AGIAEBKPEIM)
			{
				GLDNHPMNLLD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(KFGNJDOPHKP).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals7.taskData.HDJGHIGNODI != "")
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(CS_0024_003C_003E8__locals7.taskData.HDJGHIGNODI));
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(HALLABBNHJO).onClick = (GameObject o) =>
		{
			Singleton<JGFHCLCHJPI>.Instance.GDMBPKGLCEJ(CS_0024_003C_003E8__locals7.taskData.IHCHOJFOAAJ);
		};
	}
}
