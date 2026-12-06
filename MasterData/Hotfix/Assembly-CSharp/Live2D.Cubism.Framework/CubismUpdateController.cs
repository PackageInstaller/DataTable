using System;
using System.Collections.Generic;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework;

[ExecuteInEditMode]
public class CubismUpdateController : MonoBehaviour
{
	private Action PEDDPHGKJNK;

	private CubismModel MNEODOOAINF;

	public void OOBMAFNFHCM()
	{
		CubismModel cubismModel = this.EJMBEPBDDBH();
		if (cubismModel == null)
		{
			return;
		}
		PEDDPHGKJNK = null;
		List<KKAGGKILCDO> list = new List<KKAGGKILCDO>(cubismModel.GetComponents<KKAGGKILCDO>());
		GLLHDGPCJGC.ICLJNAELBFI(list);
		foreach (KKAGGKILCDO item in list)
		{
			PEDDPHGKJNK = (Action)Delegate.Combine(PEDDPHGKJNK, new Action(item.IFEOEGOLKAI));
		}
	}

	private void LateUpdate()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB() && PEDDPHGKJNK != null)
		{
			PEDDPHGKJNK();
		}
	}

	public void PNAILCODBDF()
	{
		MNEODOOAINF = this.EJMBEPBDDBH();
		List<MFIGAOFMPGC> list = new List<MFIGAOFMPGC>(MNEODOOAINF.GetComponents<MFIGAOFMPGC>());
		GLLHDGPCJGC.DBOAANNFFKL(list);
		foreach (MFIGAOFMPGC item in list)
		{
			item.OAGPFHBGKLJ();
		}
	}

	public void KJMHJLFAEAF()
	{
		if (MNEODOOAINF == null)
		{
			MNEODOOAINF = this.EJMBEPBDDBH();
			return;
		}
		List<MFIGAOFMPGC> list = new List<MFIGAOFMPGC>(MNEODOOAINF.GetComponents<MFIGAOFMPGC>());
		GLLHDGPCJGC.DBOAANNFFKL(list);
		foreach (MFIGAOFMPGC item in list)
		{
			item.EADLCGFOODK();
		}
	}

	public void DMEPLHPFJNJ()
	{
		if (MNEODOOAINF == null)
		{
			MNEODOOAINF = this.EJMBEPBDDBH();
		}
		List<MFIGAOFMPGC> list = new List<MFIGAOFMPGC>(MNEODOOAINF.GetComponents<MFIGAOFMPGC>());
		GLLHDGPCJGC.DBOAANNFFKL(list);
		foreach (MFIGAOFMPGC item in list)
		{
			item.BPHKHLIPFPP();
		}
	}

	public CubismUpdateController()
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

	private void Start()
	{
		if (!IGAJMMDJDLK.MAKMDPJLIOB())
		{
			OOBMAFNFHCM();
		}
	}
}
