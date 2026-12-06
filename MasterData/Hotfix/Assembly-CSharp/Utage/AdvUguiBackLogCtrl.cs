using System.Collections.Generic;
using UnityEngine;

namespace Utage;

public class AdvUguiBackLogCtrl : MonoBehaviour
{
	[SerializeField]
	private List<AdvUguiBacklogManager> backList;

	[SerializeField]
	private AdvEngine advEngine;

	public void Close()
	{
		for (int i = 0; i < backList.Count; i++)
		{
			AdvUguiBacklogManager advUguiBacklogManager = backList.get_Item(i);
			if (!(null == advUguiBacklogManager))
			{
				advUguiBacklogManager.Close();
			}
		}
	}

	public void Open()
	{
		AdvBackLogStyle advBackLogStyle = AdvBackLogStyle.GF2Default;
		if (advEngine.MessageWindowManager.CurrentWindow != null && advEngine.MessageWindowManager.CurrentWindow.MessageWindow != null)
		{
			advBackLogStyle = advEngine.MessageWindowManager.CurrentWindow.MessageWindow.BackLogStyle;
		}
		if (backList == null)
		{
			return;
		}
		for (int i = 0; i < backList.Count; i++)
		{
			AdvUguiBacklogManager advUguiBacklogManager = backList.get_Item(i);
			if (!(null == advUguiBacklogManager))
			{
				int num = (int)advBackLogStyle;
				if (i != num)
				{
					advUguiBacklogManager.Close();
				}
				else
				{
					advUguiBacklogManager.Open();
				}
			}
		}
	}

	public AdvUguiBackLogCtrl()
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
}
