using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerDataSectionNtf : IMessage<ClimbTowerDataSectionNtf>, IMessage, IEquatable<ClimbTowerDataSectionNtf>, IDeepCloneable<ClimbTowerDataSectionNtf>
{
	private static readonly MessageParser<ClimbTowerDataSectionNtf> _parser = new MessageParser<ClimbTowerDataSectionNtf>(() => new ClimbTowerDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int GameInfosFieldNumber = 3;

	private static readonly FieldCodec<ProClimbTowerSingleGameInfo> _repeated_GameInfos_codec = FieldCodec.ForMessage(26u, ProClimbTowerSingleGameInfo.Parser);

	private readonly RepeatedField<ProClimbTowerSingleGameInfo> GameInfos_ = new RepeatedField<ProClimbTowerSingleGameInfo>();

	public const int GlobalGameInfosFieldNumber = 4;

	private static readonly FieldCodec<ProClimbTowerGlobalGameInfo> _repeated_GlobalGameInfos_codec = FieldCodec.ForMessage(34u, ProClimbTowerGlobalGameInfo.Parser);

	private readonly RepeatedField<ProClimbTowerGlobalGameInfo> GlobalGameInfos_ = new RepeatedField<ProClimbTowerGlobalGameInfo>();

	public const int ClimbTowerActivityIdFieldNumber = 5;

	private int ClimbTowerActivityId_;

	public const int TalentInfoFieldNumber = 6;

	private ProClimbTowerTalentInfo TalentInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProClimbTowerSingleGameInfo> GameInfos => GameInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProClimbTowerGlobalGameInfo> GlobalGameInfos => GlobalGameInfos_;

	[DebuggerNonUserCode]
	public int ClimbTowerActivityId
	{
		get
		{
			return ClimbTowerActivityId_;
		}
		set
		{
			ClimbTowerActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTalentInfo TalentInfo
	{
		get
		{
			return TalentInfo_;
		}
		set
		{
			TalentInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerDataSectionNtf(ClimbTowerDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		GameInfos_ = p1.GameInfos_.Clone();
		GlobalGameInfos_ = p1.GlobalGameInfos_.Clone();
		ClimbTowerActivityId_ = p1.ClimbTowerActivityId_;
		TalentInfo_ = ((p1.TalentInfo_ != null) ? p1.TalentInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerDataSectionNtf Clone()
	{
		return new ClimbTowerDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!GameInfos_.Equals(p1.GameInfos_))
		{
			return false;
		}
		if (!GlobalGameInfos_.Equals(p1.GlobalGameInfos_))
		{
			return false;
		}
		if (ClimbTowerActivityId != p1.ClimbTowerActivityId)
		{
			return false;
		}
		if (!object.Equals(TalentInfo, p1.TalentInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= GameInfos_.GetHashCode();
		num ^= GlobalGameInfos_.GetHashCode();
		if (ClimbTowerActivityId != 0)
		{
			num ^= ClimbTowerActivityId.GetHashCode();
		}
		if (TalentInfo_ != null)
		{
			num ^= TalentInfo.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		GameInfos_.WriteTo(p1, _repeated_GameInfos_codec);
		GlobalGameInfos_.WriteTo(p1, _repeated_GlobalGameInfos_codec);
		if (ClimbTowerActivityId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ClimbTowerActivityId);
		}
		if (TalentInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(TalentInfo);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += GameInfos_.CalculateSize(_repeated_GameInfos_codec);
		num += GlobalGameInfos_.CalculateSize(_repeated_GlobalGameInfos_codec);
		if (ClimbTowerActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClimbTowerActivityId);
		}
		if (TalentInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TalentInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		GameInfos_.Add(p1.GameInfos_);
		GlobalGameInfos_.Add(p1.GlobalGameInfos_);
		if (p1.ClimbTowerActivityId != 0)
		{
			ClimbTowerActivityId = p1.ClimbTowerActivityId;
		}
		if (p1.TalentInfo_ != null)
		{
			if (TalentInfo_ == null)
			{
				TalentInfo_ = new ProClimbTowerTalentInfo();
			}
			TalentInfo.MergeFrom(p1.TalentInfo);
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
				Version = p1.ReadUInt32();
				break;
			case 26u:
				GameInfos_.AddEntriesFrom(p1, _repeated_GameInfos_codec);
				break;
			case 34u:
				GlobalGameInfos_.AddEntriesFrom(p1, _repeated_GlobalGameInfos_codec);
				break;
			case 40u:
				ClimbTowerActivityId = p1.ReadInt32();
				break;
			case 50u:
				if (TalentInfo_ == null)
				{
					TalentInfo_ = new ProClimbTowerTalentInfo();
				}
				p1.ReadMessage(TalentInfo_);
				break;
			}
		}
	}
}
