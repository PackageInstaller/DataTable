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
	public ConfigDataBattleAssistActiveCondGroupInfo(ConfigDataBattleAssistActiveCondGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActiveCondList_ = _1.ActiveCondList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleAssistActiveCondGroupInfo Clone()
	{
		return new ConfigDataBattleAssistActiveCondGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleAssistActiveCondGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleAssistActiveCondGroupInfo _1)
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
		if (!ActiveCondList_.Equals(_1.ActiveCondList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ActiveCondList_.WriteTo(_1, _repeated_ActiveCondList_codec);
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
		num += ActiveCondList_.CalculateSize(_repeated_ActiveCondList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleAssistActiveCondGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ActiveCondList_ == CommonFields.DefaultInts)
		{
			ActiveCondList_ = CommonFields.TempInts;
			ActiveCondList_.Add(_1.ActiveCondList_);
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
			ActiveCondList_.Add(_1.ActiveCondList_);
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
				if (ActiveCondList_ == CommonFields.DefaultInts)
				{
					ActiveCondList_ = CommonFields.TempInts;
					ActiveCondList_.AddEntriesFrom(_1, _repeated_ActiveCondList_codec);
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
					ActiveCondList_.AddEntriesFrom(_1, _repeated_ActiveCondList_codec);
				}
				break;
			}
		}
	}
}
