using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupReplaceReq : IMessage<SouShenCardGroupReplaceReq>, IMessage, IEquatable<SouShenCardGroupReplaceReq>, IDeepCloneable<SouShenCardGroupReplaceReq>
{
	private static readonly MessageParser<SouShenCardGroupReplaceReq> _parser = new MessageParser<SouShenCardGroupReplaceReq>(() => new SouShenCardGroupReplaceReq());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	public const int GroupInfoFieldNumber = 2;

	private ProSouShenCardGroupExportInfo GroupInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupReplaceReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SouShenCardGroupReplaceReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupReplaceReq(SouShenCardGroupReplaceReq p1)
		: this()
	{
		GroupId_ = p1.GroupId_;
		GroupInfo_ = ((p1.GroupInfo_ != null) ? p1.GroupInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupReplaceReq Clone()
	{
		return new SouShenCardGroupReplaceReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardGroupReplaceReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupReplaceReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GroupId);
		}
		if (GroupInfo_ != null)
		{
			p1.WriteRawTag(18);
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
	public void MergeFrom(SouShenCardGroupReplaceReq p1)
	{
		if (p1 == null)
		{
			return;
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
				GroupId = p1.ReadInt32();
				break;
			case 18u:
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
