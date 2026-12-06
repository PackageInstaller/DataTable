using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "NodeTree", menuName = "ScriptableObject/节点树配置")]
public class NodeTree : ScriptableObject
{
	public enum FEOOLECBNMD
	{
		Lock = -3,
		NodeRequire,
		CostRequire,
		Activatable,
		Activated
	}

	[Serializable]
	public class Node
	{
		public uint Id;

		public Vector2Int Position;

		public uint[] RequireId;

		public uint[] Links;

		public uint[] DeriveId;

		[NonSerialized]
		public FEOOLECBNMD State = FEOOLECBNMD.Lock;

		[NonSerialized]
		public uint RequireLevel;

		[NonSerialized]
		public Dictionary<uint, uint> Cost;

		public Node CFNAOEAFCEB()
		{
			return new Node
			{
				Id = Id,
				Position = Position,
				RequireId = RequireId,
				Links = Links,
				DeriveId = DeriveId
			};
		}
	}

	[Serializable]
	public class Link
	{
		public uint Id;

		public List<uint> Lines;

		public Vector2Int Start;

		public Vector2Int End;

		public Link CFNAOEAFCEB()
		{
			return new Link
			{
				Id = Id,
				Lines = Lines,
				Start = Start,
				End = End
			};
		}

		public Link()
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

	public enum AJLFGBFIPAH
	{
		Lock = -1,
		Unlock,
		Activated
	}

	public enum KPEDMFNMDCN
	{
		StraightLine,
		Polyline,
		BrokenLine,
		BezierCurve,
		QuarterCircle
	}

	public enum KIGPKFJFPAN
	{
		None,
		BreakAtStart,
		BreakAtMiddle,
		BreakAtEnd
	}

	[Serializable]
	public class Line
	{
		public uint Id;

		public int Mode;

		public int ModeParam;

		public Vector2Int Start;

		public Vector2Int End;

		[NonSerialized]
		public AJLFGBFIPAH State = AJLFGBFIPAH.Lock;

		public Vector2Int Delta => End - Start;

		public Line()
		{
		}

		public Line CFNAOEAFCEB()
		{
			return new Line
			{
				Id = Id,
				Mode = Mode,
				ModeParam = ModeParam,
				Start = Start,
				End = End
			};
		}

		public Line(uint IHCHOJFOAAJ)
		{
			Id = IHCHOJFOAAJ;
		}
	}

	[SerializeField]
	private List<Node> _nodes;

	[SerializeField]
	private List<Link> _links;

	[SerializeField]
	private List<Line> _lines;

	[NonSerialized]
	public Dictionary<uint, Node> NodeMap;

	[NonSerialized]
	public Dictionary<uint, Link> LinkMap;

	[NonSerialized]
	public Dictionary<uint, Line> LineMap;

	public NodeTree()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public Dictionary<uint, LBLPOMDEOLH> OAMKGNLNMPP()
	{
		Dictionary<uint, LBLPOMDEOLH> dictionary = new Dictionary<uint, LBLPOMDEOLH>();
		foreach (Line value in LineMap.Values)
		{
			dictionary.Add(value.Id, new LBLPOMDEOLH
			{
				GKAJGGPDEPI = value.Start,
				CIHOBLAFLGL = value.End,
				BFPDEPBEOAK = value.Mode,
				LIDDOLDHPIM = value.ModeParam,
				BFNMHCFDELN = (int)value.State
			});
		}
		return dictionary;
	}

	public bool GPLALFMHHMK()
	{
		if (NodeMap != null && LinkMap != null)
		{
			return LineMap != null;
		}
		return false;
	}

	public List<Line> ANONINKOIPG()
	{
		return _lines;
	}

	public Dictionary<uint, int> PFLGLFJMBPK()
	{
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (Line value in LineMap.Values)
		{
			dictionary.Add(value.Id, (int)value.State);
		}
		return dictionary;
	}

	public List<Link> IHPDINBCCHP()
	{
		return _links;
	}

	public NodeTree GHHMGPGKEBD()
	{
		NodeTree nodeTree = new NodeTree();
		nodeTree.NodeMap = new Dictionary<uint, Node>();
		if (_nodes != null)
		{
			foreach (Node node in _nodes)
			{
				nodeTree.NodeMap.Add(node.Id, node.CFNAOEAFCEB());
			}
		}
		nodeTree.LinkMap = new Dictionary<uint, Link>();
		if (_links != null)
		{
			foreach (Link link in _links)
			{
				nodeTree.LinkMap.Add(link.Id, link.CFNAOEAFCEB());
			}
		}
		nodeTree.LineMap = new Dictionary<uint, Line>();
		if (_lines != null)
		{
			foreach (Line line in _lines)
			{
				nodeTree.LineMap.Add(line.Id, line.CFNAOEAFCEB());
			}
		}
		return nodeTree;
	}

	public List<Node> PEJGNBLHCJE()
	{
		return _nodes;
	}

	public NodeTree(List<Node> PDDJJPFGMJO, List<Link> PGOOKAMBFIC, List<Line> CMEGDKFJNDL)
	{
		_nodes = PDDJJPFGMJO;
		_links = PGOOKAMBFIC;
		_lines = CMEGDKFJNDL;
	}
}
