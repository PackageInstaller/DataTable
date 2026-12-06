using UnityEngine;

public static class DJCMMDBIDEN
{
	public static void GCNEPFILMIJ(ref Vector2Int PGBFJPBLACJ, ref Vector2Int IGJGHHLJMPM, Vector2Int IDPHFEKPLLP, Vector2Int JHICKMPMHPH)
	{
		PGBFJPBLACJ.x = ((IDPHFEKPLLP.x <= JHICKMPMHPH.x) ? IDPHFEKPLLP.x : JHICKMPMHPH.x);
		PGBFJPBLACJ.y = ((IDPHFEKPLLP.y <= JHICKMPMHPH.y) ? IDPHFEKPLLP.y : JHICKMPMHPH.y);
		IGJGHHLJMPM.x = ((IDPHFEKPLLP.x > JHICKMPMHPH.x) ? IDPHFEKPLLP.x : JHICKMPMHPH.x);
		IGJGHHLJMPM.y = ((IDPHFEKPLLP.y > JHICKMPMHPH.y) ? IDPHFEKPLLP.y : JHICKMPMHPH.y);
	}

	public static Vector2Int[][] IOGPPMLPBDE(Vector2Int IDPHFEKPLLP, Vector2Int JHICKMPMHPH)
	{
		Vector2Int PGBFJPBLACJ = default;
		Vector2Int IGJGHHLJMPM = default;
		GCNEPFILMIJ(ref PGBFJPBLACJ, ref IGJGHHLJMPM, IDPHFEKPLLP, JHICKMPMHPH);
		Vector2Int vector2Int = IGJGHHLJMPM - PGBFJPBLACJ + Vector2Int.one;
		Vector2Int[][] array = new Vector2Int[vector2Int.y][];
		for (int i = PGBFJPBLACJ.y; i <= IGJGHHLJMPM.y; i++)
		{
			array[i - PGBFJPBLACJ.y] = new Vector2Int[vector2Int.x];
			for (int j = PGBFJPBLACJ.x; j <= IGJGHHLJMPM.x; j++)
			{
				array[i - PGBFJPBLACJ.y][j - PGBFJPBLACJ.x] = new Vector2Int(j, i);
			}
		}
		return array;
	}
}
