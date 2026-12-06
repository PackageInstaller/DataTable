using XLua;

public static class PMNNPIFKGNG
{
	public static DelegateBridge GMBACJEEACH(int OGDJMLEPNMA)
	{
		return DelegateBridge.DelegateBridgeList[OGDJMLEPNMA];
	}

	public static void FEFCMDCNIAL(int OGDJMLEPNMA, DelegateBridge AANCOLACKNB)
	{
		if (OGDJMLEPNMA >= DelegateBridge.DelegateBridgeList.Length)
		{
			DelegateBridge[] array = new DelegateBridge[OGDJMLEPNMA + 1];
			for (int i = 0; i < DelegateBridge.DelegateBridgeList.Length; i++)
			{
				array[i] = DelegateBridge.DelegateBridgeList[i];
			}
			DelegateBridge.DelegateBridgeList = array;
		}
		DelegateBridge.DelegateBridgeList[OGDJMLEPNMA] = AANCOLACKNB;
	}

	public static bool PLNJGIIKLJH(int OGDJMLEPNMA)
	{
		if (OGDJMLEPNMA < DelegateBridge.DelegateBridgeList.Length)
		{
			return DelegateBridge.DelegateBridgeList[OGDJMLEPNMA] != null;
		}
		return false;
	}
}
