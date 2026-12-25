using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouPrefabChangeBaseReq : IMessage<SBSectHuanShouPrefabChangeBaseReq>, IMessage, IEquatable<SBSectHuanShouPrefabChangeBaseReq>, IDeepCloneable<SBSectHuanShouPrefabChangeBaseReq>
{
	private static readonly MessageParser<SBSectHuanShouPrefabChangeBaseReq> _parser = new MessageParser<SBSectHuanShouPrefabChangeBaseReq>(() => new SBSectHuanShouPrefabChangeBaseReq());

	private UnknownFieldSet _unknownFields;

	public const int PrefabIdxFieldNumber = 1;

	private int PrefabIdx_;

	public const int HuanShouIdFieldNumber = 2;

	private int HuanShouId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouPrefabChangeBaseReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(12);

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
	public SBSectHuanShouPrefabChangeBaseReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeBaseReq(SBSectHuanShouPrefabChangeBaseReq p1)
		: this()
	{
		PrefabIdx_ = p1.PrefabIdx_;
		HuanShouId_ = p1.HuanShouId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeBaseReq Clone()
	{
		return new SBSectHuanShouPrefabChangeBaseReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouPrefabChangeBaseReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrefabChangeBaseReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PrefabIdx != p1.PrefabIdx)
		{
			return false;
		}
		if (HuanShouId != p1.HuanShouId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PrefabIdx != 0)
		{
			num ^= PrefabIdx.GetHashCode();
		}
		if (HuanShouId != 0)
		{
			num ^= HuanShouId.GetHashCode();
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
		if (PrefabIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PrefabIdx);
		}
		if (HuanShouId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HuanShouId);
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
		if (PrefabIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrefabIdx);
		}
		if (HuanShouId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HuanShouId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouPrefabChangeBaseReq p1)
	{
		if (p1 != null)
		{
			if (p1.PrefabIdx != 0)
			{
				PrefabIdx = p1.PrefabIdx;
			}
			if (p1.HuanShouId != 0)
			{
				HuanShouId = p1.HuanShouId;
			}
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
				PrefabIdx = p1.ReadInt32();
				break;
			case 16u:
				HuanShouId = p1.ReadInt32();
				break;
			}
		}
	}
}
