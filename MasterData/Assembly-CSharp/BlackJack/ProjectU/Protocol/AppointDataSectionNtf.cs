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
	public AppointDataSectionNtf(AppointDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		AppointInfo_ = ((p1.AppointInfo_ != null) ? p1.AppointInfo_.Clone() : null);
		AutoUseEnergyFishCount_ = p1.AutoUseEnergyFishCount_;
		UseDailyRewardTimesFunctionTypeList_ = p1.UseDailyRewardTimesFunctionTypeList_.Clone();
		PreferUseDailyRewardTimesFunctionType_ = p1.PreferUseDailyRewardTimesFunctionType_;
		UniqueLevelId2PassRound_ = p1.UniqueLevelId2PassRound_.Clone();
		AutoUseBoxEnergyCount_ = p1.AutoUseBoxEnergyCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointDataSectionNtf Clone()
	{
		return new AppointDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointDataSectionNtf p1)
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
		if (!object.Equals(AppointInfo, p1.AppointInfo))
		{
			return false;
		}
		if (AutoUseEnergyFishCount != p1.AutoUseEnergyFishCount)
		{
			return false;
		}
		if (!UseDailyRewardTimesFunctionTypeList_.Equals(p1.UseDailyRewardTimesFunctionTypeList_))
		{
			return false;
		}
		if (PreferUseDailyRewardTimesFunctionType != p1.PreferUseDailyRewardTimesFunctionType)
		{
			return false;
		}
		if (!UniqueLevelId2PassRound.Equals(p1.UniqueLevelId2PassRound))
		{
			return false;
		}
		if (AutoUseBoxEnergyCount != p1.AutoUseBoxEnergyCount)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (AppointInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(AppointInfo);
		}
		if (AutoUseEnergyFishCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AutoUseEnergyFishCount);
		}
		UseDailyRewardTimesFunctionTypeList_.WriteTo(p1, _repeated_UseDailyRewardTimesFunctionTypeList_codec);
		if (PreferUseDailyRewardTimesFunctionType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PreferUseDailyRewardTimesFunctionType);
		}
		UniqueLevelId2PassRound_.WriteTo(p1, _map_UniqueLevelId2PassRound_codec);
		if (AutoUseBoxEnergyCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(AutoUseBoxEnergyCount);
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
	public void MergeFrom(AppointDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.AppointInfo_ != null)
		{
			if (AppointInfo_ == null)
			{
				AppointInfo_ = new ProAppointInfo();
			}
			AppointInfo.MergeFrom(p1.AppointInfo);
		}
		if (p1.AutoUseEnergyFishCount != 0)
		{
			AutoUseEnergyFishCount = p1.AutoUseEnergyFishCount;
		}
		UseDailyRewardTimesFunctionTypeList_.Add(p1.UseDailyRewardTimesFunctionTypeList_);
		if (p1.PreferUseDailyRewardTimesFunctionType != 0)
		{
			PreferUseDailyRewardTimesFunctionType = p1.PreferUseDailyRewardTimesFunctionType;
		}
		UniqueLevelId2PassRound_.Add(p1.UniqueLevelId2PassRound_);
		if (p1.AutoUseBoxEnergyCount != 0)
		{
			AutoUseBoxEnergyCount = p1.AutoUseBoxEnergyCount;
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
				if (AppointInfo_ == null)
				{
					AppointInfo_ = new ProAppointInfo();
				}
				p1.ReadMessage(AppointInfo_);
				break;
			case 24u:
				AutoUseEnergyFishCount = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				UseDailyRewardTimesFunctionTypeList_.AddEntriesFrom(p1, _repeated_UseDailyRewardTimesFunctionTypeList_codec);
				break;
			case 40u:
				PreferUseDailyRewardTimesFunctionType = p1.ReadInt32();
				break;
			case 50u:
				UniqueLevelId2PassRound_.AddEntriesFrom(p1, _map_UniqueLevelId2PassRound_codec);
				break;
			case 56u:
				AutoUseBoxEnergyCount = p1.ReadInt32();
				break;
			}
		}
	}
}
