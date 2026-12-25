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
	public GuildBattleSwapDefFormationIndexAck(GuildBattleSwapDefFormationIndexAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FromIndex_ = p1.FromIndex_;
		ToIndex_ = p1.ToIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSwapDefFormationIndexAck Clone()
	{
		return new GuildBattleSwapDefFormationIndexAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSwapDefFormationIndexAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSwapDefFormationIndexAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (FromIndex != p1.FromIndex)
		{
			return false;
		}
		if (ToIndex != p1.ToIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (FromIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FromIndex);
		}
		if (ToIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ToIndex);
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
	public void MergeFrom(GuildBattleSwapDefFormationIndexAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.FromIndex != 0)
			{
				FromIndex = p1.FromIndex;
			}
			if (p1.ToIndex != 0)
			{
				ToIndex = p1.ToIndex;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				FromIndex = p1.ReadInt32();
				break;
			case 24u:
				ToIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
