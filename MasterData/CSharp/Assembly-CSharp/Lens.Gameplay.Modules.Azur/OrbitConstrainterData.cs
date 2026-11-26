namespace Lens.Gameplay.Modules.Azur;

public class OrbitConstrainterData : ConstrainterData
{
	public OrbitConstrainter.FixedContext VerticalParam;

	public OrbitConstrainter.FixedContext m_ParalledParam;

	public void SetVerticalFixParam(float accelerate, float velMax, float timeThreshold, float disThreshold)
	{
		VerticalParam.accelerate = accelerate;
		VerticalParam.velMax = velMax;
		VerticalParam.fixedTimeThresh = timeThreshold;
		VerticalParam.fixedDisSqrThresh = disThreshold * disThreshold;
		VerticalParam.enable = true;
	}

	public void SetParallelFixParam()
	{
	}

	public override void Reset()
	{
		VerticalParam = default;
		VerticalParam = default;
	}
}
