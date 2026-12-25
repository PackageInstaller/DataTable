using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupSortReq : IMessage<SouShenCardGroupSortReq>, IMessage, IEquatable<SouShenCardGroupSortReq>, IDeepCloneable<SouShenCardGroupSortReq>
{
	private static readonly MessageParser<SouShenCardGroupSortReq> _parser = new MessageParser<SouShenCardGroupSortReq>(() => new SouShenCardGroupSortReq());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_GroupIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> GroupIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupSortReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> GroupIds => GroupIds_;

	[DebuggerNonUserCode]
	public SouShenCardGroupSortReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupSortReq(SouShenCardGroupSortReq p1)
		: this()
	{
		GroupIds_ = p1.GroupIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupSortReq Clone()
	{
		return new SouShenCardGroupSortReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardGroupSortReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupSortReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!GroupIds_.Equals(p1.GroupIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GroupIds_.GetHashCode();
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
		GroupIds_.WriteTo(p1, _repeated_GroupIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GroupIds_.CalculateSize(_repeated_GroupIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardGroupSortReq p1)
	{
		if (p1 != null)
		{
			GroupIds_.Add(p1.GroupIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				GroupIds_.AddEntriesFrom(p1, _repeated_GroupIds_codec);
			}
		}
	}
}
