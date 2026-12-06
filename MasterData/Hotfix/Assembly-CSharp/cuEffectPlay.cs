using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using Naninovel;
using UnityEngine;

public class cuEffectPlay : Command
{
	private static readonly string _EFFECT_PRE_PATH = "Prefab/Effect/Nani/";

	public StringParameter effName;

	public StringParameter locPath;

	public DecimalParameter offsetX;

	public DecimalParameter offsetY;

	public DecimalParameter offsetZ;

	public DecimalParameter scale = 1f;

	public StringParameter textureReplaceName;

	public IntegerParameter textureReplaceWidth;

	[ParameterDefaultValue("false")]
	public BooleanParameter uiLayer = false;

	private static string formatPath(string in_pathStr)
	{
		if (!string.IsNullOrEmpty(in_pathStr))
		{
			return in_pathStr.Replace("Nani/../", "");
		}
		return string.Empty;
	}

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<EffectMgr>.Valid())
		{
			CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(formatPath(_EFFECT_PRE_PATH + effName), null);
			if (commonEffect != null)
			{
				if (uiLayer.Value)
				{
					Misc.SetLayer(commonEffect.gameObject, 6);
				}
				else
				{
					Misc.SetLayer(commonEffect.gameObject, 5);
				}
				if (MonoSingleton<ModelImageMgr>.Valid())
				{
					Transform trs = MonoSingleton<ModelImageMgr>.Get().transform.Find("MIRoot");
					if (!string.IsNullOrEmpty(locPath))
					{
						Transform transform = Misc.FindRecursive(trs, locPath);
						if (transform != null)
						{
							commonEffect.gameObject.transform.SetParent(transform);
						}
						commonEffect.transform.localPosition = new Vector3(offsetX, offsetY, offsetZ);
						commonEffect.transform.localScale = new Vector3(scale, scale, scale);
					}
					else
					{
						commonEffect.transform.localPosition = new Vector3(offsetX, offsetY, offsetZ);
						commonEffect.transform.localScale = new Vector3(scale, scale, scale);
					}
				}
				Singleton<ScenarioManager>.Get().Effect_add(effName.Value, commonEffect);
				if (textureReplaceName.HasValue && !textureReplaceName.Value.IsNullOrEmpty() && textureReplaceWidth.HasValue && textureReplaceWidth.Value > 0)
				{
					string path = "Naninovel/Backgrounds/" + textureReplaceName.Value;
					Texture texture = Singleton<AssetsManager>.Get().Load<Texture>(path);
					if (texture != null)
					{
						Singleton<SignalManager>.Get().Find<Signal_Scenario__changeMaterialTexture>()?.Invoke(texture, textureReplaceWidth.Value);
					}
				}
			}
		}
		return UniTask.CompletedTask;
	}
}
