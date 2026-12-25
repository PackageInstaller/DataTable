using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenCardPoolInfo : IMessage<ProSouShenCardPoolInfo>, IMessage, IEquatable<ProSouShenCardPoolInfo>, IDeepCloneable<ProSouShenCardPoolInfo>
{
	private static readonly MessageParser<ProSouShenCardPoolInfo> _parser = new MessageParser<ProSouShenCardPoolInfo>(() => new ProSouShenCardPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int SelectedTimesFieldNumber = 2;

	private int SelectedTimes_;

	public const int IsRareSelectedFieldNumber = 3;

	private bool IsRareSelected_;

	public const int LastSelectTimeFieldNumber = 4;

	private long LastSelectTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenCardPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(374);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectedTimes
	{
		get
		{
			return SelectedTimes_;
		}
		set
		{
			SelectedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRareSelected
	{
		get
		{
			return IsRareSelected_;
		}
		set
		{
			IsRareSelected_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastSelectTime
	{
		get
		{
			return LastSelectTime_;
		}
		set
		{
			LastSelectTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenCardPoolInfo(ProSouShenCardPoolInfo p1)
		: this()
	{
		PoolId_ = p1.PoolId_;
		SelectedTimes_ = p1.SelectedTimes_;
		IsRareSelected_ = p1.IsRareSelected_;
		LastSelectTime_ = p1.LastSelectTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardPoolInfo Clone()
	{
		return new ProSouShenCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardPoolInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (SelectedTimes != p1.SelectedTimes)
		{
			return false;
		}
		if (IsRareSelected != p1.IsRareSelected)
		{
			return false;
		}
		if (LastSelectTime != p1.LastSelectTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (SelectedTimes != 0)
		{
			num ^= SelectedTimes.GetHashCode();
		}
		if (IsRareSelected)
		{
			num ^= IsRareSelected.GetHashCode();
		}
		if (LastSelectTime != 0L)
		{
			num ^= LastSelectTime.GetHashCode();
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
		if (PoolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PoolId);
		}
		if (SelectedTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SelectedTimes);
		}
		if (IsRareSelected)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsRareSelected);
		}
		if (LastSelectTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(LastSelectTime);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (SelectedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedTimes);
		}
		if (IsRareSelected)
		{
			num += 2;
		}
		if (LastSelectTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSelectTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenCardPoolInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			if (p1.SelectedTimes != 0)
			{
				SelectedTimes = p1.SelectedTimes;
			}
			if (p1.IsRareSelected)
			{
				IsRareSelected = p1.IsRareSelected;
			}
			if (p1.LastSelectTime != 0L)
			{
				LastSelectTime = p1.LastSelectTime;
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
				PoolId = p1.ReadInt32();
				break;
			case 16u:
				SelectedTimes = p1.ReadInt32();
				break;
			case 24u:
				IsRareSelected = p1.ReadBool();
				break;
			case 32u:
				LastSelectTime = p1.ReadInt64();
				break;
			}
		}
	}
}
