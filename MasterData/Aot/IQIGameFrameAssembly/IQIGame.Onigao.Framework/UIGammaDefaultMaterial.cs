using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

internal static class UIGammaDefaultMaterial
{
	private const string ShaderName = "UI/IQIGammaDefault";

	private static Material _material;

	public static Material Material
	{
		get
		{
			if (_material != null)
			{
				return _material;
			}
			Shader shader = Shader.Find("UI/IQIGammaDefault");
			if (shader == null)
			{
				return Graphic.defaultGraphicMaterial;
			}
			_material = new Material(shader)
			{
				name = "UI Gamma Default Material",
				hideFlags = HideFlags.HideAndDontSave
			};
			return _material;
		}
	}
}
