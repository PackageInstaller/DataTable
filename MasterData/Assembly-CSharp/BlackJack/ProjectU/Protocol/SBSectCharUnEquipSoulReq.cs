using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectCharUnEquipSoulReq : IMessage<SBSectCharUnEquipSoulReq>, IMessage, IEquatable<SBSectCharUnEquipSoulReq>, IDeepCloneable<SBSectCharUnEquipSoulReq>
{
	private static readonly MessageParser<SBSectCharUnEquipSoulReq> _parser = new MessageParser<SBSectCharUnEquipSoulReq>(() => new SBSectCharUnEquipSoulReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SoulInstanceIdFieldNumber = 2;

	private long SoulInstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectCharUnEquipSoulReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SoulInstanceId
	{
		get
		{
			return SoulInstanceId_;
		}
		set
		{
			SoulInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectCharUnEquipSoulReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectCharUnEquipSoulReq(SBSectCharUnEquipSoulReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SoulInstanceId_ = _1.SoulInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectCharUnEquipSoulReq Clone()
	{
		return new SBSectCharUnEquipSoulReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectCharUnEquipSoulReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectCharUnEquipSoulReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SoulInstanceId != _1.SoulInstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SoulInstanceId != 0L)
		{
			num ^= SoulInstanceId.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (SoulInstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(SoulInstanceId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SoulInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SoulInstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectCharUnEquipSoulReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SoulInstanceId != 0L)
			{
				SoulInstanceId = _1.SoulInstanceId;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				SoulInstanceId = _1.ReadInt64();
				break;
			}
		}
	}
}
