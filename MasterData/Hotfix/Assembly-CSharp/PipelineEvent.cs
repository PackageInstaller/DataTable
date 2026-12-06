using System;

[Serializable]
public struct PipelineEvent
{
	public PipelineEventType Type;

	public float delay;

	public float cameraDistance;

	public bool useSetDistance;
}
