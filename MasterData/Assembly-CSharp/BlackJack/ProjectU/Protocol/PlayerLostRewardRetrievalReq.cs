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
	public PlayerLostRewardRetrievalReq(PlayerLostRewardRetrievalReq _1)
		: this()
	{
		IsPay_ = _1.IsPay_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerLostRewardRetrievalReq Clone()
	{
		return new PlayerLostRewardRetrievalReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayerLostRewardRetrievalReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerLostRewardRetrievalReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsPay != _1.IsPay)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (IsPay)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsPay);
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
	public void MergeFrom(PlayerLostRewardRetrievalReq _1)
	{
		if (_1 != null)
		{
			if (_1.IsPay)
			{
				IsPay = _1.IsPay;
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
				IsPay = _1.ReadBool();
			}
		}
	}
}
