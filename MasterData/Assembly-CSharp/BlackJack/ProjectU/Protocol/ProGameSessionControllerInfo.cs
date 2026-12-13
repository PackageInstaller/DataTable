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
	public ProGameSessionControllerInfo(ProGameSessionControllerInfo _1)
		: this()
	{
		BasicInfo_ = ((_1.BasicInfo_ != null) ? _1.BasicInfo_.Clone() : null);
		ExtraInfoType_ = _1.ExtraInfoType_;
		ExtraInfo_ = _1.ExtraInfo_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGameSessionControllerInfo Clone()
	{
		return new ProGameSessionControllerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGameSessionControllerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGameSessionControllerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicInfo, _1.BasicInfo))
		{
			return false;
		}
		if (ExtraInfoType != _1.ExtraInfoType)
		{
			return false;
		}
		if (ExtraInfo != _1.ExtraInfo)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicInfo);
		}
		if (ExtraInfoType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ExtraInfoType);
		}
		if (ExtraInfo.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteBytes(ExtraInfo);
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
	public void MergeFrom(ProGameSessionControllerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicInfo_ != null)
		{
			if (BasicInfo_ == null)
			{
				BasicInfo_ = new ProGameSessionControllerBasicInfo();
			}
			BasicInfo.MergeFrom(_1.BasicInfo);
		}
		if (_1.ExtraInfoType != 0)
		{
			ExtraInfoType = _1.ExtraInfoType;
		}
		if (_1.ExtraInfo.Length != 0)
		{
			ExtraInfo = _1.ExtraInfo;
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
			case 10u:
				if (BasicInfo_ == null)
				{
					BasicInfo_ = new ProGameSessionControllerBasicInfo();
				}
				_1.ReadMessage(BasicInfo_);
				break;
			case 16u:
				ExtraInfoType = _1.ReadInt32();
				break;
			case 26u:
				ExtraInfo = _1.ReadBytes();
				break;
			}
		}
	}
}
