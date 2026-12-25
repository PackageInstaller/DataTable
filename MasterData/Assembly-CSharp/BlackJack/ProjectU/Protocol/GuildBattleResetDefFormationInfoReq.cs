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
	public GuildBattleResetDefFormationInfoReq(GuildBattleResetDefFormationInfoReq p1)
		: this()
	{
		Index_ = p1.Index_;
		IsManage_ = p1.IsManage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleResetDefFormationInfoReq Clone()
	{
		return new GuildBattleResetDefFormationInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleResetDefFormationInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleResetDefFormationInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (IsManage)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(GuildBattleResetDefFormationInfoReq p1)
	{
		if (p1 != null)
		{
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
				Index = p1.ReadInt32();
				break;
			case 16u:
				IsManage = p1.ReadBool();
				break;
			}
		}
	}
}
