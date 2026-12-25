using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuRuProBattleRecordInfoAck : IMessage<JiuRuProBattleRecordInfoAck>, IMessage, IEquatable<JiuRuProBattleRecordInfoAck>, IDeepCloneable<JiuRuProBattleRecordInfoAck>
{
	private static readonly MessageParser<JiuRuProBattleRecordInfoAck> _parser = new MessageParser<JiuRuProBattleRecordInfoAck>(() => new JiuRuProBattleRecordInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int CompletedInfoFieldNumber = 3;

	private ProJiuRuProBattleCompletedInfo CompletedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuRuProBattleRecordInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuRuProReflection.Descriptor.MessageTypes.get_Item(5);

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
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProJiuRuProBattleCompletedInfo CompletedInfo
	{
		get
		{
			return CompletedInfo_;
		}
		set
		{
			CompletedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleRecordInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleRecordInfoAck(JiuRuProBattleRecordInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		CompletedInfo_ = ((p1.CompletedInfo_ != null) ? p1.CompletedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleRecordInfoAck Clone()
	{
		return new JiuRuProBattleRecordInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuRuProBattleRecordInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuRuProBattleRecordInfoAck p1)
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
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (!object.Equals(CompletedInfo, p1.CompletedInfo))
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (CompletedInfo_ != null)
		{
			num ^= CompletedInfo.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (CompletedInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CompletedInfo);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (CompletedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CompletedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuRuProBattleRecordInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.CompletedInfo_ != null)
		{
			if (CompletedInfo_ == null)
			{
				CompletedInfo_ = new ProJiuRuProBattleCompletedInfo();
			}
			CompletedInfo.MergeFrom(p1.CompletedInfo);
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
			case 18u:
				UserId = p1.ReadString();
				break;
			case 26u:
				if (CompletedInfo_ == null)
				{
					CompletedInfo_ = new ProJiuRuProBattleCompletedInfo();
				}
				p1.ReadMessage(CompletedInfo_);
				break;
			}
		}
	}
}
