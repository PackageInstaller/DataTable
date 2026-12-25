using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterInnerForceInfo : IMessage<ProCharacterInnerForceInfo>, IMessage, IEquatable<ProCharacterInnerForceInfo>, IDeepCloneable<ProCharacterInnerForceInfo>
{
	private static readonly MessageParser<ProCharacterInnerForceInfo> _parser = new MessageParser<ProCharacterInnerForceInfo>(() => new ProCharacterInnerForceInfo());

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

	public const int RefinedInfoFieldNumber = 5;

	private ProInnerForceRefinedInfo RefinedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterInnerForceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(299);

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
	public ProInnerForceRefinedInfo RefinedInfo
	{
		get
		{
			return RefinedInfo_;
		}
		set
		{
			RefinedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInfo(ProCharacterInnerForceInfo p1)
		: this()
	{
		TotalProperties_ = p1.TotalProperties_.Clone();
		ActiveArcaneSkillIds_ = p1.ActiveArcaneSkillIds_.Clone();
		PassiveArcaneSkillIds_ = p1.PassiveArcaneSkillIds_.Clone();
		Point_ = p1.Point_;
		RefinedInfo_ = ((p1.RefinedInfo_ != null) ? p1.RefinedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterInnerForceInfo Clone()
	{
		return new ProCharacterInnerForceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterInnerForceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterInnerForceInfo p1)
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
		if (!object.Equals(RefinedInfo, p1.RefinedInfo))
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
		if (RefinedInfo_ != null)
		{
			num ^= RefinedInfo.GetHashCode();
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
		if (RefinedInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(RefinedInfo);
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
		if (RefinedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RefinedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterInnerForceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		TotalProperties_.Add(p1.TotalProperties_);
		ActiveArcaneSkillIds_.Add(p1.ActiveArcaneSkillIds_);
		PassiveArcaneSkillIds_.Add(p1.PassiveArcaneSkillIds_);
		if (p1.Point != 0)
		{
			Point = p1.Point;
		}
		if (p1.RefinedInfo_ != null)
		{
			if (RefinedInfo_ == null)
			{
				RefinedInfo_ = new ProInnerForceRefinedInfo();
			}
			RefinedInfo.MergeFrom(p1.RefinedInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 42u:
				if (RefinedInfo_ == null)
				{
					RefinedInfo_ = new ProInnerForceRefinedInfo();
				}
				p1.ReadMessage(RefinedInfo_);
				break;
			}
		}
	}
}
