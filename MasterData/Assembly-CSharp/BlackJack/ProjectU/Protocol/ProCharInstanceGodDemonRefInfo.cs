using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharInstanceGodDemonRefInfo : IMessage<ProCharInstanceGodDemonRefInfo>, IMessage, IEquatable<ProCharInstanceGodDemonRefInfo>, IDeepCloneable<ProCharInstanceGodDemonRefInfo>
{
	private static readonly MessageParser<ProCharInstanceGodDemonRefInfo> _parser = new MessageParser<ProCharInstanceGodDemonRefInfo>(() => new ProCharInstanceGodDemonRefInfo());

	private UnknownFieldSet _unknownFields;

	public const int GodDemonAttackLinksFieldNumber = 1;

	private static readonly FieldCodec<ProCharInstanceGodDemonSlotInfo> _repeated_GodDemonAttackLinks_codec = FieldCodec.ForMessage(10u, ProCharInstanceGodDemonSlotInfo.Parser);

	private readonly RepeatedField<ProCharInstanceGodDemonSlotInfo> GodDemonAttackLinks_ = new RepeatedField<ProCharInstanceGodDemonSlotInfo>();

	public const int GodDemonDefendLinksFieldNumber = 2;

	private static readonly FieldCodec<ProCharInstanceGodDemonSlotInfo> _repeated_GodDemonDefendLinks_codec = FieldCodec.ForMessage(18u, ProCharInstanceGodDemonSlotInfo.Parser);

	private readonly RepeatedField<ProCharInstanceGodDemonSlotInfo> GodDemonDefendLinks_ = new RepeatedField<ProCharInstanceGodDemonSlotInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCharInstanceGodDemonRefInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharInstanceGodDemonSlotInfo> GodDemonAttackLinks => GodDemonAttackLinks_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharInstanceGodDemonSlotInfo> GodDemonDefendLinks => GodDemonDefendLinks_;

	[DebuggerNonUserCode]
	public ProCharInstanceGodDemonRefInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharInstanceGodDemonRefInfo(ProCharInstanceGodDemonRefInfo p1)
		: this()
	{
		GodDemonAttackLinks_ = p1.GodDemonAttackLinks_.Clone();
		GodDemonDefendLinks_ = p1.GodDemonDefendLinks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharInstanceGodDemonRefInfo Clone()
	{
		return new ProCharInstanceGodDemonRefInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharInstanceGodDemonRefInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharInstanceGodDemonRefInfo p1)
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
	public void MergeFrom(ProCharInstanceGodDemonRefInfo p1)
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
