using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Config;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FXRandomSystem : ISystem, IClass, IUpdate, ITransmit
{
	private class FXRandomInfo : IClass
	{
		public FXRandom FXRandom;

		public List<int> CanRandomIndexes = new List<int>();

		public float LastHitTime;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			FXRandom = null;
			CanRandomIndexes.Clear();
			LastHitTime = 0f;
		}

		public void ResetRandom()
		{
			LastHitTime = TimeManager.globalTime;
			CanRandomIndexes.Clear();
			for (int i = 0; i < FXRandom.FXRandomProperties.Count; i++)
			{
				CanRandomIndexes.Add(i);
			}
		}

		public void OutputRandom(ref Vector3 offset, ref Vector3 euler)
		{
			if (CanRandomIndexes.Count != 0)
			{
				int index = Random.Range(0, CanRandomIndexes.Count);
				int index2 = CanRandomIndexes.get_Item(index);
				CanRandomIndexes.RemoveAt(index);
				if (CanRandomIndexes.Count == 0)
				{
					ResetRandom();
				}
				LastHitTime = TimeManager.globalTime;
				FXRandomProperty fXRandomProperty = FXRandom.FXRandomProperties.get_Item(index2);
				offset.x = ((fXRandomProperty.Offset.x != 0f) ? fXRandomProperty.Offset.x : offset.x);
				offset.y = ((fXRandomProperty.Offset.y != 0f) ? fXRandomProperty.Offset.y : offset.y);
				offset.z = ((fXRandomProperty.Offset.z != 0f) ? fXRandomProperty.Offset.z : offset.z);
				euler.x = ((fXRandomProperty.Euler.x != 0f) ? fXRandomProperty.Euler.x : euler.x);
				euler.y = ((fXRandomProperty.Euler.y != 0f) ? fXRandomProperty.Euler.y : euler.y);
				euler.z = ((fXRandomProperty.Euler.z != 0f) ? fXRandomProperty.Euler.z : euler.z);
			}
		}
	}

	private List<FXRandomInfo> m_FXRandomInfos = new List<FXRandomInfo>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "FXRandomSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		m_FXRandomInfos.Clear();
	}

	public async UniTask Initialize(EntityHandle entity)
	{
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		for (int num = m_FXRandomInfos.Count - 1; num >= 0; num--)
		{
			FXRandomInfo fXRandomInfo = m_FXRandomInfos.get_Item(num);
			if (TimeManager.globalTime - fXRandomInfo.LastHitTime > 1f)
			{
				ClassManager.Free(fXRandomInfo);
				m_FXRandomInfos.RemoveAt(num);
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.FXRandom && args is FXRandomArgs { id: var id, offset: var offset, euler: var euler } fXRandomArgs)
		{
			if (TryGetFXRandomInfo(id, out var fxRandomInfo))
			{
				fxRandomInfo.OutputRandom(ref offset, ref euler);
			}
			fXRandomArgs.offset = offset;
			fXRandomArgs.euler = euler;
		}
	}

	private bool TryGetFXRandomInfo(int id, out FXRandomInfo fxRandomInfo)
	{
		fxRandomInfo = null;
		if (id == 0)
		{
			return false;
		}
		foreach (FXRandomInfo fXRandomInfo in m_FXRandomInfos)
		{
			if (fXRandomInfo.FXRandom.ID == id)
			{
				fxRandomInfo = fXRandomInfo;
				return true;
			}
		}
		foreach (FXRandom fXRandom in BattleConfigManager.FXRandomConfig.FXRandoms)
		{
			if (fXRandom.ID == id)
			{
				fxRandomInfo = ClassManager.Get<FXRandomInfo>();
				fxRandomInfo.FXRandom = fXRandom;
				for (int i = 0; i < fXRandom.FXRandomProperties.Count; i++)
				{
					fxRandomInfo.CanRandomIndexes.Add(i);
				}
				fxRandomInfo.LastHitTime = TimeManager.globalTime;
				m_FXRandomInfos.Add(fxRandomInfo);
				return true;
			}
		}
		return false;
	}
}
