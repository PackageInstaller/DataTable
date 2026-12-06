using System.Collections.Generic;
using UnityEngine;

public class LinkMeshImage : LineMeshImage
{
	public NONDLHFLANC direction;

	private Dictionary<uint, uint[]> MNENHKADADL = new Dictionary<uint, uint[]>();

	private JHMIBOOBGDB CDNIHCKJHKI;

	public void KDCCDABPFLG(Dictionary<uint, ICKENDLHGEC> HMJADNLGENF)
	{
		MNENHKADADL.Clear();
		Dictionary<uint, LBLPOMDEOLH> ONLDONDECLP = new Dictionary<uint, LBLPOMDEOLH>();
		foreach (KeyValuePair<uint, ICKENDLHGEC> item in HMJADNLGENF)
		{
			uint[] value = null;
			switch (item.Value.BFPDEPBEOAK)
			{
			case DEAIDAGOAFL.Broken:
			{
				Vector2Int vector2Int = (item.Value.CIHOBLAFLGL - item.Value.GKAJGGPDEPI) / 2;
				if (direction == NONDLHFLANC.Vertical && vector2Int.x != 0)
				{
					vector2Int *= Vector2Int.down;
					Vector2Int[] pLBJLNMMDCI = new Vector2Int[4]
					{
						item.Value.GKAJGGPDEPI,
						item.Value.GKAJGGPDEPI + vector2Int,
						item.Value.CIHOBLAFLGL - vector2Int,
						item.Value.CIHOBLAFLGL
					};
					value = CKEBJALCCLC(pLBJLNMMDCI, item.Value.BFNMHCFDELN, ref ONLDONDECLP);
				}
				else if (direction == NONDLHFLANC.Horizontal && vector2Int.y != 0)
				{
					vector2Int *= Vector2Int.right;
					Vector2Int[] pLBJLNMMDCI2 = new Vector2Int[4]
					{
						item.Value.GKAJGGPDEPI,
						item.Value.GKAJGGPDEPI + vector2Int,
						item.Value.CIHOBLAFLGL - vector2Int,
						item.Value.CIHOBLAFLGL
					};
					value = CKEBJALCCLC(pLBJLNMMDCI2, item.Value.BFNMHCFDELN, ref ONLDONDECLP);
				}
				else
				{
					value = CKEBJALCCLC(item.Value.GKAJGGPDEPI, item.Value.CIHOBLAFLGL, item.Value.BFNMHCFDELN, ref ONLDONDECLP);
				}
				break;
			}
			default:
				value = CKEBJALCCLC(item.Value.GKAJGGPDEPI, item.Value.CIHOBLAFLGL, item.Value.BFNMHCFDELN, ref ONLDONDECLP);
				break;
			case DEAIDAGOAFL.Curve:
				break;
			}
			MNENHKADADL.Add(item.Key, value);
		}
		NJOOMHGLGBB(ONLDONDECLP, Vector2.right);
	}

	private uint[] CKEBJALCCLC(Vector2Int CONEILLICCH, Vector2Int JCECOLIPJCB, int DCNCKLOKFJM, ref Dictionary<uint, LBLPOMDEOLH> ONLDONDECLP)
	{
		uint num = CDNIHCKJHKI.GMBACJEEACH();
		LBLPOMDEOLH value = new LBLPOMDEOLH
		{
			GKAJGGPDEPI = CONEILLICCH,
			CIHOBLAFLGL = JCECOLIPJCB,
			BFNMHCFDELN = DCNCKLOKFJM
		};
		ONLDONDECLP.Add(num, value);
		return new uint[1] { num };
	}

	private uint[] CKEBJALCCLC(Vector2Int[] PLBJLNMMDCI, int DCNCKLOKFJM, ref Dictionary<uint, LBLPOMDEOLH> ONLDONDECLP)
	{
		int num = PLBJLNMMDCI.Length - 2;
		uint[] array = new uint[num];
		for (int i = 0; i < num; i++)
		{
			uint num2 = CDNIHCKJHKI.GMBACJEEACH();
			LBLPOMDEOLH value = new LBLPOMDEOLH
			{
				GKAJGGPDEPI = PLBJLNMMDCI[i],
				CIHOBLAFLGL = PLBJLNMMDCI[i + 1],
				BFNMHCFDELN = DCNCKLOKFJM
			};
			ONLDONDECLP.Add(num2, value);
			array[i] = num2;
		}
		return array;
	}

	private void LCOPNPDGJLL(uint NIINKHFKAPM, int DCNCKLOKFJM)
	{
		if (MNENHKADADL.TryGetValue(NIINKHFKAPM, out var value) && value != null)
		{
			for (int i = 0; i < value.Length; i++)
			{
				OKMOELLOJLH(value[i], DCNCKLOKFJM);
			}
		}
	}

	public void KGCOMDOOBHL(Dictionary<uint, int> JKGPJKAIPIN)
	{
		foreach (KeyValuePair<uint, int> item in JKGPJKAIPIN)
		{
			LCOPNPDGJLL(item.Key, item.Value);
		}
		UpdateGeometry();
	}

	public void BLBINDBGDEF(uint NIINKHFKAPM, int DCNCKLOKFJM)
	{
		LCOPNPDGJLL(NIINKHFKAPM, DCNCKLOKFJM);
		UpdateGeometry();
	}
}
