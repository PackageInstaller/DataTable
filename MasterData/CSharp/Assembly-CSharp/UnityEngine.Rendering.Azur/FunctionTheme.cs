using System;
using System.Text;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class FunctionTheme
{
	public float weight;

	public float fadeSpeed = 0.2f;

	public string themeName;

	[NonSerialized]
	public int cachedThemeId = -1;

	[ThreadStatic]
	private static StringBuilder _sb;

	public virtual FunctionInput input => null;

	public virtual FunctionOutput output => null;

	private static StringBuilder sb => _sb ?? (_sb = new StringBuilder());

	public void Evaluate(float animTime)
	{
		input?.Evaluate(output, animTime);
	}
}
