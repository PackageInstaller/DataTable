using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouBossBattleFinishAck : IMessage<XiyouBossBattleFinishAck>, IMessage, IEquatable<XiyouBossBattleFinishAck>, IDeepCloneable<XiyouBossBattleFinishAck>
{
	private static readonly MessageParser<XiyouBossBattleFinishAck> _parser = new MessageParser<XiyouBossBattleFinishAck>(() => new XiyouBossBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleResultInfoFieldNumber = 2;

	private ProXiyouBossBattleResultInfo BattleResultInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouBossBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(33);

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
	public ProXiyouBossBattleResultInfo BattleResultInfo
	{
		get
		{
			return BattleResultInfo_;
		}
		set
		{
			BattleResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleFinishAck(XiyouBossBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BattleResultInfo_ = ((_1.BattleResultInfo_ != null) ? _1.BattleResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleFinishAck Clone()
	{
		return new XiyouBossBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouBossBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouBossBattleFinishAck _1)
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
		if (!object.Equals(BattleResultInfo, _1.BattleResultInfo))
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
		if (BattleResultInfo_ != null)
		{
			num ^= BattleResultInfo.GetHashCode();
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
		if (BattleResultInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BattleResultInfo);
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
		if (BattleResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleResultInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouBossBattleFinishAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.BattleResultInfo_ != null)
		{
			if (BattleResultInfo_ == null)
			{
				BattleResultInfo_ = new ProXiyouBossBattleResultInfo();
			}
			BattleResultInfo.MergeFrom(_1.BattleResultInfo);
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
			case 18u:
				if (BattleResultInfo_ == null)
				{
					BattleResultInfo_ = new ProXiyouBossBattleResultInfo();
				}
				_1.ReadMessage(BattleResultInfo_);
				break;
			}
		}
	}
}
