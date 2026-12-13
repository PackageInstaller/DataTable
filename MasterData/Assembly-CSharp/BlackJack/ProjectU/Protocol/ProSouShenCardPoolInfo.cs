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
	public ProSouShenCardPoolInfo(ProSouShenCardPoolInfo _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		SelectedTimes_ = _1.SelectedTimes_;
		IsRareSelected_ = _1.IsRareSelected_;
		LastSelectTime_ = _1.LastSelectTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardPoolInfo Clone()
	{
		return new ProSouShenCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardPoolInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (SelectedTimes != _1.SelectedTimes)
		{
			return false;
		}
		if (IsRareSelected != _1.IsRareSelected)
		{
			return false;
		}
		if (LastSelectTime != _1.LastSelectTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PoolId);
		}
		if (SelectedTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SelectedTimes);
		}
		if (IsRareSelected)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsRareSelected);
		}
		if (LastSelectTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(LastSelectTime);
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
	public void MergeFrom(ProSouShenCardPoolInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.SelectedTimes != 0)
			{
				SelectedTimes = _1.SelectedTimes;
			}
			if (_1.IsRareSelected)
			{
				IsRareSelected = _1.IsRareSelected;
			}
			if (_1.LastSelectTime != 0L)
			{
				LastSelectTime = _1.LastSelectTime;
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
				PoolId = _1.ReadInt32();
				break;
			case 16u:
				SelectedTimes = _1.ReadInt32();
				break;
			case 24u:
				IsRareSelected = _1.ReadBool();
				break;
			case 32u:
				LastSelectTime = _1.ReadInt64();
				break;
			}
		}
	}
}
