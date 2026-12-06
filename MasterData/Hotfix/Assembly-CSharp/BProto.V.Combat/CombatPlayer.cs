using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class CombatPlayer : IMessage<CombatPlayer>, IMessage, IEquatable<CombatPlayer>, IDeepCloneable<CombatPlayer>
{
	private static readonly MessageParser<CombatPlayer> _parser = new MessageParser<CombatPlayer>(() => new CombatPlayer());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 2;

	private int userId_;

	public const int PlayerDataFieldNumber = 4;

	private ByteString playerData_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<CombatPlayer> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ByteString PlayerData
	{
		get
		{
			return playerData_;
		}
		set
		{
			playerData_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CombatPlayer()
	{
	}

	[DebuggerNonUserCode]
	public CombatPlayer(CombatPlayer other)
		: this()
	{
		userId_ = other.userId_;
		playerData_ = other.playerData_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CombatPlayer Clone()
	{
		return new CombatPlayer(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CombatPlayer);
	}

	[DebuggerNonUserCode]
	public bool Equals(CombatPlayer other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (PlayerData != other.PlayerData)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (PlayerData.Length != 0)
		{
			num ^= PlayerData.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(UserId);
		}
		if (PlayerData.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteBytes(PlayerData);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserId);
		}
		if (PlayerData.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(PlayerData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CombatPlayer other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.PlayerData.Length != 0)
			{
				PlayerData = other.PlayerData;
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
			case 16u:
				UserId = input.ReadInt32();
				break;
			case 34u:
				PlayerData = input.ReadBytes();
				break;
			}
		}
	}
}
