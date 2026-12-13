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
	public ProRawBattleCommandGMCmd(ProRawBattleCommandGMCmd _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		StrCmd_ = _1.StrCmd_;
		FightStep_ = _1.FightStep_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGMCmd Clone()
	{
		return new ProRawBattleCommandGMCmd(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandGMCmd);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandGMCmd _1)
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
		if (StrCmd != _1.StrCmd)
		{
			return false;
		}
		if (FightStep != _1.FightStep)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (StrCmd.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(StrCmd);
		}
		if (FightStep != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FightStep);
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
	public void MergeFrom(ProRawBattleCommandGMCmd _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.StrCmd.Length != 0)
			{
				StrCmd = _1.StrCmd;
			}
			if (_1.FightStep != 0)
			{
				FightStep = _1.FightStep;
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
			case 18u:
				StrCmd = _1.ReadString();
				break;
			case 24u:
				FightStep = _1.ReadInt32();
				break;
			}
		}
	}
}
