using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWeaponInfo : IMessage<ProWeaponInfo>, IMessage, IEquatable<ProWeaponInfo>, IDeepCloneable<ProWeaponInfo>
{
	private static readonly MessageParser<ProWeaponInfo> _parser = new MessageParser<ProWeaponInfo>(() => new ProWeaponInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int EnhanceLevelFieldNumber = 2;

	private int EnhanceLevel_;

	public const int GradeFieldNumber = 3;

	private int Grade_;

	public const int SoulStoneInstanceIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_SoulStoneInstanceIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> SoulStoneInstanceIds_ = new RepeatedField<long>();

	public const int OutSideEnhanceInfoFieldNumber = 5;

	private ProWeaponOutSideEnhanceInfo OutSideEnhanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWeaponInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(80);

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
	public int EnhanceLevel
	{
		get
		{
			return EnhanceLevel_;
		}
		set
		{
			EnhanceLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulStoneInstanceIds => SoulStoneInstanceIds_;

	[DebuggerNonUserCode]
	public ProWeaponOutSideEnhanceInfo OutSideEnhanceInfo
	{
		get
		{
			return OutSideEnhanceInfo_;
		}
		set
		{
			OutSideEnhanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWeaponInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWeaponInfo(ProWeaponInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		EnhanceLevel_ = p1.EnhanceLevel_;
		Grade_ = p1.Grade_;
		SoulStoneInstanceIds_ = p1.SoulStoneInstanceIds_.Clone();
		OutSideEnhanceInfo_ = ((p1.OutSideEnhanceInfo_ != null) ? p1.OutSideEnhanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWeaponInfo Clone()
	{
		return new ProWeaponInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWeaponInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWeaponInfo p1)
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
		if (EnhanceLevel != p1.EnhanceLevel)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (!SoulStoneInstanceIds_.Equals(p1.SoulStoneInstanceIds_))
		{
			return false;
		}
		if (!object.Equals(OutSideEnhanceInfo, p1.OutSideEnhanceInfo))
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
		if (EnhanceLevel != 0)
		{
			num ^= EnhanceLevel.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		num ^= SoulStoneInstanceIds_.GetHashCode();
		if (OutSideEnhanceInfo_ != null)
		{
			num ^= OutSideEnhanceInfo.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (EnhanceLevel != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EnhanceLevel);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Grade);
		}
		SoulStoneInstanceIds_.WriteTo(p1, _repeated_SoulStoneInstanceIds_codec);
		if (OutSideEnhanceInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(OutSideEnhanceInfo);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (EnhanceLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnhanceLevel);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		num += SoulStoneInstanceIds_.CalculateSize(_repeated_SoulStoneInstanceIds_codec);
		if (OutSideEnhanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OutSideEnhanceInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWeaponInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.EnhanceLevel != 0)
		{
			EnhanceLevel = p1.EnhanceLevel;
		}
		if (p1.Grade != 0)
		{
			Grade = p1.Grade;
		}
		SoulStoneInstanceIds_.Add(p1.SoulStoneInstanceIds_);
		if (p1.OutSideEnhanceInfo_ != null)
		{
			if (OutSideEnhanceInfo_ == null)
			{
				OutSideEnhanceInfo_ = new ProWeaponOutSideEnhanceInfo();
			}
			OutSideEnhanceInfo.MergeFrom(p1.OutSideEnhanceInfo);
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
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				EnhanceLevel = p1.ReadInt32();
				break;
			case 24u:
				Grade = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				SoulStoneInstanceIds_.AddEntriesFrom(p1, _repeated_SoulStoneInstanceIds_codec);
				break;
			case 42u:
				if (OutSideEnhanceInfo_ == null)
				{
					OutSideEnhanceInfo_ = new ProWeaponOutSideEnhanceInfo();
				}
				p1.ReadMessage(OutSideEnhanceInfo_);
				break;
			}
		}
	}
}
