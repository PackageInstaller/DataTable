using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouSnapshotInfo : IMessage<ProSBSectHuanShouSnapshotInfo>, IMessage, IEquatable<ProSBSectHuanShouSnapshotInfo>, IDeepCloneable<ProSBSectHuanShouSnapshotInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouSnapshotInfo> _parser = new MessageParser<ProSBSectHuanShouSnapshotInfo>(() => new ProSBSectHuanShouSnapshotInfo());

	private UnknownFieldSet _unknownFields;

	public const int SnapshotIdxFieldNumber = 1;

	private int SnapshotIdx_;

	public const int HuanShouIdFieldNumber = 2;

	private int HuanShouId_;

	public const int CrystalPlateIdFieldNumber = 3;

	private int CrystalPlateId_;

	public const int CrystalSlotSnapshotsFieldNumber = 4;

	private static readonly FieldCodec<ProSBSectHuanShouCrystalSlotInfo> _repeated_CrystalSlotSnapshots_codec = FieldCodec.ForMessage(34u, ProSBSectHuanShouCrystalSlotInfo.Parser);

	private readonly RepeatedField<ProSBSectHuanShouCrystalSlotInfo> CrystalSlotSnapshots_ = new RepeatedField<ProSBSectHuanShouCrystalSlotInfo>();

	public const int SavedSeasonFieldNumber = 5;

	private int SavedSeason_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouSnapshotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(70);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SnapshotIdx
	{
		get
		{
			return SnapshotIdx_;
		}
		set
		{
			SnapshotIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HuanShouId
	{
		get
		{
			return HuanShouId_;
		}
		set
		{
			HuanShouId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CrystalPlateId
	{
		get
		{
			return CrystalPlateId_;
		}
		set
		{
			CrystalPlateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectHuanShouCrystalSlotInfo> CrystalSlotSnapshots => CrystalSlotSnapshots_;

	[DebuggerNonUserCode]
	public int SavedSeason
	{
		get
		{
			return SavedSeason_;
		}
		set
		{
			SavedSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouSnapshotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouSnapshotInfo(ProSBSectHuanShouSnapshotInfo _1)
		: this()
	{
		SnapshotIdx_ = _1.SnapshotIdx_;
		HuanShouId_ = _1.HuanShouId_;
		CrystalPlateId_ = _1.CrystalPlateId_;
		CrystalSlotSnapshots_ = _1.CrystalSlotSnapshots_.Clone();
		SavedSeason_ = _1.SavedSeason_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouSnapshotInfo Clone()
	{
		return new ProSBSectHuanShouSnapshotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectHuanShouSnapshotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouSnapshotInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SnapshotIdx != _1.SnapshotIdx)
		{
			return false;
		}
		if (HuanShouId != _1.HuanShouId)
		{
			return false;
		}
		if (CrystalPlateId != _1.CrystalPlateId)
		{
			return false;
		}
		if (!CrystalSlotSnapshots_.Equals(_1.CrystalSlotSnapshots_))
		{
			return false;
		}
		if (SavedSeason != _1.SavedSeason)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SnapshotIdx != 0)
		{
			num ^= SnapshotIdx.GetHashCode();
		}
		if (HuanShouId != 0)
		{
			num ^= HuanShouId.GetHashCode();
		}
		if (CrystalPlateId != 0)
		{
			num ^= CrystalPlateId.GetHashCode();
		}
		num ^= CrystalSlotSnapshots_.GetHashCode();
		if (SavedSeason != 0)
		{
			num ^= SavedSeason.GetHashCode();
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
		if (SnapshotIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SnapshotIdx);
		}
		if (HuanShouId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HuanShouId);
		}
		if (CrystalPlateId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CrystalPlateId);
		}
		CrystalSlotSnapshots_.WriteTo(_1, _repeated_CrystalSlotSnapshots_codec);
		if (SavedSeason != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SavedSeason);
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
		if (SnapshotIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SnapshotIdx);
		}
		if (HuanShouId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HuanShouId);
		}
		if (CrystalPlateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlateId);
		}
		num += CrystalSlotSnapshots_.CalculateSize(_repeated_CrystalSlotSnapshots_codec);
		if (SavedSeason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SavedSeason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouSnapshotInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SnapshotIdx != 0)
			{
				SnapshotIdx = _1.SnapshotIdx;
			}
			if (_1.HuanShouId != 0)
			{
				HuanShouId = _1.HuanShouId;
			}
			if (_1.CrystalPlateId != 0)
			{
				CrystalPlateId = _1.CrystalPlateId;
			}
			CrystalSlotSnapshots_.Add(_1.CrystalSlotSnapshots_);
			if (_1.SavedSeason != 0)
			{
				SavedSeason = _1.SavedSeason;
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
			case 8u:
				SnapshotIdx = _1.ReadInt32();
				break;
			case 16u:
				HuanShouId = _1.ReadInt32();
				break;
			case 24u:
				CrystalPlateId = _1.ReadInt32();
				break;
			case 34u:
				CrystalSlotSnapshots_.AddEntriesFrom(_1, _repeated_CrystalSlotSnapshots_codec);
				break;
			case 40u:
				SavedSeason = _1.ReadInt32();
				break;
			}
		}
	}
}
