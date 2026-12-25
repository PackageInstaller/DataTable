using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectAttackCityFinishAck : IMessage<SBSectAttackCityFinishAck>, IMessage, IEquatable<SBSectAttackCityFinishAck>, IDeepCloneable<SBSectAttackCityFinishAck>
{
	private static readonly MessageParser<SBSectAttackCityFinishAck> _parser = new MessageParser<SBSectAttackCityFinishAck>(() => new SBSectAttackCityFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CityIdFieldNumber = 2;

	private int CityId_;

	public const int BattleResultFieldNumber = 3;

	private ProSBSectAttackCityBattleResult BattleResult_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectAttackCityFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(64);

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
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectAttackCityBattleResult BattleResult
	{
		get
		{
			return BattleResult_;
		}
		set
		{
			BattleResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectAttackCityFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectAttackCityFinishAck(SBSectAttackCityFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CityId_ = p1.CityId_;
		BattleResult_ = ((p1.BattleResult_ != null) ? p1.BattleResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectAttackCityFinishAck Clone()
	{
		return new SBSectAttackCityFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectAttackCityFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectAttackCityFinishAck p1)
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
		if (CityId != p1.CityId)
		{
			return false;
		}
		if (!object.Equals(BattleResult, p1.BattleResult))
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
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		if (BattleResult_ != null)
		{
			num ^= BattleResult.GetHashCode();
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
		if (CityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CityId);
		}
		if (BattleResult_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BattleResult);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (BattleResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectAttackCityFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CityId != 0)
		{
			CityId = p1.CityId;
		}
		if (p1.BattleResult_ != null)
		{
			if (BattleResult_ == null)
			{
				BattleResult_ = new ProSBSectAttackCityBattleResult();
			}
			BattleResult.MergeFrom(p1.BattleResult);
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
				CityId = p1.ReadInt32();
				break;
			case 26u:
				if (BattleResult_ == null)
				{
					BattleResult_ = new ProSBSectAttackCityBattleResult();
				}
				p1.ReadMessage(BattleResult_);
				break;
			}
		}
	}
}
