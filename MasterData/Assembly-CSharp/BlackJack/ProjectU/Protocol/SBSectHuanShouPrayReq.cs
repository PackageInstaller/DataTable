using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouPrayReq : IMessage<SBSectHuanShouPrayReq>, IMessage, IEquatable<SBSectHuanShouPrayReq>, IDeepCloneable<SBSectHuanShouPrayReq>
{
	private static readonly MessageParser<SBSectHuanShouPrayReq> _parser = new MessageParser<SBSectHuanShouPrayReq>(() => new SBSectHuanShouPrayReq());

	private UnknownFieldSet _unknownFields;

	public const int PrayIdFieldNumber = 1;

	private int PrayId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouPrayReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PrayId
	{
		get
		{
			return PrayId_;
		}
		set
		{
			PrayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrayReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrayReq(SBSectHuanShouPrayReq p1)
		: this()
	{
		PrayId_ = p1.PrayId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrayReq Clone()
	{
		return new SBSectHuanShouPrayReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouPrayReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrayReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PrayId != p1.PrayId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PrayId != 0)
		{
			num ^= PrayId.GetHashCode();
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
		if (PrayId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PrayId);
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
		if (PrayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrayId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouPrayReq p1)
	{
		if (p1 != null)
		{
			if (p1.PrayId != 0)
			{
				PrayId = p1.PrayId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PrayId = p1.ReadInt32();
			}
		}
	}
}
