using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerLostRewardRetrievalReq : IMessage<PlayerLostRewardRetrievalReq>, IMessage, IEquatable<PlayerLostRewardRetrievalReq>, IDeepCloneable<PlayerLostRewardRetrievalReq>
{
	private static readonly MessageParser<PlayerLostRewardRetrievalReq> _parser = new MessageParser<PlayerLostRewardRetrievalReq>(() => new PlayerLostRewardRetrievalReq());

	private UnknownFieldSet _unknownFields;

	public const int IsPayFieldNumber = 1;

	private bool IsPay_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerLostRewardRetrievalReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsPay
	{
		get
		{
			return IsPay_;
		}
		set
		{
			IsPay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PlayerLostRewardRetrievalReq()
	{
	}

	[DebuggerNonUserCode]
	public PlayerLostRewardRetrievalReq(PlayerLostRewardRetrievalReq p1)
		: this()
	{
		IsPay_ = p1.IsPay_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerLostRewardRetrievalReq Clone()
	{
		return new PlayerLostRewardRetrievalReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerLostRewardRetrievalReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerLostRewardRetrievalReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsPay != p1.IsPay)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsPay)
		{
			num ^= IsPay.GetHashCode();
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
		if (IsPay)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsPay);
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
		if (IsPay)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerLostRewardRetrievalReq p1)
	{
		if (p1 != null)
		{
			if (p1.IsPay)
			{
				IsPay = p1.IsPay;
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
				IsPay = p1.ReadBool();
			}
		}
	}
}
