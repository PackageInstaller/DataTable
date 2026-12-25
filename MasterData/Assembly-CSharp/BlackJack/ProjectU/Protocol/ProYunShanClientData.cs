using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProYunShanClientData : IMessage<ProYunShanClientData>, IMessage, IEquatable<ProYunShanClientData>, IDeepCloneable<ProYunShanClientData>
{
	private static readonly MessageParser<ProYunShanClientData> _parser = new MessageParser<ProYunShanClientData>(() => new ProYunShanClientData());

	private UnknownFieldSet _unknownFields;

	public const int TeamLevelFieldNumber = 1;

	private int TeamLevel_;

	public const int TeamExpFieldNumber = 2;

	private int TeamExp_;

	public const int TeamMemberListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_TeamMemberList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> TeamMemberList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProYunShanClientData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TeamLevel
	{
		get
		{
			return TeamLevel_;
		}
		set
		{
			TeamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamExp
	{
		get
		{
			return TeamExp_;
		}
		set
		{
			TeamExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TeamMemberList => TeamMemberList_;

	[DebuggerNonUserCode]
	public ProYunShanClientData()
	{
	}

	[DebuggerNonUserCode]
	public ProYunShanClientData(ProYunShanClientData p1)
		: this()
	{
		TeamLevel_ = p1.TeamLevel_;
		TeamExp_ = p1.TeamExp_;
		TeamMemberList_ = p1.TeamMemberList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanClientData Clone()
	{
		return new ProYunShanClientData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProYunShanClientData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanClientData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TeamLevel != p1.TeamLevel)
		{
			return false;
		}
		if (TeamExp != p1.TeamExp)
		{
			return false;
		}
		if (!TeamMemberList_.Equals(p1.TeamMemberList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamLevel != 0)
		{
			num ^= TeamLevel.GetHashCode();
		}
		if (TeamExp != 0)
		{
			num ^= TeamExp.GetHashCode();
		}
		num ^= TeamMemberList_.GetHashCode();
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
		if (TeamLevel != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TeamLevel);
		}
		if (TeamExp != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamExp);
		}
		TeamMemberList_.WriteTo(p1, _repeated_TeamMemberList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TeamLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamLevel);
		}
		if (TeamExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamExp);
		}
		num += TeamMemberList_.CalculateSize(_repeated_TeamMemberList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProYunShanClientData p1)
	{
		if (p1 != null)
		{
			if (p1.TeamLevel != 0)
			{
				TeamLevel = p1.TeamLevel;
			}
			if (p1.TeamExp != 0)
			{
				TeamExp = p1.TeamExp;
			}
			TeamMemberList_.Add(p1.TeamMemberList_);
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
				TeamLevel = p1.ReadInt32();
				break;
			case 16u:
				TeamExp = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				TeamMemberList_.AddEntriesFrom(p1, _repeated_TeamMemberList_codec);
				break;
			}
		}
	}
}
