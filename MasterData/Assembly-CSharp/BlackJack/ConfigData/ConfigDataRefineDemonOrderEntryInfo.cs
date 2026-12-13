using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonOrderEntryInfo : IMessage<ConfigDataRefineDemonOrderEntryInfo>, IMessage, IEquatable<ConfigDataRefineDemonOrderEntryInfo>, IDeepCloneable<ConfigDataRefineDemonOrderEntryInfo>
{
	private static readonly MessageParser<ConfigDataRefineDemonOrderEntryInfo> _parser = new MessageParser<ConfigDataRefineDemonOrderEntryInfo>(() => new ConfigDataRefineDemonOrderEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaterialListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MaterialList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MaterialList_ = CommonFields.DefaultInts;

	public const int DispatchInfosFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DispatchInfos_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DispatchInfos_ = CommonFields.DefaultInts;

	public const int CondOrderListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CondOrderList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> CondOrderList_ = CommonFields.DefaultInts;

	public const int RecipeFireInfosFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RecipeFireInfos_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RecipeFireInfos_ = CommonFields.DefaultInts;

	public const int GameTotalSecondsFieldNumber = 7;

	private int GameTotalSeconds_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonOrderEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonOrderEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MaterialList => MaterialList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DispatchInfos => DispatchInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CondOrderList => CondOrderList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RecipeFireInfos => RecipeFireInfos_;

	[DebuggerNonUserCode]
	public int GameTotalSeconds
	{
		get
		{
			return GameTotalSeconds_;
		}
		set
		{
			GameTotalSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderEntryInfo(ConfigDataRefineDemonOrderEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MaterialList_ = _1.MaterialList_.Clone();
		DispatchInfos_ = _1.DispatchInfos_.Clone();
		CondOrderList_ = _1.CondOrderList_.Clone();
		RecipeFireInfos_ = _1.RecipeFireInfos_.Clone();
		GameTotalSeconds_ = _1.GameTotalSeconds_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderEntryInfo Clone()
	{
		return new ConfigDataRefineDemonOrderEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRefineDemonOrderEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonOrderEntryInfo _1)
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
		if (!MaterialList_.Equals(_1.MaterialList_))
		{
			return false;
		}
		if (!DispatchInfos_.Equals(_1.DispatchInfos_))
		{
			return false;
		}
		if (!CondOrderList_.Equals(_1.CondOrderList_))
		{
			return false;
		}
		if (!RecipeFireInfos_.Equals(_1.RecipeFireInfos_))
		{
			return false;
		}
		if (GameTotalSeconds != _1.GameTotalSeconds)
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
		num ^= MaterialList_.GetHashCode();
		num ^= DispatchInfos_.GetHashCode();
		num ^= CondOrderList_.GetHashCode();
		num ^= RecipeFireInfos_.GetHashCode();
		if (GameTotalSeconds != 0)
		{
			num ^= GameTotalSeconds.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		MaterialList_.WriteTo(_1, _repeated_MaterialList_codec);
		DispatchInfos_.WriteTo(_1, _repeated_DispatchInfos_codec);
		CondOrderList_.WriteTo(_1, _repeated_CondOrderList_codec);
		RecipeFireInfos_.WriteTo(_1, _repeated_RecipeFireInfos_codec);
		if (GameTotalSeconds != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(GameTotalSeconds);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += MaterialList_.CalculateSize(_repeated_MaterialList_codec);
		num += DispatchInfos_.CalculateSize(_repeated_DispatchInfos_codec);
		num += CondOrderList_.CalculateSize(_repeated_CondOrderList_codec);
		num += RecipeFireInfos_.CalculateSize(_repeated_RecipeFireInfos_codec);
		if (GameTotalSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameTotalSeconds);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonOrderEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MaterialList_ == CommonFields.DefaultInts)
		{
			MaterialList_ = CommonFields.TempInts;
			MaterialList_.Add(_1.MaterialList_);
			if (MaterialList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MaterialList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MaterialList_.Add(_1.MaterialList_);
		}
		if (DispatchInfos_ == CommonFields.DefaultInts)
		{
			DispatchInfos_ = CommonFields.TempInts;
			DispatchInfos_.Add(_1.DispatchInfos_);
			if (DispatchInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DispatchInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DispatchInfos_.Add(_1.DispatchInfos_);
		}
		if (CondOrderList_ == CommonFields.DefaultInts)
		{
			CondOrderList_ = CommonFields.TempInts;
			CondOrderList_.Add(_1.CondOrderList_);
			if (CondOrderList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CondOrderList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CondOrderList_.Add(_1.CondOrderList_);
		}
		if (RecipeFireInfos_ == CommonFields.DefaultInts)
		{
			RecipeFireInfos_ = CommonFields.TempInts;
			RecipeFireInfos_.Add(_1.RecipeFireInfos_);
			if (RecipeFireInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecipeFireInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecipeFireInfos_.Add(_1.RecipeFireInfos_);
		}
		if (_1.GameTotalSeconds != 0)
		{
			GameTotalSeconds = _1.GameTotalSeconds;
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
				if (MaterialList_ == CommonFields.DefaultInts)
				{
					MaterialList_ = CommonFields.TempInts;
					MaterialList_.AddEntriesFrom(_1, _repeated_MaterialList_codec);
					if (MaterialList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MaterialList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MaterialList_.AddEntriesFrom(_1, _repeated_MaterialList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DispatchInfos_ == CommonFields.DefaultInts)
				{
					DispatchInfos_ = CommonFields.TempInts;
					DispatchInfos_.AddEntriesFrom(_1, _repeated_DispatchInfos_codec);
					if (DispatchInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DispatchInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DispatchInfos_.AddEntriesFrom(_1, _repeated_DispatchInfos_codec);
				}
				break;
			case 40u:
			case 42u:
				if (CondOrderList_ == CommonFields.DefaultInts)
				{
					CondOrderList_ = CommonFields.TempInts;
					CondOrderList_.AddEntriesFrom(_1, _repeated_CondOrderList_codec);
					if (CondOrderList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CondOrderList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CondOrderList_.AddEntriesFrom(_1, _repeated_CondOrderList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RecipeFireInfos_ == CommonFields.DefaultInts)
				{
					RecipeFireInfos_ = CommonFields.TempInts;
					RecipeFireInfos_.AddEntriesFrom(_1, _repeated_RecipeFireInfos_codec);
					if (RecipeFireInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecipeFireInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecipeFireInfos_.AddEntriesFrom(_1, _repeated_RecipeFireInfos_codec);
				}
				break;
			case 56u:
				GameTotalSeconds = _1.ReadInt32();
				break;
			}
		}
	}
}
