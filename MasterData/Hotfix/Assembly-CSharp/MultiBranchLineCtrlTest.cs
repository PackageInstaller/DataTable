using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MultiBranchLineCtrl))]
public class MultiBranchLineCtrlTest : MonoBehaviour
{
	public List<Vector2Int> Blocks = new List<Vector2Int>();

	private MultiBranchLineCtrl OJEOBOKJGLG;

	private void Awake()
	{
		OJEOBOKJGLG = GetComponent<MultiBranchLineCtrl>();
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.black;
		for (int i = 0; i < OJEOBOKJGLG.ColCount; i++)
		{
			for (int j = 0; j < OJEOBOKJGLG.RowCount; j++)
			{
				Gizmos.DrawWireCube(OEOECJDKKGM.JBMGCHNFEPO(new Vector3(i + OJEOBOKJGLG.MinGridX, 0f, j + OJEOBOKJGLG.MinGridY)), Vector3.one * 1.8f);
			}
		}
		foreach (Vector2Int validBlock in OJEOBOKJGLG.ValidBlocks)
		{
			Gizmos.DrawCube(OEOECJDKKGM.JBMGCHNFEPO(new Vector3(validBlock.x, 0f, validBlock.y)), Vector3.one * 1.8f);
		}
		Gizmos.color = Color.green;
		Gizmos.DrawCube(OEOECJDKKGM.JBMGCHNFEPO(new Vector3(OJEOBOKJGLG.Start.x, 0f, OJEOBOKJGLG.Start.y)), Vector3.one * 1.8f);
		if (OJEOBOKJGLG.Paths != null)
		{
			for (int k = 0; k < OJEOBOKJGLG.Paths.Count; k++)
			{
				Gizmos.color = DebugCenter.JNAOEIEMMII(k);
				Vector2Int[] array = OJEOBOKJGLG.Paths.get_Item(k);
				for (int l = 0; l < array.Length; l++)
				{
					Vector2Int vector2Int = array[l];
					Gizmos.DrawCube(OEOECJDKKGM.JBMGCHNFEPO(new Vector3(vector2Int.x, 0f, vector2Int.y)), Vector3.one * 0.5f * 1.8f);
				}
			}
		}
		for (int m = 0; m < OJEOBOKJGLG.Targets.Count; m++)
		{
			Gizmos.color = DebugCenter.JNAOEIEMMII(OJEOBOKJGLG.Targets.Count + m);
			Gizmos.DrawCube(OEOECJDKKGM.JBMGCHNFEPO(new Vector3(OJEOBOKJGLG.Targets.get_Item(m).x, 0f, OJEOBOKJGLG.Targets.get_Item(m).y)), Vector3.one * 1.8f);
		}
	}

	private void KOPEFMIMJMK()
	{
		OJEOBOKJGLG.CAIEGLDPDDP();
		OJEOBOKJGLG.ValidBlocks.Clear();
		foreach (Vector2Int block in Blocks)
		{
			if (block.x >= OJEOBOKJGLG.MinGridX && block.x <= OJEOBOKJGLG.MaxGridX && block.y >= OJEOBOKJGLG.MinGridY && block.y <= OJEOBOKJGLG.MaxGridY)
			{
				OJEOBOKJGLG.ValidBlocks.Add(block);
			}
		}
		OJEOBOKJGLG.MIELPGNNDKD();
	}
}
