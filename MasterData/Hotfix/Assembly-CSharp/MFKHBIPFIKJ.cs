using System;

public struct MFKHBIPFIKJ(uint IMMJDDPMPDO, uint MHNEDBJJAJC, uint BELEJMIPJMO, ulong LPOHIHMLBPO) : IEquatable<MFKHBIPFIKJ>
{
	public uint EEIHHPDOLBF = IMMJDDPMPDO;

	public uint JMMBCAFFMFE = MHNEDBJJAJC;

	public uint DECAHODEMEC = BELEJMIPJMO;

	public ulong FELIKKDCHBJ = LPOHIHMLBPO;

	public bool Equals(MFKHBIPFIKJ FAGMGGJEEDO)
	{
		if (EEIHHPDOLBF == FAGMGGJEEDO.EEIHHPDOLBF && JMMBCAFFMFE == FAGMGGJEEDO.JMMBCAFFMFE && DECAHODEMEC == FAGMGGJEEDO.DECAHODEMEC)
		{
			return FELIKKDCHBJ == FAGMGGJEEDO.FELIKKDCHBJ;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is MFKHBIPFIKJ fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)(((((EEIHHPDOLBF * 397) ^ JMMBCAFFMFE) * 397) ^ DECAHODEMEC) * 397) ^ FELIKKDCHBJ.GetHashCode();
	}

	public override string ToString()
	{
		return "EnemyId" + JMMBCAFFMFE + " / 配置" + EEIHHPDOLBF + " / 实例" + DECAHODEMEC + " / 会话" + FELIKKDCHBJ;
	}
}
