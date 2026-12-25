using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSixXuanXuChallengeRecordInfo : IMessage<ProSixXuanXuChallengeRecordInfo>, IMessage, IEquatable<ProSixXuanXuChallengeRecordInfo>, IDeepCloneable<ProSixXuanXuChallengeRecordInfo>
{
	private static readonly MessageParser<ProSixXuanXuChallengeRecordInfo> _parser = new MessageParser<ProSixXuanXuChallengeRecordInfo>(() => new ProSixXuanXuChallengeRecordInfo());

	private UnknownFieldSet _unknownFields;

	public const int DamageFieldNumber = 1;

	private int Damage_;

	public const int CharInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(18u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int EquippedTalismanIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_EquippedTalismanIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> EquippedTalismanIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSixXuanXuChallengeRecordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Damage
	{
		get
		{
			return Damage_;
		}
		set
		{
			Damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EquippedTalismanIds => EquippedTalismanIds_;

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordInfo(ProSixXuanXuChallengeRecordInfo p1)
		: this()
	{
		Damage_ = p1.Damage_;
		CharInfos_ = p1.CharInfos_.Clone();
		EquippedTalismanIds_ = p1.EquippedTalismanIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordInfo Clone()
	{
		return new ProSixXuanXuChallengeRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSixXuanXuChallengeRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuChallengeRecordInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (!EquippedTalismanIds_.Equals(p1.EquippedTalismanIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		num ^= CharInfos_.GetHashCode();
		num ^= EquippedTalismanIds_.GetHashCode();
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
		if (Damage != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Damage);
		}
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		EquippedTalismanIds_.WriteTo(p1, _repeated_EquippedTalismanIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		num += EquippedTalismanIds_.CalculateSize(_repeated_EquippedTalismanIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSixXuanXuChallengeRecordInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Damage != 0)
			{
				Damage = p1.Damage;
			}
			CharInfos_.Add(p1.CharInfos_);
			EquippedTalismanIds_.Add(p1.EquippedTalismanIds_);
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
				Damage = p1.ReadInt32();
				break;
			case 18u:
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			case 24u:
			case 26u:
				EquippedTalismanIds_.AddEntriesFrom(p1, _repeated_EquippedTalismanIds_codec);
				break;
			}
		}
	}
}
