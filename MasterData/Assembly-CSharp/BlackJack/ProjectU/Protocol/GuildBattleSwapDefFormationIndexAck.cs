using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSwapDefFormationIndexAck : IMessage<GuildBattleSwapDefFormationIndexAck>, IMessage, IEquatable<GuildBattleSwapDefFormationIndexAck>, IDeepCloneable<GuildBattleSwapDefFormationIndexAck>
{
	private static readonly MessageParser<GuildBattleSwapDefFormationIndexAck> _parser = new MessageParser<GuildBattleSwapDefFormationIndexAck>(() => new GuildBattleSwapDefFormationIndexAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FromIndexFieldNumber = 2;

	private int FromIndex_;

	public const int ToIndexFieldNumber = 3;

	private int ToIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSwapDefFormationIndexAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FromIndex
	{
		get
		{
			return FromIndex_;
		}
		set
		{
			FromIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ToIndex
	{
		get
		{
			return ToIndex_;
		}
		set
		{
			ToIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleSwapDefFormationIndexAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSwapDefFormationIndexAck(GuildBattleSwapDefFormationIndexAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FromIndex_ = _1.FromIndex_;
		ToIndex_ = _1.ToIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSwapDefFormationIndexAck Clone()
	{
		return new GuildBattleSwapDefFormationIndexAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleSwapDefFormationIndexAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSwapDefFormationIndexAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (FromIndex != _1.FromIndex)
		{
			return false;
		}
		if (ToIndex != _1.ToIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (FromIndex != 0)
		{
			num ^= FromIndex.GetHashCode();
		}
		if (ToIndex != 0)
		{
			num ^= ToIndex.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (FromIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FromIndex);
		}
		if (ToIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ToIndex);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (FromIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromIndex);
		}
		if (ToIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleSwapDefFormationIndexAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FromIndex != 0)
			{
				FromIndex = _1.FromIndex;
			}
			if (_1.ToIndex != 0)
			{
				ToIndex = _1.ToIndex;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				FromIndex = _1.ReadInt32();
				break;
			case 24u:
				ToIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
