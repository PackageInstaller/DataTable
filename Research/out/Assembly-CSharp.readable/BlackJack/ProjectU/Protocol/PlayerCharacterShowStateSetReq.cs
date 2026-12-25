using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerCharacterShowStateSetReq : IMessage<PlayerCharacterShowStateSetReq>, IMessage, IEquatable<PlayerCharacterShowStateSetReq>, IDeepCloneable<PlayerCharacterShowStateSetReq>
{
	private static readonly MessageParser<PlayerCharacterShowStateSetReq> _parser = new MessageParser<PlayerCharacterShowStateSetReq>(() => new PlayerCharacterShowStateSetReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterShowSwitchStatesFieldNumber = 1;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_CharacterShowSwitchStates_codec = FieldCodec.ForMessage(10u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates_ = new RepeatedField<ProInt2BoolPair>();

	[DebuggerNonUserCode]
	public static MessageParser<PlayerCharacterShowStateSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> CharacterShowSwitchStates => CharacterShowSwitchStates_;

	[DebuggerNonUserCode]
	public PlayerCharacterShowStateSetReq()
	{
	}

	[DebuggerNonUserCode]
	public PlayerCharacterShowStateSetReq(PlayerCharacterShowStateSetReq p1)
		: this()
	{
		CharacterShowSwitchStates_ = p1.CharacterShowSwitchStates_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerCharacterShowStateSetReq Clone()
	{
		return new PlayerCharacterShowStateSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerCharacterShowStateSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerCharacterShowStateSetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		num += CharacterShowSwitchStates_.CalculateSize(_repeated_CharacterShowSwitchStates_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerCharacterShowStateSetReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CharacterShowSwitchStates_.AddEntriesFrom(p1, _repeated_CharacterShowSwitchStates_codec);
			}
		}
	}
}
