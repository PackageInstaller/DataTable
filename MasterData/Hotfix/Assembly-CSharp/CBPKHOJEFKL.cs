using System;
using System.Threading.Tasks;
using LogEngine;

public class CBPKHOJEFKL : TaskCompletionSource<bool>
{
	private static int HCCGIEJJEJH;

	public int GCCCHIGPJMG;

	private LODCustomGroup MCIEOEPEHEC;

	private void IJJMHNIAMIN()
	{
		TrySetResult(result: true);
	}

	public Task<bool> GBGPMIAIPEF(int JJDBINEHHEK)
	{
		try
		{
			MCIEOEPEHEC.JNKAKEEANMB(JJDBINEHHEK, IJJMHNIAMIN);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
			TrySetResult(result: false);
		}
		return Task;
	}

	public static CBPKHOJEFKL HKLHANAMGJN(LODCustomGroup NLNIODAMACF)
	{
		return new CBPKHOJEFKL(NLNIODAMACF);
	}

	public Task<bool> ALNOGBAOCCI(int JJDBINEHHEK, bool BOGLNCMNGGG, bool EEDDFJCHJJD = false)
	{
		try
		{
			MCIEOEPEHEC.FMIGCLBEFLP(JJDBINEHHEK, BOGLNCMNGGG, EEDDFJCHJJD, IJJMHNIAMIN);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
			TrySetResult(result: false);
		}
		return Task;
	}

	public CBPKHOJEFKL(LODCustomGroup NLNIODAMACF)
	{
		MCIEOEPEHEC = NLNIODAMACF;
		GCCCHIGPJMG = HCCGIEJJEJH++;
	}
}
