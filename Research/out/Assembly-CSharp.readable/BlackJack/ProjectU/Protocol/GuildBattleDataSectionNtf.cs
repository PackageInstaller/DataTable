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
	public GuildBattleDataSectionNtf(GuildBattleDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		LastSetDefFormation_ = ((p1.LastSetDefFormation_ != null) ? p1.LastSetDefFormation_.Clone() : null);
		CurAttackBattleInfo_ = ((p1.CurAttackBattleInfo_ != null) ? p1.CurAttackBattleInfo_.Clone() : null);
		CurPVEBattleInfo_ = ((p1.CurPVEBattleInfo_ != null) ? p1.CurPVEBattleInfo_.Clone() : null);
		SweepStorageCount_ = p1.SweepStorageCount_;
		FinishPveLevelInfos_ = p1.FinishPveLevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleDataSectionNtf Clone()
	{
		return new GuildBattleDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleDataSectionNtf p1)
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
		if (!object.Equals(LastSetDefFormation, p1.LastSetDefFormation))
		{
			return false;
		}
		if (!object.Equals(CurAttackBattleInfo, p1.CurAttackBattleInfo))
		{
			return false;
		}
		if (!object.Equals(CurPVEBattleInfo, p1.CurPVEBattleInfo))
		{
			return false;
		}
		if (SweepStorageCount != p1.SweepStorageCount)
		{
			return false;
		}
		if (!FinishPveLevelInfos.Equals(p1.FinishPveLevelInfos))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (LastSetDefFormation_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(LastSetDefFormation);
		}
		if (CurAttackBattleInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CurAttackBattleInfo);
		}
		if (CurPVEBattleInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CurPVEBattleInfo);
		}
		if (SweepStorageCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SweepStorageCount);
		}
		FinishPveLevelInfos_.WriteTo(p1, _map_FinishPveLevelInfos_codec);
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
	public void MergeFrom(GuildBattleDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.LastSetDefFormation_ != null)
		{
			if (LastSetDefFormation_ == null)
			{
				LastSetDefFormation_ = new ProGuildBattleSetDefFormationInfo();
			}
			LastSetDefFormation.MergeFrom(p1.LastSetDefFormation);
		}
		if (p1.CurAttackBattleInfo_ != null)
		{
			if (CurAttackBattleInfo_ == null)
			{
				CurAttackBattleInfo_ = new ProGuildBattleAttackBattleInfo();
			}
			CurAttackBattleInfo.MergeFrom(p1.CurAttackBattleInfo);
		}
		if (p1.CurPVEBattleInfo_ != null)
		{
			if (CurPVEBattleInfo_ == null)
			{
				CurPVEBattleInfo_ = new ProGuildBattlePVEBattleInfo();
			}
			CurPVEBattleInfo.MergeFrom(p1.CurPVEBattleInfo);
		}
		if (p1.SweepStorageCount != 0)
		{
			SweepStorageCount = p1.SweepStorageCount;
		}
		FinishPveLevelInfos_.Add(p1.FinishPveLevelInfos_);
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
				if (LastSetDefFormation_ == null)
				{
					LastSetDefFormation_ = new ProGuildBattleSetDefFormationInfo();
				}
				p1.ReadMessage(LastSetDefFormation_);
				break;
			case 26u:
				if (CurAttackBattleInfo_ == null)
				{
					CurAttackBattleInfo_ = new ProGuildBattleAttackBattleInfo();
				}
				p1.ReadMessage(CurAttackBattleInfo_);
				break;
			case 34u:
				if (CurPVEBattleInfo_ == null)
				{
					CurPVEBattleInfo_ = new ProGuildBattlePVEBattleInfo();
				}
				p1.ReadMessage(CurPVEBattleInfo_);
				break;
			case 40u:
				SweepStorageCount = p1.ReadInt32();
				break;
			case 50u:
				FinishPveLevelInfos_.AddEntriesFrom(p1, _map_FinishPveLevelInfos_codec);
				break;
			}
		}
	}
}
