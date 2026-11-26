using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class GlobalElementSetting : FunctionSetting
{
	[Tooltip("Sets the texture used for wind gust and motion highlight.")]
	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_Wind_Noise2__y0w0.tga", typeof(Texture2D))]
	public Texture2D noiseTexture;

	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_Wind_Flutter__y0w0.tga", typeof(Texture2D))]
	public Texture2D flutterTexture;

	public Vector3 windForward;

	[Range(0f, 1f)]
	[Tooltip("阴影程度对半影颜色的影响，0为固定中性半影，1为完全跟随")]
	public float penumbraStrengthInfluence = 0.25f;

	[Tooltip("CSM 级联覆盖总开关，关闭时全部覆盖不生效")]
	public bool isOverrideEnable;

	[Tooltip("是否覆盖第 0 级")]
	public bool overrideCascade;

	[Tooltip("第 0 级固定包围球中心（世界坐标）")]
	public Vector3 center = Vector3.zero;

	[Tooltip("第 0 级固定包围球半径，<=0 使用 split 推导值")]
	public float radius;

	[Tooltip("第 0 级正交投影 near/far")]
	public Vector2 rangeZ = new Vector2(-600f, 600f);

	[Tooltip("第 0 级 bias 覆盖")]
	public bool overrideBias;

	[Tooltip("第 0 级 constant bias")]
	public float constantBias = 0.05f;

	[Tooltip("第 0 级 normal bias")]
	public float normalBias = 0.5f;

	[Tooltip("是否激活 CSM 阴影质量代理")]
	public bool isOverrideCSMQuality;

	[Range(10f, 500f)]
	[Tooltip("CSM 阴影距离")]
	public float csmDistance = 10f;

	[Range(1f, 4f)]
	[Tooltip("CSM 级联数量")]
	public int csmCascadeCount = 1;

	[Tooltip("是否在当前质量配置更低时生效")]
	public bool isOnlyOverrideMinValue = true;

	[Tooltip("是否覆盖 ASM 阴影开关")]
	public bool isOverrideASM;

	[Tooltip("是否开启 ASM 阴影")]
	public bool asmEnable = true;
}
