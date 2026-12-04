using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BulletPath_Curve : BulletPath
{
	private int curveIndex;

	public void Initialize(int nCurveIndex)
	{
		curveIndex = nCurveIndex;
	}

	public override Vector3 GetPosition(float time)
	{
		if (curveIndex >= 0 && curveIndex < BattleScriptableLoader.BulletCount)
		{
			BulletConfig bulletConfig = BattleScriptableLoader.GetBulletConfig(curveIndex);
			return new Vector3(bulletConfig.x.Evaluate(time), bulletConfig.y.Evaluate(time), bulletConfig.z.Evaluate(time));
		}
		return base.GetPosition(time);
	}
}
