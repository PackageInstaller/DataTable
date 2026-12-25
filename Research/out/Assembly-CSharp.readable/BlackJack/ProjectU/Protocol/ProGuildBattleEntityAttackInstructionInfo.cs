using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityAttackInstructionInfo : IMessage<ProGuildBattleEntityAttackInstructionInfo>, IMessage, IEquatable<ProGuildBattleEntityAttackInstructionInfo>, IDeepCloneable<ProGuildBattleEntityAttackInstructionInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityAttackInstructionInfo> _parser = new MessageParser<ProGuildBattleEntityAttackInstructionInfo>(() => new ProGuildBattleEntityAttackInstructionInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int InstructionsFieldNumber = 2;

	private static readonly MapField<ulong, int>.Codec _map_Instructions_codec = new MapField<ulong, int>.Codec(FieldCodec.ForUInt64(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<ulong, int> Instructions_ = new MapField<ulong, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityAttackInstructionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(254);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<ulong, int> Instructions => Instructions_;

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInstructionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInstructionInfo(ProGuildBattleEntityAttackInstructionInfo p1)
		: this()
	{
		Version_ = p1.Version_;
		Instructions_ = p1.Instructions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInstructionInfo Clone()
	{
		return new ProGuildBattleEntityAttackInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityAttackInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityAttackInstructionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!Instructions.Equals(p1.Instructions))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= Instructions.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		Instructions_.WriteTo(p1, _map_Instructions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		num += Instructions_.CalculateSize(_map_Instructions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityAttackInstructionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			Instructions_.Add(p1.Instructions_);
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
				Version = p1.ReadInt32();
				break;
			case 18u:
				Instructions_.AddEntriesFrom(p1, _map_Instructions_codec);
				break;
			}
		}
	}
}
