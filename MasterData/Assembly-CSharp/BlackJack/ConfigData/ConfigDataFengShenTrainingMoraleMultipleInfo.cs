using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenTrainingMoraleMultipleInfo : IMessage<ConfigDataFengShenTrainingMoraleMultipleInfo>, IMessage, IEquatable<ConfigDataFengShenTrainingMoraleMultipleInfo>, IDeepCloneable<ConfigDataFengShenTrainingMoraleMultipleInfo>
{
	private static readonly MessageParser<ConfigDataFengShenTrainingMoraleMultipleInfo> _parser = new MessageParser<ConfigDataFengShenTrainingMoraleMultipleInfo>(() => new ConfigDataFengShenTrainingMoraleMultipleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LeftEndPointFieldNumber = 3;

	private int LeftEndPoint_;

	public const int RightEndPointFieldNumber = 4;

	private int RightEndPoint_;

	public const int MultipleFieldNumber = 5;

	private int Multiple_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenTrainingMoraleMultipleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenTrainingMoraleMultipleInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeftEndPoint
	{
		get
		{
			return LeftEndPoint_;
		}
		set
		{
			LeftEndPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RightEndPoint
	{
		get
		{
			return RightEndPoint_;
		}
		set
		{
			RightEndPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Multiple
	{
		get
		{
			return Multiple_;
		}
		set
		{
			Multiple_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingMoraleMultipleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingMoraleMultipleInfo(ConfigDataFengShenTrainingMoraleMultipleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LeftEndPoint_ = _1.LeftEndPoint_;
		RightEndPoint_ = _1.RightEndPoint_;
		Multiple_ = _1.Multiple_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingMoraleMultipleInfo Clone()
	{
		return new ConfigDataFengShenTrainingMoraleMultipleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenTrainingMoraleMultipleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenTrainingMoraleMultipleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (LeftEndPoint != _1.LeftEndPoint)
		{
			return false;
		}
		if (RightEndPoint != _1.RightEndPoint)
		{
			return false;
		}
		if (Multiple != _1.Multiple)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (LeftEndPoint != 0)
		{
			num ^= LeftEndPoint.GetHashCode();
		}
		if (RightEndPoint != 0)
		{
			num ^= RightEndPoint.GetHashCode();
		}
		if (Multiple != 0)
		{
			num ^= Multiple.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LeftEndPoint != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LeftEndPoint);
		}
		if (RightEndPoint != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RightEndPoint);
		}
		if (Multiple != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Multiple);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (LeftEndPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftEndPoint);
		}
		if (RightEndPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RightEndPoint);
		}
		if (Multiple != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Multiple);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenTrainingMoraleMultipleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.LeftEndPoint != 0)
			{
				LeftEndPoint = _1.LeftEndPoint;
			}
			if (_1.RightEndPoint != 0)
			{
				RightEndPoint = _1.RightEndPoint;
			}
			if (_1.Multiple != 0)
			{
				Multiple = _1.Multiple;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				LeftEndPoint = _1.ReadInt32();
				break;
			case 32u:
				RightEndPoint = _1.ReadInt32();
				break;
			case 40u:
				Multiple = _1.ReadInt32();
				break;
			}
		}
	}
}
