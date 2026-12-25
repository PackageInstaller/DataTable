using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouPrefabChangeNameReq : IMessage<SBSectHuanShouPrefabChangeNameReq>, IMessage, IEquatable<SBSectHuanShouPrefabChangeNameReq>, IDeepCloneable<SBSectHuanShouPrefabChangeNameReq>
{
	private static readonly MessageParser<SBSectHuanShouPrefabChangeNameReq> _parser = new MessageParser<SBSectHuanShouPrefabChangeNameReq>(() => new SBSectHuanShouPrefabChangeNameReq());

	private UnknownFieldSet _unknownFields;

	public const int PrefabIdxFieldNumber = 1;

	private int PrefabIdx_;

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouPrefabChangeNameReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(16);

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
	public SBSectHuanShouPrefabChangeNameReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeNameReq(SBSectHuanShouPrefabChangeNameReq p1)
		: this()
	{
		PrefabIdx_ = p1.PrefabIdx_;
		Name_ = p1.Name_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeNameReq Clone()
	{
		return new SBSectHuanShouPrefabChangeNameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouPrefabChangeNameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrefabChangeNameReq p1)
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
		if (Name != p1.Name)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Name);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouPrefabChangeNameReq p1)
	{
		if (p1 != null)
		{
			if (p1.PrefabIdx != 0)
			{
				PrefabIdx = p1.PrefabIdx;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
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
			case 18u:
				Name = p1.ReadString();
				break;
			}
		}
	}
}
