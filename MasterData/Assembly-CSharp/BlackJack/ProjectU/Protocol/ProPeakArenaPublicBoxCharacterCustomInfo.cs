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
	public ProPeakArenaPublicBoxCharacterCustomInfo(ProPeakArenaPublicBoxCharacterCustomInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SelectedActiveSkillIds_ = _1.SelectedActiveSkillIds_.Clone();
		SelectedPassiveSkillIds_ = _1.SelectedPassiveSkillIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPublicBoxCharacterCustomInfo Clone()
	{
		return new ProPeakArenaPublicBoxCharacterCustomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaPublicBoxCharacterCustomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPublicBoxCharacterCustomInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (!SelectedActiveSkillIds_.Equals(_1.SelectedActiveSkillIds_))
		{
			return false;
		}
		if (!SelectedPassiveSkillIds_.Equals(_1.SelectedPassiveSkillIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		SelectedActiveSkillIds_.WriteTo(_1, _repeated_SelectedActiveSkillIds_codec);
		SelectedPassiveSkillIds_.WriteTo(_1, _repeated_SelectedPassiveSkillIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProPeakArenaPublicBoxCharacterCustomInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			SelectedActiveSkillIds_.Add(_1.SelectedActiveSkillIds_);
			SelectedPassiveSkillIds_.Add(_1.SelectedPassiveSkillIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				CharId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SelectedActiveSkillIds_.AddEntriesFrom(_1, _repeated_SelectedActiveSkillIds_codec);
				break;
			case 24u:
			case 26u:
				SelectedPassiveSkillIds_.AddEntriesFrom(_1, _repeated_SelectedPassiveSkillIds_codec);
				break;
			}
		}
	}
}
