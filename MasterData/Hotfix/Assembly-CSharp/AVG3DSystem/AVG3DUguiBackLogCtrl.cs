using System.Collections.Generic;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DUguiBackLogCtrl : MonoBehaviour
{
	[SerializeField]
	private List<AVG3DUguiBacklogManager> backList;

	[SerializeField]
	private AVG3DEngine engine;

	public void ENGADFKMDHK()
	{
		for (int i = 0; i < backList.Count; i++)
		{
			AVG3DUguiBacklogManager aVG3DUguiBacklogManager = backList.get_Item(i);
			if (!(null == aVG3DUguiBacklogManager))
			{
				aVG3DUguiBacklogManager.ENGADFKMDHK();
			}
		}
		if (engine.Paused)
		{
			engine.DGCOGCFCDML();
		}
	}

	public AVG3DUguiBackLogCtrl()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PGGIPMNNIKI()
	{
		LHIMJCKCEBI lHIMJCKCEBI = LHIMJCKCEBI.GF2Default;
		if (backList == null)
		{
			return;
		}
		for (int i = 0; i < backList.Count; i++)
		{
			AVG3DUguiBacklogManager aVG3DUguiBacklogManager = backList.get_Item(i);
			if (!(null == aVG3DUguiBacklogManager))
			{
				int num = (int)lHIMJCKCEBI;
				if (i != num)
				{
					aVG3DUguiBacklogManager.ENGADFKMDHK();
				}
				else
				{
					aVG3DUguiBacklogManager.PGGIPMNNIKI();
				}
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		for (int i = 0; i < backList.Count; i++)
		{
			AVG3DUguiBacklogManager aVG3DUguiBacklogManager = backList.get_Item(i);
			if (!(null == aVG3DUguiBacklogManager))
			{
				aVG3DUguiBacklogManager.NIJCKENBIHJ();
			}
		}
		if (engine.Paused)
		{
			engine.DGCOGCFCDML();
		}
	}
}
