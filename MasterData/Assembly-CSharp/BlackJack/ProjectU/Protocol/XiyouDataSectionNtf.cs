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
	public XiyouDataSectionNtf(XiyouDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		GameRecordInfos_ = _1.GameRecordInfos_.Clone();
		BossInfo_ = ((_1.BossInfo_ != null) ? _1.BossInfo_.Clone() : null);
		FacultyIds_ = _1.FacultyIds_.Clone();
		GameConfId2GlobalInfo_ = _1.GameConfId2GlobalInfo_.Clone();
		GameInfo_ = ((_1.GameInfo_ != null) ? _1.GameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouDataSectionNtf Clone()
	{
		return new XiyouDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!GameRecordInfos_.Equals(_1.GameRecordInfos_))
		{
			return false;
		}
		if (!object.Equals(BossInfo, _1.BossInfo))
		{
			return false;
		}
		if (!FacultyIds_.Equals(_1.FacultyIds_))
		{
			return false;
		}
		if (!GameConfId2GlobalInfo.Equals(_1.GameConfId2GlobalInfo))
		{
			return false;
		}
		if (!object.Equals(GameInfo, _1.GameInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		GameRecordInfos_.WriteTo(_1, _repeated_GameRecordInfos_codec);
		if (BossInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BossInfo);
		}
		FacultyIds_.WriteTo(_1, _repeated_FacultyIds_codec);
		GameConfId2GlobalInfo_.WriteTo(_1, _map_GameConfId2GlobalInfo_codec);
		if (GameInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(GameInfo);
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
	public void MergeFrom(XiyouDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		GameRecordInfos_.Add(_1.GameRecordInfos_);
		if (_1.BossInfo_ != null)
		{
			if (BossInfo_ == null)
			{
				BossInfo_ = new ProXiyouBossInfo();
			}
			BossInfo.MergeFrom(_1.BossInfo);
		}
		FacultyIds_.Add(_1.FacultyIds_);
		GameConfId2GlobalInfo_.Add(_1.GameConfId2GlobalInfo_);
		if (_1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProXiyouGameInfo();
			}
			GameInfo.MergeFrom(_1.GameInfo);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				GameRecordInfos_.AddEntriesFrom(_1, _repeated_GameRecordInfos_codec);
				break;
			case 26u:
				if (BossInfo_ == null)
				{
					BossInfo_ = new ProXiyouBossInfo();
				}
				_1.ReadMessage(BossInfo_);
				break;
			case 32u:
			case 34u:
				FacultyIds_.AddEntriesFrom(_1, _repeated_FacultyIds_codec);
				break;
			case 42u:
				GameConfId2GlobalInfo_.AddEntriesFrom(_1, _map_GameConfId2GlobalInfo_codec);
				break;
			case 50u:
				if (GameInfo_ == null)
				{
					GameInfo_ = new ProXiyouGameInfo();
				}
				_1.ReadMessage(GameInfo_);
				break;
			}
		}
	}
}
