using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleDataSectionNtf : IMessage<GuildBattleDataSectionNtf>, IMessage, IEquatable<GuildBattleDataSectionNtf>, IDeepCloneable<GuildBattleDataSectionNtf>
{
	private static readonly MessageParser<GuildBattleDataSectionNtf> _parser = new MessageParser<GuildBattleDataSectionNtf>(() => new GuildBattleDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int LastSetDefFormationFieldNumber = 2;

	private ProGuildBattleSetDefFormationInfo LastSetDefFormation_;

	public const int CurAttackBattleInfoFieldNumber = 3;

	private ProGuildBattleAttackBattleInfo CurAttackBattleInfo_;

	public const int CurPVEBattleInfoFieldNumber = 4;

	private ProGuildBattlePVEBattleInfo CurPVEBattleInfo_;

	public const int SweepStorageCountFieldNumber = 5;

	private int SweepStorageCount_;

	public const int FinishPveLevelInfosFieldNumber = 6;

	private static readonly MapField<int, ProInt32List>.Codec _map_FinishPveLevelInfos_codec = new MapField<int, ProInt32List>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProInt32List.Parser), 50u);

	private readonly MapField<int, ProInt32List> FinishPveLevelInfos_ = new MapField<int, ProInt32List>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(50);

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
	public ProGuildBattleSetDefFormationInfo LastSetDefFormation
	{
		get
		{
			return LastSetDefFormation_;
		}
		set
		{
			LastSetDefFormation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleAttackBattleInfo CurAttackBattleInfo
	{
		get
		{
			return CurAttackBattleInfo_;
		}
		set
		{
			CurAttackBattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePVEBattleInfo CurPVEBattleInfo
	{
		get
		{
			return CurPVEBattleInfo_;
		}
		set
		{
			CurPVEBattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepStorageCount
	{
		get
		{
			return SweepStorageCount_;
		}
		set
		{
			SweepStorageCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProInt32List> FinishPveLevelInfos => FinishPveLevelInfos_;

	[DebuggerNonUserCode]
	public GuildBattleDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleDataSectionNtf(GuildBattleDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		LastSetDefFormation_ = ((_1.LastSetDefFormation_ != null) ? _1.LastSetDefFormation_.Clone() : null);
		CurAttackBattleInfo_ = ((_1.CurAttackBattleInfo_ != null) ? _1.CurAttackBattleInfo_.Clone() : null);
		CurPVEBattleInfo_ = ((_1.CurPVEBattleInfo_ != null) ? _1.CurPVEBattleInfo_.Clone() : null);
		SweepStorageCount_ = _1.SweepStorageCount_;
		FinishPveLevelInfos_ = _1.FinishPveLevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleDataSectionNtf Clone()
	{
		return new GuildBattleDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleDataSectionNtf _1)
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
		if (!object.Equals(LastSetDefFormation, _1.LastSetDefFormation))
		{
			return false;
		}
		if (!object.Equals(CurAttackBattleInfo, _1.CurAttackBattleInfo))
		{
			return false;
		}
		if (!object.Equals(CurPVEBattleInfo, _1.CurPVEBattleInfo))
		{
			return false;
		}
		if (SweepStorageCount != _1.SweepStorageCount)
		{
			return false;
		}
		if (!FinishPveLevelInfos.Equals(_1.FinishPveLevelInfos))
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
		if (LastSetDefFormation_ != null)
		{
			num ^= LastSetDefFormation.GetHashCode();
		}
		if (CurAttackBattleInfo_ != null)
		{
			num ^= CurAttackBattleInfo.GetHashCode();
		}
		if (CurPVEBattleInfo_ != null)
		{
			num ^= CurPVEBattleInfo.GetHashCode();
		}
		if (SweepStorageCount != 0)
		{
			num ^= SweepStorageCount.GetHashCode();
		}
		num ^= FinishPveLevelInfos.GetHashCode();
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
		if (LastSetDefFormation_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(LastSetDefFormation);
		}
		if (CurAttackBattleInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(CurAttackBattleInfo);
		}
		if (CurPVEBattleInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CurPVEBattleInfo);
		}
		if (SweepStorageCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SweepStorageCount);
		}
		FinishPveLevelInfos_.WriteTo(_1, _map_FinishPveLevelInfos_codec);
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
		if (LastSetDefFormation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LastSetDefFormation);
		}
		if (CurAttackBattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurAttackBattleInfo);
		}
		if (CurPVEBattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurPVEBattleInfo);
		}
		if (SweepStorageCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepStorageCount);
		}
		num += FinishPveLevelInfos_.CalculateSize(_map_FinishPveLevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.LastSetDefFormation_ != null)
		{
			if (LastSetDefFormation_ == null)
			{
				LastSetDefFormation_ = new ProGuildBattleSetDefFormationInfo();
			}
			LastSetDefFormation.MergeFrom(_1.LastSetDefFormation);
		}
		if (_1.CurAttackBattleInfo_ != null)
		{
			if (CurAttackBattleInfo_ == null)
			{
				CurAttackBattleInfo_ = new ProGuildBattleAttackBattleInfo();
			}
			CurAttackBattleInfo.MergeFrom(_1.CurAttackBattleInfo);
		}
		if (_1.CurPVEBattleInfo_ != null)
		{
			if (CurPVEBattleInfo_ == null)
			{
				CurPVEBattleInfo_ = new ProGuildBattlePVEBattleInfo();
			}
			CurPVEBattleInfo.MergeFrom(_1.CurPVEBattleInfo);
		}
		if (_1.SweepStorageCount != 0)
		{
			SweepStorageCount = _1.SweepStorageCount;
		}
		FinishPveLevelInfos_.Add(_1.FinishPveLevelInfos_);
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
				if (LastSetDefFormation_ == null)
				{
					LastSetDefFormation_ = new ProGuildBattleSetDefFormationInfo();
				}
				_1.ReadMessage(LastSetDefFormation_);
				break;
			case 26u:
				if (CurAttackBattleInfo_ == null)
				{
					CurAttackBattleInfo_ = new ProGuildBattleAttackBattleInfo();
				}
				_1.ReadMessage(CurAttackBattleInfo_);
				break;
			case 34u:
				if (CurPVEBattleInfo_ == null)
				{
					CurPVEBattleInfo_ = new ProGuildBattlePVEBattleInfo();
				}
				_1.ReadMessage(CurPVEBattleInfo_);
				break;
			case 40u:
				SweepStorageCount = _1.ReadInt32();
				break;
			case 50u:
				FinishPveLevelInfos_.AddEntriesFrom(_1, _map_FinishPveLevelInfos_codec);
				break;
			}
		}
	}
}
