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
	public GuildBattleSetAutoApplyAck(GuildBattleSetAutoApplyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Auto_ = _1.Auto_;
		IsApply_ = _1.IsApply_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAutoApplyAck Clone()
	{
		return new GuildBattleSetAutoApplyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleSetAutoApplyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetAutoApplyAck _1)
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
		if (Auto != _1.Auto)
		{
			return false;
		}
		if (IsApply != _1.IsApply)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Auto)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Auto);
		}
		if (IsApply)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsApply);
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
	public void MergeFrom(GuildBattleSetAutoApplyAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Auto)
			{
				Auto = _1.Auto;
			}
			if (_1.IsApply)
			{
				IsApply = _1.IsApply;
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
				Auto = _1.ReadBool();
				break;
			case 24u:
				IsApply = _1.ReadBool();
				break;
			}
		}
	}
}
