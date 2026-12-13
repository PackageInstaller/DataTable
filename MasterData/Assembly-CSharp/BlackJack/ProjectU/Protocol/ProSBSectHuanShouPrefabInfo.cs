using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouPrefabInfo : IMessage<ProSBSectHuanShouPrefabInfo>, IMessage, IEquatable<ProSBSectHuanShouPrefabInfo>, IDeepCloneable<ProSBSectHuanShouPrefabInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouPrefabInfo> _parser = new MessageParser<ProSBSectHuanShouPrefabInfo>(() => new ProSBSectHuanShouPrefabInfo());

	private UnknownFieldSet _unknownFields;

	public const int PrefabIdxFieldNumber = 1;

	private int PrefabIdx_;

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	public const int HuanShouIdFieldNumber = 3;

	private int HuanShouId_;

	public const int CrystalPlanIdxFieldNumber = 4;

	private int CrystalPlanIdx_;

	public const int IsSavedAsPrefabFieldNumber = 5;

	private bool IsSavedAsPrefab_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouPrefabInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PrefabIdx
	{
		get
		{
			return PrefabIdx_;
		}
		set
		{
			PrefabIdx_ = value;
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
	public int CrystalPlanIdx
	{
		get
		{
			return CrystalPlanIdx_;
		}
		set
		{
			CrystalPlanIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSavedAsPrefab
	{
		get
		{
			return IsSavedAsPrefab_;
		}
		set
		{
			IsSavedAsPrefab_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouPrefabInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouPrefabInfo(ProSBSectHuanShouPrefabInfo _1)
		: this()
	{
		PrefabIdx_ = _1.PrefabIdx_;
		Name_ = _1.Name_;
		HuanShouId_ = _1.HuanShouId_;
		CrystalPlanIdx_ = _1.CrystalPlanIdx_;
		IsSavedAsPrefab_ = _1.IsSavedAsPrefab_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouPrefabInfo Clone()
	{
		return new ProSBSectHuanShouPrefabInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectHuanShouPrefabInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouPrefabInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PrefabIdx != _1.PrefabIdx)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (HuanShouId != _1.HuanShouId)
		{
			return false;
		}
		if (CrystalPlanIdx != _1.CrystalPlanIdx)
		{
			return false;
		}
		if (IsSavedAsPrefab != _1.IsSavedAsPrefab)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PrefabIdx != 0)
		{
			num ^= PrefabIdx.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (HuanShouId != 0)
		{
			num ^= HuanShouId.GetHashCode();
		}
		if (CrystalPlanIdx != 0)
		{
			num ^= CrystalPlanIdx.GetHashCode();
		}
		if (IsSavedAsPrefab)
		{
			num ^= IsSavedAsPrefab.GetHashCode();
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
		if (PrefabIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PrefabIdx);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Name);
		}
		if (HuanShouId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HuanShouId);
		}
		if (CrystalPlanIdx != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CrystalPlanIdx);
		}
		if (IsSavedAsPrefab)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsSavedAsPrefab);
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
		if (PrefabIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrefabIdx);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HuanShouId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HuanShouId);
		}
		if (CrystalPlanIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlanIdx);
		}
		if (IsSavedAsPrefab)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouPrefabInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PrefabIdx != 0)
			{
				PrefabIdx = _1.PrefabIdx;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.HuanShouId != 0)
			{
				HuanShouId = _1.HuanShouId;
			}
			if (_1.CrystalPlanIdx != 0)
			{
				CrystalPlanIdx = _1.CrystalPlanIdx;
			}
			if (_1.IsSavedAsPrefab)
			{
				IsSavedAsPrefab = _1.IsSavedAsPrefab;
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
				PrefabIdx = _1.ReadInt32();
				break;
			case 18u:
				Name = _1.ReadString();
				break;
			case 24u:
				HuanShouId = _1.ReadInt32();
				break;
			case 32u:
				CrystalPlanIdx = _1.ReadInt32();
				break;
			case 40u:
				IsSavedAsPrefab = _1.ReadBool();
				break;
			}
		}
	}
}
