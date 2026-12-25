using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProYunShanActorInfo : IMessage<ProYunShanActorInfo>, IMessage, IEquatable<ProYunShanActorInfo>, IDeepCloneable<ProYunShanActorInfo>
{
	private static readonly MessageParser<ProYunShanActorInfo> _parser = new MessageParser<ProYunShanActorInfo>(() => new ProYunShanActorInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int CanUseFieldNumber = 2;

	private bool CanUse_;

	public const int SkillsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Skills_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> Skills_ = new RepeatedField<int>();

	public const int PassiveSkillsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_PassiveSkills_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> PassiveSkills_ = new RepeatedField<int>();

	public const int GuardsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Guards_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> Guards_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProYunShanActorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(1);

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
	public bool CanUse
	{
		get
		{
			return CanUse_;
		}
		set
		{
			CanUse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Skills => Skills_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkills => PassiveSkills_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Guards => Guards_;

	[DebuggerNonUserCode]
	public ProYunShanActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProYunShanActorInfo(ProYunShanActorInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		CanUse_ = p1.CanUse_;
		Skills_ = p1.Skills_.Clone();
		PassiveSkills_ = p1.PassiveSkills_.Clone();
		Guards_ = p1.Guards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanActorInfo Clone()
	{
		return new ProYunShanActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProYunShanActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanActorInfo p1)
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
		if (CanUse != p1.CanUse)
		{
			return false;
		}
		if (!Skills_.Equals(p1.Skills_))
		{
			return false;
		}
		if (!PassiveSkills_.Equals(p1.PassiveSkills_))
		{
			return false;
		}
		if (!Guards_.Equals(p1.Guards_))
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
		if (CanUse)
		{
			num ^= CanUse.GetHashCode();
		}
		num ^= Skills_.GetHashCode();
		num ^= PassiveSkills_.GetHashCode();
		num ^= Guards_.GetHashCode();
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
		if (CanUse)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(CanUse);
		}
		Skills_.WriteTo(p1, _repeated_Skills_codec);
		PassiveSkills_.WriteTo(p1, _repeated_PassiveSkills_codec);
		Guards_.WriteTo(p1, _repeated_Guards_codec);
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
		if (CanUse)
		{
			num += 2;
		}
		num += Skills_.CalculateSize(_repeated_Skills_codec);
		num += PassiveSkills_.CalculateSize(_repeated_PassiveSkills_codec);
		num += Guards_.CalculateSize(_repeated_Guards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProYunShanActorInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.CanUse)
			{
				CanUse = p1.CanUse;
			}
			Skills_.Add(p1.Skills_);
			PassiveSkills_.Add(p1.PassiveSkills_);
			Guards_.Add(p1.Guards_);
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
				CanUse = p1.ReadBool();
				break;
			case 24u:
			case 26u:
				Skills_.AddEntriesFrom(p1, _repeated_Skills_codec);
				break;
			case 32u:
			case 34u:
				PassiveSkills_.AddEntriesFrom(p1, _repeated_PassiveSkills_codec);
				break;
			case 40u:
			case 42u:
				Guards_.AddEntriesFrom(p1, _repeated_Guards_codec);
				break;
			}
		}
	}
}
