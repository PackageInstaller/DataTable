using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouWayPointInfo : IMessage<ProXiyouWayPointInfo>, IMessage, IEquatable<ProXiyouWayPointInfo>, IDeepCloneable<ProXiyouWayPointInfo>
{
	private static readonly MessageParser<ProXiyouWayPointInfo> _parser = new MessageParser<ProXiyouWayPointInfo>(() => new ProXiyouWayPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int ConfIdFieldNumber = 1;

	private int ConfId_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int TypeFieldNumber = 3;

	private int Type_;

	public const int IsLevelPostEventCompleteFieldNumber = 4;

	private bool IsLevelPostEventComplete_;

	public const int CommonEventInfoFieldNumber = 5;

	private ProXiyouCommonEventInfo CommonEventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouWayPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(368);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ConfId
	{
		get
		{
			return ConfId_;
		}
		set
		{
			ConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLevelPostEventComplete
	{
		get
		{
			return IsLevelPostEventComplete_;
		}
		set
		{
			IsLevelPostEventComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouCommonEventInfo CommonEventInfo
	{
		get
		{
			return CommonEventInfo_;
		}
		set
		{
			CommonEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointInfo(ProXiyouWayPointInfo p1)
		: this()
	{
		ConfId_ = p1.ConfId_;
		Index_ = p1.Index_;
		Type_ = p1.Type_;
		IsLevelPostEventComplete_ = p1.IsLevelPostEventComplete_;
		CommonEventInfo_ = ((p1.CommonEventInfo_ != null) ? p1.CommonEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointInfo Clone()
	{
		return new ProXiyouWayPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouWayPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouWayPointInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ConfId != p1.ConfId)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (IsLevelPostEventComplete != p1.IsLevelPostEventComplete)
		{
			return false;
		}
		if (!object.Equals(CommonEventInfo, p1.CommonEventInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ConfId != 0)
		{
			num ^= ConfId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (IsLevelPostEventComplete)
		{
			num ^= IsLevelPostEventComplete.GetHashCode();
		}
		if (CommonEventInfo_ != null)
		{
			num ^= CommonEventInfo.GetHashCode();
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
		if (ConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ConfId);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (Type != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Type);
		}
		if (IsLevelPostEventComplete)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsLevelPostEventComplete);
		}
		if (CommonEventInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CommonEventInfo);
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
		if (ConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (IsLevelPostEventComplete)
		{
			num += 2;
		}
		if (CommonEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CommonEventInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouWayPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ConfId != 0)
		{
			ConfId = p1.ConfId;
		}
		if (p1.Index != 0)
		{
			Index = p1.Index;
		}
		if (p1.Type != 0)
		{
			Type = p1.Type;
		}
		if (p1.IsLevelPostEventComplete)
		{
			IsLevelPostEventComplete = p1.IsLevelPostEventComplete;
		}
		if (p1.CommonEventInfo_ != null)
		{
			if (CommonEventInfo_ == null)
			{
				CommonEventInfo_ = new ProXiyouCommonEventInfo();
			}
			CommonEventInfo.MergeFrom(p1.CommonEventInfo);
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
				ConfId = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			case 24u:
				Type = p1.ReadInt32();
				break;
			case 32u:
				IsLevelPostEventComplete = p1.ReadBool();
				break;
			case 42u:
				if (CommonEventInfo_ == null)
				{
					CommonEventInfo_ = new ProXiyouCommonEventInfo();
				}
				p1.ReadMessage(CommonEventInfo_);
				break;
			}
		}
	}
}
