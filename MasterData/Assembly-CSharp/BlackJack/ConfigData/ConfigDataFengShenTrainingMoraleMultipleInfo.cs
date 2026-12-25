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
	public ConfigDataFengShenTrainingMoraleMultipleInfo(ConfigDataFengShenTrainingMoraleMultipleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LeftEndPoint_ = p1.LeftEndPoint_;
		RightEndPoint_ = p1.RightEndPoint_;
		Multiple_ = p1.Multiple_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenTrainingMoraleMultipleInfo Clone()
	{
		return new ConfigDataFengShenTrainingMoraleMultipleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenTrainingMoraleMultipleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenTrainingMoraleMultipleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (LeftEndPoint != p1.LeftEndPoint)
		{
			return false;
		}
		if (RightEndPoint != p1.RightEndPoint)
		{
			return false;
		}
		if (Multiple != p1.Multiple)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (LeftEndPoint != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LeftEndPoint);
		}
		if (RightEndPoint != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RightEndPoint);
		}
		if (Multiple != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Multiple);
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
	public void MergeFrom(ConfigDataFengShenTrainingMoraleMultipleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.LeftEndPoint != 0)
			{
				LeftEndPoint = p1.LeftEndPoint;
			}
			if (p1.RightEndPoint != 0)
			{
				RightEndPoint = p1.RightEndPoint;
			}
			if (p1.Multiple != 0)
			{
				Multiple = p1.Multiple;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				LeftEndPoint = p1.ReadInt32();
				break;
			case 32u:
				RightEndPoint = p1.ReadInt32();
				break;
			case 40u:
				Multiple = p1.ReadInt32();
				break;
			}
		}
	}
}
