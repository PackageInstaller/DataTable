using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeRandomEffectInfo : IMessage<ConfigDataAbysslChallengeRandomEffectInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeRandomEffectInfo>, IDeepCloneable<ConfigDataAbysslChallengeRandomEffectInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeRandomEffectInfo> _parser = new MessageParser<ConfigDataAbysslChallengeRandomEffectInfo>(() => new ConfigDataAbysslChallengeRandomEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int AssistIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AssistIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AssistIds_ = CommonFields.DefaultInts;

	public const int SignFieldNumber = 5;

	private ActorSign Sign_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeRandomEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeRandomEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AssistIds => AssistIds_;

	[DebuggerNonUserCode]
	public ActorSign Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeRandomEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeRandomEffectInfo(ConfigDataAbysslChallengeRandomEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		AssistIds_ = p1.AssistIds_.Clone();
		Sign_ = p1.Sign_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeRandomEffectInfo Clone()
	{
		return new ConfigDataAbysslChallengeRandomEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbysslChallengeRandomEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeRandomEffectInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!AssistIds_.Equals(p1.AssistIds_))
		{
			return false;
		}
		if (Sign != p1.Sign)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= AssistIds_.GetHashCode();
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num ^= Sign.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		AssistIds_.WriteTo(p1, _repeated_AssistIds_codec);
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Sign);
		}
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += AssistIds_.CalculateSize(_repeated_AssistIds_codec);
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Sign);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeRandomEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (AssistIds_ == CommonFields.DefaultInts)
		{
			AssistIds_ = CommonFields.TempInts;
			AssistIds_.Add(p1.AssistIds_);
			if (AssistIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AssistIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AssistIds_.Add(p1.AssistIds_);
		}
		if (p1.Sign != ActorSign.ActorSign_Unknow)
		{
			Sign = p1.Sign;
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
				GroupId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (AssistIds_ == CommonFields.DefaultInts)
				{
					AssistIds_ = CommonFields.TempInts;
					AssistIds_.AddEntriesFrom(p1, _repeated_AssistIds_codec);
					if (AssistIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AssistIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AssistIds_.AddEntriesFrom(p1, _repeated_AssistIds_codec);
				}
				break;
			case 40u:
				Sign_ = (ActorSign)p1.ReadEnum();
				break;
			}
		}
	}
}
