using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class COMBAT_SC_Login : IMessage<COMBAT_SC_Login>, IMessage, IEquatable<COMBAT_SC_Login>, IDeepCloneable<COMBAT_SC_Login>
{
	private static readonly MessageParser<COMBAT_SC_Login> _parser = new MessageParser<COMBAT_SC_Login>(() => new COMBAT_SC_Login());

	private UnknownFieldSet _unknownFields;

	public const int RandomSeedFieldNumber = 1;

	private int randomSeed_;

	public const int SerialBaseFieldNumber = 2;

	private uint serialBase_;

	public const int ServerTimeFieldNumber = 3;

	private long serverTime_;

	public const int BossHpFieldNumber = 4;

	private int bossHp_;

	[DebuggerNonUserCode]
	public static MessageParser<COMBAT_SC_Login> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RandomSeed
	{
		get
		{
			return randomSeed_;
		}
		set
		{
			randomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint SerialBase
	{
		get
		{
			return serialBase_;
		}
		set
		{
			serialBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ServerTime
	{
		get
		{
			return serverTime_;
		}
		set
		{
			serverTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossHp
	{
		get
		{
			return bossHp_;
		}
		set
		{
			bossHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_Login()
	{
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_Login(COMBAT_SC_Login other)
		: this()
	{
		randomSeed_ = other.randomSeed_;
		serialBase_ = other.serialBase_;
		serverTime_ = other.serverTime_;
		bossHp_ = other.bossHp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_Login Clone()
	{
		return new COMBAT_SC_Login(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as COMBAT_SC_Login);
	}

	[DebuggerNonUserCode]
	public bool Equals(COMBAT_SC_Login other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RandomSeed != other.RandomSeed)
		{
			return false;
		}
		if (SerialBase != other.SerialBase)
		{
			return false;
		}
		if (ServerTime != other.ServerTime)
		{
			return false;
		}
		if (BossHp != other.BossHp)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (SerialBase != 0)
		{
			num ^= SerialBase.GetHashCode();
		}
		if (ServerTime != 0L)
		{
			num ^= ServerTime.GetHashCode();
		}
		if (BossHp != 0)
		{
			num ^= BossHp.GetHashCode();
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
		if (RandomSeed != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RandomSeed);
		}
		if (SerialBase != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(SerialBase);
		}
		if (ServerTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(ServerTime);
		}
		if (BossHp != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(BossHp);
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
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (SerialBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SerialBase);
		}
		if (ServerTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerTime);
		}
		if (BossHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COMBAT_SC_Login other)
	{
		if (other != null)
		{
			if (other.RandomSeed != 0)
			{
				RandomSeed = other.RandomSeed;
			}
			if (other.SerialBase != 0)
			{
				SerialBase = other.SerialBase;
			}
			if (other.ServerTime != 0L)
			{
				ServerTime = other.ServerTime;
			}
			if (other.BossHp != 0)
			{
				BossHp = other.BossHp;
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
				RandomSeed = input.ReadInt32();
				break;
			case 16u:
				SerialBase = input.ReadUInt32();
				break;
			case 24u:
				ServerTime = input.ReadInt64();
				break;
			case 32u:
				BossHp = input.ReadInt32();
				break;
			}
		}
	}
}
