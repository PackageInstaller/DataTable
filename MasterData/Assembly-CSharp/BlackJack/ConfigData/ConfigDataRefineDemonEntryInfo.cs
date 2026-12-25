using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonEntryInfo : IMessage<ConfigDataRefineDemonEntryInfo>, IMessage, IEquatable<ConfigDataRefineDemonEntryInfo>, IDeepCloneable<ConfigDataRefineDemonEntryInfo>
{
	public Dictionary<int, ConfigDataRefineDemonOrderRecipeFireInfo> m_recipeCount2FireInfo = new Dictionary<int, ConfigDataRefineDemonOrderRecipeFireInfo>();

	private static readonly MessageParser<ConfigDataRefineDemonEntryInfo> _parser = new MessageParser<ConfigDataRefineDemonEntryInfo>(() => new ConfigDataRefineDemonEntryInfo());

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

	public const int InfoMissionsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_InfoMissions_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> InfoMissions_ = CommonFields.DefaultInts;

	public const int ChallengeMissionsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ChallengeMissions_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> ChallengeMissions_ = CommonFields.DefaultInts;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InfoMissions => InfoMissions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ChallengeMissions => ChallengeMissions_;

	public ConfigDataRefineDemonOrderRecipeFireInfo GetRecipeFireInfo(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataRefineDemonEntryInfo();
		ConfigDataRefineDemonOrderRecipeFireInfo value = null;
		if (m_recipeCount2FireInfo.TryGetValue(p1, out value))
		{
			return value;
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonEntryInfo(ConfigDataRefineDemonEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MaterialList_ = p1.MaterialList_.Clone();
		DispatchInfos_ = p1.DispatchInfos_.Clone();
		CondOrderList_ = p1.CondOrderList_.Clone();
		RecipeFireInfos_ = p1.RecipeFireInfos_.Clone();
		GameTotalSeconds_ = p1.GameTotalSeconds_;
		InfoMissions_ = p1.InfoMissions_.Clone();
		ChallengeMissions_ = p1.ChallengeMissions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonEntryInfo Clone()
	{
		return new ConfigDataRefineDemonEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRefineDemonEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!MaterialList_.Equals(p1.MaterialList_))
		{
			return false;
		}
		if (!DispatchInfos_.Equals(p1.DispatchInfos_))
		{
			return false;
		}
		if (!CondOrderList_.Equals(p1.CondOrderList_))
		{
			return false;
		}
		if (!RecipeFireInfos_.Equals(p1.RecipeFireInfos_))
		{
			return false;
		}
		if (GameTotalSeconds != p1.GameTotalSeconds)
		{
			return false;
		}
		if (!InfoMissions_.Equals(p1.InfoMissions_))
		{
			return false;
		}
		if (!ChallengeMissions_.Equals(p1.ChallengeMissions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		num ^= InfoMissions_.GetHashCode();
		num ^= ChallengeMissions_.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		MaterialList_.WriteTo(p1, _repeated_MaterialList_codec);
		DispatchInfos_.WriteTo(p1, _repeated_DispatchInfos_codec);
		CondOrderList_.WriteTo(p1, _repeated_CondOrderList_codec);
		RecipeFireInfos_.WriteTo(p1, _repeated_RecipeFireInfos_codec);
		if (GameTotalSeconds != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(GameTotalSeconds);
		}
		InfoMissions_.WriteTo(p1, _repeated_InfoMissions_codec);
		ChallengeMissions_.WriteTo(p1, _repeated_ChallengeMissions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += InfoMissions_.CalculateSize(_repeated_InfoMissions_codec);
		num += ChallengeMissions_.CalculateSize(_repeated_ChallengeMissions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (MaterialList_ == CommonFields.DefaultInts)
		{
			MaterialList_ = CommonFields.TempInts;
			MaterialList_.Add(p1.MaterialList_);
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
			MaterialList_.Add(p1.MaterialList_);
		}
		if (DispatchInfos_ == CommonFields.DefaultInts)
		{
			DispatchInfos_ = CommonFields.TempInts;
			DispatchInfos_.Add(p1.DispatchInfos_);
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
			DispatchInfos_.Add(p1.DispatchInfos_);
		}
		if (CondOrderList_ == CommonFields.DefaultInts)
		{
			CondOrderList_ = CommonFields.TempInts;
			CondOrderList_.Add(p1.CondOrderList_);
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
			CondOrderList_.Add(p1.CondOrderList_);
		}
		if (RecipeFireInfos_ == CommonFields.DefaultInts)
		{
			RecipeFireInfos_ = CommonFields.TempInts;
			RecipeFireInfos_.Add(p1.RecipeFireInfos_);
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
			RecipeFireInfos_.Add(p1.RecipeFireInfos_);
		}
		if (p1.GameTotalSeconds != 0)
		{
			GameTotalSeconds = p1.GameTotalSeconds;
		}
		if (InfoMissions_ == CommonFields.DefaultInts)
		{
			InfoMissions_ = CommonFields.TempInts;
			InfoMissions_.Add(p1.InfoMissions_);
			if (InfoMissions_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InfoMissions_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InfoMissions_.Add(p1.InfoMissions_);
		}
		if (ChallengeMissions_ == CommonFields.DefaultInts)
		{
			ChallengeMissions_ = CommonFields.TempInts;
			ChallengeMissions_.Add(p1.ChallengeMissions_);
			if (ChallengeMissions_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChallengeMissions_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChallengeMissions_.Add(p1.ChallengeMissions_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (MaterialList_ == CommonFields.DefaultInts)
				{
					MaterialList_ = CommonFields.TempInts;
					MaterialList_.AddEntriesFrom(p1, _repeated_MaterialList_codec);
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
					MaterialList_.AddEntriesFrom(p1, _repeated_MaterialList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DispatchInfos_ == CommonFields.DefaultInts)
				{
					DispatchInfos_ = CommonFields.TempInts;
					DispatchInfos_.AddEntriesFrom(p1, _repeated_DispatchInfos_codec);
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
					DispatchInfos_.AddEntriesFrom(p1, _repeated_DispatchInfos_codec);
				}
				break;
			case 40u:
			case 42u:
				if (CondOrderList_ == CommonFields.DefaultInts)
				{
					CondOrderList_ = CommonFields.TempInts;
					CondOrderList_.AddEntriesFrom(p1, _repeated_CondOrderList_codec);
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
					CondOrderList_.AddEntriesFrom(p1, _repeated_CondOrderList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RecipeFireInfos_ == CommonFields.DefaultInts)
				{
					RecipeFireInfos_ = CommonFields.TempInts;
					RecipeFireInfos_.AddEntriesFrom(p1, _repeated_RecipeFireInfos_codec);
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
					RecipeFireInfos_.AddEntriesFrom(p1, _repeated_RecipeFireInfos_codec);
				}
				break;
			case 56u:
				GameTotalSeconds = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (InfoMissions_ == CommonFields.DefaultInts)
				{
					InfoMissions_ = CommonFields.TempInts;
					InfoMissions_.AddEntriesFrom(p1, _repeated_InfoMissions_codec);
					if (InfoMissions_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InfoMissions_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InfoMissions_.AddEntriesFrom(p1, _repeated_InfoMissions_codec);
				}
				break;
			case 72u:
			case 74u:
				if (ChallengeMissions_ == CommonFields.DefaultInts)
				{
					ChallengeMissions_ = CommonFields.TempInts;
					ChallengeMissions_.AddEntriesFrom(p1, _repeated_ChallengeMissions_codec);
					if (ChallengeMissions_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChallengeMissions_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChallengeMissions_.AddEntriesFrom(p1, _repeated_ChallengeMissions_codec);
				}
				break;
			}
		}
	}
}
