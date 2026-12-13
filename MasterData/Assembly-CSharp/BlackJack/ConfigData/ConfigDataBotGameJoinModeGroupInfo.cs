using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameJoinModeGroupInfo : IMessage<ConfigDataBotGameJoinModeGroupInfo>, IMessage, IEquatable<ConfigDataBotGameJoinModeGroupInfo>, IDeepCloneable<ConfigDataBotGameJoinModeGroupInfo>
{
	private static readonly MessageParser<ConfigDataBotGameJoinModeGroupInfo> _parser = new MessageParser<ConfigDataBotGameJoinModeGroupInfo>(() => new ConfigDataBotGameJoinModeGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int JoinModeIdFieldNumber = 3;

	private int JoinModeId_;

	public const int KeyListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_KeyList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> KeyList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameJoinModeGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameJoinModeGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int JoinModeId
	{
		get
		{
			return JoinModeId_;
		}
		set
		{
			JoinModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KeyList => KeyList_;

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeGroupInfo(ConfigDataBotGameJoinModeGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		JoinModeId_ = _1.JoinModeId_;
		KeyList_ = _1.KeyList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeGroupInfo Clone()
	{
		return new ConfigDataBotGameJoinModeGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBotGameJoinModeGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameJoinModeGroupInfo _1)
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
		if (JoinModeId != _1.JoinModeId)
		{
			return false;
		}
		if (!KeyList_.Equals(_1.KeyList_))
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
		if (JoinModeId != 0)
		{
			num ^= JoinModeId.GetHashCode();
		}
		num ^= KeyList_.GetHashCode();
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
		if (JoinModeId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(JoinModeId);
		}
		KeyList_.WriteTo(_1, _repeated_KeyList_codec);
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
		if (JoinModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinModeId);
		}
		num += KeyList_.CalculateSize(_repeated_KeyList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBotGameJoinModeGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.JoinModeId != 0)
		{
			JoinModeId = _1.JoinModeId;
		}
		if (KeyList_ == CommonFields.DefaultInts)
		{
			KeyList_ = CommonFields.TempInts;
			KeyList_.Add(_1.KeyList_);
			if (KeyList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				KeyList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			KeyList_.Add(_1.KeyList_);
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
				JoinModeId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (KeyList_ == CommonFields.DefaultInts)
				{
					KeyList_ = CommonFields.TempInts;
					KeyList_.AddEntriesFrom(_1, _repeated_KeyList_codec);
					if (KeyList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						KeyList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					KeyList_.AddEntriesFrom(_1, _repeated_KeyList_codec);
				}
				break;
			}
		}
	}
}
