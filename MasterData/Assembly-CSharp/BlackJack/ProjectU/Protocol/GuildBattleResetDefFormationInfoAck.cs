using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleResetDefFormationInfoAck : IMessage<GuildBattleResetDefFormationInfoAck>, IMessage, IEquatable<GuildBattleResetDefFormationInfoAck>, IDeepCloneable<GuildBattleResetDefFormationInfoAck>
{
	private static readonly MessageParser<GuildBattleResetDefFormationInfoAck> _parser = new MessageParser<GuildBattleResetDefFormationInfoAck>(() => new GuildBattleResetDefFormationInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int IsManageFieldNumber = 3;

	private bool IsManage_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleResetDefFormationInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsManage
	{
		get
		{
			return IsManage_;
		}
		set
		{
			IsManage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleResetDefFormationInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleResetDefFormationInfoAck(GuildBattleResetDefFormationInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Index_ = _1.Index_;
		IsManage_ = _1.IsManage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleResetDefFormationInfoAck Clone()
	{
		return new GuildBattleResetDefFormationInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleResetDefFormationInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleResetDefFormationInfoAck _1)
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
		if (Index != _1.Index)
		{
			return false;
		}
		if (IsManage != _1.IsManage)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (IsManage)
		{
			num ^= IsManage.GetHashCode();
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
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (IsManage)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsManage);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (IsManage)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleResetDefFormationInfoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.IsManage)
			{
				IsManage = _1.IsManage;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Index = _1.ReadInt32();
				break;
			case 24u:
				IsManage = _1.ReadBool();
				break;
			}
		}
	}
}
