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
	public YunShanUploadClientDataReq(YunShanUploadClientDataReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		ClientData_ = ((_1.ClientData_ != null) ? _1.ClientData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanUploadClientDataReq Clone()
	{
		return new YunShanUploadClientDataReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as YunShanUploadClientDataReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanUploadClientDataReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!object.Equals(ClientData, _1.ClientData))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (ClientData_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(ClientData);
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
	public void MergeFrom(YunShanUploadClientDataReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.ClientData_ != null)
		{
			if (ClientData_ == null)
			{
				ClientData_ = new ProYunShanClientData();
			}
			ClientData.MergeFrom(_1.ClientData);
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
				EntryId = _1.ReadInt32();
				break;
			case 18u:
				if (ClientData_ == null)
				{
					ClientData_ = new ProYunShanClientData();
				}
				_1.ReadMessage(ClientData_);
				break;
			}
		}
	}
}
