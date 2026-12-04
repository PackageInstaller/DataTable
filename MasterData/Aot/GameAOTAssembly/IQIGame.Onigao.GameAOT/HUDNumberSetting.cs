using System;
using UnityEngine;

namespace IQIGame.Onigao.GameAOT;

[Serializable]
public class HUDNumberSetting
{
	public AnimationCurve AlphaCurve;

	public AnimationCurve ScaleCurve;

	public AnimationCurve MoveXCurve;

	public AnimationCurve MoveYCurve;

	public bool ColorOverlayEnabled;

	public Gradient ColorOverlay = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		},
		alphaKeys = new GradientAlphaKey[2]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		}
	};

	public Vector2 MoveOffset;

	public int OffsetX;

	public int OffsetY;

	public int SpriteGap;

	public bool ScreenAlign;

	public HUDAlignType ScreenAlignType = HUDAlignType.align_center;

	public HUDAlignType AlignType = HUDAlignType.align_center;

	public string SpriteName;

	public bool ShowNumber;

	public float SpeiteOffsetY;
}
