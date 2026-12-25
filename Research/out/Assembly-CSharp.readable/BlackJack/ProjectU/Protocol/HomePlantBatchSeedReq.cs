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
	public HomePlantBatchSeedReq(HomePlantBatchSeedReq p1)
		: this()
	{
		BuildingId_ = p1.BuildingId_;
		SeedId_ = p1.SeedId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomePlantBatchSeedReq Clone()
	{
		return new HomePlantBatchSeedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomePlantBatchSeedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomePlantBatchSeedReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BuildingId != p1.BuildingId)
		{
			return false;
		}
		if (SeedId != p1.SeedId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BuildingId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BuildingId);
		}
		if (SeedId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SeedId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(HomePlantBatchSeedReq p1)
	{
		if (p1 != null)
		{
			if (p1.BuildingId != 0)
			{
				BuildingId = p1.BuildingId;
			}
			if (p1.SeedId != 0)
			{
				SeedId = p1.SeedId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				BuildingId = p1.ReadInt32();
				break;
			case 16u:
				SeedId = p1.ReadInt32();
				break;
			}
		}
	}
}
