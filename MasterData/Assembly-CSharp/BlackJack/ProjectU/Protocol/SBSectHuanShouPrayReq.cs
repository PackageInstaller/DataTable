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
	public SBSectHuanShouPrayReq(SBSectHuanShouPrayReq _1)
		: this()
	{
		PrayId_ = _1.PrayId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrayReq Clone()
	{
		return new SBSectHuanShouPrayReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouPrayReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrayReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PrayId != _1.PrayId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PrayId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PrayId);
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
	public void MergeFrom(SBSectHuanShouPrayReq _1)
	{
		if (_1 != null)
		{
			if (_1.PrayId != 0)
			{
				PrayId = _1.PrayId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				PrayId = _1.ReadInt32();
			}
		}
	}
}
