using System.Collections.Generic;
using UnityEngine;

public class CGEOJCHEAJN : KOJKOIAONJN
{
	private Dictionary<uint, NodeTree.Link> PEHHBBELALE;

	private int BFJEIIMLFMD;

	private Dictionary<uint, NodeTree.Line> CBBNLHJFNAO;

	private JHMIBOOBGDB AMHCJGBCEPH;

	private NodeTree.KPEDMFNMDCN EAFKGAOFANB;

	private NodeTree.KIGPKFJFPAN MKGJIAKIJOH;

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
						vector2Int3 = ((IPDINFOEGIO.JEFMBIPGOFA.Count != 1) ? Vector2Int.zero : (HDJGHIGNODI.End - vector2Int2));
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
				array = ((!(vector2Int3 == Vector2Int.zero)) ? new Vector2Int[3] { HDJGHIGNODI.Start, vector2Int3, HDJGHIGNODI.End } : new Vector2Int[2] { HDJGHIGNODI.Start, HDJGHIGNODI.End });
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
							if (LEAEBNNIHJC.JHALEJIMINO.Count == 1)
							{
								line.ModeParam = 100;
							}
							else
							{
								line.Mode = 0;
							}
						}
						else if (LEAEBNNIHJC.HEJPILMKMAL == 0)
						{
							if (IPDINFOEGIO.JEFMBIPGOFA.Count == 1)
							{
								line.ModeParam = 0;
							}
							else
							{
								line.Mode = 0;
							}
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

	public CGEOJCHEAJN(int KMGEINBDNEC, NodeTree.KPEDMFNMDCN PNKHFNLMNOD = NodeTree.KPEDMFNMDCN.StraightLine, NodeTree.KIGPKFJFPAN NDCMAECGKFM = NodeTree.KIGPKFJFPAN.None)
	{
		BFJEIIMLFMD = KMGEINBDNEC;
		EAFKGAOFANB = PNKHFNLMNOD;
		MKGJIAKIJOH = NDCMAECGKFM;
	}
}
