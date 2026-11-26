using System;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class VehicleEventData : ITransmitArgs, IClass
{
	public enum EVehicleEventType
	{
		ENone,
		EInit,
		EPlay
	}

	public EVehicleEventType vehicleEventType;

	public Action endCb;

	public float speed;

	public Vector3 startPos;

	public Vector3 endPos;

	public string startAudioName;

	public string runningAudioName;

	public string endAudioName;

	public float startAudioTime;

	public float runningAudioTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		vehicleEventType = EVehicleEventType.ENone;
		endCb = null;
		speed = 0f;
		startPos = Vector3.zero;
		endPos = Vector3.zero;
		startAudioName = string.Empty;
		startAudioTime = 0f;
		runningAudioName = string.Empty;
		runningAudioTime = 0f;
		endAudioName = string.Empty;
	}
}
