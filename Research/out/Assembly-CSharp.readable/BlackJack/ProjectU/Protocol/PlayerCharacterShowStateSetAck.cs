using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerCharacterShowStateSetAck : IMessage<PlayerCharacterShowStateSetAck>, IMessage, IEquatable<PlayerCharacterShowStateSetAck>, IDeepCloneable<PlayerCharacterShowStateSetAck>
{
	private static readonly MessageParser<PlayerCharacterShowStateSetAck> _parser = new MessageParser<PlayerCharacterShowStateSetAck>(() => new PlayerCharacterShowStateSetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterShowSwitchStatesFieldNumber = 2;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_CharacterShowSwitchStates_codec = FieldCodec.ForMessage(18u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates_ = new RepeatedField<ProInt2BoolPair>();

	[DebuggerNonUserCode]
	public static MessageParser<PlayerCharacterShowStateSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates => CharacterShowSwitchStates_;

	[DebuggerNonUserCode]
	public PlayerCharacterShowStateSetAck()
	{
	}

	[DebuggerNonUserCode]
	public PlayerCharacterShowStateSetAck(PlayerCharacterShowStateSetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterShowSwitchStates_ = p1.CharacterShowSwitchStates_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerCharacterShowStateSetAck Clone()
	{
		return new PlayerCharacterShowStateSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerCharacterShowStateSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerCharacterShowStateSetAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!CharacterShowSwitchStates_.Equals(p1.CharacterShowSwitchStates_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= CharacterShowSwitchStates_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		CharacterShowSwitchStates_.WriteTo(p1, _repeated_CharacterShowSwitchStates_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += CharacterShowSwitchStates_.CalculateSize(_repeated_CharacterShowSwitchStates_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerCharacterShowStateSetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			CharacterShowSwitchStates_.Add(p1.CharacterShowSwitchStates_);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				CharacterShowSwitchStates_.AddEntriesFrom(p1, _repeated_CharacterShowSwitchStates_codec);
				break;
			}
		}
	}
}
