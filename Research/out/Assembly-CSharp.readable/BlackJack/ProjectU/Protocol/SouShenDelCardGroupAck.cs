using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenDelCardGroupAck : IMessage<SouShenDelCardGroupAck>, IMessage, IEquatable<SouShenDelCardGroupAck>, IDeepCloneable<SouShenDelCardGroupAck>
{
	private static readonly MessageParser<SouShenDelCardGroupAck> _parser = new MessageParser<SouShenDelCardGroupAck>(() => new SouShenDelCardGroupAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int SortGroupIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SortGroupIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SortGroupIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SouShenDelCardGroupAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(15);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SortGroupIds => SortGroupIds_;

	[DebuggerNonUserCode]
	public SouShenDelCardGroupAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenDelCardGroupAck(SouShenDelCardGroupAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GroupId_ = p1.GroupId_;
		SortGroupIds_ = p1.SortGroupIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenDelCardGroupAck Clone()
	{
		return new SouShenDelCardGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenDelCardGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenDelCardGroupAck p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!SortGroupIds_.Equals(p1.SortGroupIds_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= SortGroupIds_.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GroupId);
		}
		SortGroupIds_.WriteTo(p1, _repeated_SortGroupIds_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += SortGroupIds_.CalculateSize(_repeated_SortGroupIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenDelCardGroupAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			SortGroupIds_.Add(p1.SortGroupIds_);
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
				GroupId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				SortGroupIds_.AddEntriesFrom(p1, _repeated_SortGroupIds_codec);
				break;
			}
		}
	}
}
