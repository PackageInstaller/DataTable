using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
public class TimelinePropCtrl : MonoBehaviour
{
	public List<GameObject> HidePropList = new List<GameObject>();

	private void OnEnable()
	{
		TimelinePropHide.HideProp += DoHideProp;
		TimelinePropHide.ShowProp += DoShowProp;
	}

	private void OnDisable()
	{
		TimelinePropHide.HideProp -= DoHideProp;
		TimelinePropHide.ShowProp -= DoShowProp;
	}

	private void DoHideProp()
	{
		foreach (GameObject hideProp in HidePropList)
		{
			if (hideProp != null)
			{
				hideProp.SetActive(value: false);
			}
		}
	}

	private void DoShowProp()
	{
		foreach (GameObject hideProp in HidePropList)
		{
			if (hideProp != null)
			{
				hideProp.SetActive(value: true);
			}
		}
	}
}
