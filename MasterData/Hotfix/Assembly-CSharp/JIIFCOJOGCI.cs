using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JIIFCOJOGCI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private float PBHPJDHCBAE;

	private float CAOJHMMHOLB = 2f;

	private bool CMDPAMOHJDL;

	private LuaBindingNew EBPOFLJGDIC;

	private UICountdown AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

	private ScrollListChild APHGOLJDFPM;

	private RectTransform PHAPJIOOFBB;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public JIIFCOJOGCI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		if (PDOHBMDKNGL)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1821u, null);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		PBHPJDHCBAE = 0f;
		CMDPAMOHJDL = false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<LMKIDGKIIJK>.Instance.PEFCEEMMHFG();
		uint num = Singleton<LMKIDGKIIJK>.Instance.OPCKGEOCIDD();
		long jLKKOINJCJM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num)?.DPNEGCDHJHI ?? 0;
		AEAEMNGPIFA.GMBABDPHHIL(jLKKOINJCJM);
		AEAEMNGPIFA.LANABCFKEAD(NGOGNOKEMDK);
		uint num2 = Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP();
		LNIJADLJNDL dataById = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(num2, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById.NMCLPAKMMLC;
		if (repeatedField == null)
		{
			return;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			HOALBBIDICP dataById2 = LKPKEOCIFAI.PFANBALMIKP.GetDataById(repeatedField[i]);
			foreach (KeyValuePair<uint, uint> item in dataById2.NFHBMIDOHMF)
			{
				if (dictionary.ContainsKey(item.Key))
				{
					dictionary.set_Item(item.Key, dictionary.get_Item(item.Key) + (int)item.Value);
				}
				else
				{
					dictionary.Add(item.Key, (int)item.Value);
				}
			}
			foreach (KeyValuePair<uint, uint> item2 in dataById2.DHMJJNLLCPG)
			{
				if (dictionary.ContainsKey(item2.Key))
				{
					dictionary.set_Item(item2.Key, dictionary.get_Item(item2.Key) + (int)item2.Value);
				}
				else
				{
					dictionary.Add(item2.Key, (int)item2.Value);
				}
			}
		}
		List<uint> list = dictionary.Keys.ToList();
		list.Sort((uint x, uint y) => CPCHHGOFGPK.NDIENLMJBPC(x, y));
		int num3 = 0;
		foreach (uint item3 in list)
		{
			int iNBEPFFJIJG = dictionary.get_Item(item3);
			new MJHJCPICCOD(APHGOLJDFPM.GHHMGPGKEBD()).OEFDOBHINHI(item3, iNBEPFFJIJG, 0L);
			num3++;
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		APHGOLJDFPM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrp_Item");
		PHAPJIOOFBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_Reward");
	}

	private void NGOGNOKEMDK(bool CEDIIINDDMP)
	{
		if (CEDIIINDDMP)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1821u, null);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
