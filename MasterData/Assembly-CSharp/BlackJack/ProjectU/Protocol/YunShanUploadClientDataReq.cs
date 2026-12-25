using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanUploadClientDataReq : IMessage<YunShanUploadClientDataReq>, IMessage, IEquatable<YunShanUploadClientDataReq>, IDeepCloneable<YunShanUploadClientDataReq>
{
	private static readonly MessageParser<YunShanUploadClientDataReq> _parser = new MessageParser<YunShanUploadClientDataReq>(() => new YunShanUploadClientDataReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int ClientDataFieldNumber = 2;

	private ProYunShanClientData ClientData_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanUploadClientDataReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProYunShanClientData ClientData
	{
		get
		{
			return ClientData_;
		}
		set
		{
			ClientData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanUploadClientDataReq()
	{
	}

	[DebuggerNonUserCode]
	public YunShanUploadClientDataReq(YunShanUploadClientDataReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		ClientData_ = ((p1.ClientData_ != null) ? p1.ClientData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanUploadClientDataReq Clone()
	{
		return new YunShanUploadClientDataReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanUploadClientDataReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanUploadClientDataReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!object.Equals(ClientData, p1.ClientData))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ClientData_ != null)
		{
			num ^= ClientData.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (ClientData_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(ClientData);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ClientData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ClientData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(YunShanUploadClientDataReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.ClientData_ != null)
		{
			if (ClientData_ == null)
			{
				ClientData_ = new ProYunShanClientData();
			}
			ClientData.MergeFrom(p1.ClientData);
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
				EntryId = p1.ReadInt32();
				break;
			case 18u:
				if (ClientData_ == null)
				{
					ClientData_ = new ProYunShanClientData();
				}
				p1.ReadMessage(ClientData_);
				break;
			}
		}
	}
}
