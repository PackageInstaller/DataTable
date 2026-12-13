using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenPVPAlterEffectAck : IMessage<SouShenPVPAlterEffectAck>, IMessage, IEquatable<SouShenPVPAlterEffectAck>, IDeepCloneable<SouShenPVPAlterEffectAck>
{
	private static readonly MessageParser<SouShenPVPAlterEffectAck> _parser = new MessageParser<SouShenPVPAlterEffectAck>(() => new SouShenPVPAlterEffectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleTypeFieldNumber = 2;

	private int BattleType_;

	public const int AlterEffectInfoFieldNumber = 3;

	private ProSouShenPVPAlterEffectInfo AlterEffectInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenPVPAlterEffectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(55);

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
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPAlterEffectInfo AlterEffectInfo
	{
		get
		{
			return AlterEffectInfo_;
		}
		set
		{
			AlterEffectInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenPVPAlterEffectAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenPVPAlterEffectAck(SouShenPVPAlterEffectAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BattleType_ = _1.BattleType_;
		AlterEffectInfo_ = ((_1.AlterEffectInfo_ != null) ? _1.AlterEffectInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenPVPAlterEffectAck Clone()
	{
		return new SouShenPVPAlterEffectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenPVPAlterEffectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenPVPAlterEffectAck _1)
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
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (!object.Equals(AlterEffectInfo, _1.AlterEffectInfo))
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
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (AlterEffectInfo_ != null)
		{
			num ^= AlterEffectInfo.GetHashCode();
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
		if (BattleType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleType);
		}
		if (AlterEffectInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(AlterEffectInfo);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (AlterEffectInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AlterEffectInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenPVPAlterEffectAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.AlterEffectInfo_ != null)
		{
			if (AlterEffectInfo_ == null)
			{
				AlterEffectInfo_ = new ProSouShenPVPAlterEffectInfo();
			}
			AlterEffectInfo.MergeFrom(_1.AlterEffectInfo);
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
				BattleType = _1.ReadInt32();
				break;
			case 26u:
				if (AlterEffectInfo_ == null)
				{
					AlterEffectInfo_ = new ProSouShenPVPAlterEffectInfo();
				}
				_1.ReadMessage(AlterEffectInfo_);
				break;
			}
		}
	}
}
