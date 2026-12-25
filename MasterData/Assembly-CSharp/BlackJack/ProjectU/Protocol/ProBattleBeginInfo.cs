using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleBeginInfo : IMessage<ProBattleBeginInfo>, IMessage, IEquatable<ProBattleBeginInfo>, IDeepCloneable<ProBattleBeginInfo>
{
	private static readonly MessageParser<ProBattleBeginInfo> _parser = new MessageParser<ProBattleBeginInfo>(() => new ProBattleBeginInfo());

	private UnknownFieldSet _unknownFields;

	public const int RandomSeedFieldNumber = 1;

	private int RandomSeed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleBeginInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RandomSeed
	{
		get
		{
			return RandomSeed_;
		}
		set
		{
			RandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo(ProBattleBeginInfo p1)
		: this()
	{
		RandomSeed_ = p1.RandomSeed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo Clone()
	{
		return new ProBattleBeginInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleBeginInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleBeginInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RandomSeed != p1.RandomSeed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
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
		if (RandomSeed != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RandomSeed);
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
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleBeginInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RandomSeed != 0)
			{
				RandomSeed = p1.RandomSeed;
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
				RandomSeed = p1.ReadInt32();
			}
		}
	}
}
