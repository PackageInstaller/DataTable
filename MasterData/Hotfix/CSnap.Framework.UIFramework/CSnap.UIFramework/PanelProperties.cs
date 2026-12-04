using System;
using UnityEngine;

namespace CSnap.UIFramework;

[Serializable]
public class PanelProperties : IPanelProperties, IScreenProperties
{
	[SerializeField]
	[Tooltip("Panels go to different para-layers depending on their priority. You can set up para-layers in the Panel Layer.")]
	private PanelPriority priority;

	[SerializeField]
	private bool ignoreRaycasts;

	[SerializeField]
	protected bool alwaysPlayAnim;

	private IParameterData data;

	public PanelPriority Priority
	{
		get
		{
			return priority;
		}
		set
		{
			priority = value;
		}
	}

	public bool IgnoreRaycasts
	{
		get
		{
			return ignoreRaycasts;
		}
		set
		{
			ignoreRaycasts = value;
		}
	}

	public bool AlwaysPlayAnim
	{
		get
		{
			return alwaysPlayAnim;
		}
		set
		{
			alwaysPlayAnim = value;
		}
	}

	public IParameterData Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
		}
	}

	public PanelProperties(PanelPriority priority, bool alwaysPlay = false, IParameterData param = null)
	{
		Priority = priority;
		AlwaysPlayAnim = alwaysPlay;
		Data = param;
	}
}
