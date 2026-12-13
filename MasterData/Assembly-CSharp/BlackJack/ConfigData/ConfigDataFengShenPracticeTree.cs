using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenPracticeTree : IMessage<ConfigDataFengShenPracticeTree>, IMessage, IEquatable<ConfigDataFengShenPracticeTree>, IDeepCloneable<ConfigDataFengShenPracticeTree>
{
	private static readonly MessageParser<ConfigDataFengShenPracticeTree> _parser = new MessageParser<ConfigDataFengShenPracticeTree>(() => new ConfigDataFengShenPracticeTree());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int RoundIdFieldNumber = 4;

	private int RoundId_;

	public const int Line1NodesFieldNumber = 5;

	private static readonly FieldCodec<FengShenPracticeTreeNode> _repeated_Line1Nodes_codec = FieldCodec.ForMessage(42u, FengShenPracticeTreeNode.Parser);

	private RepeatedField<FengShenPracticeTreeNode> Line1Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;

	public const int Line2NodesFieldNumber = 6;

	private static readonly FieldCodec<FengShenPracticeTreeNode> _repeated_Line2Nodes_codec = FieldCodec.ForMessage(50u, FengShenPracticeTreeNode.Parser);

	private RepeatedField<FengShenPracticeTreeNode> Line2Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;

	public const int Line3NodesFieldNumber = 7;

	private static readonly FieldCodec<FengShenPracticeTreeNode> _repeated_Line3Nodes_codec = FieldCodec.ForMessage(58u, FengShenPracticeTreeNode.Parser);

	private RepeatedField<FengShenPracticeTreeNode> Line3Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;

	public const int Line4NodesFieldNumber = 8;

	private static readonly FieldCodec<FengShenPracticeTreeNode> _repeated_Line4Nodes_codec = FieldCodec.ForMessage(66u, FengShenPracticeTreeNode.Parser);

	private RepeatedField<FengShenPracticeTreeNode> Line4Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;

	public const int Line12NodesFieldNumber = 9;

	private static readonly FieldCodec<FengShenPracticeTreeNode> _repeated_Line12Nodes_codec = FieldCodec.ForMessage(74u, FengShenPracticeTreeNode.Parser);

	private RepeatedField<FengShenPracticeTreeNode> Line12Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;

	public const int Line34NodesFieldNumber = 10;

	private static readonly FieldCodec<FengShenPracticeTreeNode> _repeated_Line34Nodes_codec = FieldCodec.ForMessage(82u, FengShenPracticeTreeNode.Parser);

	private RepeatedField<FengShenPracticeTreeNode> Line34Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;

	public const int Line1234NodesFieldNumber = 11;

	private static readonly FieldCodec<FengShenPracticeTreeNode> _repeated_Line1234Nodes_codec = FieldCodec.ForMessage(90u, FengShenPracticeTreeNode.Parser);

	private RepeatedField<FengShenPracticeTreeNode> Line1234Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenPracticeTree> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenPracticeTreeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundId
	{
		get
		{
			return RoundId_;
		}
		set
		{
			RoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FengShenPracticeTreeNode> Line1Nodes => Line1Nodes_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenPracticeTreeNode> Line2Nodes => Line2Nodes_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenPracticeTreeNode> Line3Nodes => Line3Nodes_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenPracticeTreeNode> Line4Nodes => Line4Nodes_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenPracticeTreeNode> Line12Nodes => Line12Nodes_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenPracticeTreeNode> Line34Nodes => Line34Nodes_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenPracticeTreeNode> Line1234Nodes => Line1234Nodes_;

	[DebuggerNonUserCode]
	public ConfigDataFengShenPracticeTree()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenPracticeTree(ConfigDataFengShenPracticeTree _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		RoundId_ = _1.RoundId_;
		Line1Nodes_ = _1.Line1Nodes_.Clone();
		Line2Nodes_ = _1.Line2Nodes_.Clone();
		Line3Nodes_ = _1.Line3Nodes_.Clone();
		Line4Nodes_ = _1.Line4Nodes_.Clone();
		Line12Nodes_ = _1.Line12Nodes_.Clone();
		Line34Nodes_ = _1.Line34Nodes_.Clone();
		Line1234Nodes_ = _1.Line1234Nodes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenPracticeTree Clone()
	{
		return new ConfigDataFengShenPracticeTree(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenPracticeTree);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenPracticeTree _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (RoundId != _1.RoundId)
		{
			return false;
		}
		if (!Line1Nodes_.Equals(_1.Line1Nodes_))
		{
			return false;
		}
		if (!Line2Nodes_.Equals(_1.Line2Nodes_))
		{
			return false;
		}
		if (!Line3Nodes_.Equals(_1.Line3Nodes_))
		{
			return false;
		}
		if (!Line4Nodes_.Equals(_1.Line4Nodes_))
		{
			return false;
		}
		if (!Line12Nodes_.Equals(_1.Line12Nodes_))
		{
			return false;
		}
		if (!Line34Nodes_.Equals(_1.Line34Nodes_))
		{
			return false;
		}
		if (!Line1234Nodes_.Equals(_1.Line1234Nodes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		num ^= Line1Nodes_.GetHashCode();
		num ^= Line2Nodes_.GetHashCode();
		num ^= Line3Nodes_.GetHashCode();
		num ^= Line4Nodes_.GetHashCode();
		num ^= Line12Nodes_.GetHashCode();
		num ^= Line34Nodes_.GetHashCode();
		num ^= Line1234Nodes_.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (RoundId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoundId);
		}
		Line1Nodes_.WriteTo(_1, _repeated_Line1Nodes_codec);
		Line2Nodes_.WriteTo(_1, _repeated_Line2Nodes_codec);
		Line3Nodes_.WriteTo(_1, _repeated_Line3Nodes_codec);
		Line4Nodes_.WriteTo(_1, _repeated_Line4Nodes_codec);
		Line12Nodes_.WriteTo(_1, _repeated_Line12Nodes_codec);
		Line34Nodes_.WriteTo(_1, _repeated_Line34Nodes_codec);
		Line1234Nodes_.WriteTo(_1, _repeated_Line1234Nodes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		num += Line1Nodes_.CalculateSize(_repeated_Line1Nodes_codec);
		num += Line2Nodes_.CalculateSize(_repeated_Line2Nodes_codec);
		num += Line3Nodes_.CalculateSize(_repeated_Line3Nodes_codec);
		num += Line4Nodes_.CalculateSize(_repeated_Line4Nodes_codec);
		num += Line12Nodes_.CalculateSize(_repeated_Line12Nodes_codec);
		num += Line34Nodes_.CalculateSize(_repeated_Line34Nodes_codec);
		num += Line1234Nodes_.CalculateSize(_repeated_Line1234Nodes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenPracticeTree _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.RoundId != 0)
		{
			RoundId = _1.RoundId;
		}
		if (Line1Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
		{
			Line1Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
			Line1Nodes_.Add(_1.Line1Nodes_);
			if (Line1Nodes_.Count != 0)
			{
				CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
			}
			else
			{
				Line1Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
			}
		}
		else
		{
			Line1Nodes_.Add(_1.Line1Nodes_);
		}
		if (Line2Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
		{
			Line2Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
			Line2Nodes_.Add(_1.Line2Nodes_);
			if (Line2Nodes_.Count != 0)
			{
				CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
			}
			else
			{
				Line2Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
			}
		}
		else
		{
			Line2Nodes_.Add(_1.Line2Nodes_);
		}
		if (Line3Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
		{
			Line3Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
			Line3Nodes_.Add(_1.Line3Nodes_);
			if (Line3Nodes_.Count != 0)
			{
				CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
			}
			else
			{
				Line3Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
			}
		}
		else
		{
			Line3Nodes_.Add(_1.Line3Nodes_);
		}
		if (Line4Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
		{
			Line4Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
			Line4Nodes_.Add(_1.Line4Nodes_);
			if (Line4Nodes_.Count != 0)
			{
				CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
			}
			else
			{
				Line4Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
			}
		}
		else
		{
			Line4Nodes_.Add(_1.Line4Nodes_);
		}
		if (Line12Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
		{
			Line12Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
			Line12Nodes_.Add(_1.Line12Nodes_);
			if (Line12Nodes_.Count != 0)
			{
				CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
			}
			else
			{
				Line12Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
			}
		}
		else
		{
			Line12Nodes_.Add(_1.Line12Nodes_);
		}
		if (Line34Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
		{
			Line34Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
			Line34Nodes_.Add(_1.Line34Nodes_);
			if (Line34Nodes_.Count != 0)
			{
				CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
			}
			else
			{
				Line34Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
			}
		}
		else
		{
			Line34Nodes_.Add(_1.Line34Nodes_);
		}
		if (Line1234Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
		{
			Line1234Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
			Line1234Nodes_.Add(_1.Line1234Nodes_);
			if (Line1234Nodes_.Count != 0)
			{
				CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
			}
			else
			{
				Line1234Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
			}
		}
		else
		{
			Line1234Nodes_.Add(_1.Line1234Nodes_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				CharId = _1.ReadInt32();
				break;
			case 32u:
				RoundId = _1.ReadInt32();
				break;
			case 42u:
				if (Line1Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
				{
					Line1Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
					Line1Nodes_.AddEntriesFrom(_1, _repeated_Line1Nodes_codec);
					if (Line1Nodes_.Count != 0)
					{
						CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
					}
					else
					{
						Line1Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
					}
				}
				else
				{
					Line1Nodes_.AddEntriesFrom(_1, _repeated_Line1Nodes_codec);
				}
				break;
			case 50u:
				if (Line2Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
				{
					Line2Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
					Line2Nodes_.AddEntriesFrom(_1, _repeated_Line2Nodes_codec);
					if (Line2Nodes_.Count != 0)
					{
						CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
					}
					else
					{
						Line2Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
					}
				}
				else
				{
					Line2Nodes_.AddEntriesFrom(_1, _repeated_Line2Nodes_codec);
				}
				break;
			case 58u:
				if (Line3Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
				{
					Line3Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
					Line3Nodes_.AddEntriesFrom(_1, _repeated_Line3Nodes_codec);
					if (Line3Nodes_.Count != 0)
					{
						CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
					}
					else
					{
						Line3Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
					}
				}
				else
				{
					Line3Nodes_.AddEntriesFrom(_1, _repeated_Line3Nodes_codec);
				}
				break;
			case 66u:
				if (Line4Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
				{
					Line4Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
					Line4Nodes_.AddEntriesFrom(_1, _repeated_Line4Nodes_codec);
					if (Line4Nodes_.Count != 0)
					{
						CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
					}
					else
					{
						Line4Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
					}
				}
				else
				{
					Line4Nodes_.AddEntriesFrom(_1, _repeated_Line4Nodes_codec);
				}
				break;
			case 74u:
				if (Line12Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
				{
					Line12Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
					Line12Nodes_.AddEntriesFrom(_1, _repeated_Line12Nodes_codec);
					if (Line12Nodes_.Count != 0)
					{
						CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
					}
					else
					{
						Line12Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
					}
				}
				else
				{
					Line12Nodes_.AddEntriesFrom(_1, _repeated_Line12Nodes_codec);
				}
				break;
			case 82u:
				if (Line34Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
				{
					Line34Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
					Line34Nodes_.AddEntriesFrom(_1, _repeated_Line34Nodes_codec);
					if (Line34Nodes_.Count != 0)
					{
						CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
					}
					else
					{
						Line34Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
					}
				}
				else
				{
					Line34Nodes_.AddEntriesFrom(_1, _repeated_Line34Nodes_codec);
				}
				break;
			case 90u:
				if (Line1234Nodes_ == CommonFields.DefaultFengShenPracticeTreeNodes)
				{
					Line1234Nodes_ = CommonFields.TempFengShenPracticeTreeNodes;
					Line1234Nodes_.AddEntriesFrom(_1, _repeated_Line1234Nodes_codec);
					if (Line1234Nodes_.Count != 0)
					{
						CommonFields.TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();
					}
					else
					{
						Line1234Nodes_ = CommonFields.DefaultFengShenPracticeTreeNodes;
					}
				}
				else
				{
					Line1234Nodes_.AddEntriesFrom(_1, _repeated_Line1234Nodes_codec);
				}
				break;
			}
		}
	}
}
