using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VoteDoOnceAck : IMessage<VoteDoOnceAck>, IMessage, IEquatable<VoteDoOnceAck>, IDeepCloneable<VoteDoOnceAck>
{
	private static readonly MessageParser<VoteDoOnceAck> _parser = new MessageParser<VoteDoOnceAck>(() => new VoteDoOnceAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int VoteItemInfosFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_VoteItemInfos_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> VoteItemInfos_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<VoteDoOnceAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => VoteReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> VoteItemInfos => VoteItemInfos_;

	[DebuggerNonUserCode]
	public VoteDoOnceAck()
	{
	}

	[DebuggerNonUserCode]
	public VoteDoOnceAck(VoteDoOnceAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Id_ = p1.Id_;
		VoteItemInfos_ = p1.VoteItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VoteDoOnceAck Clone()
	{
		return new VoteDoOnceAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as VoteDoOnceAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(VoteDoOnceAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!VoteItemInfos.Equals(p1.VoteItemInfos))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= VoteItemInfos.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		VoteItemInfos_.WriteTo(p1, _map_VoteItemInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += VoteItemInfos_.CalculateSize(_map_VoteItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VoteDoOnceAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			VoteItemInfos_.Add(p1.VoteItemInfos_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 26u:
				VoteItemInfos_.AddEntriesFrom(p1, _map_VoteItemInfos_codec);
				break;
			}
		}
	}
}
