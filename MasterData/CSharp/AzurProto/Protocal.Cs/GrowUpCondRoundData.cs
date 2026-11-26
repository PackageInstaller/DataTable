using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpCondRoundData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__restCount;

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

	[ProtoMember(3, Name = "train_stamina")]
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

	[ProtoMember(4, Name = "event_money")]
	public List<GrowUpCondKV> eventMoneys { get; } = new List<GrowUpCondKV>();

	[ProtoMember(5, Name = "effect_count")]
	public List<GrowUpCondKV> effectCounts { get; } = new List<GrowUpCondKV>();

	[ProtoMember(6, Name = "spend_money")]
	public List<GrowUpCondKKV> spendMoneys { get; } = new List<GrowUpCondKKV>();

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
		ResetTrainStamina();
		foreach (GrowUpCondKV eventMoney in eventMoneys)
		{
			if (eventMoney != null)
			{
				ProtoFactory.Recycle(eventMoney);
			}
		}
		eventMoneys.Clear();
		foreach (GrowUpCondKV effectCount in effectCounts)
		{
			if (effectCount != null)
			{
				ProtoFactory.Recycle(effectCount);
			}
		}
		effectCounts.Clear();
		foreach (GrowUpCondKKV spendMoney in spendMoneys)
		{
			if (spendMoney != null)
			{
				ProtoFactory.Recycle(spendMoney);
			}
		}
		spendMoneys.Clear();
	}
}
