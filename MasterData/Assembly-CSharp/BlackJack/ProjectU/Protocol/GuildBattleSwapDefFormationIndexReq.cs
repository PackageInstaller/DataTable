using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSwapDefFormationIndexReq : IMessage<GuildBattleSwapDefFormationIndexReq>, IMessage, IEquatable<GuildBattleSwapDefFormationIndexReq>, IDeepCloneable<GuildBattleSwapDefFormationIndexReq>
{
	private static readonly MessageParser<GuildBattleSwapDefFormationIndexReq> _parser = new MessageParser<GuildBattleSwapDefFormationIndexReq>(() => new GuildBattleSwapDefFormationIndexReq());

	private UnknownFieldSet _unknownFields;

	public const int FromIndexFieldNumber = 1;

	private int FromIndex_;

	public const int ToIndexFieldNumber = 2;

	private int ToIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSwapDefFormationIndexReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GuildBattleSwapDefFormationIndexReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSwapDefFormationIndexReq(GuildBattleSwapDefFormationIndexReq p1)
		: this()
	{
		FromIndex_ = p1.FromIndex_;
		ToIndex_ = p1.ToIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSwapDefFormationIndexReq Clone()
	{
		return new GuildBattleSwapDefFormationIndexReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSwapDefFormationIndexReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSwapDefFormationIndexReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (FromIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FromIndex);
		}
		if (ToIndex != 0)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(GuildBattleSwapDefFormationIndexReq p1)
	{
		if (p1 != null)
		{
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
				FromIndex = p1.ReadInt32();
				break;
			case 16u:
				ToIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
