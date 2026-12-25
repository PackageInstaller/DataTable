using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterInnerForceInstanceInfo : IMessage<ProCharacterInnerForceInstanceInfo>, IMessage, IEquatable<ProCharacterInnerForceInstanceInfo>, IDeepCloneable<ProCharacterInnerForceInstanceInfo>
{
	private static readonly MessageParser<ProCharacterInnerForceInstanceInfo> _parser = new MessageParser<ProCharacterInnerForceInstanceInfo>(() => new ProCharacterInnerForceInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int TotalPropertiesFieldNumber = 1;

	private static readonly FieldCodec<ProDictionary> _repeated_TotalProperties_codec = FieldCodec.ForMessage(10u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> TotalProperties_ = new RepeatedField<ProDictionary>();

	public const int ActiveArcaneSkillIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ActiveArcaneSkillIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ActiveArcaneSkillIds_ = new RepeatedField<int>();

	public const int PassiveArcaneSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PassiveArcaneSkillIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PassiveArcaneSkillIds_ = new RepeatedField<int>();

	public const int PointFieldNumber = 4;

	private int Point_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterInnerForceInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> TotalProperties => TotalProperties_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActiveArcaneSkillIds => ActiveArcaneSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveArcaneSkillIds => PassiveArcaneSkillIds_;

	[DebuggerNonUserCode]
	public int Point
	{
		get
		{
			return Point_;
		}
		set
		{
			Point_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInstanceInfo(ProCharacterInnerForceInstanceInfo p1)
		: this()
	{
		TotalProperties_ = p1.TotalProperties_.Clone();
		ActiveArcaneSkillIds_ = p1.ActiveArcaneSkillIds_.Clone();
		PassiveArcaneSkillIds_ = p1.PassiveArcaneSkillIds_.Clone();
		Point_ = p1.Point_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInstanceInfo Clone()
	{
		return new ProCharacterInnerForceInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterInnerForceInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterInnerForceInstanceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!TotalProperties_.Equals(p1.TotalProperties_))
		{
			return false;
		}
		if (!ActiveArcaneSkillIds_.Equals(p1.ActiveArcaneSkillIds_))
		{
			return false;
		}
		if (!PassiveArcaneSkillIds_.Equals(p1.PassiveArcaneSkillIds_))
		{
			return false;
		}
		if (Point != p1.Point)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= TotalProperties_.GetHashCode();
		num ^= ActiveArcaneSkillIds_.GetHashCode();
		num ^= PassiveArcaneSkillIds_.GetHashCode();
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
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
		TotalProperties_.WriteTo(p1, _repeated_TotalProperties_codec);
		ActiveArcaneSkillIds_.WriteTo(p1, _repeated_ActiveArcaneSkillIds_codec);
		PassiveArcaneSkillIds_.WriteTo(p1, _repeated_PassiveArcaneSkillIds_codec);
		if (Point != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Point);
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
		num += TotalProperties_.CalculateSize(_repeated_TotalProperties_codec);
		num += ActiveArcaneSkillIds_.CalculateSize(_repeated_ActiveArcaneSkillIds_codec);
		num += PassiveArcaneSkillIds_.CalculateSize(_repeated_PassiveArcaneSkillIds_codec);
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterInnerForceInstanceInfo p1)
	{
		if (p1 != null)
		{
			TotalProperties_.Add(p1.TotalProperties_);
			ActiveArcaneSkillIds_.Add(p1.ActiveArcaneSkillIds_);
			PassiveArcaneSkillIds_.Add(p1.PassiveArcaneSkillIds_);
			if (p1.Point != 0)
			{
				Point = p1.Point;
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
			case 10u:
				TotalProperties_.AddEntriesFrom(p1, _repeated_TotalProperties_codec);
				break;
			case 16u:
			case 18u:
				ActiveArcaneSkillIds_.AddEntriesFrom(p1, _repeated_ActiveArcaneSkillIds_codec);
				break;
			case 24u:
			case 26u:
				PassiveArcaneSkillIds_.AddEntriesFrom(p1, _repeated_PassiveArcaneSkillIds_codec);
				break;
			case 32u:
				Point = p1.ReadInt32();
				break;
			}
		}
	}
}
