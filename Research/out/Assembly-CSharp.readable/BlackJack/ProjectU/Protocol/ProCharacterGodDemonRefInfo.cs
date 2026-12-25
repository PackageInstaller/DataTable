using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterGodDemonRefInfo : IMessage<ProCharacterGodDemonRefInfo>, IMessage, IEquatable<ProCharacterGodDemonRefInfo>, IDeepCloneable<ProCharacterGodDemonRefInfo>
{
	private static readonly MessageParser<ProCharacterGodDemonRefInfo> _parser = new MessageParser<ProCharacterGodDemonRefInfo>(() => new ProCharacterGodDemonRefInfo());

	private UnknownFieldSet _unknownFields;

	public const int GodDemonAttackLinksFieldNumber = 1;

	private static readonly FieldCodec<ProCharacterGodDemonSlotInfo> _repeated_GodDemonAttackLinks_codec = FieldCodec.ForMessage(10u, ProCharacterGodDemonSlotInfo.Parser);

	private readonly RepeatedField<ProCharacterGodDemonSlotInfo> GodDemonAttackLinks_ = new RepeatedField<ProCharacterGodDemonSlotInfo>();

	public const int GodDemonDefendLinksFieldNumber = 2;

	private static readonly FieldCodec<ProCharacterGodDemonSlotInfo> _repeated_GodDemonDefendLinks_codec = FieldCodec.ForMessage(18u, ProCharacterGodDemonSlotInfo.Parser);

	private readonly RepeatedField<ProCharacterGodDemonSlotInfo> GodDemonDefendLinks_ = new RepeatedField<ProCharacterGodDemonSlotInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterGodDemonRefInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterGodDemonSlotInfo> GodDemonAttackLinks => GodDemonAttackLinks_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterGodDemonSlotInfo> GodDemonDefendLinks => GodDemonDefendLinks_;

	[DebuggerNonUserCode]
	public ProCharacterGodDemonRefInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterGodDemonRefInfo(ProCharacterGodDemonRefInfo p1)
		: this()
	{
		GodDemonAttackLinks_ = p1.GodDemonAttackLinks_.Clone();
		GodDemonDefendLinks_ = p1.GodDemonDefendLinks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterGodDemonRefInfo Clone()
	{
		return new ProCharacterGodDemonRefInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterGodDemonRefInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterGodDemonRefInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!GodDemonAttackLinks_.Equals(p1.GodDemonAttackLinks_))
		{
			return false;
		}
		if (!GodDemonDefendLinks_.Equals(p1.GodDemonDefendLinks_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GodDemonAttackLinks_.GetHashCode();
		num ^= GodDemonDefendLinks_.GetHashCode();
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
		GodDemonAttackLinks_.WriteTo(p1, _repeated_GodDemonAttackLinks_codec);
		GodDemonDefendLinks_.WriteTo(p1, _repeated_GodDemonDefendLinks_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GodDemonAttackLinks_.CalculateSize(_repeated_GodDemonAttackLinks_codec);
		num += GodDemonDefendLinks_.CalculateSize(_repeated_GodDemonDefendLinks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterGodDemonRefInfo p1)
	{
		if (p1 != null)
		{
			GodDemonAttackLinks_.Add(p1.GodDemonAttackLinks_);
			GodDemonDefendLinks_.Add(p1.GodDemonDefendLinks_);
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
			case 10u:
				GodDemonAttackLinks_.AddEntriesFrom(p1, _repeated_GodDemonAttackLinks_codec);
				break;
			case 18u:
				GodDemonDefendLinks_.AddEntriesFrom(p1, _repeated_GodDemonDefendLinks_codec);
				break;
			}
		}
	}
}
