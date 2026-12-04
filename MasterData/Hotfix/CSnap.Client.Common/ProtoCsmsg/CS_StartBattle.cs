using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class CS_StartBattle : IMessage<CS_StartBattle>, IMessage, IEquatable<CS_StartBattle>, IDeepCloneable<CS_StartBattle>
{
	private static readonly MessageParser<CS_StartBattle> _parser = new MessageParser<CS_StartBattle>(() => new CS_StartBattle());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdFieldNumber = 1;

	private uint roomId_;

	public const int ParamsFieldNumber = 2;

	private StartBattleParam params_;

	public const int FillAiFieldNumber = 3;

	private bool fillAi_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_StartBattle> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint RoomId
	{
		get
		{
			return roomId_;
		}
		set
		{
			roomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StartBattleParam Params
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
	public bool FillAi
	{
		get
		{
			return fillAi_;
		}
		set
		{
			fillAi_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_StartBattle()
	{
	}

	[DebuggerNonUserCode]
	public CS_StartBattle(CS_StartBattle other)
		: this()
	{
		roomId_ = other.roomId_;
		params_ = ((other.params_ != null) ? other.params_.Clone() : null);
		fillAi_ = other.fillAi_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_StartBattle Clone()
	{
		return new CS_StartBattle(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_StartBattle);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_StartBattle other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (!object.Equals(Params, other.Params))
		{
			return false;
		}
		if (FillAi != other.FillAi)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (params_ != null)
		{
			num ^= Params.GetHashCode();
		}
		if (FillAi)
		{
			num ^= FillAi.GetHashCode();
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
		if (RoomId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(RoomId);
		}
		if (params_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Params);
		}
		if (FillAi)
		{
			output.WriteRawTag(24);
			output.WriteBool(FillAi);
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
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RoomId);
		}
		if (params_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Params);
		}
		if (FillAi)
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
	public void MergeFrom(CS_StartBattle other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoomId != 0)
		{
			RoomId = other.RoomId;
		}
		if (other.params_ != null)
		{
			if (params_ == null)
			{
				Params = new StartBattleParam();
			}
			Params.MergeFrom(other.Params);
		}
		if (other.FillAi)
		{
			FillAi = other.FillAi;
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
			case 8u:
				RoomId = input.ReadUInt32();
				break;
			case 18u:
				if (params_ == null)
				{
					Params = new StartBattleParam();
				}
				input.ReadMessage(Params);
				break;
			case 24u:
				FillAi = input.ReadBool();
				break;
			}
		}
	}
}
