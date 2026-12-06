using System.Collections.Generic;
using UnityEngine;

public class KPLCJLNGNHA : KOJKOIAONJN
{
	private Dictionary<uint, NodeTree.Link> PEHHBBELALE;

	private int BFJEIIMLFMD;

	private Dictionary<uint, NodeTree.Line> CBBNLHJFNAO;

	private JHMIBOOBGDB AMHCJGBCEPH;

	private NodeTree.KPEDMFNMDCN EAFKGAOFANB;

	private NodeTree.KIGPKFJFPAN MKGJIAKIJOH;

	private void BILGCFDEGCH(NodeTree.Line ODKPJDPIGOE, ref List<uint> JPFCMHEDDEJ)
	{
		Vector2Int delta = ODKPJDPIGOE.Delta;
		Vector2Int vector2Int = delta.NLNIOFKGBOH();
		foreach (NodeTree.Line value in CBBNLHJFNAO.Values)
		{
			if (value.Start == ODKPJDPIGOE.Start)
			{
				Vector2Int delta2 = value.Delta;
				if (!(delta2.NLNIOFKGBOH() == vector2Int))
				{
					continue;
				}
				if (delta.sqrMagnitude > delta2.sqrMagnitude)
				{
					JPFCMHEDDEJ.Add(value.Id);
					ODKPJDPIGOE.Start = value.End;
					BILGCFDEGCH(ODKPJDPIGOE, ref JPFCMHEDDEJ);
					continue;
				}
				JPFCMHEDDEJ.Add(ODKPJDPIGOE.Id);
				value.Start = ODKPJDPIGOE.End;
				JPFCMHEDDEJ.Add(value.Id);
				foreach (NodeTree.Link value2 in PEHHBBELALE.Values)
				{
					if (value2.Lines.Contains(value.Id))
					{
						int index = value2.Lines.IndexOf(value.Id);
						value2.Lines.Insert(index, ODKPJDPIGOE.Id);
					}
				}
			}
			else
			{
				if (!(value.End == ODKPJDPIGOE.End))
				{
					continue;
				}
				Vector2Int iMBDBDFDNLH = -value.Delta;
				if (!(iMBDBDFDNLH.NLNIOFKGBOH() == -vector2Int))
				{
					continue;
				}
				if (delta.sqrMagnitude > iMBDBDFDNLH.sqrMagnitude)
				{
					ODKPJDPIGOE.End = value.Start;
					BILGCFDEGCH(ODKPJDPIGOE, ref JPFCMHEDDEJ);
					JPFCMHEDDEJ.Add(value.Id);
					continue;
				}
				JPFCMHEDDEJ.Add(ODKPJDPIGOE.Id);
				value.End = ODKPJDPIGOE.Start;
				foreach (NodeTree.Link value3 in PEHHBBELALE.Values)
				{
					if (value3.Lines.Contains(value.Id))
					{
						int num = value3.Lines.IndexOf(value.Id);
						value3.Lines.Insert(num + 1, ODKPJDPIGOE.Id);
					}
				}
			}
		}
		JPFCMHEDDEJ.Add(ODKPJDPIGOE.Id);
	}

	private uint HPPLFBADGKA(Vector2Int CONEILLICCH, Vector2Int JCECOLIPJCB)
	{
		foreach (KeyValuePair<uint, NodeTree.Line> item in CBBNLHJFNAO)
		{
			if (item.Value.Start == CONEILLICCH && item.Value.End == JCECOLIPJCB)
			{
				return item.Key;
			}
		}
		return 0u;
	}

	public void HPHJGKDFMCP(ref NodeTree.Link HDJGHIGNODI, EIFCIMALHCP.LCABHBJBDFM IPDINFOEGIO, EIFCIMALHCP.LCABHBJBDFM LEAEBNNIHJC)
	{
		HDJGHIGNODI.Start = IPDINFOEGIO.BMPKMJAHGJB;
		HDJGHIGNODI.End = LEAEBNNIHJC.BMPKMJAHGJB;
		HDJGHIGNODI.Lines = new List<uint>();
		NodeTree.KPEDMFNMDCN eAFKGAOFANB = EAFKGAOFANB;
		Vector2Int[] array;
		if (eAFKGAOFANB == NodeTree.KPEDMFNMDCN.QuarterCircle)
		{
			if (HDJGHIGNODI.Start.x == HDJGHIGNODI.End.x || HDJGHIGNODI.Start.y == HDJGHIGNODI.End.y)
			{
				array = new Vector2Int[2] { HDJGHIGNODI.Start, HDJGHIGNODI.End };
			}
			else
			{
				Vector2Int vector2Int = HDJGHIGNODI.End - HDJGHIGNODI.Start;
				int num = Mathf.Min(Mathf.Abs(vector2Int.x), Mathf.Abs(vector2Int.y));
				Vector2Int vector2Int2 = new Vector2Int((int)(Mathf.Sign(vector2Int.x) * (float)num), (int)(Mathf.Sign(vector2Int.y) * (float)num));
				Vector2Int vector2Int3;
				if (Mathf.Abs(vector2Int.x) > Mathf.Abs(vector2Int.y))
				{
					if (IPDINFOEGIO.HEJPILMKMAL != 0)
					{
						vector2Int3 = ((IPDINFOEGIO.JEFMBIPGOFA.Count != 1) ? (HDJGHIGNODI.Start + vector2Int2) : (HDJGHIGNODI.End - vector2Int2));
					}
					else
					{
						vector2Int3 = HDJGHIGNODI.Start + vector2Int2;
					}
				}
				else
				{
					vector2Int3 = ((LEAEBNNIHJC.HEJPILMKMAL != 0) ? (HDJGHIGNODI.End - vector2Int2) : (HDJGHIGNODI.Start + vector2Int2));
				}
				array = new Vector2Int[3] { HDJGHIGNODI.Start, vector2Int3, HDJGHIGNODI.End };
			}
		}
		else
		{
			array = new Vector2Int[2] { HDJGHIGNODI.Start, HDJGHIGNODI.End };
		}
		for (int i = 0; i < array.Length - 1; i++)
		{
			uint num2 = HPPLFBADGKA(array[i], array[i + 1]);
			if (num2 == 0)
			{
				NodeTree.Line line = new NodeTree.Line(AMHCJGBCEPH.GMBACJEEACH());
				line.Start = array[i];
				line.End = array[i + 1];
				if (line.Start.x == line.End.x || line.Start.y == line.End.y)
				{
					line.Mode = 0;
				}
				else
				{
					line.Mode = (int)EAFKGAOFANB;
					eAFKGAOFANB = EAFKGAOFANB;
					if (eAFKGAOFANB == NodeTree.KPEDMFNMDCN.QuarterCircle)
					{
						if (IPDINFOEGIO.HEJPILMKMAL == 0)
						{
							line.ModeParam = 100;
						}
						else if (LEAEBNNIHJC.HEJPILMKMAL == 0)
						{
							line.ModeParam = 0;
						}
					}
				}
				CBBNLHJFNAO.Add(line.Id, line);
				HDJGHIGNODI.Lines.Add(line.Id);
			}
			else
			{
				HDJGHIGNODI.Lines.Add(num2);
			}
		}
	}

	public void PKBKGFGNFBL(Dictionary<uint, NodeTree.Link> PGOOKAMBFIC, Dictionary<uint, NodeTree.Line> CMEGDKFJNDL)
	{
		PEHHBBELALE = PGOOKAMBFIC;
		CBBNLHJFNAO = CMEGDKFJNDL;
	}

	public KPLCJLNGNHA(int KMGEINBDNEC, NodeTree.KPEDMFNMDCN PNKHFNLMNOD = NodeTree.KPEDMFNMDCN.StraightLine, NodeTree.KIGPKFJFPAN NDCMAECGKFM = NodeTree.KIGPKFJFPAN.None)
	{
		BFJEIIMLFMD = KMGEINBDNEC;
		EAFKGAOFANB = PNKHFNLMNOD;
		MKGJIAKIJOH = NDCMAECGKFM;
	}
}
