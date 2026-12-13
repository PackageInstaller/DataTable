using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectUserForceUpdateNtf : IMessage<SBSectUserForceUpdateNtf>, IMessage, IEquatable<SBSectUserForceUpdateNtf>, IDeepCloneable<SBSectUserForceUpdateNtf>
{
	private static readonly MessageParser<SBSectUserForceUpdateNtf> _parser = new MessageParser<SBSectUserForceUpdateNtf>(() => new SBSectUserForceUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int CurForceFieldNumber = 2;

	private int CurForce_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectUserForceUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurForce
	{
		get
		{
			return CurForce_;
		}
		set
		{
			CurForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectUserForceUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public SBSectUserForceUpdateNtf(SBSectUserForceUpdateNtf _1)
		: this()
	{
		SeasonId_ = _1.SeasonId_;
		CurForce_ = _1.CurForce_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectUserForceUpdateNtf Clone()
	{
		return new SBSectUserForceUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectUserForceUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectUserForceUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (CurForce != _1.CurForce)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (CurForce != 0)
		{
			num ^= CurForce.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeasonId);
		}
		if (CurForce != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurForce);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (CurForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurForce);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectUserForceUpdateNtf _1)
	{
		if (_1 != null)
		{
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.CurForce != 0)
			{
				CurForce = _1.CurForce;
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
				SeasonId = _1.ReadInt32();
				break;
			case 16u:
				CurForce = _1.ReadInt32();
				break;
			}
		}
	}
}
