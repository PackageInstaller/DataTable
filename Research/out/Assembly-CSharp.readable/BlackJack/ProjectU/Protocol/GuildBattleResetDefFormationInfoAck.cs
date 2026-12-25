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
	public GuildBattleResetDefFormationInfoAck(GuildBattleResetDefFormationInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Index_ = p1.Index_;
		IsManage_ = p1.IsManage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleResetDefFormationInfoAck Clone()
	{
		return new GuildBattleResetDefFormationInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleResetDefFormationInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleResetDefFormationInfoAck p1)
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
		if (Index != p1.Index)
		{
			return false;
		}
		if (IsManage != p1.IsManage)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (IsManage)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsManage);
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
	public void MergeFrom(GuildBattleResetDefFormationInfoAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.IsManage)
			{
				IsManage = p1.IsManage;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			case 24u:
				IsManage = p1.ReadBool();
				break;
			}
		}
	}
}
