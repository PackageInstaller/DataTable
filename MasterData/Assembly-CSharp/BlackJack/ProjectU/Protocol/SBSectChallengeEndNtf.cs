using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectChallengeEndNtf : IMessage<SBSectChallengeEndNtf>, IMessage, IEquatable<SBSectChallengeEndNtf>, IDeepCloneable<SBSectChallengeEndNtf>
{
	private static readonly MessageParser<SBSectChallengeEndNtf> _parser = new MessageParser<SBSectChallengeEndNtf>(() => new SBSectChallengeEndNtf());

	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 1;

	private bool IsWin_;

	public const int IsTimeoutFieldNumber = 2;

	private bool IsTimeout_;

	public const int AddForceFieldNumber = 3;

	private int AddForce_;

	public const int InstanceIdFieldNumber = 4;

	private ulong InstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectChallengeEndNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(67);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTimeout
	{
		get
		{
			return IsTimeout_;
		}
		set
		{
			IsTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddForce
	{
		get
		{
			return AddForce_;
		}
		set
		{
			AddForce_ = value;
		}
	}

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
	public SBSectChallengeEndNtf()
	{
	}

	[DebuggerNonUserCode]
	public SBSectChallengeEndNtf(SBSectChallengeEndNtf _1)
		: this()
	{
		IsWin_ = _1.IsWin_;
		IsTimeout_ = _1.IsTimeout_;
		AddForce_ = _1.AddForce_;
		InstanceId_ = _1.InstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectChallengeEndNtf Clone()
	{
		return new SBSectChallengeEndNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectChallengeEndNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectChallengeEndNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (IsTimeout != _1.IsTimeout)
		{
			return false;
		}
		if (AddForce != _1.AddForce)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (IsTimeout)
		{
			num ^= IsTimeout.GetHashCode();
		}
		if (AddForce != 0)
		{
			num ^= AddForce.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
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
		if (IsWin)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsWin);
		}
		if (IsTimeout)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsTimeout);
		}
		if (AddForce != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AddForce);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteUInt64(InstanceId);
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
		if (IsWin)
		{
			num += 2;
		}
		if (IsTimeout)
		{
			num += 2;
		}
		if (AddForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddForce);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectChallengeEndNtf _1)
	{
		if (_1 != null)
		{
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			if (_1.IsTimeout)
			{
				IsTimeout = _1.IsTimeout;
			}
			if (_1.AddForce != 0)
			{
				AddForce = _1.AddForce;
			}
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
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
				IsWin = _1.ReadBool();
				break;
			case 16u:
				IsTimeout = _1.ReadBool();
				break;
			case 24u:
				AddForce = _1.ReadInt32();
				break;
			case 32u:
				InstanceId = _1.ReadUInt64();
				break;
			}
		}
	}
}
