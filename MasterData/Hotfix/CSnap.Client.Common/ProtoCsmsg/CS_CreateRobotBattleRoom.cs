using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class CS_CreateRobotBattleRoom : IMessage<CS_CreateRobotBattleRoom>, IMessage, IEquatable<CS_CreateRobotBattleRoom>, IDeepCloneable<CS_CreateRobotBattleRoom>
{
	private static readonly MessageParser<CS_CreateRobotBattleRoom> _parser = new MessageParser<CS_CreateRobotBattleRoom>(() => new CS_CreateRobotBattleRoom());

	private UnknownFieldSet _unknownFields;

	public const int ParamsFieldNumber = 1;

	private CreateRoomParam params_;

	public const int BattleInfoFieldNumber = 2;

	private UserBattleInfo battleInfo_;

	public const int RobotTroopsFieldNumber = 3;

	private static readonly FieldCodec<UserTroop> _repeated_robotTroops_codec = FieldCodec.ForMessage(26u, UserTroop.Parser);

	private readonly RepeatedField<UserTroop> robotTroops_ = new RepeatedField<UserTroop>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_CreateRobotBattleRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(50);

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
	public UserBattleInfo BattleInfo
	{
		get
		{
			return battleInfo_;
		}
		set
		{
			battleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserTroop> RobotTroops => robotTroops_;

	[DebuggerNonUserCode]
	public CS_CreateRobotBattleRoom()
	{
	}

	[DebuggerNonUserCode]
	public CS_CreateRobotBattleRoom(CS_CreateRobotBattleRoom other)
		: this()
	{
		params_ = ((other.params_ != null) ? other.params_.Clone() : null);
		battleInfo_ = ((other.battleInfo_ != null) ? other.battleInfo_.Clone() : null);
		robotTroops_ = other.robotTroops_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_CreateRobotBattleRoom Clone()
	{
		return new CS_CreateRobotBattleRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_CreateRobotBattleRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_CreateRobotBattleRoom other)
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
		if (!object.Equals(BattleInfo, other.BattleInfo))
		{
			return false;
		}
		if (!robotTroops_.Equals(other.robotTroops_))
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
		if (battleInfo_ != null)
		{
			num ^= BattleInfo.GetHashCode();
		}
		num ^= robotTroops_.GetHashCode();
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
			output.WriteRawTag(10);
			output.WriteMessage(Params);
		}
		if (battleInfo_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(BattleInfo);
		}
		robotTroops_.WriteTo(output, _repeated_robotTroops_codec);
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
		if (battleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleInfo);
		}
		num += robotTroops_.CalculateSize(_repeated_robotTroops_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_CreateRobotBattleRoom other)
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
		if (other.battleInfo_ != null)
		{
			if (battleInfo_ == null)
			{
				BattleInfo = new UserBattleInfo();
			}
			BattleInfo.MergeFrom(other.BattleInfo);
		}
		robotTroops_.Add(other.robotTroops_);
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
			case 10u:
				if (params_ == null)
				{
					Params = new CreateRoomParam();
				}
				input.ReadMessage(Params);
				break;
			case 18u:
				if (battleInfo_ == null)
				{
					BattleInfo = new UserBattleInfo();
				}
				input.ReadMessage(BattleInfo);
				break;
			case 26u:
				robotTroops_.AddEntriesFrom(input, _repeated_robotTroops_codec);
				break;
			}
		}
	}
}
