using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomePlantBatchSeedReq : IMessage<HomePlantBatchSeedReq>, IMessage, IEquatable<HomePlantBatchSeedReq>, IDeepCloneable<HomePlantBatchSeedReq>
{
	private static readonly MessageParser<HomePlantBatchSeedReq> _parser = new MessageParser<HomePlantBatchSeedReq>(() => new HomePlantBatchSeedReq());

	private UnknownFieldSet _unknownFields;

	public const int BuildingIdFieldNumber = 1;

	private int BuildingId_;

	public const int SeedIdFieldNumber = 2;

	private int SeedId_;

	[DebuggerNonUserCode]
	public static MessageParser<HomePlantBatchSeedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BuildingId
	{
		get
		{
			return BuildingId_;
		}
		set
		{
			BuildingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeedId
	{
		get
		{
			return SeedId_;
		}
		set
		{
			SeedId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomePlantBatchSeedReq()
	{
	}

	[DebuggerNonUserCode]
	public HomePlantBatchSeedReq(HomePlantBatchSeedReq _1)
		: this()
	{
		BuildingId_ = _1.BuildingId_;
		SeedId_ = _1.SeedId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomePlantBatchSeedReq Clone()
	{
		return new HomePlantBatchSeedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomePlantBatchSeedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomePlantBatchSeedReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BuildingId != _1.BuildingId)
		{
			return false;
		}
		if (SeedId != _1.SeedId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
		}
		if (SeedId != 0)
		{
			num ^= SeedId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (BuildingId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BuildingId);
		}
		if (SeedId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SeedId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		if (SeedId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeedId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomePlantBatchSeedReq _1)
	{
		if (_1 != null)
		{
			if (_1.BuildingId != 0)
			{
				BuildingId = _1.BuildingId;
			}
			if (_1.SeedId != 0)
			{
				SeedId = _1.SeedId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				BuildingId = _1.ReadInt32();
				break;
			case 16u:
				SeedId = _1.ReadInt32();
				break;
			}
		}
	}
}
