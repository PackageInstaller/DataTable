using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamViewReq : IMessage<TeamViewReq>, IMessage, IEquatable<TeamViewReq>, IDeepCloneable<TeamViewReq>
{
	private static readonly MessageParser<TeamViewReq> _parser = new MessageParser<TeamViewReq>(() => new TeamViewReq());

	private UnknownFieldSet _unknownFields;

	public const int GameFunctionTypeFieldNumber = 1;

	private int GameFunctionType_;

	public const int ChapterIdFieldNumber = 2;

	private int ChapterId_;

	public const int SectionIdFieldNumber = 3;

	private int SectionId_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamViewReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int ChapterId
	{
		get
		{
			return ChapterId_;
		}
		set
		{
			ChapterId_ = value;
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
	public TeamViewReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamViewReq(TeamViewReq p1)
		: this()
	{
		GameFunctionType_ = p1.GameFunctionType_;
		ChapterId_ = p1.ChapterId_;
		SectionId_ = p1.SectionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamViewReq Clone()
	{
		return new TeamViewReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamViewReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamViewReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		if (ChapterId != p1.ChapterId)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameFunctionType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameFunctionType);
		}
		if (ChapterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ChapterId);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SectionId);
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
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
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
	public void MergeFrom(TeamViewReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameFunctionType != 0)
			{
				GameFunctionType = p1.GameFunctionType;
			}
			if (p1.ChapterId != 0)
			{
				ChapterId = p1.ChapterId;
			}
			if (p1.SectionId != 0)
			{
				SectionId = p1.SectionId;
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
				GameFunctionType = p1.ReadInt32();
				break;
			case 16u:
				ChapterId = p1.ReadInt32();
				break;
			case 24u:
				SectionId = p1.ReadInt32();
				break;
			}
		}
	}
}
