using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityGroupInfo : IMessage<ProGuildBattleEntityGroupInfo>, IMessage, IEquatable<ProGuildBattleEntityGroupInfo>, IDeepCloneable<ProGuildBattleEntityGroupInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityGroupInfo> _parser = new MessageParser<ProGuildBattleEntityGroupInfo>(() => new ProGuildBattleEntityGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int EntityListFieldNumber = 3;

	private static readonly FieldCodec<ProGuildBattleEntitySummary> _repeated_EntityList_codec = FieldCodec.ForMessage(26u, ProGuildBattleEntitySummary.Parser);

	private readonly RepeatedField<ProGuildBattleEntitySummary> EntityList_ = new RepeatedField<ProGuildBattleEntitySummary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(250);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildBattleEntitySummary> EntityList => EntityList_;

	[DebuggerNonUserCode]
	public ProGuildBattleEntityGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityGroupInfo(ProGuildBattleEntityGroupInfo p1)
		: this()
	{
		Version_ = p1.Version_;
		GroupId_ = p1.GroupId_;
		EntityList_ = p1.EntityList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityGroupInfo Clone()
	{
		return new ProGuildBattleEntityGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityGroupInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!EntityList_.Equals(p1.EntityList_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= EntityList_.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GroupId);
		}
		EntityList_.WriteTo(p1, _repeated_EntityList_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += EntityList_.CalculateSize(_repeated_EntityList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityGroupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			EntityList_.Add(p1.EntityList_);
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
			case 16u:
				GroupId = p1.ReadInt32();
				break;
			case 26u:
				EntityList_.AddEntriesFrom(p1, _repeated_EntityList_codec);
				break;
			}
		}
	}
}
