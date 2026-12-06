using System;
using System.Collections.Generic;
using System.Threading;

namespace XLua;

public class DelegateBridge(int reference, APNHOPGJGHN luaenv) : ANJMFHIAKAJ(reference, luaenv)
{
	internal static DelegateBridge[] DelegateBridgeList = new DelegateBridge[0];

	public static bool Gen_Flag = false;

	private int _oldTop;

	private Stack<int> _stack = new Stack<int>();

	public void PCall(IntPtr L, int nArgs, int nResults, int errFunc)
	{
		if (HPOICJENMAH.EEBHKGOBCGB(L, nArgs, nResults, errFunc) != 0)
		{
			KHMOHFCNBGB.KMJBIHBMPOD(errFunc - 1);
		}
	}

	public void InvokeSessionStart()
	{
		Monitor.Enter(KHMOHFCNBGB.PNPPKOFIMHE);
		IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
		_stack.Push(_oldTop);
		_oldTop = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
		HPOICJENMAH.CENJEGCFMPN(kAMIBMCMPJA, KHMOHFCNBGB.FFAIJAMPGEE);
		HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
	}

	public void Invoke(int nRet)
	{
		if (HPOICJENMAH.EEBHKGOBCGB(KHMOHFCNBGB.KAMIBMCMPJA, HPOICJENMAH.GCMKMKHKMMI(KHMOHFCNBGB.KAMIBMCMPJA) - _oldTop - 2, nRet, _oldTop + 1) != 0)
		{
			int oldTop = _oldTop;
			_oldTop = _stack.Pop();
			Monitor.Exit(KHMOHFCNBGB.PNPPKOFIMHE);
			KHMOHFCNBGB.KMJBIHBMPOD(oldTop);
		}
	}

	public void InvokeSessionEnd()
	{
		HPOICJENMAH.OEIKCAOKJNI(KHMOHFCNBGB.KAMIBMCMPJA, _oldTop);
		_oldTop = _stack.Pop();
		Monitor.Exit(KHMOHFCNBGB.PNPPKOFIMHE);
	}

	public TResult InvokeSessionEndWithResult<TResult>()
	{
		if (HPOICJENMAH.GCMKMKHKMMI(KHMOHFCNBGB.KAMIBMCMPJA) < _oldTop + 2)
		{
			InvokeSessionEnd();
			throw new InvalidOperationException("no result!");
		}
		try
		{
			KHMOHFCNBGB.AMAAGLKOCEL.GMBACJEEACH(KHMOHFCNBGB.KAMIBMCMPJA, _oldTop + 2, out TResult NECKPKCEBJM);
			return NECKPKCEBJM;
		}
		finally
		{
			InvokeSessionEnd();
		}
	}

	public void InParam<T>(T p)
	{
		try
		{
			KHMOHFCNBGB.AMAAGLKOCEL.EEMEINBBFMI(KHMOHFCNBGB.KAMIBMCMPJA, p);
		}
		catch (Exception ex)
		{
			InvokeSessionEnd();
			throw ex;
		}
	}

	public void InParams<T>(T[] ps)
	{
		try
		{
			for (int i = 0; i < ps.Length; i++)
			{
				KHMOHFCNBGB.AMAAGLKOCEL.EEMEINBBFMI(KHMOHFCNBGB.KAMIBMCMPJA, ps[i]);
			}
		}
		catch (Exception ex)
		{
			InvokeSessionEnd();
			throw ex;
		}
	}

	public void OutParam<TResult>(int pos, out TResult ret)
	{
		if (HPOICJENMAH.GCMKMKHKMMI(KHMOHFCNBGB.KAMIBMCMPJA) < _oldTop + 2 + pos)
		{
			InvokeSessionEnd();
			throw new InvalidOperationException("no result in " + pos);
		}
		try
		{
			KHMOHFCNBGB.AMAAGLKOCEL.GMBACJEEACH(KHMOHFCNBGB.KAMIBMCMPJA, _oldTop + 2 + pos, out ret);
		}
		catch (Exception ex)
		{
			InvokeSessionEnd();
			throw ex;
		}
	}

	public void Action()
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			int fCLDIMCAJDH = HPOICJENMAH.CENJEGCFMPN(kAMIBMCMPJA, KHMOHFCNBGB.FFAIJAMPGEE);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			if (HPOICJENMAH.EEBHKGOBCGB(kAMIBMCMPJA, 0, 0, fCLDIMCAJDH) != 0)
			{
				KHMOHFCNBGB.KMJBIHBMPOD(num);
			}
			HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
		}
	}

	public void Action<T1>(T1 p1)
	{
		//Discarded unreachable code: IL_000e, IL_0045, IL_0048, IL_0062, IL_0076, IL_0078, IL_007a
		//IL_0081: Invalid comparison between Unknown and F8
		//IL_0065: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0045*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	public void Action<T1, T2>(T1 p1, T2 p2)
	{
		//Discarded unreachable code: IL_000e, IL_004d, IL_004f, IL_005b, IL_0062, IL_006a, IL_006d, IL_0076, IL_007f
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0069: Expected F8, but got I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004d*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public void Action<T1, T2, T3>(T1 p1, T2 p2, T3 p3)
	{
		//Discarded unreachable code: IL_000e, IL_003c, IL_004b, IL_004e, IL_0054, IL_005b, IL_0063, IL_006a, IL_0071, IL_0074, IL_0076, IL_0082, IL_0083, IL_008a
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected I8, but got VT
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_0091: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004b*/;
		}
		if (checked((ulong)/*Error near IL_0003: Stack underflow*/) != 6)
		{
			/*Error: Could not find block for branch target IL_003c*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/* /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public unsafe void Action<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4)
	{
		//Discarded unreachable code: IL_000e, IL_0012, IL_0015, IL_001c, IL_0028, IL_002e, IL_0033, IL_0042, IL_0043, IL_0045, IL_004c, IL_004e, IL_0051, IL_0053, IL_0056, IL_005f, IL_006a, IL_0077, IL_0079, IL_007f, IL_0085, IL_0089, IL_0095
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0009: Invalid comparison between Unknown and F4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I8
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0051*/;
		}
		if ((ulong)checked((long)/*Error near IL_0003: Stack underflow*/) > 3uL)
		{
			/*Error: Could not find block for branch target IL_0043*/;
		}
		*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
		if ((float)/*Error near IL_000b: Stack underflow*/ <= ((float[])/*Error near IL_0009: Stack underflow*/)[(double)/*Error near IL_0008: Stack underflow*/])
		{
			/*Error: Could not find block for branch target IL_0042*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ == /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_002e*/;
		}
		/*Error: Could not find block for branch target IL_0012*/;
	}

	public TResult Func<TResult>()
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			int fCLDIMCAJDH = HPOICJENMAH.CENJEGCFMPN(kAMIBMCMPJA, KHMOHFCNBGB.FFAIJAMPGEE);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			if (HPOICJENMAH.EEBHKGOBCGB(kAMIBMCMPJA, 0, 1, fCLDIMCAJDH) != 0)
			{
				KHMOHFCNBGB.KMJBIHBMPOD(num);
			}
			TResult NECKPKCEBJM;
			try
			{
				aMAAGLKOCEL.GMBACJEEACH(kAMIBMCMPJA, -1, out NECKPKCEBJM);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
			}
			return NECKPKCEBJM;
		}
	}

	public TResult Func<T1, TResult>(T1 p1)
	{
		//Discarded unreachable code: IL_000e, IL_004f, IL_0051, IL_005d, IL_0069, IL_006c, IL_0077, IL_0078, IL_007c
		//IL_0083: Expected native int or pointer, but got Obj
		//IL_0099: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I8
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084->IL0084: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004f*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	public TResult Func<T1, T2, TResult>(T1 p1, T2 p2)
	{
		//Discarded unreachable code: IL_000e, IL_004e, IL_0050, IL_007f, IL_0080
		//IL_008b: Expected native int or pointer, but got Obj
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_008c->IL008c: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_004e*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	public TResult Func<T1, T2, T3, TResult>(T1 p1, T2 p2, T3 p3)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			int fCLDIMCAJDH = HPOICJENMAH.CENJEGCFMPN(kAMIBMCMPJA, KHMOHFCNBGB.FFAIJAMPGEE);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, p1);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, p2);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, p3);
			if (HPOICJENMAH.EEBHKGOBCGB(kAMIBMCMPJA, 3, 1, fCLDIMCAJDH) != 0)
			{
				KHMOHFCNBGB.KMJBIHBMPOD(num);
			}
			TResult NECKPKCEBJM;
			try
			{
				aMAAGLKOCEL.GMBACJEEACH(kAMIBMCMPJA, -1, out NECKPKCEBJM);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
			}
			return NECKPKCEBJM;
		}
	}

	public TResult Func<T1, T2, T3, T4, TResult>(T1 p1, T2 p2, T3 p3, T4 p4)
	{
		lock (KHMOHFCNBGB.PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KHMOHFCNBGB.KAMIBMCMPJA;
			BOBHLFMFMNG aMAAGLKOCEL = KHMOHFCNBGB.AMAAGLKOCEL;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			int fCLDIMCAJDH = HPOICJENMAH.CENJEGCFMPN(kAMIBMCMPJA, KHMOHFCNBGB.FFAIJAMPGEE);
			HPOICJENMAH.JKBLHGGOOME(kAMIBMCMPJA, IOKCFEMFCDN);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, p1);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, p2);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, p3);
			aMAAGLKOCEL.EEMEINBBFMI(kAMIBMCMPJA, p4);
			if (HPOICJENMAH.EEBHKGOBCGB(kAMIBMCMPJA, 4, 1, fCLDIMCAJDH) != 0)
			{
				KHMOHFCNBGB.KMJBIHBMPOD(num);
			}
			TResult NECKPKCEBJM;
			try
			{
				aMAAGLKOCEL.GMBACJEEACH(kAMIBMCMPJA, -1, out NECKPKCEBJM);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
			}
			return NECKPKCEBJM;
		}
	}
}
