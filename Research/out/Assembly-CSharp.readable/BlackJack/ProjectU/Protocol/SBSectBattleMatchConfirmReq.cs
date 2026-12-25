using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectBattleMatchConfirmReq : IMessage<SBSectBattleMatchConfirmReq>, IMessage, IEquatable<SBSectBattleMatchConfirmReq>, IDeepCloneable<SBSectBattleMatchConfirmReq>
{
	private static readonly MessageParser<SBSectBattleMatchConfirmReq> _parser = new MessageParser<SBSectBattleMatchConfirmReq>(() => new SBSectBattleMatchConfirmReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int AgreeFieldNumber = 2;

	private bool Agree_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectBattleMatchConfirmReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Agree
	{
		get
		{
			return Agree_;
		}
		set
		{
			Agree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectBattleMatchConfirmReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectBattleMatchConfirmReq(SBSectBattleMatchConfirmReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		Agree_ = p1.Agree_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectBattleMatchConfirmReq Clone()
	{
		return new SBSectBattleMatchConfirmReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectBattleMatchConfirmReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectBattleMatchConfirmReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (Agree != p1.Agree)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Agree)
		{
			num ^= Agree.GetHashCode();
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
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (Agree)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Agree);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (Agree)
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
	public void MergeFrom(SBSectBattleMatchConfirmReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.Agree)
			{
				Agree = p1.Agree;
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
				InstanceId = p1.ReadUInt64();
				break;
			case 16u:
				Agree = p1.ReadBool();
				break;
			}
		}
	}
}
