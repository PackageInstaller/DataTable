using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpCondAccumData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__restCount;

	private uint? __pbn__eventStepCount;

	private uint? __pbn__trainStamina;

	[ProtoMember(1, Name = "train_count")]
	public List<GrowUpCondKV> trainCounts { get; } = new List<GrowUpCondKV>();

	[ProtoMember(2, Name = "rest_count")]
	public uint restCount
	{
		get
		{
			return __pbn__restCount.GetValueOrDefault();
		}
		set
		{
			__pbn__restCount = value;
		}
	}

	[ProtoMember(3, Name = "event_step_count")]
	public uint eventStepCount
	{
		get
		{
			return __pbn__eventStepCount.GetValueOrDefault();
		}
		set
		{
			__pbn__eventStepCount = value;
		}
	}

	[ProtoMember(4, Name = "train_stamina")]
	public uint trainStamina
	{
		get
		{
			return __pbn__trainStamina.GetValueOrDefault();
		}
		set
		{
			__pbn__trainStamina = value;
		}
	}

	[ProtoMember(5, Name = "event_money")]
	public List<GrowUpCondKV> eventMoneys { get; } = new List<GrowUpCondKV>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRestCount(uint restCount)
	{
		if (!ProtoPoolBase.CheckDefault(restCount))
		{
			this.restCount = restCount;
		}
	}

	public bool ShouldSerializeRestCount()
	{
		return __pbn__restCount.HasValue;
	}

	public void ResetRestCount()
	{
		__pbn__restCount = null;
	}

	public void SetEventStepCount(uint eventStepCount)
	{
		if (!ProtoPoolBase.CheckDefault(eventStepCount))
		{
			this.eventStepCount = eventStepCount;
		}
	}

	public bool ShouldSerializeEventStepCount()
	{
		return __pbn__eventStepCount.HasValue;
	}

	public void ResetEventStepCount()
	{
		__pbn__eventStepCount = null;
	}

	public void SetTrainStamina(uint trainStamina)
	{
		if (!ProtoPoolBase.CheckDefault(trainStamina))
		{
			this.trainStamina = trainStamina;
		}
	}

	public bool ShouldSerializeTrainStamina()
	{
		return __pbn__trainStamina.HasValue;
	}

	public void ResetTrainStamina()
	{
		__pbn__trainStamina = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GrowUpCondKV trainCount in trainCounts)
		{
			if (trainCount != null)
			{
				ProtoFactory.Recycle(trainCount);
			}
		}
		trainCounts.Clear();
		ResetRestCount();
		ResetEventStepCount();
		ResetTrainStamina();
		foreach (GrowUpCondKV eventMoney in eventMoneys)
		{
			if (eventMoney != null)
			{
				ProtoFactory.Recycle(eventMoney);
			}
		}
		eventMoneys.Clear();
	}
}
