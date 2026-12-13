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
	public ProGuildBattleEntityAttackInstructionInfo(ProGuildBattleEntityAttackInstructionInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		Instructions_ = _1.Instructions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInstructionInfo Clone()
	{
		return new ProGuildBattleEntityAttackInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityAttackInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityAttackInstructionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!Instructions.Equals(_1.Instructions))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		Instructions_.WriteTo(_1, _map_Instructions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProGuildBattleEntityAttackInstructionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			Instructions_.Add(_1.Instructions_);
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
				Version = _1.ReadInt32();
				break;
			case 18u:
				Instructions_.AddEntriesFrom(_1, _map_Instructions_codec);
				break;
			}
		}
	}
}
