using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenDelCardGroupReq : IMessage<SouShenDelCardGroupReq>, IMessage, IEquatable<SouShenDelCardGroupReq>, IDeepCloneable<SouShenDelCardGroupReq>
{
	private static readonly MessageParser<SouShenDelCardGroupReq> _parser = new MessageParser<SouShenDelCardGroupReq>(() => new SouShenDelCardGroupReq());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenDelCardGroupReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SouShenDelCardGroupReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenDelCardGroupReq(SouShenDelCardGroupReq _1)
		: this()
	{
		GroupId_ = _1.GroupId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenDelCardGroupReq Clone()
	{
		return new SouShenDelCardGroupReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenDelCardGroupReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenDelCardGroupReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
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
		if (GroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GroupId);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenDelCardGroupReq _1)
	{
		if (_1 != null)
		{
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				GroupId = _1.ReadInt32();
			}
		}
	}
}
