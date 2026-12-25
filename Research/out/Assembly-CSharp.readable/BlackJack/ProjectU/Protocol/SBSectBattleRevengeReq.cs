using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectBattleRevengeReq : IMessage<SBSectBattleRevengeReq>, IMessage, IEquatable<SBSectBattleRevengeReq>, IDeepCloneable<SBSectBattleRevengeReq>
{
	private static readonly MessageParser<SBSectBattleRevengeReq> _parser = new MessageParser<SBSectBattleRevengeReq>(() => new SBSectBattleRevengeReq());

	private UnknownFieldSet _unknownFields;

	public const int FromRevengeIdFieldNumber = 1;

	private ulong FromRevengeId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectBattleRevengeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong FromRevengeId
	{
		get
		{
			return FromRevengeId_;
		}
		set
		{
			FromRevengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectBattleRevengeReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectBattleRevengeReq(SBSectBattleRevengeReq p1)
		: this()
	{
		FromRevengeId_ = p1.FromRevengeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectBattleRevengeReq Clone()
	{
		return new SBSectBattleRevengeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectBattleRevengeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectBattleRevengeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FromRevengeId != p1.FromRevengeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FromRevengeId != 0L)
		{
			num ^= FromRevengeId.GetHashCode();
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
		if (FromRevengeId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(FromRevengeId);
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
		if (FromRevengeId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FromRevengeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectBattleRevengeReq p1)
	{
		if (p1 != null)
		{
			if (p1.FromRevengeId != 0L)
			{
				FromRevengeId = p1.FromRevengeId;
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
				FromRevengeId = p1.ReadUInt64();
			}
		}
	}
}
