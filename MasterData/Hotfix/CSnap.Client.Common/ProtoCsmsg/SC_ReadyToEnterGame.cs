using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ReadyToEnterGame : IMessage<SC_ReadyToEnterGame>, IMessage, IEquatable<SC_ReadyToEnterGame>, IDeepCloneable<SC_ReadyToEnterGame>
{
	private static readonly MessageParser<SC_ReadyToEnterGame> _parser = new MessageParser<SC_ReadyToEnterGame>(() => new SC_ReadyToEnterGame());

	private UnknownFieldSet _unknownFields;

	public const int EnterGameTimeFieldNumber = 2;

	private long enterGameTime_;

	public const int TeammateTroopFieldNumber = 3;

	private static readonly FieldCodec<UserReadyEnterBattleInfo> _repeated_teammateTroop_codec = FieldCodec.ForMessage(26u, UserReadyEnterBattleInfo.Parser);

	private readonly RepeatedField<UserReadyEnterBattleInfo> teammateTroop_ = new RepeatedField<UserReadyEnterBattleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReadyToEnterGame> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleBanPickReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long EnterGameTime
	{
		get
		{
			return enterGameTime_;
		}
		set
		{
			enterGameTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserReadyEnterBattleInfo> TeammateTroop => teammateTroop_;

	[DebuggerNonUserCode]
	public SC_ReadyToEnterGame()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReadyToEnterGame(SC_ReadyToEnterGame other)
		: this()
	{
		enterGameTime_ = other.enterGameTime_;
		teammateTroop_ = other.teammateTroop_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReadyToEnterGame Clone()
	{
		return new SC_ReadyToEnterGame(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReadyToEnterGame);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReadyToEnterGame other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EnterGameTime != other.EnterGameTime)
		{
			return false;
		}
		if (!teammateTroop_.Equals(other.teammateTroop_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EnterGameTime != 0L)
		{
			num ^= EnterGameTime.GetHashCode();
		}
		num ^= teammateTroop_.GetHashCode();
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
		if (EnterGameTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(EnterGameTime);
		}
		teammateTroop_.WriteTo(output, _repeated_teammateTroop_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EnterGameTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EnterGameTime);
		}
		num += teammateTroop_.CalculateSize(_repeated_teammateTroop_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ReadyToEnterGame other)
	{
		if (other != null)
		{
			if (other.EnterGameTime != 0L)
			{
				EnterGameTime = other.EnterGameTime;
			}
			teammateTroop_.Add(other.teammateTroop_);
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
				EnterGameTime = input.ReadInt64();
				break;
			case 26u:
				teammateTroop_.AddEntriesFrom(input, _repeated_teammateTroop_codec);
				break;
			}
		}
	}
}
