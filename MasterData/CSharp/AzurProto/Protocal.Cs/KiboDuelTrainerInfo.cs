using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelTrainerInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__trainerId;

	private string __pbn__name;

	private uint? __pbn__level;

	[ProtoMember(1)]
	public uint trainerId
	{
		get
		{
			return __pbn__trainerId.GetValueOrDefault();
		}
		set
		{
			__pbn__trainerId = value;
		}
	}

	[ProtoMember(2, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(3, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTrainerId(uint trainerId)
	{
		if (!ProtoPoolBase.CheckDefault(trainerId))
		{
			this.trainerId = trainerId;
		}
	}

	public bool ShouldSerializeTrainerId()
	{
		return __pbn__trainerId.HasValue;
	}

	public void ResetTrainerId()
	{
		__pbn__trainerId = null;
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTrainerId();
		ResetName();
		ResetLevel();
	}
}
