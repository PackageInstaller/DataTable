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
	public ProRawBattleCommandGiveUp(ProRawBattleCommandGiveUp p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		GiveUpType_ = p1.GiveUpType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGiveUp Clone()
	{
		return new ProRawBattleCommandGiveUp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandGiveUp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandGiveUp p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (GiveUpType != p1.GiveUpType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (GiveUpType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GiveUpType);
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
	public void MergeFrom(ProRawBattleCommandGiveUp p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.GiveUpType != 0)
			{
				GiveUpType = p1.GiveUpType;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
				GiveUpType = p1.ReadInt32();
				break;
			}
		}
	}
}
