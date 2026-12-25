using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HeadBattleShowSetReq : IMessage<HeadBattleShowSetReq>, IMessage, IEquatable<HeadBattleShowSetReq>, IDeepCloneable<HeadBattleShowSetReq>
{
	private static readonly MessageParser<HeadBattleShowSetReq> _parser = new MessageParser<HeadBattleShowSetReq>(() => new HeadBattleShowSetReq());

	private UnknownFieldSet _unknownFields;

	public const int HeadPortraitIdFieldNumber = 1;

	private int HeadPortraitId_;

	[DebuggerNonUserCode]
	public static MessageParser<HeadBattleShowSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HeadPortraitId
	{
		get
		{
			return HeadPortraitId_;
		}
		set
		{
			HeadPortraitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HeadBattleShowSetReq()
	{
	}

	[DebuggerNonUserCode]
	public HeadBattleShowSetReq(HeadBattleShowSetReq p1)
		: this()
	{
		HeadPortraitId_ = p1.HeadPortraitId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HeadBattleShowSetReq Clone()
	{
		return new HeadBattleShowSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HeadBattleShowSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HeadBattleShowSetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (HeadPortraitId != p1.HeadPortraitId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HeadPortraitId != 0)
		{
			num ^= HeadPortraitId.GetHashCode();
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
		if (HeadPortraitId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(HeadPortraitId);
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
		if (HeadPortraitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadPortraitId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HeadBattleShowSetReq p1)
	{
		if (p1 != null)
		{
			if (p1.HeadPortraitId != 0)
			{
				HeadPortraitId = p1.HeadPortraitId;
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
				HeadPortraitId = p1.ReadInt32();
			}
		}
	}
}
