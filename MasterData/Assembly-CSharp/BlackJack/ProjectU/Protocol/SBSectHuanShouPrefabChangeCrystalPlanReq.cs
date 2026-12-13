using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouPrefabChangeCrystalPlanReq : IMessage<SBSectHuanShouPrefabChangeCrystalPlanReq>, IMessage, IEquatable<SBSectHuanShouPrefabChangeCrystalPlanReq>, IDeepCloneable<SBSectHuanShouPrefabChangeCrystalPlanReq>
{
	private static readonly MessageParser<SBSectHuanShouPrefabChangeCrystalPlanReq> _parser = new MessageParser<SBSectHuanShouPrefabChangeCrystalPlanReq>(() => new SBSectHuanShouPrefabChangeCrystalPlanReq());

	private UnknownFieldSet _unknownFields;

	public const int PrefabIdxFieldNumber = 1;

	private int PrefabIdx_;

	public const int CrystalPlanIdFieldNumber = 2;

	private int CrystalPlanId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouPrefabChangeCrystalPlanReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(14);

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
	public int CrystalPlanId
	{
		get
		{
			return CrystalPlanId_;
		}
		set
		{
			CrystalPlanId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeCrystalPlanReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeCrystalPlanReq(SBSectHuanShouPrefabChangeCrystalPlanReq _1)
		: this()
	{
		PrefabIdx_ = _1.PrefabIdx_;
		CrystalPlanId_ = _1.CrystalPlanId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeCrystalPlanReq Clone()
	{
		return new SBSectHuanShouPrefabChangeCrystalPlanReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouPrefabChangeCrystalPlanReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrefabChangeCrystalPlanReq _1)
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
		if (CrystalPlanId != _1.CrystalPlanId)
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
		if (CrystalPlanId != 0)
		{
			num ^= CrystalPlanId.GetHashCode();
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
		if (CrystalPlanId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CrystalPlanId);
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
		if (CrystalPlanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlanId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouPrefabChangeCrystalPlanReq _1)
	{
		if (_1 != null)
		{
			if (_1.PrefabIdx != 0)
			{
				PrefabIdx = _1.PrefabIdx;
			}
			if (_1.CrystalPlanId != 0)
			{
				CrystalPlanId = _1.CrystalPlanId;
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
			case 16u:
				CrystalPlanId = _1.ReadInt32();
				break;
			}
		}
	}
}
