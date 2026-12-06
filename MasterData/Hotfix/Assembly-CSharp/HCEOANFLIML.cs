using System;
using System.IO;
using UnityEngine;

public class HCEOANFLIML : CLNDDBCCJCE
{
	private const int DPHPEKOADME = 5;

	private MemoryStream BMOFAFDGFHL = new MemoryStream();

	private MemoryStream PINJFFIJLPK = new MemoryStream();

	private MemoryStream FMFEMKHNJHM = new MemoryStream();

	private string NOLMNBHGCAB = "";

	private void GNOPBGNFBDB(MemoryStream FEJNILNCPEL, MemoryStream BHPNAHLMIHE)
	{
		long num = FEJNILNCPEL.Length - FEJNILNCPEL.Position;
		BHPNAHLMIHE.Write(FEJNILNCPEL.GetBuffer(), (int)FEJNILNCPEL.Position, (int)num);
	}

	private int FANGDGLBGMD(MemoryStream EJAPKFKLGAL, MemoryStream MNEJEFMECEO)
	{
		EJAPKFKLGAL.SetLength(0L);
		int num = (int)MNEJEFMECEO.Position;
		BitConverter.ToUInt16(MNEJEFMECEO.GetBuffer(), num);
		num += 2;
		ushort num2 = BitConverter.ToUInt16(MNEJEFMECEO.GetBuffer(), num);
		num += 2;
		num2 += 4;
		EJAPKFKLGAL.Write(MNEJEFMECEO.GetBuffer(), (int)MNEJEFMECEO.Position, num2);
		MNEJEFMECEO.Position += num2;
		return num2;
	}

	public override void CINCEPAENNM()
	{
		BMOFAFDGFHL.Position = 0L;
		while (DOFKDDGCPOG())
		{
		}
	}

	public override void BBJFBLCJJAM(string JKNOALOCPCD)
	{
		NOLMNBHGCAB = JKNOALOCPCD;
	}

	private bool DOFKDDGCPOG()
	{
		int num = (int)BMOFAFDGFHL.Position;
		if (BMOFAFDGFHL.Length - num < 5)
		{
			return false;
		}
		byte[] buffer = BMOFAFDGFHL.GetBuffer();
		ushort gHMKAPFNMBM = BitConverter.ToUInt16(buffer, num);
		num += 2;
		bool flag = BitConverter.ToBoolean(buffer, num);
		num++;
		ushort num2 = BitConverter.ToUInt16(buffer, num);
		num += 2;
		if (num2 > BMOFAFDGFHL.Length - num)
		{
			return false;
		}
		if (flag)
		{
			int length = NOLMNBHGCAB.Length;
			for (int i = 0; i < num2; i++)
			{
				buffer[num + i] = (byte)(buffer[num + i] ^ NOLMNBHGCAB.get_Chars(i % length));
			}
		}
		IJMBBPDEHMC(gHMKAPFNMBM, num, num2);
		return true;
	}

	public override void KKOFLOEDLCF(byte[] ABMCDKBCOMK, long BCBONHGCPDP, long OGFLGDLPIKH)
	{
		PINJFFIJLPK.SetLength(0L);
		GNOPBGNFBDB(BMOFAFDGFHL, PINJFFIJLPK);
		PINJFFIJLPK.Position = 0L;
		BMOFAFDGFHL.SetLength(0L);
		GNOPBGNFBDB(PINJFFIJLPK, BMOFAFDGFHL);
		BMOFAFDGFHL.Write(ABMCDKBCOMK, (int)BCBONHGCPDP, (int)OGFLGDLPIKH);
	}

	private void IJMBBPDEHMC(ushort GHMKAPFNMBM, int JIHGANFCKMH, int NINELMGDIBI)
	{
		bool flag = false;
		BMOFAFDGFHL.Position = JIHGANFCKMH;
		int num = 0;
		do
		{
			num += FANGDGLBGMD(FMFEMKHNJHM, BMOFAFDGFHL);
			flag = BMOFAFDGFHL.Position == JIHGANFCKMH + NINELMGDIBI;
			try
			{
				EFNIECPMENI?.Invoke(GHMKAPFNMBM, FMFEMKHNJHM.GetBuffer(), 0, (int)FMFEMKHNJHM.Length, flag);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
			}
		}
		while (num < NINELMGDIBI);
	}

	public HCEOANFLIML(FCNBOHBMCDH LBMGENDDBAI)
		: base(LBMGENDDBAI)
	{
	}

	public override void OPMEMALNPAK()
	{
		BBJFBLCJJAM("");
	}
}
