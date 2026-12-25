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
	public XiyouOpenCardPackAck(XiyouOpenCardPackAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PackId_ = p1.PackId_;
		OpenedPackInfo_ = ((p1.OpenedPackInfo_ != null) ? p1.OpenedPackInfo_.Clone() : null);
		AddCardPackCount_ = p1.AddCardPackCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouOpenCardPackAck Clone()
	{
		return new XiyouOpenCardPackAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouOpenCardPackAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouOpenCardPackAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (PackId != p1.PackId)
		{
			return false;
		}
		if (!object.Equals(OpenedPackInfo, p1.OpenedPackInfo))
		{
			return false;
		}
		if (AddCardPackCount != p1.AddCardPackCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (PackId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PackId);
		}
		if (OpenedPackInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(OpenedPackInfo);
		}
		if (AddCardPackCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AddCardPackCount);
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
	public void MergeFrom(XiyouOpenCardPackAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.PackId != 0)
		{
			PackId = p1.PackId;
		}
		if (p1.OpenedPackInfo_ != null)
		{
			if (OpenedPackInfo_ == null)
			{
				OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
			}
			OpenedPackInfo.MergeFrom(p1.OpenedPackInfo);
		}
		if (p1.AddCardPackCount != 0)
		{
			AddCardPackCount = p1.AddCardPackCount;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				PackId = p1.ReadInt32();
				break;
			case 26u:
				if (OpenedPackInfo_ == null)
				{
					OpenedPackInfo_ = new ProXiyouOpenedCardPackInfo();
				}
				p1.ReadMessage(OpenedPackInfo_);
				break;
			case 32u:
				AddCardPackCount = p1.ReadInt32();
				break;
			}
		}
	}
}
