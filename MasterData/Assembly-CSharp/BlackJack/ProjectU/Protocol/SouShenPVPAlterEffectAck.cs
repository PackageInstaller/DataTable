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
	public SouShenPVPAlterEffectAck(SouShenPVPAlterEffectAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BattleType_ = p1.BattleType_;
		AlterEffectInfo_ = ((p1.AlterEffectInfo_ != null) ? p1.AlterEffectInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenPVPAlterEffectAck Clone()
	{
		return new SouShenPVPAlterEffectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenPVPAlterEffectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenPVPAlterEffectAck p1)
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
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (!object.Equals(AlterEffectInfo, p1.AlterEffectInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleType);
		}
		if (AlterEffectInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(AlterEffectInfo);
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
	public void MergeFrom(SouShenPVPAlterEffectAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.BattleType != 0)
		{
			BattleType = p1.BattleType;
		}
		if (p1.AlterEffectInfo_ != null)
		{
			if (AlterEffectInfo_ == null)
			{
				AlterEffectInfo_ = new ProSouShenPVPAlterEffectInfo();
			}
			AlterEffectInfo.MergeFrom(p1.AlterEffectInfo);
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
				BattleType = p1.ReadInt32();
				break;
			case 26u:
				if (AlterEffectInfo_ == null)
				{
					AlterEffectInfo_ = new ProSouShenPVPAlterEffectInfo();
				}
				p1.ReadMessage(AlterEffectInfo_);
				break;
			}
		}
	}
}
