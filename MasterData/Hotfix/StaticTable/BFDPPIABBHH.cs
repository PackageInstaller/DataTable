using UnityEngine;

public class BFDPPIABBHH
{
	public enum DFNHOCBCJIE
	{
		Enemy = 0,
		GunPreset = 1,
		EnemyGunPreset = 3
	}

	public int MHNEDBJJAJC;

	public int ADGAEJOCILH;

	public Vector3 MAFGBGEHLBJ;

	public int NAMCNIHPEPF;

	public bool PEMCNNOPBDF;

	public bool BLNAOMJCLNM;

	public int APKDGHLDNDM;

	public bool NJCNJDNDIDM;

	public int LBBLICNGNMG;

	public DFNHOCBCJIE EABGLHNCPPK;

	public BFDPPIABBHH(string OHOBGIGFMNL)
	{
		string[] array = OHOBGIGFMNL.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (!int.TryParse(array[0], out ADGAEJOCILH))
		{
			ADGAEJOCILH = 0;
		}
		if (!int.TryParse(array[1], out MHNEDBJJAJC))
		{
			MHNEDBJJAJC = 0;
		}
		string[] array2 = array[2].Split(FOLNGIKNDAM.DLOCGCPIOLD);
		float result = 0f;
		float.TryParse(array2[1], out result);
		MAFGBGEHLBJ = new Vector3(0f, result, 0f);
		if (array.Length >= 4 && !int.TryParse(array[3], out NAMCNIHPEPF))
		{
			NAMCNIHPEPF = 0;
		}
		if (array.Length >= 5 && !bool.TryParse(array[4], out PEMCNNOPBDF))
		{
			PEMCNNOPBDF = false;
		}
		if (array.Length >= 6 && !bool.TryParse(array[5], out BLNAOMJCLNM))
		{
			BLNAOMJCLNM = false;
		}
		if (array.Length >= 7 && !int.TryParse(array[6], out APKDGHLDNDM))
		{
			APKDGHLDNDM = 0;
		}
		if (array.Length >= 8 && !bool.TryParse(array[7], out NJCNJDNDIDM))
		{
			NJCNJDNDIDM = false;
		}
		if (array.Length >= 9 && !int.TryParse(array[8], out LBBLICNGNMG))
		{
			LBBLICNGNMG = 0;
		}
		if (array.Length >= 11 && int.TryParse(array[10], out var result2))
		{
			EABGLHNCPPK = (DFNHOCBCJIE)result2;
		}
	}
}
