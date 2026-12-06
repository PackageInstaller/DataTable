using System;
using LogEngine;

public abstract class FNDFAPEOOIJ<T> where T : GLLFEBCKJBA
{
	private NNADPDJJFJG[] CIEKLIDKFFI = new NNADPDJJFJG[24];

	protected readonly T DNCPDCJEAIG;

	public void DJGIEFHKCNL<TCom, TArg0>(Action<TCom, TArg0> EKKHGACDHMG, TArg0 EEFOLGDBFGN)
	{
		NNADPDJJFJG[] array = JGLNHBEEONP();
		if (array == null)
		{
			return;
		}
		NNADPDJJFJG[] array2 = array;
		foreach (NNADPDJJFJG nNADPDJJFJG in array2)
		{
			try
			{
				if (nNADPDJJFJG != null && nNADPDJJFJG is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public T OMMOHBNMEHL<T>() where T : NNADPDJJFJG, new()
	{
		if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out NPJJKLPCBLH DADOPOJBBPO))
		{
			return null;
		}
		int num = Convert.ToInt32(DADOPOJBBPO);
		T val = NNADPDJJFJG.CPHAJOBJLKL<T>(DNCPDCJEAIG);
		val.MOLMKCBPIAH = DADOPOJBBPO.ToString();
		val.MDHIIBJABHP = num;
		CIEKLIDKFFI[num] = val;
		CIEKLIDKFFI.Initialize();
		return val;
	}

	private NNADPDJJFJG[] JGLNHBEEONP()
	{
		return CIEKLIDKFFI;
	}

	public T DABMFHCKJLB<T>(NPJJKLPCBLH DKAEPOJLGIC) where T : NNADPDJJFJG
	{
		return CIEKLIDKFFI[(int)DKAEPOJLGIC] as T;
	}

	public FNDFAPEOOIJ(T DNCPDCJEAIG)
	{
		this.DNCPDCJEAIG = DNCPDCJEAIG;
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2, TArg3>(Action<TCom, TArg0, TArg1, TArg2, TArg3> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK, TArg3 KBPOAHCNKOE)
	{
		NNADPDJJFJG[] array = JGLNHBEEONP();
		if (array == null)
		{
			return;
		}
		NNADPDJJFJG[] array2 = array;
		foreach (NNADPDJJFJG nNADPDJJFJG in array2)
		{
			try
			{
				if (nNADPDJJFJG != null && nNADPDJJFJG is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK, KBPOAHCNKOE);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public void DJGIEFHKCNL<TCom>(Action<TCom> EKKHGACDHMG)
	{
		NNADPDJJFJG[] array = JGLNHBEEONP();
		if (array == null)
		{
			return;
		}
		NNADPDJJFJG[] array2 = array;
		foreach (NNADPDJJFJG nNADPDJJFJG in array2)
		{
			try
			{
				if (nNADPDJJFJG != null && nNADPDJJFJG is TCom obj)
				{
					EKKHGACDHMG(obj);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2>(Action<TCom, TArg0, TArg1, TArg2> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK)
	{
		NNADPDJJFJG[] array = JGLNHBEEONP();
		if (array == null)
		{
			return;
		}
		NNADPDJJFJG[] array2 = array;
		foreach (NNADPDJJFJG nNADPDJJFJG in array2)
		{
			try
			{
				if (nNADPDJJFJG != null && nNADPDJJFJG is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1>(Action<TCom, TArg0, TArg1> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH)
	{
		NNADPDJJFJG[] array = JGLNHBEEONP();
		if (array == null)
		{
			return;
		}
		NNADPDJJFJG[] array2 = array;
		foreach (NNADPDJJFJG nNADPDJJFJG in array2)
		{
			try
			{
				if (nNADPDJJFJG != null && nNADPDJJFJG is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}
}
