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
	public ProXiyouWayPointInfo(ProXiyouWayPointInfo _1)
		: this()
	{
		ConfId_ = _1.ConfId_;
		Index_ = _1.Index_;
		Type_ = _1.Type_;
		IsLevelPostEventComplete_ = _1.IsLevelPostEventComplete_;
		CommonEventInfo_ = ((_1.CommonEventInfo_ != null) ? _1.CommonEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointInfo Clone()
	{
		return new ProXiyouWayPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouWayPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouWayPointInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ConfId != _1.ConfId)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (IsLevelPostEventComplete != _1.IsLevelPostEventComplete)
		{
			return false;
		}
		if (!object.Equals(CommonEventInfo, _1.CommonEventInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ConfId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ConfId);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (Type != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Type);
		}
		if (IsLevelPostEventComplete)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsLevelPostEventComplete);
		}
		if (CommonEventInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(CommonEventInfo);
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
	public void MergeFrom(ProXiyouWayPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ConfId != 0)
		{
			ConfId = _1.ConfId;
		}
		if (_1.Index != 0)
		{
			Index = _1.Index;
		}
		if (_1.Type != 0)
		{
			Type = _1.Type;
		}
		if (_1.IsLevelPostEventComplete)
		{
			IsLevelPostEventComplete = _1.IsLevelPostEventComplete;
		}
		if (_1.CommonEventInfo_ != null)
		{
			if (CommonEventInfo_ == null)
			{
				CommonEventInfo_ = new ProXiyouCommonEventInfo();
			}
			CommonEventInfo.MergeFrom(_1.CommonEventInfo);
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
				ConfId = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			case 24u:
				Type = _1.ReadInt32();
				break;
			case 32u:
				IsLevelPostEventComplete = _1.ReadBool();
				break;
			case 42u:
				if (CommonEventInfo_ == null)
				{
					CommonEventInfo_ = new ProXiyouCommonEventInfo();
				}
				_1.ReadMessage(CommonEventInfo_);
				break;
			}
		}
	}
}
