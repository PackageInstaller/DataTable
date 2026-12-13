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
	public HeadBattleShowSetReq(HeadBattleShowSetReq _1)
		: this()
	{
		HeadPortraitId_ = _1.HeadPortraitId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HeadBattleShowSetReq Clone()
	{
		return new HeadBattleShowSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HeadBattleShowSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HeadBattleShowSetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HeadPortraitId != _1.HeadPortraitId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (HeadPortraitId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HeadPortraitId);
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
	public void MergeFrom(HeadBattleShowSetReq _1)
	{
		if (_1 != null)
		{
			if (_1.HeadPortraitId != 0)
			{
				HeadPortraitId = _1.HeadPortraitId;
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
				HeadPortraitId = _1.ReadInt32();
			}
		}
	}
}
