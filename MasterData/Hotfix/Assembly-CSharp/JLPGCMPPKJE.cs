using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using XLua.LuaUiBind;

public class JLPGCMPPKJE : global::CNKJFNHAEPF<CJEBFFJBMPG>, FLLIIPINAPP
{
	private Dictionary<uint, HBNPDNEJIME> HOJFHGKABJB = new Dictionary<uint, HBNPDNEJIME>();

	private Queue<HBNPDNEJIME> CCGJJPPGHBM = new Queue<HBNPDNEJIME>();

	private List<uint> CPKODLIDPFF = new List<uint>();

	private HashSet<uint> KJODLOGLFHP = new HashSet<uint>();

	private Dictionary<uint, HBNPDNEJIME> COHADONIBCD = new Dictionary<uint, HBNPDNEJIME>();

	private Queue<HBNPDNEJIME> APPNGICHMLK = new Queue<HBNPDNEJIME>();

	private unsafe void AMGLLDFIGPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0004: Stack underflow*/ > 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
		{
			if ((int)/*Error near IL_0009: Stack underflow*/ > (int)checked((short)/*Error near IL_0007: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/* checked((long)(*unchecked((int*)(nint)/*Error near IL_000e: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((IntPtr[])/*Error near IL_0014: Stack underflow*/)[6];
			/*Error near IL_0014: Unknown opcode: 0xB1*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ != /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void HLNLECBLPOH(EMBIHDHHBCA DPDGIPHDKCC)
	{
		List<POJIACKEABB> list = DPDGIPHDKCC.MIGLFNBOMAJ;
		bool eCACABAAFDJ = list.Count > 0;
		AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.KGCKJBEILIG, eCACABAAFDJ);
		AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.PLNPNAENBPO, eCACABAAFDJ);
		CPKODLIDPFF.Clear();
		int num = 1;
		int num2 = list.Count - 1;
		while (num2 >= 0 && num <= 3)
		{
			uint item = list.get_Item(num2).BMNGJNFCFJJ();
			CPKODLIDPFF.Add(item);
			num++;
			num2--;
		}
		KJODLOGLFHP.Clear();
		foreach (KeyValuePair<uint, HBNPDNEJIME> item2 in COHADONIBCD)
		{
			uint key = item2.Key;
			if (!CPKODLIDPFF.Contains(key))
			{
				KJODLOGLFHP.Add(key);
			}
		}
		foreach (uint item3 in KJODLOGLFHP)
		{
			HBNPDNEJIME hBNPDNEJIME = COHADONIBCD.get_Item(item3);
			hBNPDNEJIME.ICIIPEMJMDK();
			COHADONIBCD.Remove(item3);
			APPNGICHMLK.Enqueue(hBNPDNEJIME);
		}
		for (int i = 0; i < CPKODLIDPFF.Count; i++)
		{
			uint key2 = CPKODLIDPFF.get_Item(i);
			HBNPDNEJIME value = null;
			if (!COHADONIBCD.TryGetValue(key2, out value))
			{
				value = APPNGICHMLK.Dequeue();
				int index = list.Count - 1 - i;
				value.PIHKNKOGBBH(list.get_Item(index));
				COHADONIBCD.Add(key2, value);
			}
			value.NHEEOCIMLBN();
		}
	}

	private void ACHNIFEPFEC()
	{
		bool flag = DMAIBPDOCDD.LJDOEGJAKGD.HJCJMIMBNKL(out var _);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(882, flag);
	}

	public override void KHKKOIACPJF(ODBPJMAPHKG CKAAEELGKDP)
	{
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.ACDOAOLAFHJ, ACHNIFEPFEC);
		int num = 10;
		for (int i = 0; i < num; i++)
		{
			HBNPDNEJIME hBNPDNEJIME = new HBNPDNEJIME();
			GameObject gameObject = AGAKLCLLJEN.KELFAFLJCMA(AJEIKDPGGEK.GNNMDHAOFOL.childItem.gameObject, AJEIKDPGGEK.GNNMDHAOFOL.transform);
			hBNPDNEJIME.GDCNKNLNPAN(gameObject.GetComponent<LuaBindingNew>());
			CCGJJPPGHBM.Enqueue(hBNPDNEJIME);
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1000081u, AMGLLDFIGPB);
		Singleton<MessageSystemEx>.Instance.AddListener(1000062u, AMGLLDFIGPB);
		int num2 = 3;
		for (int j = 0; j < num2; j++)
		{
			HBNPDNEJIME hBNPDNEJIME2 = new HBNPDNEJIME();
			GameObject gameObject2 = AGAKLCLLJEN.KELFAFLJCMA(AJEIKDPGGEK.KGCKJBEILIG.childItem.gameObject, AJEIKDPGGEK.KGCKJBEILIG.transform);
			hBNPDNEJIME2.GDCNKNLNPAN(gameObject2.GetComponent<LuaBindingNew>());
			APPNGICHMLK.Enqueue(hBNPDNEJIME2);
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1000003u, PICODFKPGNK);
	}

	private void PICODFKPGNK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EMBIHDHHBCA dPDGIPHDKCC = (EMBIHDHHBCA)DKMPBDOFJNA.PGLIFEADPLM;
		HLNLECBLPOH(dPDGIPHDKCC);
	}

	public unsafe override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0004: Stack underflow*/ > 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
		{
			if ((int)/*Error near IL_0009: Stack underflow*/ > (int)checked((short)/*Error near IL_0007: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/* checked((long)(*unchecked((int*)(nint)/*Error near IL_000e: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((IntPtr[])/*Error near IL_0014: Stack underflow*/)[6];
			/*Error near IL_0014: Unknown opcode: 0xB1*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ != /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000081u, AMGLLDFIGPB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000062u, AMGLLDFIGPB);
		foreach (KeyValuePair<uint, HBNPDNEJIME> item in HOJFHGKABJB)
		{
			HBNPDNEJIME value = item.Value;
			value.ICIIPEMJMDK();
			CCGJJPPGHBM.Enqueue(value);
		}
		HOJFHGKABJB.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000003u, PICODFKPGNK);
		foreach (KeyValuePair<uint, HBNPDNEJIME> item2 in COHADONIBCD)
		{
			HBNPDNEJIME value2 = item2.Value;
			value2.ICIIPEMJMDK();
			APPNGICHMLK.Enqueue(value2);
		}
		COHADONIBCD.Clear();
	}

	public void IFEOEGOLKAI()
	{
		KJODLOGLFHP.Clear();
		foreach (KeyValuePair<uint, HBNPDNEJIME> item in HOJFHGKABJB)
		{
			if (!item.Value.Update())
			{
				KJODLOGLFHP.Add(item.Key);
			}
		}
		foreach (uint item2 in KJODLOGLFHP)
		{
			HBNPDNEJIME hBNPDNEJIME = HOJFHGKABJB.get_Item(item2);
			hBNPDNEJIME.ICIIPEMJMDK();
			HOJFHGKABJB.Remove(item2);
			CCGJJPPGHBM.Enqueue(hBNPDNEJIME);
		}
		KJODLOGLFHP.Clear();
		foreach (KeyValuePair<uint, HBNPDNEJIME> item3 in COHADONIBCD)
		{
			if (!item3.Value.Update())
			{
				KJODLOGLFHP.Add(item3.Key);
			}
		}
		foreach (uint item4 in KJODLOGLFHP)
		{
			HBNPDNEJIME hBNPDNEJIME2 = COHADONIBCD.get_Item(item4);
			hBNPDNEJIME2.ICIIPEMJMDK();
			COHADONIBCD.Remove(item4);
			APPNGICHMLK.Enqueue(hBNPDNEJIME2);
		}
	}

	public void CBHDBCFEDIA(List<POJIACKEABB> GOBEBACICJP)
	{
		int num = 10;
		CPKODLIDPFF.Clear();
		int num2 = 1;
		int num3 = GOBEBACICJP.Count - 1;
		while (num3 >= 0 && num2 <= num)
		{
			uint item = GOBEBACICJP.get_Item(num3).BMNGJNFCFJJ();
			CPKODLIDPFF.Add(item);
			num2++;
			num3--;
		}
		KJODLOGLFHP.Clear();
		foreach (KeyValuePair<uint, HBNPDNEJIME> item2 in HOJFHGKABJB)
		{
			uint key = item2.Key;
			if (!CPKODLIDPFF.Contains(key))
			{
				KJODLOGLFHP.Add(key);
			}
		}
		foreach (uint item3 in KJODLOGLFHP)
		{
			HBNPDNEJIME hBNPDNEJIME = HOJFHGKABJB.get_Item(item3);
			hBNPDNEJIME.ICIIPEMJMDK();
			HOJFHGKABJB.Remove(item3);
			CCGJJPPGHBM.Enqueue(hBNPDNEJIME);
		}
		for (int i = 0; i < CPKODLIDPFF.Count; i++)
		{
			uint key2 = CPKODLIDPFF.get_Item(i);
			HBNPDNEJIME value = null;
			if (!HOJFHGKABJB.TryGetValue(key2, out value))
			{
				value = CCGJJPPGHBM.Dequeue();
				int index = GOBEBACICJP.Count - 1 - i;
				value.PIHKNKOGBBH(GOBEBACICJP.get_Item(index));
				HOJFHGKABJB.Add(key2, value);
			}
			value.NHEEOCIMLBN();
		}
	}
}
