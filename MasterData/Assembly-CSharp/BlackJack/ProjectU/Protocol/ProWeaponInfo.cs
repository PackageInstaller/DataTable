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
	public ProWeaponInfo(ProWeaponInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		EnhanceLevel_ = _1.EnhanceLevel_;
		Grade_ = _1.Grade_;
		SoulStoneInstanceIds_ = _1.SoulStoneInstanceIds_.Clone();
		OutSideEnhanceInfo_ = ((_1.OutSideEnhanceInfo_ != null) ? _1.OutSideEnhanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWeaponInfo Clone()
	{
		return new ProWeaponInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWeaponInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWeaponInfo _1)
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
		if (EnhanceLevel != _1.EnhanceLevel)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (!SoulStoneInstanceIds_.Equals(_1.SoulStoneInstanceIds_))
		{
			return false;
		}
		if (!object.Equals(OutSideEnhanceInfo, _1.OutSideEnhanceInfo))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (EnhanceLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EnhanceLevel);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Grade);
		}
		SoulStoneInstanceIds_.WriteTo(_1, _repeated_SoulStoneInstanceIds_codec);
		if (OutSideEnhanceInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(OutSideEnhanceInfo);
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
	public void MergeFrom(ProWeaponInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.EnhanceLevel != 0)
		{
			EnhanceLevel = _1.EnhanceLevel;
		}
		if (_1.Grade != 0)
		{
			Grade = _1.Grade;
		}
		SoulStoneInstanceIds_.Add(_1.SoulStoneInstanceIds_);
		if (_1.OutSideEnhanceInfo_ != null)
		{
			if (OutSideEnhanceInfo_ == null)
			{
				OutSideEnhanceInfo_ = new ProWeaponOutSideEnhanceInfo();
			}
			OutSideEnhanceInfo.MergeFrom(_1.OutSideEnhanceInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				EnhanceLevel = _1.ReadInt32();
				break;
			case 24u:
				Grade = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				SoulStoneInstanceIds_.AddEntriesFrom(_1, _repeated_SoulStoneInstanceIds_codec);
				break;
			case 42u:
				if (OutSideEnhanceInfo_ == null)
				{
					OutSideEnhanceInfo_ = new ProWeaponOutSideEnhanceInfo();
				}
				_1.ReadMessage(OutSideEnhanceInfo_);
				break;
			}
		}
	}
}
