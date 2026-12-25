using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class InnerForceRefinedStartReq : IMessage<InnerForceRefinedStartReq>, IMessage, IEquatable<InnerForceRefinedStartReq>, IDeepCloneable<InnerForceRefinedStartReq>
{
	private static readonly MessageParser<InnerForceRefinedStartReq> _parser = new MessageParser<InnerForceRefinedStartReq>(() => new InnerForceRefinedStartReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	[DebuggerNonUserCode]
	public static MessageParser<InnerForceRefinedStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(74);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedStartReq()
	{
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedStartReq(InnerForceRefinedStartReq p1)
		: this()
	{
		CharacterId_ = p1.CharacterId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedStartReq Clone()
	{
		return new InnerForceRefinedStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as InnerForceRefinedStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(InnerForceRefinedStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterId);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(InnerForceRefinedStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CharacterId = p1.ReadInt32();
			}
		}
	}
}
