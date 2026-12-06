using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEAHLAHGIGK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private UICountdown AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

	private Transform PHAPJIOOFBB;

	private ScrollListChild APHGOLJDFPM;

	private float PBHPJDHCBAE;

	private float CAOJHMMHOLB = 2f;

	private bool CMDPAMOHJDL;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		PBHPJDHCBAE += Time.deltaTime;
		if (PBHPJDHCBAE >= CAOJHMMHOLB && !CMDPAMOHJDL)
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			CMDPAMOHJDL = true;
		}
	}

	protected override void INBCAKGPCNG()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEAEMNGPIFA = componentInChildren.GMBACJEEACH<UICountdown>("mText_Time");
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		PHAPJIOOFBB = componentInChildren.GMBACJEEACH<Transform>("mGrp_Reward");
		APHGOLJDFPM = componentInChildren.GMBACJEEACH<ScrollListChild>("mGrp_Item");
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		base.INBCAKGPCNG();
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		if (PDOHBMDKNGL)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1804u, null);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		Singleton<KILGDGPEMBF>.Instance.HKGFONIOFDM();
		base.FAGHHFMMNLH();
		PBHPJDHCBAE = 0f;
		CMDPAMOHJDL = false;
		DLODMMBEMDK(NGADOECMJMP: false);
	}

	private void NGOGNOKEMDK(bool CEDIIINDDMP)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JDENBPILABA jDENBPILABA = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO();
		uint num = jDENBPILABA?.PFINJNBFBFG ?? 0;
		long jLKKOINJCJM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(num)?.DPNEGCDHJHI ?? 0;
		AEAEMNGPIFA.GMBABDPHHIL(jLKKOINJCJM);
		AEAEMNGPIFA.LANABCFKEAD(NGOGNOKEMDK);
		LKPKEOCIFAI.FPKOMFAIDIE.ForcePreLoadAll();
		LKPKEOCIFAI.FPKOMFAIDIE.GetList();
		if (jDENBPILABA.PHFCPKNENHD == 1001)
		{
			PHAPJIOOFBB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(jDENBPILABA.PHFCPKNENHD);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.OLOCHPFLEGH.GetDataById(dataById.IHHCGFHDAOF)?.BJHIGAPDGBP;
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		if (repeatedField != null)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < repeatedField.Count; i++)
			{
				string[] array = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(repeatedField[i]).JABHDJIOGKD.Split(';');
				for (int j = 0; j < array.Length; j++)
				{
					string[] source = array[j].Split(',');
					list.AddRange(source.ToList());
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				string[] array2 = list.get_Item(k).Split(':');
				uint key = uint.Parse(array2[0]);
				int num2 = int.Parse(array2[1]);
				if (dictionary.TryGetValue(key, out var value))
				{
					dictionary.set_Item(key, value + num2);
				}
				else
				{
					dictionary.set_Item(key, num2);
				}
			}
		}
		for (int l = 0; l < dataById.LFDIBLKCBNJ.Count; l++)
		{
			uint num3 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(dataById.LFDIBLKCBNJ[l]).MKFKIGOPDGB;
			foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num3).KMKKPPIPBCC)
			{
				uint key2 = item.Key;
				uint value2 = item.Value;
				if (dictionary.TryGetValue(key2, out var value3))
				{
					dictionary.set_Item(key2, value3 + (int)value2);
				}
				else
				{
					dictionary.set_Item(key2, (int)value2);
				}
			}
		}
		foreach (KeyValuePair<uint, int> item2 in dictionary)
		{
			new MJHJCPICCOD(APHGOLJDFPM.GHHMGPGKEBD()).OEFDOBHINHI(item2.Key, item2.Value, 0L);
		}
	}

	public JEAHLAHGIGK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<MessageSystemEx>.Instance.SendMessage(1801u, null);
	}
}
