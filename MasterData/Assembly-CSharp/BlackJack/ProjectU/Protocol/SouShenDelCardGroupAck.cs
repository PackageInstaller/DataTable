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
	public SouShenDelCardGroupAck(SouShenDelCardGroupAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GroupId_ = _1.GroupId_;
		SortGroupIds_ = _1.SortGroupIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenDelCardGroupAck Clone()
	{
		return new SouShenDelCardGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenDelCardGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenDelCardGroupAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (!SortGroupIds_.Equals(_1.SortGroupIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GroupId);
		}
		SortGroupIds_.WriteTo(_1, _repeated_SortGroupIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(SouShenDelCardGroupAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			SortGroupIds_.Add(_1.SortGroupIds_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				GroupId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				SortGroupIds_.AddEntriesFrom(_1, _repeated_SortGroupIds_codec);
				break;
			}
		}
	}
}
