using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BulletLineSmokeEffect : BulletEffect
{
	[Header("生命周期时长")]
	public float SettingLineLifeSpan = 0.5f;

	[Header("不透明度-生命周期时间百分比曲线(横轴为0-1)")]
	public AnimationCurve AlphaCurve;

	private float _remainLifeSpan;

	public override void SetPositions(VFXBallisticSpawnParam ballisticSpawnParam)
	{
		base.SetPositions(ballisticSpawnParam);
		if ((bool)MyLineRenderer)
		{
			_remainLifeSpan = SettingLineLifeSpan;
		}
	}

	public override void BulletEffectTick(float deltaTime)
	{
		base.BulletEffectTick(deltaTime);
		if ((bool)MyLineRenderer && _remainLifeSpan > 0f && MyLineRenderer.sharedMaterials != null)
		{
			float num = 0f;
			num = ((_remainLifeSpan != SettingLineLifeSpan) ? Mathf.Clamp01(1f - _remainLifeSpan / SettingLineLifeSpan) : 0f);
			float a = AlphaCurve.Evaluate(num);
			using (MaterialModify materialModify = new MaterialModify(MyLineRenderer, reset: false, 0))
			{
				Color color = MyLineRenderer.sharedMaterial.GetColor(ShaderEffectPropertyID.MainColor);
				color.a = a;
				materialModify.SetColor(ShaderEffectPropertyID.MainColor, color);
			}
			_remainLifeSpan -= deltaTime;
			if (_remainLifeSpan <= 0f)
			{
				MyLineRenderer.positionCount = 0;
			}
		}
	}
}
