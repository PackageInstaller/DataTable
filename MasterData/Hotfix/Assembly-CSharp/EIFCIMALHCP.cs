using System.Collections.Generic;
using UnityEngine;

public class EIFCIMALHCP
{
	public class LCABHBJBDFM
	{
		public uint BJHIGAPDGBP;

		public int KNMOONJHJPI;

		public int HEJPILMKMAL;

		public Vector2Int BMPKMJAHGJB;

		public readonly List<uint> JHALEJIMINO = new List<uint>();

		public List<uint> BBIAEBIKDEF = new List<uint>();

		public List<uint> JEFMBIPGOFA = new List<uint>();

		public LCABHBJBDFM()
		{
		}

		public LCABHBJBDFM(NodeTree.Node NMHIDLMLBHE)
		{
			BJHIGAPDGBP = NMHIDLMLBHE.Id;
			BMPKMJAHGJB = NMHIDLMLBHE.Position;
			uint[] requireId = NMHIDLMLBHE.RequireId;
			foreach (uint item in requireId)
			{
				JHALEJIMINO.Add(item);
			}
			requireId = NMHIDLMLBHE.DeriveId;
			foreach (uint item2 in requireId)
			{
				JEFMBIPGOFA.Add(item2);
			}
		}

		public NodeTree.Node GIEEHAKHJHP()
		{
			return new NodeTree.Node
			{
				Id = BJHIGAPDGBP,
				Position = BMPKMJAHGJB,
				RequireId = JHALEJIMINO.ToArray(),
				Links = BBIAEBIKDEF.ToArray(),
				DeriveId = JEFMBIPGOFA.ToArray()
			};
		}
	}

	private Dictionary<uint, LCABHBJBDFM> GMNGCAHKNJK = new Dictionary<uint, LCABHBJBDFM>();

	private Dictionary<uint, NodeTree.Link> PEHHBBELALE = new Dictionary<uint, NodeTree.Link>();

	private Dictionary<uint, NodeTree.Line> CBBNLHJFNAO = new Dictionary<uint, NodeTree.Line>();

	private ICOECIHHMMA NHLOIKGELPM;

	private KOJKOIAONJN GMOJACHJLNK;

	private JHMIBOOBGDB EFHEFHCONMP;

	public void BNPEMEPKKAM(Dictionary<uint, uint[]> DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint[]> item in DMLAAAJAFLL)
		{
			LCABHBJBDFM lCABHBJBDFM = new LCABHBJBDFM();
			lCABHBJBDFM.BJHIGAPDGBP = item.Key;
			if (item.Value != null)
			{
				uint[] value = item.Value;
				foreach (uint num in value)
				{
					if (num != 0)
					{
						lCABHBJBDFM.JHALEJIMINO.Add(num);
					}
				}
			}
			GMNGCAHKNJK.Add(lCABHBJBDFM.BJHIGAPDGBP, lCABHBJBDFM);
		}
		foreach (LCABHBJBDFM value2 in GMNGCAHKNJK.Values)
		{
			if (value2.JHALEJIMINO == null || value2.JHALEJIMINO.Count == 0)
			{
				continue;
			}
			foreach (uint item2 in value2.JHALEJIMINO)
			{
				if (GMNGCAHKNJK.get_Item(item2).JEFMBIPGOFA == null)
				{
					GMNGCAHKNJK.get_Item(item2).JEFMBIPGOFA = new List<uint>();
				}
				GMNGCAHKNJK.get_Item(item2).JEFMBIPGOFA.Add(value2.BJHIGAPDGBP);
			}
		}
		NHLOIKGELPM.IEHIOEDNFAH(GMNGCAHKNJK);
		foreach (LCABHBJBDFM value3 in GMNGCAHKNJK.Values)
		{
			if (value3.JHALEJIMINO != null && value3.JHALEJIMINO.Count != 0)
			{
				value3.BBIAEBIKDEF = new List<uint>();
				for (int j = 0; j < value3.JHALEJIMINO.Count; j++)
				{
					uint iMJEPJKHLDA = value3.JHALEJIMINO.get_Item(j);
					value3.BBIAEBIKDEF.Add(OOEPOFCJPLF(iMJEPJKHLDA, value3.BJHIGAPDGBP));
				}
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		GMNGCAHKNJK?.Clear();
		PEHHBBELALE?.Clear();
		CBBNLHJFNAO?.Clear();
	}

	public void KPONFOPDDAL()
	{
		PEHHBBELALE.Clear();
		CBBNLHJFNAO.Clear();
		foreach (LCABHBJBDFM value in GMNGCAHKNJK.Values)
		{
			if (value.JHALEJIMINO != null && value.JHALEJIMINO.Count != 0)
			{
				value.BBIAEBIKDEF = new List<uint>();
				for (int i = 0; i < value.JHALEJIMINO.Count; i++)
				{
					uint iMJEPJKHLDA = value.JHALEJIMINO.get_Item(i);
					value.BBIAEBIKDEF.Add(OOEPOFCJPLF(iMJEPJKHLDA, value.BJHIGAPDGBP));
				}
			}
		}
	}

	public NodeTree KIMBHKEKJKC()
	{
		List<NodeTree.Node> list = new List<NodeTree.Node>();
		foreach (LCABHBJBDFM value in GMNGCAHKNJK.Values)
		{
			list.Add(value.GIEEHAKHJHP());
		}
		List<NodeTree.Link> list2 = new List<NodeTree.Link>();
		foreach (NodeTree.Link value2 in PEHHBBELALE.Values)
		{
			list2.Add(value2);
		}
		List<NodeTree.Line> list3 = new List<NodeTree.Line>();
		foreach (NodeTree.Line value3 in CBBNLHJFNAO.Values)
		{
			list3.Add(value3);
		}
		return new NodeTree(list, list2, list3);
	}

	public NodeTree GIEEHAKHJHP()
	{
		NodeTree nodeTree = new NodeTree();
		nodeTree.NodeMap = new Dictionary<uint, NodeTree.Node>(GMNGCAHKNJK.Count);
		foreach (KeyValuePair<uint, LCABHBJBDFM> item in GMNGCAHKNJK)
		{
			nodeTree.NodeMap.Add(item.Key, item.Value.GIEEHAKHJHP());
		}
		nodeTree.LinkMap = new Dictionary<uint, NodeTree.Link>(PEHHBBELALE.Count);
		foreach (KeyValuePair<uint, NodeTree.Link> item2 in PEHHBBELALE)
		{
			nodeTree.LinkMap.Add(item2.Key, item2.Value.CFNAOEAFCEB());
		}
		nodeTree.LineMap = new Dictionary<uint, NodeTree.Line>(CBBNLHJFNAO.Count);
		foreach (KeyValuePair<uint, NodeTree.Line> item3 in CBBNLHJFNAO)
		{
			nodeTree.LineMap.Add(item3.Key, item3.Value.CFNAOEAFCEB());
		}
		return nodeTree;
	}

	public void LFGONJIOLCJ(NodeTree OPAMHLMAHEE)
	{
		foreach (NodeTree.Node item in OPAMHLMAHEE.PEJGNBLHCJE())
		{
			LCABHBJBDFM lCABHBJBDFM = new LCABHBJBDFM(item);
			GMNGCAHKNJK.Add(lCABHBJBDFM.BJHIGAPDGBP, lCABHBJBDFM);
		}
		foreach (NodeTree.Link item2 in OPAMHLMAHEE.IHPDINBCCHP())
		{
			PEHHBBELALE.Add(item2.Id, item2);
		}
		foreach (NodeTree.Line item3 in OPAMHLMAHEE.ANONINKOIPG())
		{
			CBBNLHJFNAO.Add(item3.Id, item3);
		}
	}

	private uint OOEPOFCJPLF(uint IMJEPJKHLDA, uint IEELGIJIDAL)
	{
		LCABHBJBDFM iPDINFOEGIO = GMNGCAHKNJK.get_Item(IMJEPJKHLDA);
		LCABHBJBDFM lEAEBNNIHJC = GMNGCAHKNJK.get_Item(IEELGIJIDAL);
		NodeTree.Link HDJGHIGNODI = new NodeTree.Link();
		HDJGHIGNODI.Id = EFHEFHCONMP.GMBACJEEACH();
		GMOJACHJLNK.HPHJGKDFMCP(ref HDJGHIGNODI, iPDINFOEGIO, lEAEBNNIHJC);
		PEHHBBELALE.Add(HDJGHIGNODI.Id, HDJGHIGNODI);
		return HDJGHIGNODI.Id;
	}

	public EIFCIMALHCP(ICOECIHHMMA GLAMPMNAGPP, KOJKOIAONJN JFGKEPDJENL)
	{
		NHLOIKGELPM = GLAMPMNAGPP;
		GMOJACHJLNK = JFGKEPDJENL;
		GMOJACHJLNK.PKBKGFGNFBL(PEHHBBELALE, CBBNLHJFNAO);
	}
}
