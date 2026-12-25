using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouBattleEventInfo : IMessage<ProXiyouBattleEventInfo>, IMessage, IEquatable<ProXiyouBattleEventInfo>, IDeepCloneable<ProXiyouBattleEventInfo>
{
	private static readonly MessageParser<ProXiyouBattleEventInfo> _parser = new MessageParser<ProXiyouBattleEventInfo>(() => new ProXiyouBattleEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseInfoFieldNumber = 1;

	private ProXiyouEventInfo BaseInfo_;

	public const int StateFieldNumber = 2;

	private int State_;

	public const int ExtraInfoIdFieldNumber = 3;

	private int ExtraInfoId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouBattleEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(366);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProXiyouEventInfo BaseInfo
	{
		get
		{
			return BaseInfo_;
		}
		set
		{
			BaseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return State_;
		}
		set
		{
			State_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraInfoId
	{
		get
		{
			return ExtraInfoId_;
		}
		set
		{
			ExtraInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouBattleEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouBattleEventInfo(ProXiyouBattleEventInfo p1)
		: this()
	{
		BaseInfo_ = ((p1.BaseInfo_ != null) ? p1.BaseInfo_.Clone() : null);
		State_ = p1.State_;
		ExtraInfoId_ = p1.ExtraInfoId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouBattleEventInfo Clone()
	{
		return new ProXiyouBattleEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouBattleEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouBattleEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, p1.BaseInfo))
		{
			return false;
		}
		if (State != p1.State)
		{
			return false;
		}
		if (ExtraInfoId != p1.ExtraInfoId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BaseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (ExtraInfoId != 0)
		{
			num ^= ExtraInfoId.GetHashCode();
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
		if (BaseInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BaseInfo);
		}
		if (State != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(State);
		}
		if (ExtraInfoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExtraInfoId);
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
		if (BaseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (ExtraInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraInfoId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouBattleEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProXiyouEventInfo();
			}
			BaseInfo.MergeFrom(p1.BaseInfo);
		}
		if (p1.State != 0)
		{
			State = p1.State;
		}
		if (p1.ExtraInfoId != 0)
		{
			ExtraInfoId = p1.ExtraInfoId;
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
			case 10u:
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProXiyouEventInfo();
				}
				p1.ReadMessage(BaseInfo_);
				break;
			case 16u:
				State = p1.ReadInt32();
				break;
			case 24u:
				ExtraInfoId = p1.ReadInt32();
				break;
			}
		}
	}
}
