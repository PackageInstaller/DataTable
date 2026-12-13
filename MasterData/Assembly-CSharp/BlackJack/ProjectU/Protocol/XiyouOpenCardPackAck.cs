using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouOpenCardPackAck : IMessage<XiyouOpenCardPackAck>, IMessage, IEquatable<XiyouOpenCardPackAck>, IDeepCloneable<XiyouOpenCardPackAck>
{
	private static readonly MessageParser<XiyouOpenCardPackAck> _parser = new MessageParser<XiyouOpenCardPackAck>(() => new XiyouOpenCardPackAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PackIdFieldNumber = 2;

	private int PackId_;

	public const int OpenedPackInfoFieldNumber = 3;

	private ProXiyouOpenedCardPackInfo OpenedPackInfo_;

	public const int AddCardPackCountFieldNumber = 4;

	private int AddCardPackCount_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouOpenCardPackAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PackId
	{
		get
		{
			return PackId_;
		}
		set
		{
			PackId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouOpenedCardPackInfo OpenedPackInfo
	{
		get
		{
			return OpenedPackInfo_;
		}
		set
		{
			OpenedPackInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddCardPackCount
	{
		get
		{
			return AddCardPackCount_;
		}
		set
		{
			AddCardPackCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouOpenCardPackAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouOpenCardPackAck(XiyouOpenCardPackAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PackId_ = _1.PackId_;
		OpenedPackInfo_ = ((_1.OpenedPackInfo_ != null) ? _1.OpenedPackInfo_.Clone() : null);
		AddCardPackCount_ = _1.AddCardPackCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouOpenCardPackAck Clone()
	{
		return new XiyouOpenCardPackAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouOpenCardPackAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouOpenCardPackAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (PackId != _1.PackId)
		{
			return false;
		}
		if (!object.Equals(OpenedPackInfo, _1.OpenedPackInfo))
		{
			return false;
		}
		if (AddCardPackCount != _1.AddCardPackCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (PackId != 0)
		{
			num ^= PackId.GetHashCode();
		}
		if (OpenedPackInfo_ != null)
		{
			num ^= OpenedPackInfo.GetHashCode();
		}
		if (AddCardPackCount != 0)
		{
			num ^= AddCardPackCount.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (PackId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PackId);
		}
		if (OpenedPackInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(OpenedPackInfo);
		}
		if (AddCardPackCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AddCardPackCount);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (PackId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PackId);
		}
		if (OpenedPackInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OpenedPackInfo);
		}
		if (AddCardPackCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddCardPackCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouOpenCardPackAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.PackId != 0)
		{
			PackId = _1.PackId;
		}
		if (_1.OpenedPackInfo_ != null)
		{
			if (OpenedPackInfo_ == null)
			{
				OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
			}
			OpenedPackInfo.MergeFrom(_1.OpenedPackInfo);
		}
		if (_1.AddCardPackCount != 0)
		{
			AddCardPackCount = _1.AddCardPackCount;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				PackId = _1.ReadInt32();
				break;
			case 26u:
				if (OpenedPackInfo_ == null)
				{
					OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
				}
				_1.ReadMessage(OpenedPackInfo_);
				break;
			case 32u:
				AddCardPackCount = _1.ReadInt32();
				break;
			}
		}
	}
}
