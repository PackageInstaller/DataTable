using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class CombatReporterPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class LHKCMCGJCNJ
	{
		public int i1;

		public CombatReporterPanel _003C_003E4__this;

		public LHKCMCGJCNJ()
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

		internal void GPNBNNMECFF()
		{
			_003C_003E4__this.KEELHDCAHJB(i1);
		}
	}

	public List<GameObject> ButtonTabs;

	public List<ReporterPanel> Panels;

	public Button ClearBtn;

	public Button ExitBtn;

	public CombatReporterPanel()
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

	public void NPDMGKJOMDO()
	{
		for (int i = 0; i < ButtonTabs.Count; i++)
		{
			LHKCMCGJCNJ CS_0024_003C_003E8__locals4 = new LHKCMCGJCNJ();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.i1 = i;
			ButtonTabs.get_Item(i).GetComponent<Button>().onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.KEELHDCAHJB(CS_0024_003C_003E8__locals4.i1);
			});
		}
		for (int num = 0; num < Panels.Count; num++)
		{
			ReporterPanel component = Panels.get_Item(num).GetComponent<ReporterPanel>();
			if (component != null)
			{
				component.NPDMGKJOMDO();
			}
		}
		ClearBtn.onClick.AddListener(LNDOFLIAKHP);
		ExitBtn.onClick.AddListener(BCDHMBLKIHJ);
	}

	private void KEELHDCAHJB(int JFDBEBMJNEE)
	{
		if (Panels != null && Panels.Count > 0 && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < Panels.Count)
		{
			for (int i = 0; i < Panels.Count; i++)
			{
				Panels.get_Item(i).gameObject.SetActive(i == JFDBEBMJNEE);
			}
		}
	}

	public void BNMIMODLHDJ()
	{
		for (int i = 0; i < Panels.Count; i++)
		{
			ReporterPanel component = Panels.get_Item(i).GetComponent<ReporterPanel>();
			if (component != null)
			{
				component.BNMIMODLHDJ();
			}
		}
		gameObject.SetActive(value: false);
	}

	private void BCDHMBLKIHJ()
	{
		BNMIMODLHDJ();
	}

	private void LNDOFLIAKHP()
	{
		Singleton<OGNDAJIEOHA>.Instance.MAEKONGFNPP?.DFNGGLDDPEN();
		foreach (ReporterPanel panel in Panels)
		{
			panel.NIJCKENBIHJ();
		}
	}

	public void FJCKNDEFDKB()
	{
		for (int i = 0; i < Panels.Count; i++)
		{
			ReporterPanel component = Panels.get_Item(i).GetComponent<ReporterPanel>();
			if (component != null)
			{
				component.FJCKNDEFDKB();
			}
		}
		gameObject.SetActive(value: true);
	}
}
