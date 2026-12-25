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
	public HomeDataSectionNtf(HomeDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Buildings_ = p1.Buildings_.Clone();
		CustsomizeObjectInfos_ = p1.CustsomizeObjectInfos_.Clone();
		MusicGameSongInfos_ = p1.MusicGameSongInfos_.Clone();
		UnlockMusicGameSongIds_ = p1.UnlockMusicGameSongIds_.Clone();
		UnlockBgmSongIds_ = p1.UnlockBgmSongIds_.Clone();
		CurrBgmSongId_ = p1.CurrBgmSongId_;
		IsCollectionItem_ = p1.IsCollectionItem_;
		AutoData_ = ((p1.AutoData_ != null) ? p1.AutoData_.Clone() : null);
		UnlockedAutoFoods_ = p1.UnlockedAutoFoods_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeDataSectionNtf Clone()
	{
		return new HomeDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeDataSectionNtf p1)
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
		if (!Buildings_.Equals(p1.Buildings_))
		{
			return false;
		}
		if (!CustsomizeObjectInfos.Equals(p1.CustsomizeObjectInfos))
		{
			return false;
		}
		if (!MusicGameSongInfos_.Equals(p1.MusicGameSongInfos_))
		{
			return false;
		}
		if (!UnlockMusicGameSongIds_.Equals(p1.UnlockMusicGameSongIds_))
		{
			return false;
		}
		if (!UnlockBgmSongIds_.Equals(p1.UnlockBgmSongIds_))
		{
			return false;
		}
		if (CurrBgmSongId != p1.CurrBgmSongId)
		{
			return false;
		}
		if (IsCollectionItem != p1.IsCollectionItem)
		{
			return false;
		}
		if (!object.Equals(AutoData, p1.AutoData))
		{
			return false;
		}
		if (!UnlockedAutoFoods_.Equals(p1.UnlockedAutoFoods_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		Buildings_.WriteTo(p1, _repeated_Buildings_codec);
		CustsomizeObjectInfos_.WriteTo(p1, _map_CustsomizeObjectInfos_codec);
		MusicGameSongInfos_.WriteTo(p1, _repeated_MusicGameSongInfos_codec);
		UnlockMusicGameSongIds_.WriteTo(p1, _repeated_UnlockMusicGameSongIds_codec);
		UnlockBgmSongIds_.WriteTo(p1, _repeated_UnlockBgmSongIds_codec);
		if (CurrBgmSongId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CurrBgmSongId);
		}
		if (IsCollectionItem)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsCollectionItem);
		}
		if (AutoData_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(AutoData);
		}
		UnlockedAutoFoods_.WriteTo(p1, _repeated_UnlockedAutoFoods_codec);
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
	public void MergeFrom(HomeDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		Buildings_.Add(p1.Buildings_);
		CustsomizeObjectInfos_.Add(p1.CustsomizeObjectInfos_);
		MusicGameSongInfos_.Add(p1.MusicGameSongInfos_);
		UnlockMusicGameSongIds_.Add(p1.UnlockMusicGameSongIds_);
		UnlockBgmSongIds_.Add(p1.UnlockBgmSongIds_);
		if (p1.CurrBgmSongId != 0)
		{
			CurrBgmSongId = p1.CurrBgmSongId;
		}
		if (p1.IsCollectionItem)
		{
			IsCollectionItem = p1.IsCollectionItem;
		}
		if (p1.AutoData_ != null)
		{
			if (AutoData_ == null)
			{
				AutoData_ = new ProHomeAutoData();
			}
			AutoData.MergeFrom(p1.AutoData);
		}
		UnlockedAutoFoods_.Add(p1.UnlockedAutoFoods_);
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
				Buildings_.AddEntriesFrom(p1, _repeated_Buildings_codec);
				break;
			case 26u:
				CustsomizeObjectInfos_.AddEntriesFrom(p1, _map_CustsomizeObjectInfos_codec);
				break;
			case 34u:
				MusicGameSongInfos_.AddEntriesFrom(p1, _repeated_MusicGameSongInfos_codec);
				break;
			case 40u:
			case 42u:
				UnlockMusicGameSongIds_.AddEntriesFrom(p1, _repeated_UnlockMusicGameSongIds_codec);
				break;
			case 48u:
			case 50u:
				UnlockBgmSongIds_.AddEntriesFrom(p1, _repeated_UnlockBgmSongIds_codec);
				break;
			case 56u:
				CurrBgmSongId = p1.ReadInt32();
				break;
			case 64u:
				IsCollectionItem = p1.ReadBool();
				break;
			case 74u:
				if (AutoData_ == null)
				{
					AutoData_ = new ProHomeAutoData();
				}
				p1.ReadMessage(AutoData_);
				break;
			case 80u:
			case 82u:
				UnlockedAutoFoods_.AddEntriesFrom(p1, _repeated_UnlockedAutoFoods_codec);
				break;
			}
		}
	}
}
