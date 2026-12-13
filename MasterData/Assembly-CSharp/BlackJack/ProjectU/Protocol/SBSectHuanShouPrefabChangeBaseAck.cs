using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouPrefabChangeBaseAck : IMessage<SBSectHuanShouPrefabChangeBaseAck>, IMessage, IEquatable<SBSectHuanShouPrefabChangeBaseAck>, IDeepCloneable<SBSectHuanShouPrefabChangeBaseAck>
{
	private static readonly MessageParser<SBSectHuanShouPrefabChangeBaseAck> _parser = new MessageParser<SBSectHuanShouPrefabChangeBaseAck>(() => new SBSectHuanShouPrefabChangeBaseAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PrefabIdxFieldNumber = 2;

	private int PrefabIdx_;

	public const int HuanShouIdFieldNumber = 3;

	private int HuanShouId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouPrefabChangeBaseAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public SBSectHuanShouPrefabChangeBaseAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeBaseAck(SBSectHuanShouPrefabChangeBaseAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PrefabIdx_ = _1.PrefabIdx_;
		HuanShouId_ = _1.HuanShouId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeBaseAck Clone()
	{
		return new SBSectHuanShouPrefabChangeBaseAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouPrefabChangeBaseAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrefabChangeBaseAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (PrefabIdx != _1.PrefabIdx)
		{
			return false;
		}
		if (HuanShouId != _1.HuanShouId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (PrefabIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PrefabIdx);
		}
		if (HuanShouId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HuanShouId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SBSectHuanShouPrefabChangeBaseAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.PrefabIdx != 0)
			{
				PrefabIdx = _1.PrefabIdx;
			}
			if (_1.HuanShouId != 0)
			{
				HuanShouId = _1.HuanShouId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				PrefabIdx = _1.ReadInt32();
				break;
			case 24u:
				HuanShouId = _1.ReadInt32();
				break;
			}
		}
	}
}
