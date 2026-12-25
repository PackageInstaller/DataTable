using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSetAutoApplyAck : IMessage<GuildBattleSetAutoApplyAck>, IMessage, IEquatable<GuildBattleSetAutoApplyAck>, IDeepCloneable<GuildBattleSetAutoApplyAck>
{
	private static readonly MessageParser<GuildBattleSetAutoApplyAck> _parser = new MessageParser<GuildBattleSetAutoApplyAck>(() => new GuildBattleSetAutoApplyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AutoFieldNumber = 2;

	private bool Auto_;

	public const int IsApplyFieldNumber = 3;

	private bool IsApply_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSetAutoApplyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(5);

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
	public bool Auto
	{
		get
		{
			return Auto_;
		}
		set
		{
			Auto_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsApply
	{
		get
		{
			return IsApply_;
		}
		set
		{
			IsApply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAutoApplyAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAutoApplyAck(GuildBattleSetAutoApplyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Auto_ = p1.Auto_;
		IsApply_ = p1.IsApply_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAutoApplyAck Clone()
	{
		return new GuildBattleSetAutoApplyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSetAutoApplyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetAutoApplyAck p1)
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
		if (Auto != p1.Auto)
		{
			return false;
		}
		if (IsApply != p1.IsApply)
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
		if (Auto)
		{
			num ^= Auto.GetHashCode();
		}
		if (IsApply)
		{
			num ^= IsApply.GetHashCode();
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
		if (Auto)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Auto);
		}
		if (IsApply)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsApply);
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
		if (Auto)
		{
			num += 2;
		}
		if (IsApply)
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
	public void MergeFrom(GuildBattleSetAutoApplyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Auto)
			{
				Auto = p1.Auto;
			}
			if (p1.IsApply)
			{
				IsApply = p1.IsApply;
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
				Auto = p1.ReadBool();
				break;
			case 24u:
				IsApply = p1.ReadBool();
				break;
			}
		}
	}
}
