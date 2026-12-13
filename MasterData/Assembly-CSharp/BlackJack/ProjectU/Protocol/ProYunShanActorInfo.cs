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
	public ProYunShanActorInfo(ProYunShanActorInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		CanUse_ = _1.CanUse_;
		Skills_ = _1.Skills_.Clone();
		PassiveSkills_ = _1.PassiveSkills_.Clone();
		Guards_ = _1.Guards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanActorInfo Clone()
	{
		return new ProYunShanActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProYunShanActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanActorInfo _1)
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
		if (CanUse != _1.CanUse)
		{
			return false;
		}
		if (!Skills_.Equals(_1.Skills_))
		{
			return false;
		}
		if (!PassiveSkills_.Equals(_1.PassiveSkills_))
		{
			return false;
		}
		if (!Guards_.Equals(_1.Guards_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (CanUse)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(CanUse);
		}
		Skills_.WriteTo(_1, _repeated_Skills_codec);
		PassiveSkills_.WriteTo(_1, _repeated_PassiveSkills_codec);
		Guards_.WriteTo(_1, _repeated_Guards_codec);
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
	public void MergeFrom(ProYunShanActorInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.CanUse)
			{
				CanUse = _1.CanUse;
			}
			Skills_.Add(_1.Skills_);
			PassiveSkills_.Add(_1.PassiveSkills_);
			Guards_.Add(_1.Guards_);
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
				CanUse = _1.ReadBool();
				break;
			case 24u:
			case 26u:
				Skills_.AddEntriesFrom(_1, _repeated_Skills_codec);
				break;
			case 32u:
			case 34u:
				PassiveSkills_.AddEntriesFrom(_1, _repeated_PassiveSkills_codec);
				break;
			case 40u:
			case 42u:
				Guards_.AddEntriesFrom(_1, _repeated_Guards_codec);
				break;
			}
		}
	}
}
