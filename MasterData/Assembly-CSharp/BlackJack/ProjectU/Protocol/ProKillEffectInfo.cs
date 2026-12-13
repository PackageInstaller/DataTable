using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProKillEffectInfo : IMessage<ProKillEffectInfo>, IMessage, IEquatable<ProKillEffectInfo>, IDeepCloneable<ProKillEffectInfo>
{
	private static readonly MessageParser<ProKillEffectInfo> _parser = new MessageParser<ProKillEffectInfo>(() => new ProKillEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int KillEffectIdFieldNumber = 1;

	private int KillEffectId_;

	public const int KillCountFieldNumber = 2;

	private int KillCount_;

	public const int SlotCountFieldNumber = 3;

	private int SlotCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProKillEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(382);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int KillEffectId
	{
		get
		{
			return KillEffectId_;
		}
		set
		{
			KillEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillCount
	{
		get
		{
			return KillCount_;
		}
		set
		{
			KillCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotCount
	{
		get
		{
			return SlotCount_;
		}
		set
		{
			SlotCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProKillEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProKillEffectInfo(ProKillEffectInfo _1)
		: this()
	{
		KillEffectId_ = _1.KillEffectId_;
		KillCount_ = _1.KillCount_;
		SlotCount_ = _1.SlotCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProKillEffectInfo Clone()
	{
		return new ProKillEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProKillEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProKillEffectInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (KillEffectId != _1.KillEffectId)
		{
			return false;
		}
		if (KillCount != _1.KillCount)
		{
			return false;
		}
		if (SlotCount != _1.SlotCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KillEffectId != 0)
		{
			num ^= KillEffectId.GetHashCode();
		}
		if (KillCount != 0)
		{
			num ^= KillCount.GetHashCode();
		}
		if (SlotCount != 0)
		{
			num ^= SlotCount.GetHashCode();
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
		if (KillEffectId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(KillEffectId);
		}
		if (KillCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(KillCount);
		}
		if (SlotCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotCount);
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
		if (KillEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEffectId);
		}
		if (KillCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillCount);
		}
		if (SlotCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProKillEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.KillEffectId != 0)
			{
				KillEffectId = _1.KillEffectId;
			}
			if (_1.KillCount != 0)
			{
				KillCount = _1.KillCount;
			}
			if (_1.SlotCount != 0)
			{
				SlotCount = _1.SlotCount;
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
				KillEffectId = _1.ReadInt32();
				break;
			case 16u:
				KillCount = _1.ReadInt32();
				break;
			case 24u:
				SlotCount = _1.ReadInt32();
				break;
			}
		}
	}
}
