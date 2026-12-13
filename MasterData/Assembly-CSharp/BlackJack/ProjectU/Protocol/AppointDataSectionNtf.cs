using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointDataSectionNtf : IMessage<AppointDataSectionNtf>, IMessage, IEquatable<AppointDataSectionNtf>, IDeepCloneable<AppointDataSectionNtf>
{
	private static readonly MessageParser<AppointDataSectionNtf> _parser = new MessageParser<AppointDataSectionNtf>(() => new AppointDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int AppointInfoFieldNumber = 2;

	private ProAppointInfo AppointInfo_;

	public const int AutoUseEnergyFishCountFieldNumber = 3;

	private int AutoUseEnergyFishCount_;

	public const int UseDailyRewardTimesFunctionTypeListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UseDailyRewardTimesFunctionTypeList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> UseDailyRewardTimesFunctionTypeList_ = new RepeatedField<int>();

	public const int PreferUseDailyRewardTimesFunctionTypeFieldNumber = 5;

	private int PreferUseDailyRewardTimesFunctionType_;

	public const int UniqueLevelId2PassRoundFieldNumber = 6;

	private static readonly MapField<ulong, int>.Codec _map_UniqueLevelId2PassRound_codec = new MapField<ulong, int>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<ulong, int> UniqueLevelId2PassRound_ = new MapField<ulong, int>();

	public const int AutoUseBoxEnergyCountFieldNumber = 7;

	private int AutoUseBoxEnergyCount_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(74);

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
	public ProAppointInfo AppointInfo
	{
		get
		{
			return AppointInfo_;
		}
		set
		{
			AppointInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoUseEnergyFishCount
	{
		get
		{
			return AutoUseEnergyFishCount_;
		}
		set
		{
			AutoUseEnergyFishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UseDailyRewardTimesFunctionTypeList => UseDailyRewardTimesFunctionTypeList_;

	[DebuggerNonUserCode]
	public int PreferUseDailyRewardTimesFunctionType
	{
		get
		{
			return PreferUseDailyRewardTimesFunctionType_;
		}
		set
		{
			PreferUseDailyRewardTimesFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<ulong, int> UniqueLevelId2PassRound => UniqueLevelId2PassRound_;

	[DebuggerNonUserCode]
	public int AutoUseBoxEnergyCount
	{
		get
		{
			return AutoUseBoxEnergyCount_;
		}
		set
		{
			AutoUseBoxEnergyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public AppointDataSectionNtf(AppointDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		AppointInfo_ = ((_1.AppointInfo_ != null) ? _1.AppointInfo_.Clone() : null);
		AutoUseEnergyFishCount_ = _1.AutoUseEnergyFishCount_;
		UseDailyRewardTimesFunctionTypeList_ = _1.UseDailyRewardTimesFunctionTypeList_.Clone();
		PreferUseDailyRewardTimesFunctionType_ = _1.PreferUseDailyRewardTimesFunctionType_;
		UniqueLevelId2PassRound_ = _1.UniqueLevelId2PassRound_.Clone();
		AutoUseBoxEnergyCount_ = _1.AutoUseBoxEnergyCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointDataSectionNtf Clone()
	{
		return new AppointDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AppointDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointDataSectionNtf _1)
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
		if (!object.Equals(AppointInfo, _1.AppointInfo))
		{
			return false;
		}
		if (AutoUseEnergyFishCount != _1.AutoUseEnergyFishCount)
		{
			return false;
		}
		if (!UseDailyRewardTimesFunctionTypeList_.Equals(_1.UseDailyRewardTimesFunctionTypeList_))
		{
			return false;
		}
		if (PreferUseDailyRewardTimesFunctionType != _1.PreferUseDailyRewardTimesFunctionType)
		{
			return false;
		}
		if (!UniqueLevelId2PassRound.Equals(_1.UniqueLevelId2PassRound))
		{
			return false;
		}
		if (AutoUseBoxEnergyCount != _1.AutoUseBoxEnergyCount)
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
		if (AppointInfo_ != null)
		{
			num ^= AppointInfo.GetHashCode();
		}
		if (AutoUseEnergyFishCount != 0)
		{
			num ^= AutoUseEnergyFishCount.GetHashCode();
		}
		num ^= UseDailyRewardTimesFunctionTypeList_.GetHashCode();
		if (PreferUseDailyRewardTimesFunctionType != 0)
		{
			num ^= PreferUseDailyRewardTimesFunctionType.GetHashCode();
		}
		num ^= UniqueLevelId2PassRound.GetHashCode();
		if (AutoUseBoxEnergyCount != 0)
		{
			num ^= AutoUseBoxEnergyCount.GetHashCode();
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
		if (AppointInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(AppointInfo);
		}
		if (AutoUseEnergyFishCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AutoUseEnergyFishCount);
		}
		UseDailyRewardTimesFunctionTypeList_.WriteTo(_1, _repeated_UseDailyRewardTimesFunctionTypeList_codec);
		if (PreferUseDailyRewardTimesFunctionType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PreferUseDailyRewardTimesFunctionType);
		}
		UniqueLevelId2PassRound_.WriteTo(_1, _map_UniqueLevelId2PassRound_codec);
		if (AutoUseBoxEnergyCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(AutoUseBoxEnergyCount);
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
		if (AppointInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AppointInfo);
		}
		if (AutoUseEnergyFishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoUseEnergyFishCount);
		}
		num += UseDailyRewardTimesFunctionTypeList_.CalculateSize(_repeated_UseDailyRewardTimesFunctionTypeList_codec);
		if (PreferUseDailyRewardTimesFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreferUseDailyRewardTimesFunctionType);
		}
		num += UniqueLevelId2PassRound_.CalculateSize(_map_UniqueLevelId2PassRound_codec);
		if (AutoUseBoxEnergyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoUseBoxEnergyCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.AppointInfo_ != null)
		{
			if (AppointInfo_ == null)
			{
				AppointInfo_ = new ProAppointInfo();
			}
			AppointInfo.MergeFrom(_1.AppointInfo);
		}
		if (_1.AutoUseEnergyFishCount != 0)
		{
			AutoUseEnergyFishCount = _1.AutoUseEnergyFishCount;
		}
		UseDailyRewardTimesFunctionTypeList_.Add(_1.UseDailyRewardTimesFunctionTypeList_);
		if (_1.PreferUseDailyRewardTimesFunctionType != 0)
		{
			PreferUseDailyRewardTimesFunctionType = _1.PreferUseDailyRewardTimesFunctionType;
		}
		UniqueLevelId2PassRound_.Add(_1.UniqueLevelId2PassRound_);
		if (_1.AutoUseBoxEnergyCount != 0)
		{
			AutoUseBoxEnergyCount = _1.AutoUseBoxEnergyCount;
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
				if (AppointInfo_ == null)
				{
					AppointInfo_ = new ProAppointInfo();
				}
				_1.ReadMessage(AppointInfo_);
				break;
			case 24u:
				AutoUseEnergyFishCount = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				UseDailyRewardTimesFunctionTypeList_.AddEntriesFrom(_1, _repeated_UseDailyRewardTimesFunctionTypeList_codec);
				break;
			case 40u:
				PreferUseDailyRewardTimesFunctionType = _1.ReadInt32();
				break;
			case 50u:
				UniqueLevelId2PassRound_.AddEntriesFrom(_1, _map_UniqueLevelId2PassRound_codec);
				break;
			case 56u:
				AutoUseBoxEnergyCount = _1.ReadInt32();
				break;
			}
		}
	}
}
