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
	public ProSouShenCardGroupCharacterInfo(ProSouShenCardGroupCharacterInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		ActiveSkillIds_ = p1.ActiveSkillIds_.Clone();
		PassiveSkillIds_ = p1.PassiveSkillIds_.Clone();
		SkinId_ = p1.SkinId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupCharacterInfo Clone()
	{
		return new ProSouShenCardGroupCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenCardGroupCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardGroupCharacterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!ActiveSkillIds_.Equals(p1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(p1.PassiveSkillIds_))
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		ActiveSkillIds_.WriteTo(p1, _repeated_ActiveSkillIds_codec);
		PassiveSkillIds_.WriteTo(p1, _repeated_PassiveSkillIds_codec);
		if (SkinId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkinId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProSouShenCardGroupCharacterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			ActiveSkillIds_.Add(p1.ActiveSkillIds_);
			PassiveSkillIds_.Add(p1.PassiveSkillIds_);
			if (p1.SkinId != 0)
			{
				SkinId = p1.SkinId;
			}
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
				Id = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				ActiveSkillIds_.AddEntriesFrom(p1, _repeated_ActiveSkillIds_codec);
				break;
			case 24u:
			case 26u:
				PassiveSkillIds_.AddEntriesFrom(p1, _repeated_PassiveSkillIds_codec);
				break;
			case 32u:
				SkinId = p1.ReadInt32();
				break;
			}
		}
	}
}
