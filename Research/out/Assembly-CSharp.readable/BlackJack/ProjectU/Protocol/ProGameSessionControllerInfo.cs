using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGameSessionControllerInfo : IMessage<ProGameSessionControllerInfo>, IMessage, IEquatable<ProGameSessionControllerInfo>, IDeepCloneable<ProGameSessionControllerInfo>
{
	private static readonly MessageParser<ProGameSessionControllerInfo> _parser = new MessageParser<ProGameSessionControllerInfo>(() => new ProGameSessionControllerInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicInfoFieldNumber = 1;

	private ProGameSessionControllerBasicInfo BasicInfo_;

	public const int ExtraInfoTypeFieldNumber = 2;

	private int ExtraInfoType_;

	public const int ExtraInfoFieldNumber = 3;

	private ByteString ExtraInfo_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<ProGameSessionControllerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(124);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGameSessionControllerBasicInfo BasicInfo
	{
		get
		{
			return BasicInfo_;
		}
		set
		{
			BasicInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraInfoType
	{
		get
		{
			return ExtraInfoType_;
		}
		set
		{
			ExtraInfoType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ByteString ExtraInfo
	{
		get
		{
			return ExtraInfo_;
		}
		set
		{
			ExtraInfo_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProGameSessionControllerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGameSessionControllerInfo(ProGameSessionControllerInfo p1)
		: this()
	{
		BasicInfo_ = ((p1.BasicInfo_ != null) ? p1.BasicInfo_.Clone() : null);
		ExtraInfoType_ = p1.ExtraInfoType_;
		ExtraInfo_ = p1.ExtraInfo_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGameSessionControllerInfo Clone()
	{
		return new ProGameSessionControllerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGameSessionControllerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGameSessionControllerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicInfo, p1.BasicInfo))
		{
			return false;
		}
		if (ExtraInfoType != p1.ExtraInfoType)
		{
			return false;
		}
		if (ExtraInfo != p1.ExtraInfo)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicInfo_ != null)
		{
			num ^= BasicInfo.GetHashCode();
		}
		if (ExtraInfoType != 0)
		{
			num ^= ExtraInfoType.GetHashCode();
		}
		if (ExtraInfo.Length != 0)
		{
			num ^= ExtraInfo.GetHashCode();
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
		if (BasicInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicInfo);
		}
		if (ExtraInfoType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ExtraInfoType);
		}
		if (ExtraInfo.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteBytes(ExtraInfo);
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
		if (BasicInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicInfo);
		}
		if (ExtraInfoType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraInfoType);
		}
		if (ExtraInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(ExtraInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGameSessionControllerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicInfo_ != null)
		{
			if (BasicInfo_ == null)
			{
				BasicInfo_ = new ProGameSessionControllerBasicInfo();
			}
			BasicInfo.MergeFrom(p1.BasicInfo);
		}
		if (p1.ExtraInfoType != 0)
		{
			ExtraInfoType = p1.ExtraInfoType;
		}
		if (p1.ExtraInfo.Length != 0)
		{
			ExtraInfo = p1.ExtraInfo;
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
				if (BasicInfo_ == null)
				{
					BasicInfo_ = new ProGameSessionControllerBasicInfo();
				}
				p1.ReadMessage(BasicInfo_);
				break;
			case 16u:
				ExtraInfoType = p1.ReadInt32();
				break;
			case 26u:
				ExtraInfo = p1.ReadBytes();
				break;
			}
		}
	}
}
