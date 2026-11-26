using System;

namespace AzurEngine.Streaming.BRG.Tool;

public struct AutoTestStep
{
	public string name;

	public Action apply;

	public float warmupTime;

	public float sampleTime;

	public bool isIndirect;

	public Action revert;

	public float revertWaitTime;

	public bool isBrg;
}
