using System.Collections.Generic;
using Google.Protobuf.Collections;

public class FPHHLLEALHD : PFBMJGNNMAN
{
	public class BLKIHFJAFLM
	{
		public uint GMDOILDMLED;

		public Dictionary<uint, uint> CMGLPOOGNAM;

		public BLKIHFJAFLM()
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

	private List<uint> DBPPMFDAMLC;

	private List<uint> BKGAJHNJOGK;

	private Dictionary<uint, int> GOAFHLILJNB;

	private Dictionary<uint, BLKIHFJAFLM> PHHFPBBOICD;

	public int CCGADJPFAEP()
	{
		return GOAFHLILJNB.get_Item(27u);
	}

	public uint EOBOAGDMLKN()
	{
		return (uint)GOAFHLILJNB.get_Item(33u);
	}

	public bool BBHKGOMOLNN()
	{
		return GOAFHLILJNB.get_Item(31u) > 0;
	}

	public int PNNKFNLPEMH()
	{
		return GOAFHLILJNB.get_Item(22u);
	}

	public void KPJNJNBNHAA(RepeatedField<uint> FGJIMDMJBCA)
	{
		LPGHBBNLIFA();
		foreach (uint item in FGJIMDMJBCA)
		{
			DBPPMFDAMLC.Add(item);
			GFCKKOBNCMG dataById = LKPKEOCIFAI.PEACKPDBHFI.GetDataById(item);
			Dictionary<uint, List<int[]>> dictionary = MCJIKJFDIIN(dataById.EFKLPICPEEE);
			foreach (uint key3 in dictionary.Keys)
			{
				switch (key3)
				{
				case 10u:
				{
					List<int[]> list = dictionary.get_Item(key3);
					for (int i = 0; i < list.Count; i++)
					{
						if (list.get_Item(i).Length < 3)
						{
							ICGIBJMKKJL.HCACLDKOOCC("天赋节点({0})属性配置有误，{1}类型需要三个数据！", item, key3);
							continue;
						}
						uint num = (uint)list.get_Item(i)[0];
						int num2 = list.get_Item(i)[1] - 1;
						uint num3 = (uint)list.get_Item(i)[2];
						CFLAKCGOBNF dataById2 = LKPKEOCIFAI.DINOEFBIMBH.GetDataById(num);
						if (dataById2.EOCFHPJIDGE.Length < num2)
						{
							ICGIBJMKKJL.HCACLDKOOCC("天赋节点({0})属性配置有误，{1}技能只有{2}个元素，天赋修改的元素索引却为{3}！", item, num, dataById2.EOCFHPJIDGE.Length, num2);
							continue;
						}
						uint key = dataById2.EOCFHPJIDGE[num2];
						PHHFPBBOICD.get_Item(num).CMGLPOOGNAM.get_Item(key) += num3;
					}
					continue;
				}
				case 11u:
				{
					List<int[]> list2 = dictionary.get_Item(key3);
					for (int j = 0; j < list2.Count; j++)
					{
						if (list2.get_Item(j).Length < 2)
						{
							ICGIBJMKKJL.HCACLDKOOCC("天赋节点({0})属性配置有误，{1}类型需要两个数据！", item, key3);
							continue;
						}
						uint key2 = (uint)list2.get_Item(j)[0];
						uint num4 = (uint)list2.get_Item(j)[1];
						PHHFPBBOICD.get_Item(key2).GMDOILDMLED += num4;
					}
					continue;
				}
				}
				if (GOAFHLILJNB.TryGetValue(key3, out var value))
				{
					for (int k = 0; k < dictionary.get_Item(key3).Count; k++)
					{
						for (int l = 0; l < dictionary.get_Item(key3).get_Item(k).Length; l++)
						{
							value += dictionary.get_Item(key3).get_Item(k)[l];
						}
					}
					GOAFHLILJNB.set_Item(key3, value);
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("找不到对应天赋属性{0}", key3);
				}
			}
		}
		LKPKEOCIFAI.BDHPLKNKBMB.ForcePreLoadAll();
		foreach (BNAJOHABKEA item2 in LKPKEOCIFAI.BDHPLKNKBMB.GetList())
		{
			if (DBPPMFDAMLC.Contains(item2.IFBNBJDBGCH))
			{
				BKGAJHNJOGK.Add(item2.IHCHOJFOAAJ);
			}
		}
	}

	public bool CJHHLADGAGH()
	{
		return GOAFHLILJNB.get_Item(21u) > 0;
	}

	public override void GHPCAEGMIMN()
	{
	}

	public bool GOJKBADGAPK()
	{
		return GOAFHLILJNB.get_Item(30u) > 1;
	}

	public bool IEOGPDACHDK(GDMIFPMBKHP JGBCKGMKADD)
	{
		if (JGBCKGMKADD != GDMIFPMBKHP.Monster)
		{
			return false;
		}
		return GOAFHLILJNB.get_Item(32u) > 0;
	}

	public FPHHLLEALHD()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private Dictionary<uint, List<int[]>> MCJIKJFDIIN(string DMLAAAJAFLL)
	{
		Dictionary<uint, List<int[]>> dictionary = new Dictionary<uint, List<int[]>>();
		string[] array = DMLAAAJAFLL.Split(';');
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Split(':');
			if (array2.Length > 1)
			{
				uint key = uint.Parse(array2[0]);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, new List<int[]>());
				}
				string[] array3 = array2[1].Split(',');
				int[] array4 = new int[array3.Length];
				for (int j = 0; j < array3.Length; j++)
				{
					array4[j] = int.Parse(array3[j]);
				}
				dictionary.get_Item(key).Add(array4);
			}
		}
		return dictionary;
	}

	public BLKIHFJAFLM CKIOGDLHEFI(uint CMIJCFHPPEM)
	{
		if (PHHFPBBOICD.TryGetValue(CMIJCFHPPEM, out var value))
		{
			return value;
		}
		return null;
	}

	public int KOFGIMPMGIG()
	{
		return GOAFHLILJNB.get_Item(26u);
	}

	public uint BCLFIIDCLAN()
	{
		return (uint)GOAFHLILJNB.get_Item(28u);
	}

	public bool CHICLCGJCDF()
	{
		return GOAFHLILJNB.get_Item(23u) > 0;
	}

	public void CKHGCCLDHFA()
	{
		string text = "";
		foreach (uint item in BKGAJHNJOGK)
		{
			BNAJOHABKEA dataById = LKPKEOCIFAI.BDHPLKNKBMB.GetDataById(item);
			string text2 = (DBPPMFDAMLC.Contains(dataById.IFBNBJDBGCH) ? "已解锁" : "未解锁");
			text += $"天赋{dataById.IHCHOJFOAAJ}-{dataById.IFBNBJDBGCH}-{dataById.LOFOELMBDBM}{text2}\n";
		}
		ICGIBJMKKJL.HCACLDKOOCC(text);
	}

	public override void NICOKPIEMHN()
	{
		DBPPMFDAMLC.Clear();
		DBPPMFDAMLC = null;
		BKGAJHNJOGK.Clear();
		BKGAJHNJOGK = null;
		GOAFHLILJNB.Clear();
		GOAFHLILJNB = null;
		PHHFPBBOICD.Clear();
		PHHFPBBOICD = null;
	}

	public float KEIPKOIMOIF()
	{
		return (float)GOAFHLILJNB.get_Item(24u) / 1000f;
	}

	public int CJMAGOMDEKF()
	{
		return GOAFHLILJNB.get_Item(29u);
	}

	public bool HEOLBKKJNPB()
	{
		return GOAFHLILJNB.get_Item(25u) > 0;
	}

	public List<uint> PPEGBPCJJLH()
	{
		return BKGAJHNJOGK;
	}

	public bool LIFGFBOIGGI()
	{
		return GOAFHLILJNB.get_Item(20u) > 0;
	}

	public bool FMEPCNGEACG()
	{
		return GOAFHLILJNB.get_Item(30u) > 0;
	}

	private void LPGHBBNLIFA()
	{
		DBPPMFDAMLC = new List<uint>(16);
		BKGAJHNJOGK = new List<uint>(16);
		GOAFHLILJNB = new Dictionary<uint, int>(16);
		foreach (DNDDDAJPDLM item in LKPKEOCIFAI.PAJJAIFGJBK.GetList())
		{
			if (item.BJHIGAPDGBP >= 20)
			{
				GOAFHLILJNB.Add(item.BJHIGAPDGBP, (int)item.HFFLPBLGAJH);
			}
		}
		PHHFPBBOICD = new Dictionary<uint, BLKIHFJAFLM>(16);
		foreach (CFLAKCGOBNF item2 in LKPKEOCIFAI.DINOEFBIMBH.GetList())
		{
			BLKIHFJAFLM bLKIHFJAFLM = new BLKIHFJAFLM();
			bLKIHFJAFLM.CMGLPOOGNAM = new Dictionary<uint, uint>(8);
			foreach (uint item3 in item2.EOCFHPJIDGE)
			{
				bLKIHFJAFLM.CMGLPOOGNAM.Add(item3, 0u);
			}
			PHHFPBBOICD.Add(item2.IHCHOJFOAAJ, bLKIHFJAFLM);
		}
	}

	public override void FLEEKHBILKG()
	{
	}
}
