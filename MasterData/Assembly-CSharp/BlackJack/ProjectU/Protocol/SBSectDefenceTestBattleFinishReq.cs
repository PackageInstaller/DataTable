using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectDefenceTestBattleFinishReq : IMessage<SBSectDefenceTestBattleFinishReq>, IMessage, IEquatable<SBSectDefenceTestBattleFinishReq>, IDeepCloneable<SBSectDefenceTestBattleFinishReq>
{
	private static readonly MessageParser<SBSectDefenceTestBattleFinishReq> _parser = new MessageParser<SBSectDefenceTestBattleFinishReq>(() => new SBSectDefenceTestBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectDefenceTestBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(82);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SBSectDefenceTestBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectDefenceTestBattleFinishReq(SBSectDefenceTestBattleFinishReq p1)
		: this()
	{
		CityId_ = p1.CityId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectDefenceTestBattleFinishReq Clone()
	{
		return new SBSectDefenceTestBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectDefenceTestBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectDefenceTestBattleFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CityId != p1.CityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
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
		if (CityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CityId);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectDefenceTestBattleFinishReq p1)
	{
		if (p1 != null)
		{
			if (p1.CityId != 0)
			{
				CityId = p1.CityId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CityId = p1.ReadInt32();
			}
		}
	}
}
