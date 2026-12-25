using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateChangeItemRarityPoolInfo : IMessage<ConfigDataTearlessGateChangeItemRarityPoolInfo>, IMessage, IEquatable<ConfigDataTearlessGateChangeItemRarityPoolInfo>, IDeepCloneable<ConfigDataTearlessGateChangeItemRarityPoolInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateChangeItemRarityPoolInfo> _parser = new MessageParser<ConfigDataTearlessGateChangeItemRarityPoolInfo>(() => new ConfigDataTearlessGateChangeItemRarityPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FromItemIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_FromItemIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> FromItemIdList_ = CommonFields.DefaultInts;

	public const int ToItemIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ToItemIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ToItemIdList_ = CommonFields.DefaultInts;

	public HashSet<int> FromItemIdSet { get; set; }

	public HashSet<int> ToItemIdSet { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateChangeItemRarityPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateChangeItemRarityPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> FromItemIdList => FromItemIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ToItemIdList => ToItemIdList_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChangeItemRarityPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChangeItemRarityPoolInfo(ConfigDataTearlessGateChangeItemRarityPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FromItemIdList_ = p1.FromItemIdList_.Clone();
		ToItemIdList_ = p1.ToItemIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateChangeItemRarityPoolInfo Clone()
	{
		return new ConfigDataTearlessGateChangeItemRarityPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateChangeItemRarityPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateChangeItemRarityPoolInfo p1)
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
		if (!FromItemIdList_.Equals(p1.FromItemIdList_))
		{
			return false;
		}
		if (!ToItemIdList_.Equals(p1.ToItemIdList_))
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
		num ^= FromItemIdList_.GetHashCode();
		num ^= ToItemIdList_.GetHashCode();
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
		FromItemIdList_.WriteTo(p1, _repeated_FromItemIdList_codec);
		ToItemIdList_.WriteTo(p1, _repeated_ToItemIdList_codec);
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
		num += FromItemIdList_.CalculateSize(_repeated_FromItemIdList_codec);
		num += ToItemIdList_.CalculateSize(_repeated_ToItemIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateChangeItemRarityPoolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (FromItemIdList_ == CommonFields.DefaultInts)
		{
			FromItemIdList_ = CommonFields.TempInts;
			FromItemIdList_.Add(p1.FromItemIdList_);
			if (FromItemIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FromItemIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FromItemIdList_.Add(p1.FromItemIdList_);
		}
		if (ToItemIdList_ == CommonFields.DefaultInts)
		{
			ToItemIdList_ = CommonFields.TempInts;
			ToItemIdList_.Add(p1.ToItemIdList_);
			if (ToItemIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ToItemIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ToItemIdList_.Add(p1.ToItemIdList_);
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
				if (FromItemIdList_ == CommonFields.DefaultInts)
				{
					FromItemIdList_ = CommonFields.TempInts;
					FromItemIdList_.AddEntriesFrom(p1, _repeated_FromItemIdList_codec);
					if (FromItemIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FromItemIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FromItemIdList_.AddEntriesFrom(p1, _repeated_FromItemIdList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ToItemIdList_ == CommonFields.DefaultInts)
				{
					ToItemIdList_ = CommonFields.TempInts;
					ToItemIdList_.AddEntriesFrom(p1, _repeated_ToItemIdList_codec);
					if (ToItemIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ToItemIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ToItemIdList_.AddEntriesFrom(p1, _repeated_ToItemIdList_codec);
				}
				break;
			}
		}
	}
}
