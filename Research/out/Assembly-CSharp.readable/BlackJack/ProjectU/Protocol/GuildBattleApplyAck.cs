using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleApplyAck : IMessage<GuildBattleApplyAck>, IMessage, IEquatable<GuildBattleApplyAck>, IDeepCloneable<GuildBattleApplyAck>
{
	private static readonly MessageParser<GuildBattleApplyAck> _parser = new MessageParser<GuildBattleApplyAck>(() => new GuildBattleApplyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ApplyOrCancelFieldNumber = 2;

	private bool ApplyOrCancel_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleApplyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(3);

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
	public bool ApplyOrCancel
	{
		get
		{
			return ApplyOrCancel_;
		}
		set
		{
			ApplyOrCancel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattleApplyAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleApplyAck(GuildBattleApplyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ApplyOrCancel_ = p1.ApplyOrCancel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleApplyAck Clone()
	{
		return new GuildBattleApplyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleApplyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleApplyAck p1)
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
		if (ApplyOrCancel != p1.ApplyOrCancel)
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
		if (ApplyOrCancel)
		{
			num ^= ApplyOrCancel.GetHashCode();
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
		if (ApplyOrCancel)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(ApplyOrCancel);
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
		if (ApplyOrCancel)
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
	public void MergeFrom(GuildBattleApplyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ApplyOrCancel)
			{
				ApplyOrCancel = p1.ApplyOrCancel;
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
				ApplyOrCancel = p1.ReadBool();
				break;
			}
		}
	}
}
