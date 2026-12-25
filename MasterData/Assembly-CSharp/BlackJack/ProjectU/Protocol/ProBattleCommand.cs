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
	public ProBattleCommand(ProBattleCommand p1)
		: this()
	{
		StepNum_ = p1.StepNum_;
		rawBattleCommand_ = ((p1.rawBattleCommand_ != null) ? p1.rawBattleCommand_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleCommand Clone()
	{
		return new ProBattleCommand(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleCommand);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleCommand p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StepNum != p1.StepNum)
		{
			return false;
		}
		if (!object.Equals(rawBattleCommand, p1.rawBattleCommand))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (StepNum != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StepNum);
		}
		if (rawBattleCommand_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(rawBattleCommand);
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
	public void MergeFrom(ProBattleCommand p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.StepNum != 0)
		{
			StepNum = p1.StepNum;
		}
		if (p1.rawBattleCommand_ != null)
		{
			if (rawBattleCommand_ == null)
			{
				rawBattleCommand_ = new ProRawBattleCommand();
			}
			rawBattleCommand.MergeFrom(p1.rawBattleCommand);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				StepNum = p1.ReadInt32();
				break;
			case 18u:
				if (rawBattleCommand_ == null)
				{
					rawBattleCommand_ = new ProRawBattleCommand();
				}
				p1.ReadMessage(rawBattleCommand_);
				break;
			}
		}
	}
}
