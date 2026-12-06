using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class OECFACAALEF
{
	[CompilerGenerated]
	private sealed class DPKPJOKJELP
	{
		public string prefabName;

		internal bool IONALCKIEOG(string n)
		{
			return prefabName.Contains(n);
		}

		public DPKPJOKJELP()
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
	}

	[CompilerGenerated]
	private sealed class HHEIBMJDMCG
	{
		public string prefabName;

		public HHEIBMJDMCG()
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

		internal bool AHJGIHDPLNG(string n)
		{
			return prefabName.Contains(n);
		}
	}

	private ReplaceableModel.NCAMMDGGFNF IADCNICLOBM;

	private OOEDOMCFFAM OCECPOGDBJC;

	private List<string> ONEELOHPNBI = new List<string>();

	private List<uint> PDNDEDCEADM = new List<uint>();

	private int NOAGDJMEEBF;

	private Dictionary<uint, List<uint>> IODBENDGABK = new Dictionary<uint, List<uint>>();

	private Dictionary<uint, uint> CBAAHCNKCIL = new Dictionary<uint, uint>();

	private Dictionary<uint, List<string>> NJMDHLJEEAN = new Dictionary<uint, List<string>>();

	private Dictionary<string, GameObject> EIMALEHDLEI = new Dictionary<string, GameObject>();

	private Dictionary<ReplaceableModel.NCAMMDGGFNF, Dictionary<string, GameObject>> AMLIAADGOHD = new Dictionary<ReplaceableModel.NCAMMDGGFNF, Dictionary<string, GameObject>>();

	private List<string> KEFPHPHDGLO = new List<string>();

	private List<string> CNLEDCAIMMI = new List<string>();

	public List<uint> LGEEEPBGCFA => PDNDEDCEADM;

	public uint EPMKAHHNFKJ => PDNDEDCEADM.get_Item(NOAGDJMEEBF);

	public Dictionary<uint, List<uint>> NACCBJIGMKD => IODBENDGABK;

	public Dictionary<uint, uint> KICKMLOIBBM
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		}
	}

	private bool AOCJENALMAO(List<string> KBDNCBAAOBL, string NGKJKFEJOLI, bool LFAFCNAEHPO = true)
	{
		bool result = false;
		foreach (string item in KBDNCBAAOBL)
		{
			if (LFAFCNAEHPO && item.EndsWith(NGKJKFEJOLI))
			{
				result = true;
				break;
			}
			if (!LFAFCNAEHPO && item.Contains(NGKJKFEJOLI))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void PKBKGFGNFBL(OOEDOMCFFAM OKOHJMONMDH, List<GameObject> BCEDCBEAIKN)
	{
		if (OKOHJMONMDH == null || OKOHJMONMDH.BJHIGAPDGBP == 0)
		{
			LoggerHelper.Error("ReplaceableModelRes ClothesData Error");
			return;
		}
		GGMBBFPLMHH();
		List<string> list = new List<string>();
		OCECPOGDBJC = OKOHJMONMDH;
		PDNDEDCEADM = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(OCECPOGDBJC.BJHIGAPDGBP).LGEEEPBGCFA.ToList();
		foreach (uint item5 in PDNDEDCEADM)
		{
			BEKIHEFNAOA dataById = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item5, ignoreEmpty: true);
			if (dataById == null)
			{
				LoggerHelper.Error("ReplaceableModelRes listPartsGroupDatas: " + item5 + " is Null");
				return;
			}
			if (dataById.OFHDNCKBNJE == null)
			{
				LoggerHelper.Error("ReplaceableModelRes listPartsGroupDatas: " + item5 + "PartsGroupList is Null");
				return;
			}
			List<uint> list2 = dataById.OFHDNCKBNJE.ToList();
			IODBENDGABK.set_Item(item5, list2);
			uint value = 0u;
			foreach (uint item6 in list2)
			{
				HPFJCIFGOAF dataById2 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item6, ignoreEmpty: true);
				if (dataById2 == null)
				{
					LoggerHelper.Error("ReplaceableModelRes listPartsListDatas: " + item6 + " is Null");
					continue;
				}
				if (dataById2.HPIFEMHEEMJ == 1)
				{
					value = dataById2.FEFAFNNJBJD;
				}
				List<string> list3 = new List<string>();
				if (dataById2.HPCJHAGGGNI != 0)
				{
					continue;
				}
				RepeatedField<uint> repeatedField = dataById2.HLENHFPIGJE;
				if (repeatedField == null)
				{
					LoggerHelper.Error("ReplaceableModelRes listPartsListDatas: " + item5 + "ResourceId  is Null");
					continue;
				}
				foreach (uint item7 in repeatedField)
				{
					CMHGNNOBABP dataById3 = LKPKEOCIFAI.BGIJKKNANEN.GetDataById(item7, ignoreEmpty: true);
					if (dataById3 == null)
					{
						LoggerHelper.Error("ReplaceableModelRes listPartsResourceDatas: " + item7 + "partsResource  is Null");
						continue;
					}
					string item = dataById3.KIGDECNBDCI;
					list3.Add(item);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
				NJMDHLJEEAN.set_Item(item6, list3);
			}
			CBAAHCNKCIL.set_Item(item5, value);
		}
		foreach (GameObject item8 in BCEDCBEAIKN)
		{
			if (null == item8)
			{
				LoggerHelper.Error("SetData rmList: rm  is Null");
				continue;
			}
			string name = item8.name;
			if ((name.Contains("Dorm") || name.Contains("Fight")) && name.Contains("_P1_"))
			{
				int num = name.LastIndexOf("P1_") + 3;
				int length = name.LastIndexOf('_') - num;
				string item2 = name.Substring(num, length);
				if (!ONEELOHPNBI.Contains(item2))
				{
					ONEELOHPNBI.Add(item2);
				}
			}
			if ((name.Contains("Dorm") || name.Contains("Fight")) && name.Contains("_P2_"))
			{
				int num2 = name.LastIndexOf("P2_") + 3;
				int length2 = name.LastIndexOf('_') - num2;
				string item3 = name.Substring(num2, length2);
				if (!ONEELOHPNBI.Contains(item3))
				{
					ONEELOHPNBI.Add(item3);
				}
			}
			if ((name.Contains("Dorm") || name.Contains("Fight")) && name.Contains("_P3_"))
			{
				int num3 = name.LastIndexOf("P3_") + 3;
				int length3 = name.LastIndexOf('_') - num3;
				string item4 = name.Substring(num3, length3);
				if (!ONEELOHPNBI.Contains(item4))
				{
					ONEELOHPNBI.Add(item4);
				}
			}
		}
		foreach (GameObject item9 in BCEDCBEAIKN)
		{
			DPKPJOKJELP CS_0024_003C_003E8__locals13 = new DPKPJOKJELP();
			if (null == item9)
			{
				LoggerHelper.Error("SetData rmList: rm  is Null");
				continue;
			}
			CS_0024_003C_003E8__locals13.prefabName = item9.name;
			if (ONEELOHPNBI.Any((string n) => CS_0024_003C_003E8__locals13.prefabName.Contains(n)))
			{
				if (CS_0024_003C_003E8__locals13.prefabName.Contains("Dorm") || CS_0024_003C_003E8__locals13.prefabName.Contains("Fight"))
				{
					continue;
				}
				string text = "";
				foreach (string item10 in list)
				{
					if (CS_0024_003C_003E8__locals13.prefabName.Contains(item10) && item10.Length > text.Length)
					{
						text = item10;
					}
				}
				if (text != "")
				{
					EIMALEHDLEI.set_Item(text, item9);
				}
				continue;
			}
			string text2 = "";
			foreach (string item11 in list)
			{
				if (CS_0024_003C_003E8__locals13.prefabName.Contains(item11) && item11.Length > text2.Length)
				{
					text2 = item11;
				}
			}
			if (text2 != "")
			{
				EIMALEHDLEI.set_Item(text2, item9);
			}
		}
		foreach (GameObject item12 in BCEDCBEAIKN)
		{
			HHEIBMJDMCG CS_0024_003C_003E8__locals14 = new HHEIBMJDMCG();
			if (null == item12)
			{
				LoggerHelper.Error("SetData rmList: rm  is Null");
				continue;
			}
			CS_0024_003C_003E8__locals14.prefabName = item12.name;
			if (ONEELOHPNBI.Any((string n) => CS_0024_003C_003E8__locals14.prefabName.Contains(n)))
			{
				ReplaceableModel.NCAMMDGGFNF key = ReplaceableModel.NCAMMDGGFNF.Default;
				if (CS_0024_003C_003E8__locals14.prefabName.Contains("Dorm"))
				{
					key = ReplaceableModel.NCAMMDGGFNF.Dorm;
				}
				else if (CS_0024_003C_003E8__locals14.prefabName.Contains("Fight"))
				{
					key = ReplaceableModel.NCAMMDGGFNF.Fight;
				}
				if (!AMLIAADGOHD.ContainsKey(key))
				{
					AMLIAADGOHD.set_Item(key, new Dictionary<string, GameObject>());
				}
				AMLIAADGOHD.get_Item(key).set_Item(CS_0024_003C_003E8__locals14.prefabName, item12);
				if (EIMALEHDLEI.ContainsKey(CS_0024_003C_003E8__locals14.prefabName))
				{
					EIMALEHDLEI.Remove(CS_0024_003C_003E8__locals14.prefabName);
				}
			}
		}
	}

	public Dictionary<uint, uint> EPJIAOLMCKO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void AMOFNMELDDD(string FECELILLLAL, int IKMDFOOPGAK, Dictionary<int, GameObject> HOJBNLCCFJD, ref int IHFMCEDJEIG)
	{
		if (AMLIAADGOHD.ContainsKey(IADCNICLOBM))
		{
			foreach (KeyValuePair<string, GameObject> item in AMLIAADGOHD.get_Item(IADCNICLOBM))
			{
				string key = item.Key;
				GameObject value = item.Value;
				if (!key.Contains($"_{FECELILLLAL}_{IADCNICLOBM}"))
				{
					continue;
				}
				if (AOCJENALMAO(CNLEDCAIMMI, $"_{FECELILLLAL}_{IADCNICLOBM}"))
				{
					ReplaceableModel.NCAMMDGGFNF nCAMMDGGFNF = ((IADCNICLOBM != ReplaceableModel.NCAMMDGGFNF.Dorm) ? ReplaceableModel.NCAMMDGGFNF.Dorm : ReplaceableModel.NCAMMDGGFNF.Fight);
					if (!AOCJENALMAO(KEFPHPHDGLO, $"_{FECELILLLAL}_{nCAMMDGGFNF}") || !AMLIAADGOHD.ContainsKey(nCAMMDGGFNF))
					{
						break;
					}
					foreach (KeyValuePair<string, GameObject> item2 in AMLIAADGOHD.get_Item(nCAMMDGGFNF))
					{
						if (item2.Key.Contains($"_{FECELILLLAL}_{nCAMMDGGFNF}"))
						{
							value = item2.Value;
							break;
						}
					}
				}
				if (!HOJBNLCCFJD.ContainsKey(IKMDFOOPGAK))
				{
					HOJBNLCCFJD.set_Item(IKMDFOOPGAK, value);
					break;
				}
				HOJBNLCCFJD.set_Item(IHFMCEDJEIG, value);
				IHFMCEDJEIG--;
				break;
			}
		}
		if (EIMALEHDLEI.ContainsKey(FECELILLLAL))
		{
			if (AOCJENALMAO(CNLEDCAIMMI, "_" + FECELILLLAL))
			{
				return;
			}
			if (!HOJBNLCCFJD.ContainsKey(IKMDFOOPGAK))
			{
				HOJBNLCCFJD.set_Item(IKMDFOOPGAK, EIMALEHDLEI.get_Item(FECELILLLAL));
			}
			else
			{
				HOJBNLCCFJD.set_Item(IHFMCEDJEIG, EIMALEHDLEI.get_Item(FECELILLLAL));
				IHFMCEDJEIG--;
			}
		}
		if (AOCJENALMAO(KEFPHPHDGLO, "_" + FECELILLLAL) && EIMALEHDLEI.ContainsKey(FECELILLLAL))
		{
			if (!HOJBNLCCFJD.ContainsKey(IKMDFOOPGAK))
			{
				HOJBNLCCFJD.set_Item(IKMDFOOPGAK, EIMALEHDLEI.get_Item(FECELILLLAL));
				return;
			}
			HOJBNLCCFJD.set_Item(IHFMCEDJEIG, EIMALEHDLEI.get_Item(FECELILLLAL));
			IHFMCEDJEIG--;
		}
	}

	public void BNIOFKDKPDG(ReplaceableModel.NCAMMDGGFNF HGDLBFHODOB = ReplaceableModel.NCAMMDGGFNF.Default)
	{
		IADCNICLOBM = HGDLBFHODOB;
	}

	public void NKINDCBCLIN()
	{
		NOAGDJMEEBF--;
		if (NOAGDJMEEBF < 0)
		{
			NOAGDJMEEBF = PDNDEDCEADM.Count - 1;
		}
	}

	public void JPOFBLIPDAM()
	{
		NOAGDJMEEBF++;
		if (NOAGDJMEEBF >= PDNDEDCEADM.Count)
		{
			NOAGDJMEEBF = 0;
		}
	}

	public void BPNILKLILMH(string[] NGJBOFNBPLH, string[] BIOHCECEMDF)
	{
		KEFPHPHDGLO = NGJBOFNBPLH.ToList();
		CNLEDCAIMMI = BIOHCECEMDF.ToList();
	}

	public void PFCMEJCNCJO(int OGCFHEEBKJL, int KIHJIOIFNNB, ReplaceableModel.NCAMMDGGFNF IHPGBEIMPGG, string CLNHKOKMOEG)
	{
		if (OGCFHEEBKJL < 0 || OGCFHEEBKJL >= PDNDEDCEADM.Count)
		{
			LoggerHelper.Error("modelIndex >= _partsTypeList.Count");
			return;
		}
		uint key = PDNDEDCEADM.get_Item(OGCFHEEBKJL);
		List<uint> list = IODBENDGABK.get_Item(key);
		if (KIHJIOIFNNB < 0 || KIHJIOIFNNB >= list.Count)
		{
			LoggerHelper.Error("pIndex < 0 || pIndex >= partGroupList.Count");
			return;
		}
		CBAAHCNKCIL.set_Item(key, list.get_Item(KIHJIOIFNNB));
		IADCNICLOBM = IHPGBEIMPGG;
	}

	public void GGMBBFPLMHH()
	{
		IADCNICLOBM = ReplaceableModel.NCAMMDGGFNF.Default;
		ONEELOHPNBI.Clear();
		OCECPOGDBJC = null;
		PDNDEDCEADM.Clear();
		IODBENDGABK.Clear();
		CBAAHCNKCIL.Clear();
		NJMDHLJEEAN.Clear();
		EIMALEHDLEI.Clear();
		AMLIAADGOHD.Clear();
	}

	public void LBNKEKECHAH()
	{
		uint key = PDNDEDCEADM.get_Item(NOAGDJMEEBF);
		List<uint> list = IODBENDGABK.get_Item(key);
		int num = list.IndexOf(CBAAHCNKCIL.get_Item(key));
		num--;
		if (num < 0)
		{
			num = list.Count - 1;
		}
		CBAAHCNKCIL.set_Item(key, list.get_Item(num));
	}

	public void HDEBDMLLDGO()
	{
		uint key = PDNDEDCEADM.get_Item(NOAGDJMEEBF);
		List<uint> list = IODBENDGABK.get_Item(key);
		int num = list.IndexOf(CBAAHCNKCIL.get_Item(key));
		num++;
		if (num >= list.Count)
		{
			num = 0;
		}
		CBAAHCNKCIL.set_Item(key, list.get_Item(num));
	}

	public Dictionary<int, GameObject> GLICOLGHLLM()
	{
		Dictionary<int, GameObject> dictionary = new Dictionary<int, GameObject>();
		int IHFMCEDJEIG = 0;
		foreach (KeyValuePair<uint, uint> item in CBAAHCNKCIL)
		{
			int key = (int)item.Key;
			uint value = item.Value;
			if (!NJMDHLJEEAN.ContainsKey(value))
			{
				continue;
			}
			foreach (string item2 in NJMDHLJEEAN.get_Item(value))
			{
				AMOFNMELDDD(item2, key, dictionary, ref IHFMCEDJEIG);
			}
		}
		return dictionary;
	}
}
