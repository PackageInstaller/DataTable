using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

public abstract class ChiyoPerformanceView : IClass
{
	public static readonly Dictionary<EChiyoPerformanceViewType, Type> viewTypeDic = new Dictionary<EChiyoPerformanceViewType, Type>
	{
		{
			EChiyoPerformanceViewType.GameObject3D,
			typeof(Chiyo3DGameObjectView)
		},
		{
			EChiyoPerformanceViewType.Debug,
			typeof(ChiyoDebugView)
		}
	};

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract EChiyoPerformanceViewType viewType { get; }

	public abstract ChiyoPerformanceController controller { get; }

	public abstract void OnReset();

	public abstract void Init(ChiyoViewInitData data, ChiyoPerformanceController controller);

	public abstract void Show(bool isShow);

	public abstract void OnStateChanged(EChiyoPerformanceState prevState);

	public abstract void OnMovedToNextWave();

	public abstract void Update(float deltaTime);
}
