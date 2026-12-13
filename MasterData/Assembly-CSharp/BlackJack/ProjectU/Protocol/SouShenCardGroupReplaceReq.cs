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
	public SouShenCardGroupReplaceReq(SouShenCardGroupReplaceReq _1)
		: this()
	{
		GroupId_ = _1.GroupId_;
		GroupInfo_ = ((_1.GroupInfo_ != null) ? _1.GroupInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupReplaceReq Clone()
	{
		return new SouShenCardGroupReplaceReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardGroupReplaceReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupReplaceReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (!object.Equals(GroupInfo, _1.GroupInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GroupId);
		}
		if (GroupInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GroupInfo);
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
	public void MergeFrom(SouShenCardGroupReplaceReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.GroupInfo_ != null)
		{
			if (GroupInfo_ == null)
			{
				GroupInfo_ = new ProSouShenCardGroupExportInfo();
			}
			GroupInfo.MergeFrom(_1.GroupInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				GroupId = _1.ReadInt32();
				break;
			case 18u:
				if (GroupInfo_ == null)
				{
					GroupInfo_ = new ProSouShenCardGroupExportInfo();
				}
				_1.ReadMessage(GroupInfo_);
				break;
			}
		}
	}
}
