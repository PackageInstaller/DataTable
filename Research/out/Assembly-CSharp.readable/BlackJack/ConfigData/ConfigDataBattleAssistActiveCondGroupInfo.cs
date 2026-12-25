using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleAssistActiveCondGroupInfo : IMessage<ConfigDataBattleAssistActiveCondGroupInfo>, IMessage, IEquatable<ConfigDataBattleAssistActiveCondGroupInfo>, IDeepCloneable<ConfigDataBattleAssistActiveCondGroupInfo>
{
	private static readonly MessageParser<ConfigDataBattleAssistActiveCondGroupInfo> _parser = new MessageParser<ConfigDataBattleAssistActiveCondGroupInfo>(() => new ConfigDataBattleAssistActiveCondGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActiveCondListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ActiveCondList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ActiveCondList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleAssistActiveCondGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleAssistActiveCondGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ActiveCondList => ActiveCondList_;

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondGroupInfo(ConfigDataBattleAssistActiveCondGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActiveCondList_ = p1.ActiveCondList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondGroupInfo Clone()
	{
		return new ConfigDataBattleAssistActiveCondGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleAssistActiveCondGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAssistActiveCondGroupInfo p1)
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
		if (!ActiveCondList_.Equals(p1.ActiveCondList_))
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
		num ^= ActiveCondList_.GetHashCode();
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
		ActiveCondList_.WriteTo(p1, _repeated_ActiveCondList_codec);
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
		num += ActiveCondList_.CalculateSize(_repeated_ActiveCondList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleAssistActiveCondGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ActiveCondList_ == CommonFields.DefaultInts)
		{
			ActiveCondList_ = CommonFields.TempInts;
			ActiveCondList_.Add(p1.ActiveCondList_);
			if (ActiveCondList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActiveCondList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActiveCondList_.Add(p1.ActiveCondList_);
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
				if (ActiveCondList_ == CommonFields.DefaultInts)
				{
					ActiveCondList_ = CommonFields.TempInts;
					ActiveCondList_.AddEntriesFrom(p1, _repeated_ActiveCondList_codec);
					if (ActiveCondList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActiveCondList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActiveCondList_.AddEntriesFrom(p1, _repeated_ActiveCondList_codec);
				}
				break;
			}
		}
	}
}
