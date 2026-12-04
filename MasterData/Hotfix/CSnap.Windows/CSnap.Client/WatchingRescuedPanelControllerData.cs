using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class WatchingRescuedPanelControllerData : IParameterData
{
	public uint EntityId;

	public string Text;

	public EInteractHandleUIEnum HandleType;

	public float TotalTime;

	public float AlreadyCrossTime;

	public float Speed;

	public Color FillColor;

	public WatchingRescuedPanelControllerData(uint entityId, string text, EInteractHandleUIEnum handleType, float totalTime, float alreadyCrossTime = 0f, float speed = 1f, Color fillColor = default(Color))
	{
		EntityId = entityId;
		Text = text;
		HandleType = handleType;
		TotalTime = totalTime;
		AlreadyCrossTime = alreadyCrossTime;
		Speed = speed;
		FillColor = fillColor;
	}
}
