using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaPublicBoxCharacterCustomInfo : IMessage<ProPeakArenaPublicBoxCharacterCustomInfo>, IMessage, IEquatable<ProPeakArenaPublicBoxCharacterCustomInfo>, IDeepCloneable<ProPeakArenaPublicBoxCharacterCustomInfo>
{
	private static readonly MessageParser<ProPeakArenaPublicBoxCharacterCustomInfo> _parser = new MessageParser<ProPeakArenaPublicBoxCharacterCustomInfo>(() => new ProPeakArenaPublicBoxCharacterCustomInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SelectedActiveSkillIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelectedActiveSkillIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelectedActiveSkillIds_ = new RepeatedField<int>();

	public const int SelectedPassiveSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SelectedPassiveSkillIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SelectedPassiveSkillIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaPublicBoxCharacterCustomInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedActiveSkillIds => SelectedActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedPassiveSkillIds => SelectedPassiveSkillIds_;

	[DebuggerNonUserCode]
	public ProPeakArenaPublicBoxCharacterCustomInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPublicBoxCharacterCustomInfo(ProPeakArenaPublicBoxCharacterCustomInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SelectedActiveSkillIds_ = p1.SelectedActiveSkillIds_.Clone();
		SelectedPassiveSkillIds_ = p1.SelectedPassiveSkillIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPublicBoxCharacterCustomInfo Clone()
	{
		return new ProPeakArenaPublicBoxCharacterCustomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaPublicBoxCharacterCustomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPublicBoxCharacterCustomInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!SelectedActiveSkillIds_.Equals(p1.SelectedActiveSkillIds_))
		{
			return false;
		}
		if (!SelectedPassiveSkillIds_.Equals(p1.SelectedPassiveSkillIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= SelectedActiveSkillIds_.GetHashCode();
		num ^= SelectedPassiveSkillIds_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		SelectedActiveSkillIds_.WriteTo(p1, _repeated_SelectedActiveSkillIds_codec);
		SelectedPassiveSkillIds_.WriteTo(p1, _repeated_SelectedPassiveSkillIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		num += SelectedActiveSkillIds_.CalculateSize(_repeated_SelectedActiveSkillIds_codec);
		num += SelectedPassiveSkillIds_.CalculateSize(_repeated_SelectedPassiveSkillIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaPublicBoxCharacterCustomInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			SelectedActiveSkillIds_.Add(p1.SelectedActiveSkillIds_);
			SelectedPassiveSkillIds_.Add(p1.SelectedPassiveSkillIds_);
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SelectedActiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedActiveSkillIds_codec);
				break;
			case 24u:
			case 26u:
				SelectedPassiveSkillIds_.AddEntriesFrom(p1, _repeated_SelectedPassiveSkillIds_codec);
				break;
			}
		}
	}
}
