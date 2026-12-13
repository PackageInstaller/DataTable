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
	public ProRawBattleCommand(ProRawBattleCommand _1)
		: this()
	{
		CommandId_ = _1.CommandId_;
		CommandBody_ = _1.CommandBody_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommand Clone()
	{
		return new ProRawBattleCommand(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommand);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommand _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CommandId != _1.CommandId)
		{
			return false;
		}
		if (CommandBody != _1.CommandBody)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CommandId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CommandId);
		}
		if (CommandBody.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteBytes(CommandBody);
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
	public void MergeFrom(ProRawBattleCommand _1)
	{
		if (_1 != null)
		{
			if (_1.CommandId != 0)
			{
				CommandId = _1.CommandId;
			}
			if (_1.CommandBody.Length != 0)
			{
				CommandBody = _1.CommandBody;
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
				CommandId = _1.ReadInt32();
				break;
			case 18u:
				CommandBody = _1.ReadBytes();
				break;
			}
		}
	}
}
