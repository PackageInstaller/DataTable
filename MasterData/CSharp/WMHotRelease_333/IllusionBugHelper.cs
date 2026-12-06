using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class IllusionBugHelper : HotBehaviour
{
	public void LoadShader()
	{
		PostProcessLayer component = UIRootCtrl.inst.uiCamera.GetComponent<PostProcessLayer>();
		FieldInfo field = typeof(PostProcessLayer).GetField("m_ActiveEffects", BindingFlags.Instance | BindingFlags.NonPublic);
		List<PostProcessEffectRenderer> list = (List<PostProcessEffectRenderer>)field.GetValue(component);
		for (int i = 0; i < list.Count; i++)
		{
			PostProcessEffectRenderer postProcessEffectRenderer = list.get_Item(i);
			Type type = postProcessEffectRenderer.GetType();
			string text = postProcessEffectRenderer.ToString();
			if (text.Contains("CircleDistortionRender"))
			{
				FieldInfo field2 = type.GetField("_shader", BindingFlags.Instance | BindingFlags.NonPublic);
				field2.SetValue(postProcessEffectRenderer, WMResources.Load<Shader>("Shaders/P05/CircleDistortion.shader"));
			}
			else if (text.Contains("ReverseColorRender"))
			{
				FieldInfo field3 = type.GetField("_shader", BindingFlags.Instance | BindingFlags.NonPublic);
				field3.SetValue(postProcessEffectRenderer, WMResources.Load<Shader>("Shaders/P05/ReverseColor.shader"));
			}
		}
	}
}
