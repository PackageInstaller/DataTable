using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamAutoMatchReq : IMessage<TeamAutoMatchReq>, IMessage, IEquatable<TeamAutoMatchReq>, IDeepCloneable<TeamAutoMatchReq>
{
	private static readonly MessageParser<TeamAutoMatchReq> _parser = new MessageParser<TeamAutoMatchReq>(() => new TeamAutoMatchReq());

	private UnknownFieldSet _unknownFields;

	public const int GameFunctionTypeFieldNumber = 1;

	private int GameFunctionType_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamAutoMatchReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TeamAutoMatchReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamAutoMatchReq(TeamAutoMatchReq _1)
		: this()
	{
		GameFunctionType_ = _1.GameFunctionType_;
		SectionId_ = _1.SectionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamAutoMatchReq Clone()
	{
		return new TeamAutoMatchReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamAutoMatchReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamAutoMatchReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (GameFunctionType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GameFunctionType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(TeamAutoMatchReq _1)
	{
		if (_1 != null)
		{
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
				GameFunctionType = _1.ReadInt32();
				break;
			case 16u:
				SectionId = _1.ReadInt32();
				break;
			}
		}
	}
}
