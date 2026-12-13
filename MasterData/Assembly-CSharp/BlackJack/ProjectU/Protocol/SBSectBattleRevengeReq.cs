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
	public SBSectBattleRevengeReq(SBSectBattleRevengeReq _1)
		: this()
	{
		FromRevengeId_ = _1.FromRevengeId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectBattleRevengeReq Clone()
	{
		return new SBSectBattleRevengeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectBattleRevengeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectBattleRevengeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FromRevengeId != _1.FromRevengeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (FromRevengeId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(FromRevengeId);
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
	public void MergeFrom(SBSectBattleRevengeReq _1)
	{
		if (_1 != null)
		{
			if (_1.FromRevengeId != 0L)
			{
				FromRevengeId = _1.FromRevengeId;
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
				FromRevengeId = _1.ReadUInt64();
			}
		}
	}
}
