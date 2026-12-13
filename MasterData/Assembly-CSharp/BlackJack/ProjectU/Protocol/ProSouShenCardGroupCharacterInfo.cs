using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenCardGroupCharacterInfo : IMessage<ProSouShenCardGroupCharacterInfo>, IMessage, IEquatable<ProSouShenCardGroupCharacterInfo>, IDeepCloneable<ProSouShenCardGroupCharacterInfo>
{
	private static readonly MessageParser<ProSouShenCardGroupCharacterInfo> _parser = new MessageParser<ProSouShenCardGroupCharacterInfo>(() => new ProSouShenCardGroupCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int ActiveSkillIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ActiveSkillIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ActiveSkillIds_ = new RepeatedField<int>();

	public const int PassiveSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PassiveSkillIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PassiveSkillIds_ = new RepeatedField<int>();

	public const int SkinIdFieldNumber = 4;

	private int SkinId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenCardGroupCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(351);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActiveSkillIds => ActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkillIds => PassiveSkillIds_;

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupCharacterInfo(ProSouShenCardGroupCharacterInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		ActiveSkillIds_ = _1.ActiveSkillIds_.Clone();
		PassiveSkillIds_ = _1.PassiveSkillIds_.Clone();
		SkinId_ = _1.SkinId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupCharacterInfo Clone()
	{
		return new ProSouShenCardGroupCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenCardGroupCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardGroupCharacterInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!ActiveSkillIds_.Equals(_1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(_1.PassiveSkillIds_))
		{
			return false;
		}
		if (SkinId != _1.SkinId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ActiveSkillIds_.GetHashCode();
		num ^= PassiveSkillIds_.GetHashCode();
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		ActiveSkillIds_.WriteTo(_1, _repeated_ActiveSkillIds_codec);
		PassiveSkillIds_.WriteTo(_1, _repeated_PassiveSkillIds_codec);
		if (SkinId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SkinId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += ActiveSkillIds_.CalculateSize(_repeated_ActiveSkillIds_codec);
		num += PassiveSkillIds_.CalculateSize(_repeated_PassiveSkillIds_codec);
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenCardGroupCharacterInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			ActiveSkillIds_.Add(_1.ActiveSkillIds_);
			PassiveSkillIds_.Add(_1.PassiveSkillIds_);
			if (_1.SkinId != 0)
			{
				SkinId = _1.SkinId;
			}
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
				Id = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				ActiveSkillIds_.AddEntriesFrom(_1, _repeated_ActiveSkillIds_codec);
				break;
			case 24u:
			case 26u:
				PassiveSkillIds_.AddEntriesFrom(_1, _repeated_PassiveSkillIds_codec);
				break;
			case 32u:
				SkinId = _1.ReadInt32();
				break;
			}
		}
	}
}
