using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MotseTheoryBossBattleStartAck : IMessage<MotseTheoryBossBattleStartAck>, IMessage, IEquatable<MotseTheoryBossBattleStartAck>, IDeepCloneable<MotseTheoryBossBattleStartAck>
{
	private static readonly MessageParser<MotseTheoryBossBattleStartAck> _parser = new MessageParser<MotseTheoryBossBattleStartAck>(() => new MotseTheoryBossBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TypeFieldNumber = 2;

	private int Type_;

	public const int BossBattleIdFieldNumber = 3;

	private int BossBattleId_;

	public const int BeginInfoFieldNumber = 4;

	private ProBattleBeginInfo BeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<MotseTheoryBossBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MotseTheoryReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossBattleId
	{
		get
		{
			return BossBattleId_;
		}
		set
		{
			BossBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BeginInfo
	{
		get
		{
			return BeginInfo_;
		}
		set
		{
			BeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleStartAck(MotseTheoryBossBattleStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Type_ = _1.Type_;
		BossBattleId_ = _1.BossBattleId_;
		BeginInfo_ = ((_1.BeginInfo_ != null) ? _1.BeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleStartAck Clone()
	{
		return new MotseTheoryBossBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MotseTheoryBossBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryBossBattleStartAck _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (BossBattleId != _1.BossBattleId)
		{
			return false;
		}
		if (!object.Equals(BeginInfo, _1.BeginInfo))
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
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (BossBattleId != 0)
		{
			num ^= BossBattleId.GetHashCode();
		}
		if (BeginInfo_ != null)
		{
			num ^= BeginInfo.GetHashCode();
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
		if (Type != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Type);
		}
		if (BossBattleId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BossBattleId);
		}
		if (BeginInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BeginInfo);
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
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (BossBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossBattleId);
		}
		if (BeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BeginInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MotseTheoryBossBattleStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Type != 0)
		{
			Type = _1.Type;
		}
		if (_1.BossBattleId != 0)
		{
			BossBattleId = _1.BossBattleId;
		}
		if (_1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(_1.BeginInfo);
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
				Type = _1.ReadInt32();
				break;
			case 24u:
				BossBattleId = _1.ReadInt32();
				break;
			case 34u:
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				_1.ReadMessage(BeginInfo_);
				break;
			}
		}
	}
}
