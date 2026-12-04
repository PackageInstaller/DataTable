using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateTroopData : IMessage<SC_UpdateTroopData>, IMessage, IEquatable<SC_UpdateTroopData>, IDeepCloneable<SC_UpdateTroopData>
{
	private static readonly MessageParser<SC_UpdateTroopData> _parser = new MessageParser<SC_UpdateTroopData>(() => new SC_UpdateTroopData());

	private UnknownFieldSet _unknownFields;

	public const int TroopIndexFieldNumber = 2;

	private int troopIndex_;

	public const int TroopsBaseFieldNumber = 3;

	private UserTroopShowBase troopsBase_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateTroopData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TroopIndex
	{
		get
		{
			return troopIndex_;
		}
		set
		{
			troopIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTroopShowBase TroopsBase
	{
		get
		{
			return troopsBase_;
		}
		set
		{
			troopsBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateTroopData()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateTroopData(SC_UpdateTroopData other)
		: this()
	{
		troopIndex_ = other.troopIndex_;
		troopsBase_ = ((other.troopsBase_ != null) ? other.troopsBase_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateTroopData Clone()
	{
		return new SC_UpdateTroopData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateTroopData);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateTroopData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TroopIndex != other.TroopIndex)
		{
			return false;
		}
		if (!object.Equals(TroopsBase, other.TroopsBase))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TroopIndex != 0)
		{
			num ^= TroopIndex.GetHashCode();
		}
		if (troopsBase_ != null)
		{
			num ^= TroopsBase.GetHashCode();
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
		if (TroopIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(TroopIndex);
		}
		if (troopsBase_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(TroopsBase);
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
		if (TroopIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TroopIndex);
		}
		if (troopsBase_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TroopsBase);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateTroopData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TroopIndex != 0)
		{
			TroopIndex = other.TroopIndex;
		}
		if (other.troopsBase_ != null)
		{
			if (troopsBase_ == null)
			{
				TroopsBase = new UserTroopShowBase();
			}
			TroopsBase.MergeFrom(other.TroopsBase);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 16u:
				TroopIndex = input.ReadInt32();
				break;
			case 26u:
				if (troopsBase_ == null)
				{
					TroopsBase = new UserTroopShowBase();
				}
				input.ReadMessage(TroopsBase);
				break;
			}
		}
	}
}
