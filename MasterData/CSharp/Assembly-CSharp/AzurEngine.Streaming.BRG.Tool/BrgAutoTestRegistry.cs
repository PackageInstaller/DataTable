using System;
using System.Collections.Generic;

namespace AzurEngine.Streaming.BRG.Tool;

public class BrgAutoTestRegistry
{
	private static BrgAutoTestRegistry _instance;

	private readonly List<AutoTestStep> _steps = new List<AutoTestStep>();

	public static BrgAutoTestRegistry Instance => _instance ?? (_instance = new BrgAutoTestRegistry());

	public IReadOnlyList<AutoTestStep> Steps => _steps;

	public int Count => _steps.Count;

	public void RegisterAutoTestStep(string name, Action apply, float warmupTime = 10f, float sampleTime = 5f, bool isIndirect = false, Action revert = null, float revertWaitTime = 5f, bool isBrg = false)
	{
		_steps.Add(new AutoTestStep
		{
			name = name,
			apply = apply,
			warmupTime = warmupTime,
			sampleTime = sampleTime,
			isIndirect = isIndirect,
			revert = revert,
			revertWaitTime = revertWaitTime,
			isBrg = isBrg
		});
	}

	public void ClearAutoTestSteps()
	{
		_steps.Clear();
	}
}
