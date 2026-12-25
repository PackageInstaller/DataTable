using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWeaponInstanceInfo : IMessage<ProWeaponInstanceInfo>, IMessage, IEquatable<ProWeaponInstanceInfo>, IDeepCloneable<ProWeaponInstanceInfo>
{
	private static readonly MessageParser<ProWeaponInstanceInfo> _parser = new MessageParser<ProWeaponInstanceInfo>(() => new ProWeaponInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharidFieldNumber = 1;

	private int Charid_;

	public const int EnhanceLevelFieldNumber = 3;

	private int EnhanceLevel_;

	public const int GradeFieldNumber = 4;

	private int Grade_;

	public const int Soul1FieldNumber = 5;

	private ProBagItemInfo Soul1_;

	public const int Soul2FieldNumber = 6;

	private ProBagItemInfo Soul2_;

	public const int Soul3FieldNumber = 7;

	private ProBagItemInfo Soul3_;

	public const int WeaponIdFieldNumber = 8;

	private int WeaponId_;

	public const int OutSideEnhanceInfoFieldNumber = 9;

	private ProWeaponOutSideEnhanceInfo OutSideEnhanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWeaponInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Charid
	{
		get
		{
			return Charid_;
		}
		set
		{
			Charid_ = value;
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
	public ProBagItemInfo Soul1
	{
		get
		{
			return Soul1_;
		}
		set
		{
			Soul1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo Soul2
	{
		get
		{
			return Soul2_;
		}
		set
		{
			Soul2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo Soul3
	{
		get
		{
			return Soul3_;
		}
		set
		{
			Soul3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponId
	{
		get
		{
			return WeaponId_;
		}
		set
		{
			WeaponId_ = value;
		}
	}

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
	public ProWeaponInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWeaponInstanceInfo(ProWeaponInstanceInfo p1)
		: this()
	{
		Charid_ = p1.Charid_;
		EnhanceLevel_ = p1.EnhanceLevel_;
		Grade_ = p1.Grade_;
		Soul1_ = ((p1.Soul1_ != null) ? p1.Soul1_.Clone() : null);
		Soul2_ = ((p1.Soul2_ != null) ? p1.Soul2_.Clone() : null);
		Soul3_ = ((p1.Soul3_ != null) ? p1.Soul3_.Clone() : null);
		WeaponId_ = p1.WeaponId_;
		OutSideEnhanceInfo_ = ((p1.OutSideEnhanceInfo_ != null) ? p1.OutSideEnhanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWeaponInstanceInfo Clone()
	{
		return new ProWeaponInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWeaponInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWeaponInstanceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Charid != p1.Charid)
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
		if (!object.Equals(Soul1, p1.Soul1))
		{
			return false;
		}
		if (!object.Equals(Soul2, p1.Soul2))
		{
			return false;
		}
		if (!object.Equals(Soul3, p1.Soul3))
		{
			return false;
		}
		if (WeaponId != p1.WeaponId)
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
		if (Charid != 0)
		{
			num ^= Charid.GetHashCode();
		}
		if (EnhanceLevel != 0)
		{
			num ^= EnhanceLevel.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Soul1_ != null)
		{
			num ^= Soul1.GetHashCode();
		}
		if (Soul2_ != null)
		{
			num ^= Soul2.GetHashCode();
		}
		if (Soul3_ != null)
		{
			num ^= Soul3.GetHashCode();
		}
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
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
		if (Charid != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Charid);
		}
		if (EnhanceLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EnhanceLevel);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Grade);
		}
		if (Soul1_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(Soul1);
		}
		if (Soul2_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(Soul2);
		}
		if (Soul3_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(Soul3);
		}
		if (WeaponId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(WeaponId);
		}
		if (OutSideEnhanceInfo_ != null)
		{
			p1.WriteRawTag(74);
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
		if (Charid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Charid);
		}
		if (EnhanceLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnhanceLevel);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Soul1_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Soul1);
		}
		if (Soul2_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Soul2);
		}
		if (Soul3_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Soul3);
		}
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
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
	public void MergeFrom(ProWeaponInstanceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Charid != 0)
		{
			Charid = p1.Charid;
		}
		if (p1.EnhanceLevel != 0)
		{
			EnhanceLevel = p1.EnhanceLevel;
		}
		if (p1.Grade != 0)
		{
			Grade = p1.Grade;
		}
		if (p1.Soul1_ != null)
		{
			if (Soul1_ == null)
			{
				Soul1_ = new ProBagItemInfo();
			}
			Soul1.MergeFrom(p1.Soul1);
		}
		if (p1.Soul2_ != null)
		{
			if (Soul2_ == null)
			{
				Soul2_ = new ProBagItemInfo();
			}
			Soul2.MergeFrom(p1.Soul2);
		}
		if (p1.Soul3_ != null)
		{
			if (Soul3_ == null)
			{
				Soul3_ = new ProBagItemInfo();
			}
			Soul3.MergeFrom(p1.Soul3);
		}
		if (p1.WeaponId != 0)
		{
			WeaponId = p1.WeaponId;
		}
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
				Charid = p1.ReadInt32();
				break;
			case 24u:
				EnhanceLevel = p1.ReadInt32();
				break;
			case 32u:
				Grade = p1.ReadInt32();
				break;
			case 42u:
				if (Soul1_ == null)
				{
					Soul1_ = new ProBagItemInfo();
				}
				p1.ReadMessage(Soul1_);
				break;
			case 50u:
				if (Soul2_ == null)
				{
					Soul2_ = new ProBagItemInfo();
				}
				p1.ReadMessage(Soul2_);
				break;
			case 58u:
				if (Soul3_ == null)
				{
					Soul3_ = new ProBagItemInfo();
				}
				p1.ReadMessage(Soul3_);
				break;
			case 64u:
				WeaponId = p1.ReadInt32();
				break;
			case 74u:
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
