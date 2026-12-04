using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDsamsg;

public sealed class stb_create_room : IMessage<stb_create_room>, IMessage, IEquatable<stb_create_room>, IDeepCloneable<stb_create_room>
{
	private static readonly MessageParser<stb_create_room> _parser = new MessageParser<stb_create_room>(() => new stb_create_room());

	private UnknownFieldSet _unknownFields;

	public const int MapIdFieldNumber = 1;

	private int mapId_;

	public const int BattleIdFieldNumber = 2;

	private int battleId_;

	public const int ExtendModeIdFieldNumber = 3;

	private int extendModeId_;

	[DebuggerNonUserCode]
	public static MessageParser<stb_create_room> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtendModeId
	{
		get
		{
			return extendModeId_;
		}
		set
		{
			extendModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public stb_create_room()
	{
	}

	[DebuggerNonUserCode]
	public stb_create_room(stb_create_room other)
		: this()
	{
		mapId_ = other.mapId_;
		battleId_ = other.battleId_;
		extendModeId_ = other.extendModeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public stb_create_room Clone()
	{
		return new stb_create_room(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as stb_create_room);
	}

	[DebuggerNonUserCode]
	public bool Equals(stb_create_room other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (ExtendModeId != other.ExtendModeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (ExtendModeId != 0)
		{
			num ^= ExtendModeId.GetHashCode();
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
		if (MapId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(MapId);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(BattleId);
		}
		if (ExtendModeId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ExtendModeId);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (ExtendModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtendModeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(stb_create_room other)
	{
		if (other != null)
		{
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
			}
			if (other.ExtendModeId != 0)
			{
				ExtendModeId = other.ExtendModeId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				MapId = input.ReadInt32();
				break;
			case 16u:
				BattleId = input.ReadInt32();
				break;
			case 24u:
				ExtendModeId = input.ReadInt32();
				break;
			}
		}
	}
}
