using System;
using System.Collections.Generic;
using CommonFrameWork;

public class AHADIJFKFAO
{
	public static void CNGPBMHHBHP(Dictionary<uint, NodeTree> MBEICOPCNIP, ref HashSet<uint> JPFCMHEDDEJ)
	{
		foreach (NodeTree value in MBEICOPCNIP.Values)
		{
			CNGPBMHHBHP(value, ref JPFCMHEDDEJ);
		}
	}

	public static void CNGPBMHHBHP(NodeTree OPAMHLMAHEE, ref HashSet<uint> JPFCMHEDDEJ)
	{
		foreach (NodeTree.Node value in OPAMHLMAHEE.NodeMap.Values)
		{
			if (value.Cost == null)
			{
				continue;
			}
			foreach (uint key in value.Cost.Keys)
			{
				if (!JPFCMHEDDEJ.Contains(key))
				{
					JPFCMHEDDEJ.Add(key);
				}
			}
		}
	}

	protected static bool HIIABOLKCDH(uint[] JPFCMHEDDEJ, uint IMBDBDFDNLH)
	{
		for (int i = 0; i < JPFCMHEDDEJ.Length; i++)
		{
			if (JPFCMHEDDEJ[i] == IMBDBDFDNLH)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NJDMPAIDLJC(Dictionary<uint, NodeTree> MBEICOPCNIP)
	{
		foreach (NodeTree value in MBEICOPCNIP.Values)
		{
			if (NJDMPAIDLJC(value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool NJDMPAIDLJC(NodeTree OPAMHLMAHEE)
	{
		foreach (NodeTree.Node value in OPAMHLMAHEE.NodeMap.Values)
		{
			if (value.State == NodeTree.FEOOLECBNMD.Activatable)
			{
				return true;
			}
		}
		return false;
	}

	public AHADIJFKFAO()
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

	public static bool EIGPDLAGGJK(Dictionary<uint, uint> HJIEKEMOAPE)
	{
		if (HJIEKEMOAPE == null)
		{
			return true;
		}
		foreach (KeyValuePair<uint, uint> item in HJIEKEMOAPE)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L) < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public static void KOKNJEKOBPA(NodeTree OPAMHLMAHEE, uint IHCHOJFOAAJ, ref HashSet<uint> DAJDEMHOIFL, ref HashSet<uint> IECDGJMDDCB, Func<Dictionary<uint, uint>, bool> GKBNLCBJIMN)
	{
		if (!OPAMHLMAHEE.NodeMap.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return;
		}
		value.State = NodeTree.FEOOLECBNMD.Activated;
		foreach (NodeTree.Node value2 in OPAMHLMAHEE.NodeMap.Values)
		{
			if (value2.Id == IHCHOJFOAAJ)
			{
				DAJDEMHOIFL.Add(value2.Id);
				uint[] links = value2.Links;
				foreach (uint key in links)
				{
					foreach (uint line in OPAMHLMAHEE.LinkMap.get_Item(key).Lines)
					{
						OPAMHLMAHEE.LineMap.get_Item(line).State = NodeTree.AJLFGBFIPAH.Activated;
						IECDGJMDDCB.Add(line);
					}
				}
			}
			else if (value2.State == NodeTree.FEOOLECBNMD.NodeRequire)
			{
				if (!HIIABOLKCDH(value2.RequireId, IHCHOJFOAAJ))
				{
					continue;
				}
				bool flag = true;
				uint[] links = value2.RequireId;
				foreach (uint key2 in links)
				{
					if (OPAMHLMAHEE.NodeMap.get_Item(key2).State != NodeTree.FEOOLECBNMD.Activated)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
				if (GKBNLCBJIMN(value2.Cost))
				{
					value2.State = NodeTree.FEOOLECBNMD.Activatable;
				}
				else
				{
					value2.State = NodeTree.FEOOLECBNMD.CostRequire;
				}
				DAJDEMHOIFL.Add(value2.Id);
				links = value2.Links;
				foreach (uint key3 in links)
				{
					foreach (uint line2 in OPAMHLMAHEE.LinkMap.get_Item(key3).Lines)
					{
						OPAMHLMAHEE.LineMap.get_Item(line2).State = NodeTree.AJLFGBFIPAH.Unlock;
						IECDGJMDDCB.Add(line2);
					}
				}
			}
			else if (value2.State == NodeTree.FEOOLECBNMD.Activatable && !GKBNLCBJIMN(value2.Cost))
			{
				value2.State = NodeTree.FEOOLECBNMD.CostRequire;
				DAJDEMHOIFL.Add(value2.Id);
			}
		}
	}

	public static void KFGACMBNEHO(NodeTree OPAMHLMAHEE, ref HashSet<uint> DAJDEMHOIFL, Func<Dictionary<uint, uint>, bool> GKBNLCBJIMN)
	{
		foreach (NodeTree.Node value in OPAMHLMAHEE.NodeMap.Values)
		{
			if (value.State == NodeTree.FEOOLECBNMD.Activatable || value.State == NodeTree.FEOOLECBNMD.CostRequire)
			{
				if (GKBNLCBJIMN(value.Cost))
				{
					value.State = NodeTree.FEOOLECBNMD.Activatable;
				}
				else
				{
					value.State = NodeTree.FEOOLECBNMD.CostRequire;
				}
				DAJDEMHOIFL.Add(value.Id);
			}
		}
	}

	public static void JBGBEADBNIJ(NodeTree OPAMHLMAHEE, List<uint> JPFCMHEDDEJ, Func<uint> JLMBMCAMINB, Func<Dictionary<uint, uint>, bool> GKBNLCBJIMN)
	{
		if (OPAMHLMAHEE == null || !OPAMHLMAHEE.GPLALFMHHMK() || JPFCMHEDDEJ == null)
		{
			return;
		}
		foreach (NodeTree.Node value in OPAMHLMAHEE.NodeMap.Values)
		{
			if (JLMBMCAMINB != null && value.RequireLevel > JLMBMCAMINB())
			{
				value.State = NodeTree.FEOOLECBNMD.Lock;
				continue;
			}
			uint[] links;
			if (JPFCMHEDDEJ.Contains(value.Id))
			{
				value.State = NodeTree.FEOOLECBNMD.Activated;
				links = value.Links;
				foreach (uint key in links)
				{
					foreach (uint line in OPAMHLMAHEE.LinkMap.get_Item(key).Lines)
					{
						OPAMHLMAHEE.LineMap.get_Item(line).State = NodeTree.AJLFGBFIPAH.Activated;
					}
				}
				continue;
			}
			if (value.RequireId == null || value.RequireId.Length == 0)
			{
				if (GKBNLCBJIMN(value.Cost))
				{
					value.State = NodeTree.FEOOLECBNMD.Activatable;
				}
				else
				{
					value.State = NodeTree.FEOOLECBNMD.CostRequire;
				}
				continue;
			}
			bool flag = true;
			links = value.RequireId;
			foreach (uint item in links)
			{
				if (!JPFCMHEDDEJ.Contains(item))
				{
					flag = false;
				}
			}
			if (flag)
			{
				if (GKBNLCBJIMN(value.Cost))
				{
					value.State = NodeTree.FEOOLECBNMD.Activatable;
				}
				else
				{
					value.State = NodeTree.FEOOLECBNMD.CostRequire;
				}
				links = value.Links;
				foreach (uint key2 in links)
				{
					foreach (uint line2 in OPAMHLMAHEE.LinkMap.get_Item(key2).Lines)
					{
						OPAMHLMAHEE.LineMap.get_Item(line2).State = NodeTree.AJLFGBFIPAH.Unlock;
					}
				}
			}
			else
			{
				value.State = NodeTree.FEOOLECBNMD.NodeRequire;
			}
		}
	}
}
