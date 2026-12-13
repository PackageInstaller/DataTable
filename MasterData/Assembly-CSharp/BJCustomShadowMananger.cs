using System.Collections.Generic;
using BlackJack.ProjectU;
using UnityEngine;

public class BJCustomShadowMananger : Singleton<BJCustomShadowMananger>
{
	public BJCustomShadow BJCustomShadowObject { get; set; }

	public List<Renderer> DynamicObjRendersList { get; set; }

	public bool GetCustomShadowEnabled()
	{
		if (BJCustomShadowObject != null && BJCustomShadowObject.enabled)
		{
			return BJCustomShadowObject.IsValid();
		}
		return false;
	}
}
