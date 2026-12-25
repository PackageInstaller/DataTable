using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupReplaceAck : IMessage<SouShenCardGroupReplaceAck>, IMessage, IEquatable<SouShenCardGroupReplaceAck>, IDeepCloneable<SouShenCardGroupReplaceAck>
{
	private static readonly MessageParser<SouShenCardGroupReplaceAck> _parser = new MessageParser<SouShenCardGroupReplaceAck>(() => new SouShenCardGroupReplaceAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int GroupInfoFieldNumber = 3;

	private ProSouShenCardGroupExportInfo GroupInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupReplaceAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public ProSouShenCardGroupExportInfo GroupInfo
	{
		get
		{
			return GroupInfo_;
		}
		set
		{
			GroupInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupReplaceAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupReplaceAck(SouShenCardGroupReplaceAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GroupId_ = p1.GroupId_;
		GroupInfo_ = ((p1.GroupInfo_ != null) ? p1.GroupInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupReplaceAck Clone()
	{
		return new SouShenCardGroupReplaceAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardGroupReplaceAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupReplaceAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!object.Equals(GroupInfo, p1.GroupInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (GroupInfo_ != null)
		{
			num ^= GroupInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GroupId);
		}
		if (GroupInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(GroupInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (GroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GroupInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardGroupReplaceAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.GroupInfo_ != null)
		{
			if (GroupInfo_ == null)
			{
				GroupInfo_ = new ProSouShenCardGroupExportInfo();
			}
			GroupInfo.MergeFrom(p1.GroupInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				GroupId = p1.ReadInt32();
				break;
			case 26u:
				if (GroupInfo_ == null)
				{
					GroupInfo_ = new ProSouShenCardGroupExportInfo();
				}
				p1.ReadMessage(GroupInfo_);
				break;
			}
		}
	}
}
