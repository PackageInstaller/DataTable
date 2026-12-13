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
	public ProBattleBeginInfo(ProBattleBeginInfo _1)
		: this()
	{
		RandomSeed_ = _1.RandomSeed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo Clone()
	{
		return new ProBattleBeginInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleBeginInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleBeginInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RandomSeed != _1.RandomSeed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RandomSeed != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RandomSeed);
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
	public void MergeFrom(ProBattleBeginInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RandomSeed != 0)
			{
				RandomSeed = _1.RandomSeed;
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
				RandomSeed = _1.ReadInt32();
			}
		}
	}
}
