using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_BattlePassBuy : IMessage<SC_BattlePassBuy>, IMessage, IEquatable<SC_BattlePassBuy>, IDeepCloneable<SC_BattlePassBuy>
{
	private static readonly MessageParser<SC_BattlePassBuy> _parser = new MessageParser<SC_BattlePassBuy>(() => new SC_BattlePassBuy());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int StageFieldNumber = 2;

	private int stage_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int ItemMapFieldNumber = 4;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 34u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_BattlePassBuy> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePassReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return stage_;
		}
		set
		{
			stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public SC_BattlePassBuy()
	{
	}

	[DebuggerNonUserCode]
	public SC_BattlePassBuy(SC_BattlePassBuy other)
		: this()
	{
		errorCode_ = other.errorCode_;
		stage_ = other.stage_;
		level_ = other.level_;
		itemMap_ = other.itemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_BattlePassBuy Clone()
	{
		return new SC_BattlePassBuy(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_BattlePassBuy);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_BattlePassBuy other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (Stage != other.Stage)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= ItemMap.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (Stage != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Stage);
		}
		if (Level != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Level);
		}
		itemMap_.WriteTo(output, _map_itemMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_BattlePassBuy other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.Stage != 0)
			{
				Stage = other.Stage;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			itemMap_.Add(other.itemMap_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				Stage = input.ReadInt32();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 34u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			}
		}
	}
}
