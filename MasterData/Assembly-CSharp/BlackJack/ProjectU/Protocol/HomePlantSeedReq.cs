using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomePlantSeedReq : IMessage<HomePlantSeedReq>, IMessage, IEquatable<HomePlantSeedReq>, IDeepCloneable<HomePlantSeedReq>
{
	private static readonly MessageParser<HomePlantSeedReq> _parser = new MessageParser<HomePlantSeedReq>(() => new HomePlantSeedReq());

	private UnknownFieldSet _unknownFields;

	public const int BuildingIdFieldNumber = 1;

	private int BuildingId_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int SeedIdFieldNumber = 3;

	private int SeedId_;

	[DebuggerNonUserCode]
	public static MessageParser<HomePlantSeedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(16);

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
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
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
	public HomePlantSeedReq()
	{
	}

	[DebuggerNonUserCode]
	public HomePlantSeedReq(HomePlantSeedReq p1)
		: this()
	{
		BuildingId_ = p1.BuildingId_;
		Index_ = p1.Index_;
		SeedId_ = p1.SeedId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomePlantSeedReq Clone()
	{
		return new HomePlantSeedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomePlantSeedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomePlantSeedReq p1)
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
		if (Index != p1.Index)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (SeedId != 0)
		{
			p1.WriteRawTag(24);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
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
	public void MergeFrom(HomePlantSeedReq p1)
	{
		if (p1 != null)
		{
			if (p1.BuildingId != 0)
			{
				BuildingId = p1.BuildingId;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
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
				Index = p1.ReadInt32();
				break;
			case 24u:
				SeedId = p1.ReadInt32();
				break;
			}
		}
	}
}
