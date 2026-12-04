using System;
using CSnap.UIFramework;

namespace CSnap.Client;

public class LoadingPercentParameter : IParameterData
{
	private readonly Func<float> _percentGetter;

	public float CurrentPercent => _percentGetter();

	public LoadingPercentParameter(Func<float> percentGetter)
	{
		_percentGetter = percentGetter;
	}
}
