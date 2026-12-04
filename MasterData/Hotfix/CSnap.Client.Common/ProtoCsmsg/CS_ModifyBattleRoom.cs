using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class CS_ModifyBattleRoom : IMessage<CS_ModifyBattleRoom>, IMessage, IEquatable<CS_ModifyBattleRoom>, IDeepCloneable<CS_ModifyBattleRoom>
{
	private static readonly MessageParser<CS_ModifyBattleRoom> _parser = new MessageParser<CS_ModifyBattleRoom>(() => new CS_ModifyBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int ParamsFieldNumber = 8;

	private CreateRoomParam params_;

	public const int InvalidParseCodeFieldNumber = 10;

	private ErrorCode invalidParseCode_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ModifyBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public CreateRoomParam Params
	{
		get
		{
			return params_;
		}
		set
		{
			params_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ErrorCode InvalidParseCode
	{
		get
		{
			return invalidParseCode_;
		}
		set
		{
			invalidParseCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ModifyBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public CS_ModifyBattleRoom(CS_ModifyBattleRoom other)
		: this()
	{
		params_ = ((other.params_ != null) ? other.params_.Clone() : null);
		invalidParseCode_ = other.invalidParseCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ModifyBattleRoom Clone()
	{
		return new CS_ModifyBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ModifyBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ModifyBattleRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Params, other.Params))
		{
			return false;
		}
		if (InvalidParseCode != other.InvalidParseCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (params_ != null)
		{
			num ^= Params.GetHashCode();
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num ^= InvalidParseCode.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (params_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(Params);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			output.WriteRawTag(80);
			output.WriteEnum((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (params_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Params);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ModifyBattleRoom other)
	{
		if (other == null)
		{
			return;
		}
		if (other.params_ != null)
		{
			if (params_ == null)
			{
				Params = new CreateRoomParam();
			}
			Params.MergeFrom(other.Params);
		}
		if (other.InvalidParseCode != ErrorCode.Success)
		{
			InvalidParseCode = other.InvalidParseCode;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 66u:
				if (params_ == null)
				{
					Params = new CreateRoomParam();
				}
				input.ReadMessage(Params);
				break;
			case 80u:
				InvalidParseCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
