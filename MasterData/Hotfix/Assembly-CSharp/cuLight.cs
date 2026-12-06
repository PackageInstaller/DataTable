using System.Collections.Generic;
using Framework.Helper;
using Naninovel;
using UnityEngine;

public class cuLight : Command
{
	public static readonly string DEFAULT_LIGHT = "默认";

	private static Dictionary<string, Vector4> _dictColorSet = new Dictionary<string, Vector4> { 
	{
		DEFAULT_LIGHT,
		new Vector4(0f, 0f, 100f, 1f)
	} };

	public StringParameter lightName;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (lightName.HasValue && !lightName.Value.IsNullOrEmpty())
		{
			Execute(lightName.Value);
		}
		return UniTask.CompletedTask;
	}

	public static void Execute(string in_lightName)
	{
		if (!in_lightName.IsNullOrEmpty() && _dictColorSet.ContainsKey(in_lightName) && MonoSingleton<ModelImageMgr>.Valid())
		{
			Light modelLight = MonoSingleton<ModelImageMgr>.Get().modelLight;
			if (modelLight != null)
			{
				Vector4 vector = _dictColorSet.get_Item(in_lightName);
				modelLight.color = Misc.GetHsvColor((int)vector.x, (int)vector.y, (int)vector.z);
				modelLight.intensity = vector.w;
			}
		}
	}
}
