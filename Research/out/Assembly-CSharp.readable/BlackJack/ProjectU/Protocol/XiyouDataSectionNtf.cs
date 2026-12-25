using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouDataSectionNtf : IMessage<XiyouDataSectionNtf>, IMessage, IEquatable<XiyouDataSectionNtf>, IDeepCloneable<XiyouDataSectionNtf>
{
	private static readonly MessageParser<XiyouDataSectionNtf> _parser = new MessageParser<XiyouDataSectionNtf>(() => new XiyouDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int GameRecordInfosFieldNumber = 2;

	private static readonly FieldCodec<ProXiyouGameRecordSaveInfo> _repeated_GameRecordInfos_codec = FieldCodec.ForMessage(18u, ProXiyouGameRecordSaveInfo.Parser);

	private readonly RepeatedField<ProXiyouGameRecordSaveInfo> GameRecordInfos_ = new RepeatedField<ProXiyouGameRecordSaveInfo>();

	public const int BossInfoFieldNumber = 3;

	private ProXiyouBossInfo BossInfo_;

	public const int FacultyIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FacultyIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> FacultyIds_ = new RepeatedField<int>();

	public const int GameConfId2GlobalInfoFieldNumber = 5;

	private static readonly MapField<int, ProXiyouGlobalInfo>.Codec _map_GameConfId2GlobalInfo_codec = new MapField<int, ProXiyouGlobalInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProXiyouGlobalInfo.Parser), 42u);

	private readonly MapField<int, ProXiyouGlobalInfo> GameConfId2GlobalInfo_ = new MapField<int, ProXiyouGlobalInfo>();

	public const int GameInfoFieldNumber = 6;

	private ProXiyouGameInfo GameInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(75);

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
	public RepeatedField<ProXiyouGameRecordSaveInfo> GameRecordInfos => GameRecordInfos_;

	[DebuggerNonUserCode]
	public ProXiyouBossInfo BossInfo
	{
		get
		{
			return BossInfo_;
		}
		set
		{
			BossInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FacultyIds => FacultyIds_;

	[DebuggerNonUserCode]
	public MapField<int, ProXiyouGlobalInfo> GameConfId2GlobalInfo => GameConfId2GlobalInfo_;

	[DebuggerNonUserCode]
	public ProXiyouGameInfo GameInfo
	{
		get
		{
			return GameInfo_;
		}
		set
		{
			GameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public XiyouDataSectionNtf(XiyouDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		GameRecordInfos_ = p1.GameRecordInfos_.Clone();
		BossInfo_ = ((p1.BossInfo_ != null) ? p1.BossInfo_.Clone() : null);
		FacultyIds_ = p1.FacultyIds_.Clone();
		GameConfId2GlobalInfo_ = p1.GameConfId2GlobalInfo_.Clone();
		GameInfo_ = ((p1.GameInfo_ != null) ? p1.GameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouDataSectionNtf Clone()
	{
		return new XiyouDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouDataSectionNtf p1)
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
		if (!GameRecordInfos_.Equals(p1.GameRecordInfos_))
		{
			return false;
		}
		if (!object.Equals(BossInfo, p1.BossInfo))
		{
			return false;
		}
		if (!FacultyIds_.Equals(p1.FacultyIds_))
		{
			return false;
		}
		if (!GameConfId2GlobalInfo.Equals(p1.GameConfId2GlobalInfo))
		{
			return false;
		}
		if (!object.Equals(GameInfo, p1.GameInfo))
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
		num ^= GameRecordInfos_.GetHashCode();
		if (BossInfo_ != null)
		{
			num ^= BossInfo.GetHashCode();
		}
		num ^= FacultyIds_.GetHashCode();
		num ^= GameConfId2GlobalInfo.GetHashCode();
		if (GameInfo_ != null)
		{
			num ^= GameInfo.GetHashCode();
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
		GameRecordInfos_.WriteTo(p1, _repeated_GameRecordInfos_codec);
		if (BossInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BossInfo);
		}
		FacultyIds_.WriteTo(p1, _repeated_FacultyIds_codec);
		GameConfId2GlobalInfo_.WriteTo(p1, _map_GameConfId2GlobalInfo_codec);
		if (GameInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(GameInfo);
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
		num += GameRecordInfos_.CalculateSize(_repeated_GameRecordInfos_codec);
		if (BossInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BossInfo);
		}
		num += FacultyIds_.CalculateSize(_repeated_FacultyIds_codec);
		num += GameConfId2GlobalInfo_.CalculateSize(_map_GameConfId2GlobalInfo_codec);
		if (GameInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		GameRecordInfos_.Add(p1.GameRecordInfos_);
		if (p1.BossInfo_ != null)
		{
			if (BossInfo_ == null)
			{
				BossInfo_ = new ProXiyouBossInfo();
			}
			BossInfo.MergeFrom(p1.BossInfo);
		}
		FacultyIds_.Add(p1.FacultyIds_);
		GameConfId2GlobalInfo_.Add(p1.GameConfId2GlobalInfo_);
		if (p1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProXiyouGameInfo();
			}
			GameInfo.MergeFrom(p1.GameInfo);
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
			case 18u:
				GameRecordInfos_.AddEntriesFrom(p1, _repeated_GameRecordInfos_codec);
				break;
			case 26u:
				if (BossInfo_ == null)
				{
					BossInfo_ = new ProXiyouBossInfo();
				}
				p1.ReadMessage(BossInfo_);
				break;
			case 32u:
			case 34u:
				FacultyIds_.AddEntriesFrom(p1, _repeated_FacultyIds_codec);
				break;
			case 42u:
				GameConfId2GlobalInfo_.AddEntriesFrom(p1, _map_GameConfId2GlobalInfo_codec);
				break;
			case 50u:
				if (GameInfo_ == null)
				{
					GameInfo_ = new ProXiyouGameInfo();
				}
				p1.ReadMessage(GameInfo_);
				break;
			}
		}
	}
}
