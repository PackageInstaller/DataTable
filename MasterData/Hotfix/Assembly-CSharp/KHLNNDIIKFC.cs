using System;
using System.Collections.Generic;
using LogEngine;

public class KHLNNDIIKFC
{
	private class MJNEILCACAL
	{
		public PDDDDAPJKJM LADNIKGINBO;

		public EBALAKAHFCL PLDLILPMBCD;

		public Func<EBALAKAHFCL, bool> ALODDBLOHII;

		public MJNEILCACAL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private readonly List<MJNEILCACAL> PDKJKLLPPFN = new List<MJNEILCACAL>();

	public void JGMHBDFODND(PDDDDAPJKJM LADNIKGINBO, EBALAKAHFCL MJIJBLMLDOH, Func<EBALAKAHFCL, bool> MODJLNFBHEH = null)
	{
		for (int i = 0; i < PDKJKLLPPFN.Count; i++)
		{
			if (PDKJKLLPPFN.get_Item(i).LADNIKGINBO == LADNIKGINBO)
			{
				LoggerHelper.Info($"[LobbyInput] AddLock type={LADNIKGINBO} 重复添加，后者覆盖前者");
				PDKJKLLPPFN.get_Item(i).PLDLILPMBCD = MJIJBLMLDOH;
				PDKJKLLPPFN.get_Item(i).ALODDBLOHII = MODJLNFBHEH;
				return;
			}
		}
		PDKJKLLPPFN.Add(new MJNEILCACAL
		{
			LADNIKGINBO = LADNIKGINBO,
			PLDLILPMBCD = MJIJBLMLDOH,
			ALODDBLOHII = MODJLNFBHEH
		});
		LoggerHelper.Info($"[LobbyInput] AddLock type={LADNIKGINBO} new entry");
	}

	public void AHCPHMNBJIM(PDDDDAPJKJM LADNIKGINBO)
	{
		for (int num = PDKJKLLPPFN.Count - 1; num >= 0; num--)
		{
			if (PDKJKLLPPFN.get_Item(num).LADNIKGINBO == LADNIKGINBO)
			{
				PDKJKLLPPFN.RemoveAt(num);
				LoggerHelper.Info($"[LobbyInput] RemoveLock type={LADNIKGINBO} success=true");
				return;
			}
		}
		LoggerHelper.Info($"[LobbyInput] RemoveLock type={LADNIKGINBO} success=false");
	}

	public bool FENLMHJFDPP(EBALAKAHFCL EHJPJCCCGOF)
	{
		for (int num = PDKJKLLPPFN.Count - 1; num >= 0; num--)
		{
			MJNEILCACAL mJNEILCACAL = PDKJKLLPPFN.get_Item(num);
			if ((mJNEILCACAL.PLDLILPMBCD & EHJPJCCCGOF) != 0)
			{
				if (mJNEILCACAL.ALODDBLOHII == null)
				{
					return false;
				}
				if (!mJNEILCACAL.ALODDBLOHII(EHJPJCCCGOF))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void NIJCKENBIHJ()
	{
		if (PDKJKLLPPFN.Count > 0)
		{
			LoggerHelper.Info($"[LobbyInput] Clear count={PDKJKLLPPFN.Count}");
		}
		PDKJKLLPPFN.Clear();
	}
}
