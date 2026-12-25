using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaSideDetailInfo : IMessage<ProPeakArenaSideDetailInfo>, IMessage, IEquatable<ProPeakArenaSideDetailInfo>, IDeepCloneable<ProPeakArenaSideDetailInfo>
{
	private static readonly MessageParser<ProPeakArenaSideDetailInfo> _parser = new MessageParser<ProPeakArenaSideDetailInfo>(() => new ProPeakArenaSideDetailInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int UserNameFieldNumber = 2;

	private string UserName_ = "";

	public const int HeadIconFieldNumber = 3;

	private long HeadIcon_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int CharInfosFieldNumber = 5;

	private static readonly FieldCodec<ProPeakArenaSideCharInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(42u, ProPeakArenaSideCharInfo.Parser);

	private readonly RepeatedField<ProPeakArenaSideCharInfo> CharInfos_ = new RepeatedField<ProPeakArenaSideCharInfo>();

	public const int NameplateFieldNumber = 6;

	private int Nameplate_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaSideDetailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(81);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string UserName
	{
		get
		{
			return UserName_;
		}
		set
		{
			UserName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaSideCharInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public int Nameplate
	{
		get
		{
			return Nameplate_;
		}
		set
		{
			Nameplate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSideDetailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSideDetailInfo(ProPeakArenaSideDetailInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		UserName_ = p1.UserName_;
		HeadIcon_ = p1.HeadIcon_;
		Level_ = p1.Level_;
		CharInfos_ = p1.CharInfos_.Clone();
		Nameplate_ = p1.Nameplate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSideDetailInfo Clone()
	{
		return new ProPeakArenaSideDetailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaSideDetailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaSideDetailInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (UserName != p1.UserName)
		{
			return false;
		}
		if (HeadIcon != p1.HeadIcon)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (Nameplate != p1.Nameplate)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= CharInfos_.GetHashCode();
		if (Nameplate != 0)
		{
			num ^= Nameplate.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (UserName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserName);
		}
		if (HeadIcon != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(HeadIcon);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		if (Nameplate != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Nameplate);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		if (Nameplate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Nameplate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaSideDetailInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.UserName.Length != 0)
			{
				UserName = p1.UserName;
			}
			if (p1.HeadIcon != 0L)
			{
				HeadIcon = p1.HeadIcon;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			CharInfos_.Add(p1.CharInfos_);
			if (p1.Nameplate != 0)
			{
				Nameplate = p1.Nameplate;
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
				UserId = p1.ReadString();
				break;
			case 18u:
				UserName = p1.ReadString();
				break;
			case 24u:
				HeadIcon = p1.ReadInt64();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 42u:
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			case 48u:
				Nameplate = p1.ReadInt32();
				break;
			}
		}
	}
}
