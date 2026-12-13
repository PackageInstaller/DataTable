using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamJoinReq : IMessage<TeamJoinReq>, IMessage, IEquatable<TeamJoinReq>, IDeepCloneable<TeamJoinReq>
{
	private static readonly MessageParser<TeamJoinReq> _parser = new MessageParser<TeamJoinReq>(() => new TeamJoinReq());

	private UnknownFieldSet _unknownFields;

	public const int TeamInstanceIdFieldNumber = 1;

	private int TeamInstanceId_;

	public const int GameFunctionTypeFieldNumber = 2;

	private int GameFunctionType_;

	public const int SectionIdFieldNumber = 3;

	private int SectionId_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamJoinReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TeamInstanceId
	{
		get
		{
			return TeamInstanceId_;
		}
		set
		{
			TeamInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamJoinReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamJoinReq(TeamJoinReq _1)
		: this()
	{
		TeamInstanceId_ = _1.TeamInstanceId_;
		GameFunctionType_ = _1.GameFunctionType_;
		SectionId_ = _1.SectionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamJoinReq Clone()
	{
		return new TeamJoinReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamJoinReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamJoinReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TeamInstanceId != _1.TeamInstanceId)
		{
			return false;
		}
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamInstanceId != 0)
		{
			num ^= TeamInstanceId.GetHashCode();
		}
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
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
		if (TeamInstanceId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TeamInstanceId);
		}
		if (GameFunctionType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GameFunctionType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SectionId);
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
		if (TeamInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamInstanceId);
		}
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamJoinReq _1)
	{
		if (_1 != null)
		{
			if (_1.TeamInstanceId != 0)
			{
				TeamInstanceId = _1.TeamInstanceId;
			}
			if (_1.GameFunctionType != 0)
			{
				GameFunctionType = _1.GameFunctionType;
			}
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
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
				TeamInstanceId = _1.ReadInt32();
				break;
			case 16u:
				GameFunctionType = _1.ReadInt32();
				break;
			case 24u:
				SectionId = _1.ReadInt32();
				break;
			}
		}
	}
}
