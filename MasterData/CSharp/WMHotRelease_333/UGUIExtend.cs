using UnityEngine;
using UnityEngine.UI;

public static class UGUIExtend
{
	public static void ToGray(this Graphic self, float gray = 1f)
	{
		Material material = (self.material.name.Contains("Gray") ? self.material : (self.material = new Material(WMResources.Load<Shader>("Shaders/P05/UI/Gray.shader"))));
		material.SetFloat(ShaderPropertyToID._Gray, gray);
	}
}
