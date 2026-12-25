using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouCrystalPlanInfo : IMessage<ProSBSectHuanShouCrystalPlanInfo>, IMessage, IEquatable<ProSBSectHuanShouCrystalPlanInfo>, IDeepCloneable<ProSBSectHuanShouCrystalPlanInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouCrystalPlanInfo> _parser = new MessageParser<ProSBSectHuanShouCrystalPlanInfo>(() => new ProSBSectHuanShouCrystalPlanInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlanIdxFieldNumber = 1;

	private int PlanIdx_;

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	public const int CrystalPlateIdFieldNumber = 3;

	private int CrystalPlateId_;

	public const int SlotCrystalIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_SlotCrystalIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> SlotCrystalIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouCrystalPlanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PlanIdx
	{
		get
		{
			return PlanIdx_;
		}
		set
		{
			PlanIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<long> SlotCrystalIds => SlotCrystalIds_;

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalPlanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalPlanInfo(ProSBSectHuanShouCrystalPlanInfo p1)
		: this()
	{
		PlanIdx_ = p1.PlanIdx_;
		Name_ = p1.Name_;
		CrystalPlateId_ = p1.CrystalPlateId_;
		SlotCrystalIds_ = p1.SlotCrystalIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalPlanInfo Clone()
	{
		return new ProSBSectHuanShouCrystalPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectHuanShouCrystalPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCrystalPlanInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PlanIdx != p1.PlanIdx)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (CrystalPlateId != p1.CrystalPlateId)
		{
			return false;
		}
		if (!SlotCrystalIds_.Equals(p1.SlotCrystalIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlanIdx != 0)
		{
			num ^= PlanIdx.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (CrystalPlateId != 0)
		{
			num ^= CrystalPlateId.GetHashCode();
		}
		num ^= SlotCrystalIds_.GetHashCode();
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
		if (PlanIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PlanIdx);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Name);
		}
		if (CrystalPlateId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CrystalPlateId);
		}
		SlotCrystalIds_.WriteTo(p1, _repeated_SlotCrystalIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PlanIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlanIdx);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (CrystalPlateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlateId);
		}
		num += SlotCrystalIds_.CalculateSize(_repeated_SlotCrystalIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouCrystalPlanInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PlanIdx != 0)
			{
				PlanIdx = p1.PlanIdx;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.CrystalPlateId != 0)
			{
				CrystalPlateId = p1.CrystalPlateId;
			}
			SlotCrystalIds_.Add(p1.SlotCrystalIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				PlanIdx = p1.ReadInt32();
				break;
			case 18u:
				Name = p1.ReadString();
				break;
			case 24u:
				CrystalPlateId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				SlotCrystalIds_.AddEntriesFrom(p1, _repeated_SlotCrystalIds_codec);
				break;
			}
		}
	}
}
