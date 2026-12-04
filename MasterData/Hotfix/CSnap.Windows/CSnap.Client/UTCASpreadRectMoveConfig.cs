using UnityEngine;

namespace CSnap.Client;

public class UTCASpreadRectMoveConfig : UTCABaseConfig
{
	[Header("开启散发不够就逐渐透明看不到等操作透明度的选项")]
	public bool EnableAlphaChange;

	[Header("策划配置 | 准星当前武器最终散发值->UI扩散位移距离 的系数")]
	public float SpreadCoeff = 15f;

	[Header("策划配置 | 准星散发最大偏移量")]
	public float SpreadOffsetMax = 100f;

	[Header("策划配置 | 准星散发值出现透明效果的区间")]
	public Vector2 SpreadAlphaActiveRange = new Vector2(0.1f, 0.4f);

	[Header("策划配置 | 准星散发值透明度区间")]
	public Vector2 SpreadAlphaValueRange = new Vector2(0f, 1f);

	[Header("策划配置 | 准星散发值低于多少完全消失")]
	public float SpreadValueLimitMin = 0.1f;

	public RectTransform trans_leftSpread;

	public RectTransform trans_rightSpread;

	public RectTransform trans_left;

	public RectTransform trans_right;

	public RectTransform trans_top;

	public RectTransform trans_bot;

	public RectTransform trans_leftTopFrame;

	public RectTransform trans_leftDownFrame;

	public RectTransform trans_rightTopFrame;

	public RectTransform trans_rightDownFrame;

	public RectTransform trans_ScaleSpread;
}
