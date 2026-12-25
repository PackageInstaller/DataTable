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
	public ProKillEffectInfo(ProKillEffectInfo p1)
		: this()
	{
		KillEffectId_ = p1.KillEffectId_;
		KillCount_ = p1.KillCount_;
		SlotCount_ = p1.SlotCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProKillEffectInfo Clone()
	{
		return new ProKillEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProKillEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProKillEffectInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (KillEffectId != p1.KillEffectId)
		{
			return false;
		}
		if (KillCount != p1.KillCount)
		{
			return false;
		}
		if (SlotCount != p1.SlotCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (KillEffectId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(KillEffectId);
		}
		if (KillCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(KillCount);
		}
		if (SlotCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SlotCount);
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
	public void MergeFrom(ProKillEffectInfo p1)
	{
		if (p1 != null)
		{
			if (p1.KillEffectId != 0)
			{
				KillEffectId = p1.KillEffectId;
			}
			if (p1.KillCount != 0)
			{
				KillCount = p1.KillCount;
			}
			if (p1.SlotCount != 0)
			{
				SlotCount = p1.SlotCount;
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
				KillEffectId = p1.ReadInt32();
				break;
			case 16u:
				KillCount = p1.ReadInt32();
				break;
			case 24u:
				SlotCount = p1.ReadInt32();
				break;
			}
		}
	}
}
