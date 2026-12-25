using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattlePveStartReq : IMessage<GuildBattlePveStartReq>, IMessage, IEquatable<GuildBattlePveStartReq>, IDeepCloneable<GuildBattlePveStartReq>
{
	private static readonly MessageParser<GuildBattlePveStartReq> _parser = new MessageParser<GuildBattlePveStartReq>(() => new GuildBattlePveStartReq());

	private UnknownFieldSet _unknownFields;

	public const int LibraryIdFieldNumber = 1;

	private int LibraryId_;

	public const int TeamIndexFieldNumber = 2;

	private int TeamIndex_;

	public const int ConfigIdFieldNumber = 3;

	private int ConfigId_;

	public const int StageFieldNumber = 4;

	private int Stage_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattlePveStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LibraryId
	{
		get
		{
			return LibraryId_;
		}
		set
		{
			LibraryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamIndex
	{
		get
		{
			return TeamIndex_;
		}
		set
		{
			TeamIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ConfigId
	{
		get
		{
			return ConfigId_;
		}
		set
		{
			ConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return Stage_;
		}
		set
		{
			Stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattlePveStartReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattlePveStartReq(GuildBattlePveStartReq p1)
		: this()
	{
		LibraryId_ = p1.LibraryId_;
		TeamIndex_ = p1.TeamIndex_;
		ConfigId_ = p1.ConfigId_;
		Stage_ = p1.Stage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveStartReq Clone()
	{
		return new GuildBattlePveStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattlePveStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LibraryId != p1.LibraryId)
		{
			return false;
		}
		if (TeamIndex != p1.TeamIndex)
		{
			return false;
		}
		if (ConfigId != p1.ConfigId)
		{
			return false;
		}
		if (Stage != p1.Stage)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LibraryId != 0)
		{
			num ^= LibraryId.GetHashCode();
		}
		if (TeamIndex != 0)
		{
			num ^= TeamIndex.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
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
		if (LibraryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LibraryId);
		}
		if (TeamIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamIndex);
		}
		if (ConfigId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ConfigId);
		}
		if (Stage != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Stage);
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
		if (LibraryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LibraryId);
		}
		if (TeamIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIndex);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattlePveStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.LibraryId != 0)
			{
				LibraryId = p1.LibraryId;
			}
			if (p1.TeamIndex != 0)
			{
				TeamIndex = p1.TeamIndex;
			}
			if (p1.ConfigId != 0)
			{
				ConfigId = p1.ConfigId;
			}
			if (p1.Stage != 0)
			{
				Stage = p1.Stage;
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
				LibraryId = p1.ReadInt32();
				break;
			case 16u:
				TeamIndex = p1.ReadInt32();
				break;
			case 24u:
				ConfigId = p1.ReadInt32();
				break;
			case 32u:
				Stage = p1.ReadInt32();
				break;
			}
		}
	}
}
