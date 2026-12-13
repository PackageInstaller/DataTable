using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleResetDefFormationInfoReq : IMessage<GuildBattleResetDefFormationInfoReq>, IMessage, IEquatable<GuildBattleResetDefFormationInfoReq>, IDeepCloneable<GuildBattleResetDefFormationInfoReq>
{
	private static readonly MessageParser<GuildBattleResetDefFormationInfoReq> _parser = new MessageParser<GuildBattleResetDefFormationInfoReq>(() => new GuildBattleResetDefFormationInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int IsManageFieldNumber = 2;

	private bool IsManage_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleResetDefFormationInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GuildBattleResetDefFormationInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleResetDefFormationInfoReq(GuildBattleResetDefFormationInfoReq _1)
		: this()
	{
		Index_ = _1.Index_;
		IsManage_ = _1.IsManage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleResetDefFormationInfoReq Clone()
	{
		return new GuildBattleResetDefFormationInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleResetDefFormationInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleResetDefFormationInfoReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
		}
		if (IsManage)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(GuildBattleResetDefFormationInfoReq _1)
	{
		if (_1 != null)
		{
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
				Index = _1.ReadInt32();
				break;
			case 16u:
				IsManage = _1.ReadBool();
				break;
			}
		}
	}
}
