using UnityEngine;
using UnityEngine.Rendering.Universal;

[CreateAssetMenu(fileName = "ContourEffectConfig", menuName = "TA Tools/创建交互物描边配置")]
public class ContourOutlineEffectConfig : ScriptableObject
{
	[Header("轮廓边颜色")]
	[ColorUsage(true, true)]
	public Color ContourEdgeColor = Color.white;

	[Header("轮廓内部颜色")]
	[ColorUsage(true, true)]
	public Color ContourInnerColor = Color.grey;

	[Header("轮廓宽度")]
	[Range(1f, 5f)]
	public float ContourEdgeWidth = 3f;

	[Space(5f)]
	[Header("呼吸灯效果")]
	public bool EnableBreathingLamp;

	[Range(0.1f, 5f)]
	[Header("闪烁速度")]
	public float BreathingSpeed = 2f;

	public void PGHHINIHPGO()
	{
		ContourLineRenderPass.SetContourColorAndWidth(ContourEdgeWidth, ContourEdgeColor, ContourInnerColor, EnableBreathingLamp, BreathingSpeed);
	}
}
