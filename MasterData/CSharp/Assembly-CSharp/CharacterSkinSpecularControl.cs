using UnityEngine;

[ExecuteInEditMode]
public class CharacterSkinSpecularControl : MonoBehaviour
{
	[Tooltip("0:对应光照方向向上偏移，1:对应光照方向向视线方向偏移")]
	[Range(0f, 1f)]
	public float lightDirUpViewBias = 0.3f;

	[Tooltip("光照方向的偏移量，0表示不偏移")]
	[Range(0f, 1f)]
	public float lightDirBiasScale = 0.7f;

	[Tooltip("勾选该选项时，角色皮肤高光方向完全自定义，与场景光照方向无关。此时上述两个偏移量参数无效。")]
	public bool useCustomSpecularLightDir;

	[Tooltip("自定义皮肤高光光照方向")]
	public Vector3 customSpecularLightDir = new Vector3(30f, 50f, 0f);

	private static readonly int useScriptSkinSpecControlID = Shader.PropertyToID("_UseScriptSkinSpecControl");

	private static readonly int scriptLightDirUpViewBiasID = Shader.PropertyToID("_ScriptLightDirUpViewBias");

	private static readonly int scriptLightDirBiasScaleID = Shader.PropertyToID("_ScriptLightDirBiasScale");

	private static readonly int useScriptSkinSpecLightID = Shader.PropertyToID("_UseScriptSkinSpecLight");

	private static readonly int scriptSpecLightDirID = Shader.PropertyToID("_ScriptSpecLightDir");

	private void OnEnable()
	{
		SetGlobalProperty(enable: true);
	}

	private void Update()
	{
		SetGlobalProperty(enable: true);
	}

	private void OnDisable()
	{
		SetGlobalProperty(enable: false);
	}

	private void SetGlobalProperty(bool enable)
	{
		if (enable)
		{
			Shader.SetGlobalInt(useScriptSkinSpecControlID, 1);
			Shader.SetGlobalFloat(scriptLightDirUpViewBiasID, lightDirUpViewBias);
			Shader.SetGlobalFloat(scriptLightDirBiasScaleID, lightDirBiasScale);
			Shader.SetGlobalInt(useScriptSkinSpecLightID, useCustomSpecularLightDir ? 1 : 0);
			Shader.SetGlobalVector(scriptSpecLightDirID, -(Quaternion.Euler(customSpecularLightDir) * Vector3.forward));
		}
		else
		{
			Shader.SetGlobalInt(useScriptSkinSpecControlID, 0);
			Shader.SetGlobalFloat(scriptLightDirUpViewBiasID, 0.3f);
			Shader.SetGlobalFloat(scriptLightDirBiasScaleID, 0.7f);
			Shader.SetGlobalInt(useScriptSkinSpecLightID, 0);
			Shader.SetGlobalVector(scriptSpecLightDirID, -Vector3.forward);
		}
	}
}
