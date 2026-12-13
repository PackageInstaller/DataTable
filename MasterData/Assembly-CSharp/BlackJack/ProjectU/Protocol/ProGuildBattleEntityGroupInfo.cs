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
	public ProGuildBattleEntityGroupInfo(ProGuildBattleEntityGroupInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		GroupId_ = _1.GroupId_;
		EntityList_ = _1.EntityList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityGroupInfo Clone()
	{
		return new ProGuildBattleEntityGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityGroupInfo _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (!EntityList_.Equals(_1.EntityList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GroupId);
		}
		EntityList_.WriteTo(_1, _repeated_EntityList_codec);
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
	public void MergeFrom(ProGuildBattleEntityGroupInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			EntityList_.Add(_1.EntityList_);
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
			case 16u:
				GroupId = _1.ReadInt32();
				break;
			case 26u:
				EntityList_.AddEntriesFrom(_1, _repeated_EntityList_codec);
				break;
			}
		}
	}
}
