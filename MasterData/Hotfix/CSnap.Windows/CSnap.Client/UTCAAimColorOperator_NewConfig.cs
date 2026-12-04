using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAAimColorOperator_NewConfig : IUTCAMonoOperator<UTCAAimCenterColorParam>, IUTCAMonoOperatorBase, IResetable
{
	public UTCAAimColorConfig config;

	public void Init()
	{
	}

	public void OperateMono(UTCAAimCenterColorParam param)
	{
		foreach (AimColorInfo aimColorInfo in config.AimColorInfos)
		{
			SetColor(aimColorInfo, param.crosshairHitEnemyEtc ? aimColorInfo.Color_HitEnemyEtc : aimColorInfo.Color_HitNormalEtc);
		}
	}

	private void SetColor(AimColorInfo colorInfo, Color color)
	{
		if (colorInfo.img != null)
		{
			colorInfo.img.color = color;
		}
	}

	public void Dispose()
	{
		foreach (AimColorInfo aimColorInfo in config.AimColorInfos)
		{
			SetColor(aimColorInfo, aimColorInfo.Color_HitNormalEtc);
		}
		config = null;
	}

	public void Reset()
	{
	}
}
