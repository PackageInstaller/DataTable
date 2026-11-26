using System;

namespace Azur.Gameplay.Graph.Blueprint;

public class Chiyo3DGameObjectView : ChiyoPerformanceView
{
	public override EChiyoPerformanceViewType viewType { get; }

	public override ChiyoPerformanceController controller { get; }

	public override void OnReset()
	{
	}

	public override void Init(ChiyoViewInitData data, ChiyoPerformanceController controller)
	{
		throw new NotImplementedException();
	}

	public override void Show(bool isShow)
	{
		throw new NotImplementedException();
	}

	public override void OnStateChanged(EChiyoPerformanceState prevState)
	{
		throw new NotImplementedException();
	}

	public override void OnMovedToNextWave()
	{
		throw new NotImplementedException();
	}

	public override void Update(float deltaTime)
	{
		throw new NotImplementedException();
	}
}
