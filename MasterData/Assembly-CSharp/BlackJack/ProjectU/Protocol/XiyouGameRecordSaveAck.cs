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
	public XiyouGameRecordSaveAck(XiyouGameRecordSaveAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ReplaceGameRecordId_ = p1.ReplaceGameRecordId_;
		GameRecordInfo_ = ((p1.GameRecordInfo_ != null) ? p1.GameRecordInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveAck Clone()
	{
		return new XiyouGameRecordSaveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouGameRecordSaveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouGameRecordSaveAck p1)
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
		if (ReplaceGameRecordId != p1.ReplaceGameRecordId)
		{
			return false;
		}
		if (!object.Equals(GameRecordInfo, p1.GameRecordInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ReplaceGameRecordId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ReplaceGameRecordId);
		}
		if (GameRecordInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(GameRecordInfo);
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
	public void MergeFrom(XiyouGameRecordSaveAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ReplaceGameRecordId != 0)
		{
			ReplaceGameRecordId = p1.ReplaceGameRecordId;
		}
		if (p1.GameRecordInfo_ != null)
		{
			if (GameRecordInfo_ == null)
			{
				GameRecordInfo_ = new ProXiyouGameRecordSaveInfo();
			}
			GameRecordInfo.MergeFrom(p1.GameRecordInfo);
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
				ReplaceGameRecordId = p1.ReadInt32();
				break;
			case 26u:
				if (GameRecordInfo_ == null)
				{
					GameRecordInfo_ = new ProXiyouGameRecordSaveInfo();
				}
				p1.ReadMessage(GameRecordInfo_);
				break;
			}
		}
	}
}
