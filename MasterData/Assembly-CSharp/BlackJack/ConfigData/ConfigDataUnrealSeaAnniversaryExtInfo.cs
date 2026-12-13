using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaAnniversaryExtInfo : IMessage<ConfigDataUnrealSeaAnniversaryExtInfo>, IMessage, IEquatable<ConfigDataUnrealSeaAnniversaryExtInfo>, IDeepCloneable<ConfigDataUnrealSeaAnniversaryExtInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaAnniversaryExtInfo> _parser = new MessageParser<ConfigDataUnrealSeaAnniversaryExtInfo>(() => new ConfigDataUnrealSeaAnniversaryExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VoiceIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_VoiceIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> VoiceIds_ = CommonFields.DefaultInts;

	public const int NewsIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_NewsIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> NewsIds_ = CommonFields.DefaultInts;

	public const int ActionIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ActionIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ActionIds_ = CommonFields.DefaultInts;

	public const int UnlockActionNewsIdFieldNumber = 6;

	private int UnlockActionNewsId_;

	public const int UnlockActionDialogIdFieldNumber = 7;

	private int UnlockActionDialogId_;

	public ConfigDataUnrealSeaSetting Belong { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaAnniversaryExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaAnniversaryExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> VoiceIds => VoiceIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NewsIds => NewsIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActionIds => ActionIds_;

	[DebuggerNonUserCode]
	public int UnlockActionNewsId
	{
		get
		{
			return UnlockActionNewsId_;
		}
		set
		{
			UnlockActionNewsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockActionDialogId
	{
		get
		{
			return UnlockActionDialogId_;
		}
		set
		{
			UnlockActionDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryExtInfo(ConfigDataUnrealSeaAnniversaryExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VoiceIds_ = _1.VoiceIds_.Clone();
		NewsIds_ = _1.NewsIds_.Clone();
		ActionIds_ = _1.ActionIds_.Clone();
		UnlockActionNewsId_ = _1.UnlockActionNewsId_;
		UnlockActionDialogId_ = _1.UnlockActionDialogId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryExtInfo Clone()
	{
		return new ConfigDataUnrealSeaAnniversaryExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaAnniversaryExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaAnniversaryExtInfo _1)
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
		if (!VoiceIds_.Equals(_1.VoiceIds_))
		{
			return false;
		}
		if (!NewsIds_.Equals(_1.NewsIds_))
		{
			return false;
		}
		if (!ActionIds_.Equals(_1.ActionIds_))
		{
			return false;
		}
		if (UnlockActionNewsId != _1.UnlockActionNewsId)
		{
			return false;
		}
		if (UnlockActionDialogId != _1.UnlockActionDialogId)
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
		num ^= VoiceIds_.GetHashCode();
		num ^= NewsIds_.GetHashCode();
		num ^= ActionIds_.GetHashCode();
		if (UnlockActionNewsId != 0)
		{
			num ^= UnlockActionNewsId.GetHashCode();
		}
		if (UnlockActionDialogId != 0)
		{
			num ^= UnlockActionDialogId.GetHashCode();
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
		VoiceIds_.WriteTo(_1, _repeated_VoiceIds_codec);
		NewsIds_.WriteTo(_1, _repeated_NewsIds_codec);
		ActionIds_.WriteTo(_1, _repeated_ActionIds_codec);
		if (UnlockActionNewsId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(UnlockActionNewsId);
		}
		if (UnlockActionDialogId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(UnlockActionDialogId);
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
		num += VoiceIds_.CalculateSize(_repeated_VoiceIds_codec);
		num += NewsIds_.CalculateSize(_repeated_NewsIds_codec);
		num += ActionIds_.CalculateSize(_repeated_ActionIds_codec);
		if (UnlockActionNewsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockActionNewsId);
		}
		if (UnlockActionDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockActionDialogId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaAnniversaryExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (VoiceIds_ == CommonFields.DefaultInts)
		{
			VoiceIds_ = CommonFields.TempInts;
			VoiceIds_.Add(_1.VoiceIds_);
			if (VoiceIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				VoiceIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			VoiceIds_.Add(_1.VoiceIds_);
		}
		if (NewsIds_ == CommonFields.DefaultInts)
		{
			NewsIds_ = CommonFields.TempInts;
			NewsIds_.Add(_1.NewsIds_);
			if (NewsIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NewsIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NewsIds_.Add(_1.NewsIds_);
		}
		if (ActionIds_ == CommonFields.DefaultInts)
		{
			ActionIds_ = CommonFields.TempInts;
			ActionIds_.Add(_1.ActionIds_);
			if (ActionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActionIds_.Add(_1.ActionIds_);
		}
		if (_1.UnlockActionNewsId != 0)
		{
			UnlockActionNewsId = _1.UnlockActionNewsId;
		}
		if (_1.UnlockActionDialogId != 0)
		{
			UnlockActionDialogId = _1.UnlockActionDialogId;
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
				if (VoiceIds_ == CommonFields.DefaultInts)
				{
					VoiceIds_ = CommonFields.TempInts;
					VoiceIds_.AddEntriesFrom(_1, _repeated_VoiceIds_codec);
					if (VoiceIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						VoiceIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					VoiceIds_.AddEntriesFrom(_1, _repeated_VoiceIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (NewsIds_ == CommonFields.DefaultInts)
				{
					NewsIds_ = CommonFields.TempInts;
					NewsIds_.AddEntriesFrom(_1, _repeated_NewsIds_codec);
					if (NewsIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NewsIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NewsIds_.AddEntriesFrom(_1, _repeated_NewsIds_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ActionIds_ == CommonFields.DefaultInts)
				{
					ActionIds_ = CommonFields.TempInts;
					ActionIds_.AddEntriesFrom(_1, _repeated_ActionIds_codec);
					if (ActionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActionIds_.AddEntriesFrom(_1, _repeated_ActionIds_codec);
				}
				break;
			case 48u:
				UnlockActionNewsId = _1.ReadInt32();
				break;
			case 56u:
				UnlockActionDialogId = _1.ReadInt32();
				break;
			}
		}
	}
}
