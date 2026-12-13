using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuUnrealSeaClientInfo : IMessage<ConfigDataTaiWuUnrealSeaClientInfo>, IMessage, IEquatable<ConfigDataTaiWuUnrealSeaClientInfo>, IDeepCloneable<ConfigDataTaiWuUnrealSeaClientInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuUnrealSeaClientInfo> _parser = new MessageParser<ConfigDataTaiWuUnrealSeaClientInfo>(() => new ConfigDataTaiWuUnrealSeaClientInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MapIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MapIds_ = CommonFields.DefaultInts;

	public const int MapNodePathsFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_MapNodePaths_codec = FieldCodec.ForString(34u);

	private RepeatedField<string> MapNodePaths_ = CommonFields.DefaultStrings;

	public const int NodeIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_NodeIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> NodeIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuUnrealSeaClientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuUnrealSeaClientInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MapIds => MapIds_;

	[DebuggerNonUserCode]
	public RepeatedField<string> MapNodePaths => MapNodePaths_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NodeIds => NodeIds_;

	[DebuggerNonUserCode]
	public ConfigDataTaiWuUnrealSeaClientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuUnrealSeaClientInfo(ConfigDataTaiWuUnrealSeaClientInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapIds_ = _1.MapIds_.Clone();
		MapNodePaths_ = _1.MapNodePaths_.Clone();
		NodeIds_ = _1.NodeIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuUnrealSeaClientInfo Clone()
	{
		return new ConfigDataTaiWuUnrealSeaClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuUnrealSeaClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuUnrealSeaClientInfo _1)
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
		if (!MapIds_.Equals(_1.MapIds_))
		{
			return false;
		}
		if (!MapNodePaths_.Equals(_1.MapNodePaths_))
		{
			return false;
		}
		if (!NodeIds_.Equals(_1.NodeIds_))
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
		num ^= MapIds_.GetHashCode();
		num ^= MapNodePaths_.GetHashCode();
		num ^= NodeIds_.GetHashCode();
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
		MapIds_.WriteTo(_1, _repeated_MapIds_codec);
		MapNodePaths_.WriteTo(_1, _repeated_MapNodePaths_codec);
		NodeIds_.WriteTo(_1, _repeated_NodeIds_codec);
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
		num += MapIds_.CalculateSize(_repeated_MapIds_codec);
		num += MapNodePaths_.CalculateSize(_repeated_MapNodePaths_codec);
		num += NodeIds_.CalculateSize(_repeated_NodeIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuUnrealSeaClientInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MapIds_ == CommonFields.DefaultInts)
		{
			MapIds_ = CommonFields.TempInts;
			MapIds_.Add(_1.MapIds_);
			if (MapIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MapIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MapIds_.Add(_1.MapIds_);
		}
		if (MapNodePaths_ == CommonFields.DefaultStrings)
		{
			MapNodePaths_ = CommonFields.TempStrings;
			MapNodePaths_.Add(_1.MapNodePaths_);
			if (MapNodePaths_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				MapNodePaths_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			MapNodePaths_.Add(_1.MapNodePaths_);
		}
		if (NodeIds_ == CommonFields.DefaultInts)
		{
			NodeIds_ = CommonFields.TempInts;
			NodeIds_.Add(_1.NodeIds_);
			if (NodeIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NodeIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NodeIds_.Add(_1.NodeIds_);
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
			case 26u:
				if (MapIds_ == CommonFields.DefaultInts)
				{
					MapIds_ = CommonFields.TempInts;
					MapIds_.AddEntriesFrom(_1, _repeated_MapIds_codec);
					if (MapIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MapIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MapIds_.AddEntriesFrom(_1, _repeated_MapIds_codec);
				}
				break;
			case 34u:
				if (MapNodePaths_ == CommonFields.DefaultStrings)
				{
					MapNodePaths_ = CommonFields.TempStrings;
					MapNodePaths_.AddEntriesFrom(_1, _repeated_MapNodePaths_codec);
					if (MapNodePaths_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						MapNodePaths_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					MapNodePaths_.AddEntriesFrom(_1, _repeated_MapNodePaths_codec);
				}
				break;
			case 40u:
			case 42u:
				if (NodeIds_ == CommonFields.DefaultInts)
				{
					NodeIds_ = CommonFields.TempInts;
					NodeIds_.AddEntriesFrom(_1, _repeated_NodeIds_codec);
					if (NodeIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NodeIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NodeIds_.AddEntriesFrom(_1, _repeated_NodeIds_codec);
				}
				break;
			}
		}
	}
}
