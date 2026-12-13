using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleCommand : IMessage<ProBattleCommand>, IMessage, IEquatable<ProBattleCommand>, IDeepCloneable<ProBattleCommand>
{
	private static readonly MessageParser<ProBattleCommand> _parser = new MessageParser<ProBattleCommand>(() => new ProBattleCommand());

	private UnknownFieldSet _unknownFields;

	public const int StepNumFieldNumber = 1;

	private int StepNum_;

	public const int rawBattleCommandFieldNumber = 2;

	private ProRawBattleCommand rawBattleCommand_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleCommand> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(233);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StepNum
	{
		get
		{
			return StepNum_;
		}
		set
		{
			StepNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommand rawBattleCommand
	{
		get
		{
			return rawBattleCommand_;
		}
		set
		{
			rawBattleCommand_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleCommand()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleCommand(ProBattleCommand _1)
		: this()
	{
		StepNum_ = _1.StepNum_;
		rawBattleCommand_ = ((_1.rawBattleCommand_ != null) ? _1.rawBattleCommand_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleCommand Clone()
	{
		return new ProBattleCommand(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleCommand);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleCommand _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StepNum != _1.StepNum)
		{
			return false;
		}
		if (!object.Equals(rawBattleCommand, _1.rawBattleCommand))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StepNum != 0)
		{
			num ^= StepNum.GetHashCode();
		}
		if (rawBattleCommand_ != null)
		{
			num ^= rawBattleCommand.GetHashCode();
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
		if (StepNum != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StepNum);
		}
		if (rawBattleCommand_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(rawBattleCommand);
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
		if (StepNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepNum);
		}
		if (rawBattleCommand_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(rawBattleCommand);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleCommand _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.StepNum != 0)
		{
			StepNum = _1.StepNum;
		}
		if (_1.rawBattleCommand_ != null)
		{
			if (rawBattleCommand_ == null)
			{
				rawBattleCommand_ = new ProRawBattleCommand();
			}
			rawBattleCommand.MergeFrom(_1.rawBattleCommand);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				StepNum = _1.ReadInt32();
				break;
			case 18u:
				if (rawBattleCommand_ == null)
				{
					rawBattleCommand_ = new ProRawBattleCommand();
				}
				_1.ReadMessage(rawBattleCommand_);
				break;
			}
		}
	}
}
