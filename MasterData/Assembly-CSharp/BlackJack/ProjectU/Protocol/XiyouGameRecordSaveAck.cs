using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouGameRecordSaveAck : IMessage<XiyouGameRecordSaveAck>, IMessage, IEquatable<XiyouGameRecordSaveAck>, IDeepCloneable<XiyouGameRecordSaveAck>
{
	private static readonly MessageParser<XiyouGameRecordSaveAck> _parser = new MessageParser<XiyouGameRecordSaveAck>(() => new XiyouGameRecordSaveAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ReplaceGameRecordIdFieldNumber = 2;

	private int ReplaceGameRecordId_;

	public const int GameRecordInfoFieldNumber = 3;

	private ProXiyouGameRecordSaveInfo GameRecordInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouGameRecordSaveAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(24);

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
	public int ReplaceGameRecordId
	{
		get
		{
			return ReplaceGameRecordId_;
		}
		set
		{
			ReplaceGameRecordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouGameRecordSaveInfo GameRecordInfo
	{
		get
		{
			return GameRecordInfo_;
		}
		set
		{
			GameRecordInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveAck(XiyouGameRecordSaveAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ReplaceGameRecordId_ = _1.ReplaceGameRecordId_;
		GameRecordInfo_ = ((_1.GameRecordInfo_ != null) ? _1.GameRecordInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveAck Clone()
	{
		return new XiyouGameRecordSaveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouGameRecordSaveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouGameRecordSaveAck _1)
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
		if (ReplaceGameRecordId != _1.ReplaceGameRecordId)
		{
			return false;
		}
		if (!object.Equals(GameRecordInfo, _1.GameRecordInfo))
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
		if (ReplaceGameRecordId != 0)
		{
			num ^= ReplaceGameRecordId.GetHashCode();
		}
		if (GameRecordInfo_ != null)
		{
			num ^= GameRecordInfo.GetHashCode();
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
		if (ReplaceGameRecordId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ReplaceGameRecordId);
		}
		if (GameRecordInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(GameRecordInfo);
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
		if (ReplaceGameRecordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceGameRecordId);
		}
		if (GameRecordInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameRecordInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouGameRecordSaveAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ReplaceGameRecordId != 0)
		{
			ReplaceGameRecordId = _1.ReplaceGameRecordId;
		}
		if (_1.GameRecordInfo_ != null)
		{
			if (GameRecordInfo_ == null)
			{
				GameRecordInfo_ = new ProXiyouGameRecordSaveInfo();
			}
			GameRecordInfo.MergeFrom(_1.GameRecordInfo);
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
				ReplaceGameRecordId = _1.ReadInt32();
				break;
			case 26u:
				if (GameRecordInfo_ == null)
				{
					GameRecordInfo_ = new ProXiyouGameRecordSaveInfo();
				}
				_1.ReadMessage(GameRecordInfo_);
				break;
			}
		}
	}
}
