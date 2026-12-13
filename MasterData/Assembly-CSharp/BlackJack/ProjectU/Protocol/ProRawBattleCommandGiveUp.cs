using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandGiveUp : IMessage<ProRawBattleCommandGiveUp>, IMessage, IEquatable<ProRawBattleCommandGiveUp>, IDeepCloneable<ProRawBattleCommandGiveUp>
{
	private static readonly MessageParser<ProRawBattleCommandGiveUp> _parser = new MessageParser<ProRawBattleCommandGiveUp>(() => new ProRawBattleCommandGiveUp());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int GiveUpTypeFieldNumber = 2;

	private int GiveUpType_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandGiveUp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiveUpType
	{
		get
		{
			return GiveUpType_;
		}
		set
		{
			GiveUpType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGiveUp()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGiveUp(ProRawBattleCommandGiveUp _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		GiveUpType_ = _1.GiveUpType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGiveUp Clone()
	{
		return new ProRawBattleCommandGiveUp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandGiveUp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandGiveUp _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (GiveUpType != _1.GiveUpType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (GiveUpType != 0)
		{
			num ^= GiveUpType.GetHashCode();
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
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (GiveUpType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GiveUpType);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (GiveUpType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiveUpType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandGiveUp _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.GiveUpType != 0)
			{
				GiveUpType = _1.GiveUpType;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
				GiveUpType = _1.ReadInt32();
				break;
			}
		}
	}
}
