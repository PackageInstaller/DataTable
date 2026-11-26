using System.Collections.Generic;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Unity.Mathematics;

namespace Azur.Gameplay.World.BRG;

public class BreakItemRenderer : BaseBRGRenderer
{
	public List<BRGConvertionInfo> m_ScanLightMeshInfoList;

	private float m_Progress;

	public void StartFracture(float ExplodeTime, float TranslationalEnergy, float RotationalEnergy, float MassInfluence, float shrinkSpeed, float4 ExplosionCenter, float4 ExtraVelocity, float4 Acceleration)
	{
		if (Added)
		{
			Singleton<BrgManager>.Get().StartFracture(m_AOIObjID, ExplodeTime, TranslationalEnergy, RotationalEnergy, MassInfluence, shrinkSpeed, ExplosionCenter, ExtraVelocity, Acceleration);
		}
	}

	public void UpdateProgress(float progress, float TranslationalEnergy, float RotationalEnergy, float MassInfluence, float shrinkSpeed, float4 ExplosionCenter, float4 ExtraVelocity, float4 Acceleration)
	{
		m_Progress = progress;
		if (Added)
		{
			Singleton<BrgManager>.Get().UpdateAoiObj(m_AOIObjID, m_Progress);
		}
	}

	public bool CheckNEnableFractureMats()
	{
		if (Added)
		{
			return Singleton<BrgManager>.Get().CheckNEnableFractureMats(AOIObjID);
		}
		return false;
	}
}
