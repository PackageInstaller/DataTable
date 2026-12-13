using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeDataSectionNtf : IMessage<HomeDataSectionNtf>, IMessage, IEquatable<HomeDataSectionNtf>, IDeepCloneable<HomeDataSectionNtf>
{
	private static readonly MessageParser<HomeDataSectionNtf> _parser = new MessageParser<HomeDataSectionNtf>(() => new HomeDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int BuildingsFieldNumber = 2;

	private static readonly FieldCodec<ProHomeBuilding> _repeated_Buildings_codec = FieldCodec.ForMessage(18u, ProHomeBuilding.Parser);

	private readonly RepeatedField<ProHomeBuilding> Buildings_ = new RepeatedField<ProHomeBuilding>();

	public const int CustsomizeObjectInfosFieldNumber = 3;

	private static readonly MapField<int, ProHomeSceneCustsomizeObjectInfo>.Codec _map_CustsomizeObjectInfos_codec = new MapField<int, ProHomeSceneCustsomizeObjectInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProHomeSceneCustsomizeObjectInfo.Parser), 26u);

	private readonly MapField<int, ProHomeSceneCustsomizeObjectInfo> CustsomizeObjectInfos_ = new MapField<int, ProHomeSceneCustsomizeObjectInfo>();

	public const int MusicGameSongInfosFieldNumber = 4;

	private static readonly FieldCodec<ProMusicGameSongInfo> _repeated_MusicGameSongInfos_codec = FieldCodec.ForMessage(34u, ProMusicGameSongInfo.Parser);

	private readonly RepeatedField<ProMusicGameSongInfo> MusicGameSongInfos_ = new RepeatedField<ProMusicGameSongInfo>();

	public const int UnlockMusicGameSongIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UnlockMusicGameSongIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> UnlockMusicGameSongIds_ = new RepeatedField<int>();

	public const int UnlockBgmSongIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_UnlockBgmSongIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> UnlockBgmSongIds_ = new RepeatedField<int>();

	public const int CurrBgmSongIdFieldNumber = 7;

	private int CurrBgmSongId_;

	public const int IsCollectionItemFieldNumber = 8;

	private bool IsCollectionItem_;

	public const int AutoDataFieldNumber = 9;

	private ProHomeAutoData AutoData_;

	public const int UnlockedAutoFoodsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_UnlockedAutoFoods_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> UnlockedAutoFoods_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(51);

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
	public RepeatedField<ProHomeBuilding> Buildings => Buildings_;

	[DebuggerNonUserCode]
	public MapField<int, ProHomeSceneCustsomizeObjectInfo> CustsomizeObjectInfos => CustsomizeObjectInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProMusicGameSongInfo> MusicGameSongInfos => MusicGameSongInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockMusicGameSongIds => UnlockMusicGameSongIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockBgmSongIds => UnlockBgmSongIds_;

	[DebuggerNonUserCode]
	public int CurrBgmSongId
	{
		get
		{
			return CurrBgmSongId_;
		}
		set
		{
			CurrBgmSongId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCollectionItem
	{
		get
		{
			return IsCollectionItem_;
		}
		set
		{
			IsCollectionItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeAutoData AutoData
	{
		get
		{
			return AutoData_;
		}
		set
		{
			AutoData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedAutoFoods => UnlockedAutoFoods_;

	[DebuggerNonUserCode]
	public HomeDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeDataSectionNtf(HomeDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Buildings_ = _1.Buildings_.Clone();
		CustsomizeObjectInfos_ = _1.CustsomizeObjectInfos_.Clone();
		MusicGameSongInfos_ = _1.MusicGameSongInfos_.Clone();
		UnlockMusicGameSongIds_ = _1.UnlockMusicGameSongIds_.Clone();
		UnlockBgmSongIds_ = _1.UnlockBgmSongIds_.Clone();
		CurrBgmSongId_ = _1.CurrBgmSongId_;
		IsCollectionItem_ = _1.IsCollectionItem_;
		AutoData_ = ((_1.AutoData_ != null) ? _1.AutoData_.Clone() : null);
		UnlockedAutoFoods_ = _1.UnlockedAutoFoods_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeDataSectionNtf Clone()
	{
		return new HomeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeDataSectionNtf _1)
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
		if (!Buildings_.Equals(_1.Buildings_))
		{
			return false;
		}
		if (!CustsomizeObjectInfos.Equals(_1.CustsomizeObjectInfos))
		{
			return false;
		}
		if (!MusicGameSongInfos_.Equals(_1.MusicGameSongInfos_))
		{
			return false;
		}
		if (!UnlockMusicGameSongIds_.Equals(_1.UnlockMusicGameSongIds_))
		{
			return false;
		}
		if (!UnlockBgmSongIds_.Equals(_1.UnlockBgmSongIds_))
		{
			return false;
		}
		if (CurrBgmSongId != _1.CurrBgmSongId)
		{
			return false;
		}
		if (IsCollectionItem != _1.IsCollectionItem)
		{
			return false;
		}
		if (!object.Equals(AutoData, _1.AutoData))
		{
			return false;
		}
		if (!UnlockedAutoFoods_.Equals(_1.UnlockedAutoFoods_))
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
		num ^= Buildings_.GetHashCode();
		num ^= CustsomizeObjectInfos.GetHashCode();
		num ^= MusicGameSongInfos_.GetHashCode();
		num ^= UnlockMusicGameSongIds_.GetHashCode();
		num ^= UnlockBgmSongIds_.GetHashCode();
		if (CurrBgmSongId != 0)
		{
			num ^= CurrBgmSongId.GetHashCode();
		}
		if (IsCollectionItem)
		{
			num ^= IsCollectionItem.GetHashCode();
		}
		if (AutoData_ != null)
		{
			num ^= AutoData.GetHashCode();
		}
		num ^= UnlockedAutoFoods_.GetHashCode();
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
		Buildings_.WriteTo(_1, _repeated_Buildings_codec);
		CustsomizeObjectInfos_.WriteTo(_1, _map_CustsomizeObjectInfos_codec);
		MusicGameSongInfos_.WriteTo(_1, _repeated_MusicGameSongInfos_codec);
		UnlockMusicGameSongIds_.WriteTo(_1, _repeated_UnlockMusicGameSongIds_codec);
		UnlockBgmSongIds_.WriteTo(_1, _repeated_UnlockBgmSongIds_codec);
		if (CurrBgmSongId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CurrBgmSongId);
		}
		if (IsCollectionItem)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsCollectionItem);
		}
		if (AutoData_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(AutoData);
		}
		UnlockedAutoFoods_.WriteTo(_1, _repeated_UnlockedAutoFoods_codec);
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
		num += Buildings_.CalculateSize(_repeated_Buildings_codec);
		num += CustsomizeObjectInfos_.CalculateSize(_map_CustsomizeObjectInfos_codec);
		num += MusicGameSongInfos_.CalculateSize(_repeated_MusicGameSongInfos_codec);
		num += UnlockMusicGameSongIds_.CalculateSize(_repeated_UnlockMusicGameSongIds_codec);
		num += UnlockBgmSongIds_.CalculateSize(_repeated_UnlockBgmSongIds_codec);
		if (CurrBgmSongId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrBgmSongId);
		}
		if (IsCollectionItem)
		{
			num += 2;
		}
		if (AutoData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AutoData);
		}
		num += UnlockedAutoFoods_.CalculateSize(_repeated_UnlockedAutoFoods_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		Buildings_.Add(_1.Buildings_);
		CustsomizeObjectInfos_.Add(_1.CustsomizeObjectInfos_);
		MusicGameSongInfos_.Add(_1.MusicGameSongInfos_);
		UnlockMusicGameSongIds_.Add(_1.UnlockMusicGameSongIds_);
		UnlockBgmSongIds_.Add(_1.UnlockBgmSongIds_);
		if (_1.CurrBgmSongId != 0)
		{
			CurrBgmSongId = _1.CurrBgmSongId;
		}
		if (_1.IsCollectionItem)
		{
			IsCollectionItem = _1.IsCollectionItem;
		}
		if (_1.AutoData_ != null)
		{
			if (AutoData_ == null)
			{
				AutoData_ = new ProHomeAutoData();
			}
			AutoData.MergeFrom(_1.AutoData);
		}
		UnlockedAutoFoods_.Add(_1.UnlockedAutoFoods_);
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
				Buildings_.AddEntriesFrom(_1, _repeated_Buildings_codec);
				break;
			case 26u:
				CustsomizeObjectInfos_.AddEntriesFrom(_1, _map_CustsomizeObjectInfos_codec);
				break;
			case 34u:
				MusicGameSongInfos_.AddEntriesFrom(_1, _repeated_MusicGameSongInfos_codec);
				break;
			case 40u:
			case 42u:
				UnlockMusicGameSongIds_.AddEntriesFrom(_1, _repeated_UnlockMusicGameSongIds_codec);
				break;
			case 48u:
			case 50u:
				UnlockBgmSongIds_.AddEntriesFrom(_1, _repeated_UnlockBgmSongIds_codec);
				break;
			case 56u:
				CurrBgmSongId = _1.ReadInt32();
				break;
			case 64u:
				IsCollectionItem = _1.ReadBool();
				break;
			case 74u:
				if (AutoData_ == null)
				{
					AutoData_ = new ProHomeAutoData();
				}
				_1.ReadMessage(AutoData_);
				break;
			case 80u:
			case 82u:
				UnlockedAutoFoods_.AddEntriesFrom(_1, _repeated_UnlockedAutoFoods_codec);
				break;
			}
		}
	}
}
