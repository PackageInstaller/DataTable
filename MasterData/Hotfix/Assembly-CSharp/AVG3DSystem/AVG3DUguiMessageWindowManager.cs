using System.Collections.Generic;
using LogEngine;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DUguiMessageWindowManager : MonoBehaviour
{
	protected Dictionary<string, AVG3DUguiMessageWindow> EDJGKCGNAHD = new Dictionary<string, AVG3DUguiMessageWindow>();

	public virtual Dictionary<string, AVG3DUguiMessageWindow> PJOHOJLIPML
	{
		get
		{
			if (EDJGKCGNAHD.Count == 0)
			{
				AIJKHJDLJNA();
			}
			return EDJGKCGNAHD;
		}
	}

	protected virtual void GFLPLGJIAPG(AVG3DUguiMessageWindow BGHPEACGFFB)
	{
		string text = BGHPEACGFFB.gameObject.name;
		if (EDJGKCGNAHD.ContainsKey(text))
		{
			if (!EDJGKCGNAHD.ContainsValue(BGHPEACGFFB))
			{
				LoggerHelper.Error("AVG3D  " + text + " is already exists in windows");
			}
		}
		else
		{
			EDJGKCGNAHD.Add(text, BGHPEACGFFB);
		}
	}

	internal virtual void FANBMNGPLKC()
	{
		foreach (KeyValuePair<string, AVG3DUguiMessageWindow> item in EDJGKCGNAHD)
		{
			item.Value.FANBMNGPLKC();
		}
	}

	protected virtual void AIJKHJDLJNA()
	{
		EDJGKCGNAHD = new Dictionary<string, AVG3DUguiMessageWindow>();
		AVG3DUguiMessageWindow[] componentsInChildren = GetComponentsInChildren<AVG3DUguiMessageWindow>(includeInactive: true);
		foreach (AVG3DUguiMessageWindow bGHPEACGFFB in componentsInChildren)
		{
			GFLPLGJIAPG(bGHPEACGFFB);
		}
	}

	internal virtual void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
		foreach (KeyValuePair<string, AVG3DUguiMessageWindow> item in EDJGKCGNAHD)
		{
			item.Value.EKELMLFAEFL();
		}
	}

	internal virtual void NIJCKENBIHJ()
	{
		gameObject.SetActive(value: false);
		foreach (KeyValuePair<string, AVG3DUguiMessageWindow> item in EDJGKCGNAHD)
		{
			item.Value.NIJCKENBIHJ();
		}
	}

	internal virtual void ENGADFKMDHK()
	{
		gameObject.SetActive(value: false);
		foreach (KeyValuePair<string, AVG3DUguiMessageWindow> item in EDJGKCGNAHD)
		{
			item.Value.EPAEMFLAKDN();
		}
	}
}
