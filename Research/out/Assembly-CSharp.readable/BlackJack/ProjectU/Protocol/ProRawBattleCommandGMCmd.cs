using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandGMCmd : IMessage<ProRawBattleCommandGMCmd>, IMessage, IEquatable<ProRawBattleCommandGMCmd>, IDeepCloneable<ProRawBattleCommandGMCmd>
{
	private static readonly MessageParser<ProRawBattleCommandGMCmd> _parser = new MessageParser<ProRawBattleCommandGMCmd>(() => new ProRawBattleCommandGMCmd());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int StrCmdFieldNumber = 2;

	private string StrCmd_ = "";

	public const int FightStepFieldNumber = 3;

	private int FightStep_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandGMCmd> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(35);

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
	public string StrCmd
	{
		get
		{
			return StrCmd_;
		}
		set
		{
			StrCmd_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int FightStep
	{
		get
		{
			return FightStep_;
		}
		set
		{
			FightStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGMCmd()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGMCmd(ProRawBattleCommandGMCmd p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		StrCmd_ = p1.StrCmd_;
		FightStep_ = p1.FightStep_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGMCmd Clone()
	{
		return new ProRawBattleCommandGMCmd(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandGMCmd);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandGMCmd p1)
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
		if (StrCmd != p1.StrCmd)
		{
			return false;
		}
		if (FightStep != p1.FightStep)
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
		if (StrCmd.Length != 0)
		{
			num ^= StrCmd.GetHashCode();
		}
		if (FightStep != 0)
		{
			num ^= FightStep.GetHashCode();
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
		if (StrCmd.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(StrCmd);
		}
		if (FightStep != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FightStep);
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
		if (StrCmd.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StrCmd);
		}
		if (FightStep != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightStep);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandGMCmd p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.StrCmd.Length != 0)
			{
				StrCmd = p1.StrCmd;
			}
			if (p1.FightStep != 0)
			{
				FightStep = p1.FightStep;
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
			case 18u:
				StrCmd = p1.ReadString();
				break;
			case 24u:
				FightStep = p1.ReadInt32();
				break;
			}
		}
	}
}
