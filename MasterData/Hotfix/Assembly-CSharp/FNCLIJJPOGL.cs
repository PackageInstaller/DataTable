using System.Collections.Generic;
using CommonFrameWork;

public class FNCLIJJPOGL : AHADIJFKFAO
{
	private const string NFBBPNAFONF = "Assets/ConfigPrefab/Darkzone/Talent/{0}.asset";

	private static void HDCHLANILPL(NodeTree OPAMHLMAHEE)
	{
		foreach (NodeTree.Node value in OPAMHLMAHEE.NodeMap.Values)
		{
			BNAJOHABKEA dataById = LKPKEOCIFAI.BDHPLKNKBMB.GetDataById(value.Id);
			value.Cost = new Dictionary<uint, uint>();
			foreach (KeyValuePair<uint, int> item in dataById.HJIEKEMOAPE)
			{
				value.Cost.Add(item.Key, (uint)item.Value);
			}
		}
	}

	private static uint ELDHIKJAECJ()
	{
		return Singleton<AccountNetCmdHandler>.Instance.GetLevel();
	}

	public static string ILEEAAHCFBM(uint IHCHOJFOAAJ)
	{
		return $"Assets/ConfigPrefab/Darkzone/Talent/{IHCHOJFOAAJ}.asset";
	}

	public static void JBGBEADBNIJ(NodeTree OPAMHLMAHEE, List<uint> JPFCMHEDDEJ)
	{
		AHADIJFKFAO.JBGBEADBNIJ(OPAMHLMAHEE, JPFCMHEDDEJ, ELDHIKJAECJ, AHADIJFKFAO.EIGPDLAGGJK);
	}

	public FNCLIJJPOGL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public static void JPBDABPBLBF(NodeTree OPAMHLMAHEE)
	{
		foreach (NodeTree.Line value in OPAMHLMAHEE.LineMap.Values)
		{
			value.State = NodeTree.AJLFGBFIPAH.Lock;
		}
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		foreach (NodeTree.Node value2 in OPAMHLMAHEE.NodeMap.Values)
		{
			if (value2.RequireLevel > level)
			{
				value2.State = NodeTree.FEOOLECBNMD.Lock;
			}
			else if (value2.RequireId == null || value2.RequireId.Length == 0)
			{
				if (AHADIJFKFAO.EIGPDLAGGJK(value2.Cost))
				{
					value2.State = NodeTree.FEOOLECBNMD.Activatable;
				}
				else
				{
					value2.State = NodeTree.FEOOLECBNMD.CostRequire;
				}
			}
			else
			{
				value2.State = NodeTree.FEOOLECBNMD.NodeRequire;
			}
		}
	}

	public static Dictionary<uint, NodeTree> FLPPHOIADMA()
	{
		Dictionary<uint, NodeTree> dictionary = new Dictionary<uint, NodeTree>();
		List<JIMABAGCJDM> list = LKPKEOCIFAI.IJDAFGBKDFN.GetList();
		dictionary = new Dictionary<uint, NodeTree>(list.Count);
		foreach (JIMABAGCJDM item in list)
		{
			NodeTree nodeTree = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<NodeTree>(ILEEAAHCFBM(item.BJHIGAPDGBP));
			if (nodeTree != null)
			{
				NodeTree nodeTree2 = nodeTree.GHHMGPGKEBD();
				HDCHLANILPL(nodeTree2);
				dictionary.Add(item.BJHIGAPDGBP, nodeTree2);
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(nodeTree);
			}
		}
		return dictionary;
	}

	public static void KFGACMBNEHO(NodeTree OPAMHLMAHEE, ref HashSet<uint> DAJDEMHOIFL)
	{
		AHADIJFKFAO.KFGACMBNEHO(OPAMHLMAHEE, ref DAJDEMHOIFL, AHADIJFKFAO.EIGPDLAGGJK);
	}

	public static void KOKNJEKOBPA(NodeTree OPAMHLMAHEE, uint IHCHOJFOAAJ, ref HashSet<uint> DAJDEMHOIFL, ref HashSet<uint> IECDGJMDDCB)
	{
		AHADIJFKFAO.KOKNJEKOBPA(OPAMHLMAHEE, IHCHOJFOAAJ, ref DAJDEMHOIFL, ref IECDGJMDDCB, AHADIJFKFAO.EIGPDLAGGJK);
	}
}
