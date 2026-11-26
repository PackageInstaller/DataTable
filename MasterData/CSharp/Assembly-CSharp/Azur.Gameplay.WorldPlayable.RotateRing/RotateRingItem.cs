using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint.RotateRing;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.RotateRing;

public class RotateRingItem : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public int Id { get; private set; }

	public int ctrlId { get; private set; }

	public int currentAngle { get; private set; }

	public List<int> correctAngles { get; private set; }

	public int rotateAxis { get; private set; }

	public int rotateAngle { get; private set; }

	public float rotateSpeed { get; private set; }

	public RelativeTransform ringRT { get; private set; }

	public Quaternion targetRotation { get; private set; }

	public void OnReset()
	{
		Id = 0;
		currentAngle = 0;
		correctAngles = null;
		ringRT = null;
	}

	public void Init(RingConvertArg arg, int currentAngle = 0)
	{
		Id = arg.ringId;
		rotateAngle = arg.rotateAngle;
		rotateAxis = Mathf.Clamp(arg.rotateAxis, 0, 2);
		rotateSpeed = arg.rotateSpeed;
		correctAngles = arg.correctAngles;
		this.currentAngle = currentAngle;
	}

	public void InitRotateRT(PlayableUnit playableUnit)
	{
		if (ringRT == null && playableUnit.TryGetPlayableObject(Id, out var target))
		{
			if (target == null)
			{
				MJLog.LogError("旋转石环机关，无法获取石环物件，ID：{0}。", Id, ELogModule.Playable);
				return;
			}
			if (!target.TryGetWorldEntity(out var entityHandle))
			{
				MJLog.LogError("旋转石环机关，无法获取石环Entity，ID：{0}。", Id, ELogModule.Playable);
				return;
			}
			ringRT = entityHandle.GetEntity<AliveEntity>().transform;
			InitCurrentAngle(Mathf.RoundToInt(ringRT.localEulerAngles.get_Item(rotateAxis)));
		}
	}

	private void InitCurrentAngle(int initAngle)
	{
		if (rotateAngle > 0)
		{
			initAngle = (initAngle % 360 + 360) % 360;
			int num = GCD(rotateAngle, 360);
			currentAngle = Mathf.RoundToInt((float)initAngle / (float)num) * num % 360;
		}
	}

	private static int GCD(int a, int b)
	{
		while (b != 0)
		{
			int num = b;
			b = a % b;
			a = num;
		}
		return a;
	}

	public void StartRotate(int ctrlId, int times = 1)
	{
		this.ctrlId = ctrlId;
		currentAngle += times * rotateAngle;
		Vector3 zero = Vector3.zero;
		zero.set_Item(rotateAxis, (float)currentAngle);
		targetRotation = Quaternion.Euler(zero);
		currentAngle = (currentAngle % 360 + 360) % 360;
	}

	public bool TickRotate(float deltaTime, out int correctIndex)
	{
		correctIndex = -1;
		if (ringRT == null)
		{
			return true;
		}
		ringRT.localRotation = Quaternion.RotateTowards(ringRT.localRotation, targetRotation, rotateSpeed * deltaTime);
		if (Quaternion.Angle(ringRT.localRotation, targetRotation) < 1f)
		{
			ringRT.localRotation = targetRotation;
			correctIndex = correctAngles.IndexOf(currentAngle);
			return true;
		}
		return false;
	}

	public int GetCorrectIndex()
	{
		if (correctAngles == null || correctAngles.Count == 0)
		{
			return -1;
		}
		return correctAngles.IndexOf(currentAngle);
	}
}
