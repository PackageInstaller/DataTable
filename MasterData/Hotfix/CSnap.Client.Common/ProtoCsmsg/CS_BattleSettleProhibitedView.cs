using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_BattleSettleProhibitedView : IMessage<CS_BattleSettleProhibitedView>, IMessage, IEquatable<CS_BattleSettleProhibitedView>, IDeepCloneable<CS_BattleSettleProhibitedView>
{
	private static readonly MessageParser<CS_BattleSettleProhibitedView> _parser = new MessageParser<CS_BattleSettleProhibitedView>(() => new CS_BattleSettleProhibitedView());

	private UnknownFieldSet _unknownFields;

	public const int BanFieldNumber = 1;

	private bool ban_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_BattleSettleProhibitedView> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Ban
	{
		get
		{
			return ban_;
		}
		set
		{
			ban_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_BattleSettleProhibitedView()
	{
	}

	[DebuggerNonUserCode]
	public CS_BattleSettleProhibitedView(CS_BattleSettleProhibitedView other)
		: this()
	{
		ban_ = other.ban_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_BattleSettleProhibitedView Clone()
	{
		return new CS_BattleSettleProhibitedView(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_BattleSettleProhibitedView);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_BattleSettleProhibitedView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Ban != other.Ban)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Ban)
		{
			num ^= Ban.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Ban)
		{
			output.WriteRawTag(8);
			output.WriteBool(Ban);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Ban)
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
	public void MergeFrom(CS_BattleSettleProhibitedView other)
	{
		if (other != null)
		{
			if (other.Ban)
			{
				Ban = other.Ban;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				Ban = input.ReadBool();
			}
		}
	}
}
