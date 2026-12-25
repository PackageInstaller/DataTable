using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommand : IMessage<ProRawBattleCommand>, IMessage, IEquatable<ProRawBattleCommand>, IDeepCloneable<ProRawBattleCommand>
{
	private static readonly MessageParser<ProRawBattleCommand> _parser = new MessageParser<ProRawBattleCommand>(() => new ProRawBattleCommand());

	private UnknownFieldSet _unknownFields;

	public const int CommandIdFieldNumber = 1;

	private int CommandId_;

	public const int CommandBodyFieldNumber = 2;

	private ByteString CommandBody_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommand> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(232);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CommandId
	{
		get
		{
			return CommandId_;
		}
		set
		{
			CommandId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ByteString CommandBody
	{
		get
		{
			return CommandBody_;
		}
		set
		{
			CommandBody_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommand()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommand(ProRawBattleCommand p1)
		: this()
	{
		CommandId_ = p1.CommandId_;
		CommandBody_ = p1.CommandBody_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommand Clone()
	{
		return new ProRawBattleCommand(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommand);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommand p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CommandId != p1.CommandId)
		{
			return false;
		}
		if (CommandBody != p1.CommandBody)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CommandId != 0)
		{
			num ^= CommandId.GetHashCode();
		}
		if (CommandBody.Length != 0)
		{
			num ^= CommandBody.GetHashCode();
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
		if (CommandId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CommandId);
		}
		if (CommandBody.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteBytes(CommandBody);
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
		if (CommandId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommandId);
		}
		if (CommandBody.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(CommandBody);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommand p1)
	{
		if (p1 != null)
		{
			if (p1.CommandId != 0)
			{
				CommandId = p1.CommandId;
			}
			if (p1.CommandBody.Length != 0)
			{
				CommandBody = p1.CommandBody;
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
				CommandId = p1.ReadInt32();
				break;
			case 18u:
				CommandBody = p1.ReadBytes();
				break;
			}
		}
	}
}
