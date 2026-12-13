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
	public ProPeakArenaSideDetailInfo(ProPeakArenaSideDetailInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		UserName_ = _1.UserName_;
		HeadIcon_ = _1.HeadIcon_;
		Level_ = _1.Level_;
		CharInfos_ = _1.CharInfos_.Clone();
		Nameplate_ = _1.Nameplate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSideDetailInfo Clone()
	{
		return new ProPeakArenaSideDetailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaSideDetailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaSideDetailInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (UserName != _1.UserName)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!CharInfos_.Equals(_1.CharInfos_))
		{
			return false;
		}
		if (Nameplate != _1.Nameplate)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (UserName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserName);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(HeadIcon);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		CharInfos_.WriteTo(_1, _repeated_CharInfos_codec);
		if (Nameplate != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Nameplate);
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
	public void MergeFrom(ProPeakArenaSideDetailInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.UserName.Length != 0)
			{
				UserName = _1.UserName;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			CharInfos_.Add(_1.CharInfos_);
			if (_1.Nameplate != 0)
			{
				Nameplate = _1.Nameplate;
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 18u:
				UserName = _1.ReadString();
				break;
			case 24u:
				HeadIcon = _1.ReadInt64();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 42u:
				CharInfos_.AddEntriesFrom(_1, _repeated_CharInfos_codec);
				break;
			case 48u:
				Nameplate = _1.ReadInt32();
				break;
			}
		}
	}
}
