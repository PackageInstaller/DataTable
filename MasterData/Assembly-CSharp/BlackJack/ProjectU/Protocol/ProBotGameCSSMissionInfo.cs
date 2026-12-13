using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameCSSMissionInfo : IMessage<ProBotGameCSSMissionInfo>, IMessage, IEquatable<ProBotGameCSSMissionInfo>, IDeepCloneable<ProBotGameCSSMissionInfo>
{
	private static readonly MessageParser<ProBotGameCSSMissionInfo> _parser = new MessageParser<ProBotGameCSSMissionInfo>(() => new ProBotGameCSSMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	public const int DisplayUserIdsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_DisplayUserIds_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> DisplayUserIds_ = new RepeatedField<string>();

	public const int IdFieldNumber = 3;

	private int Id_;

	public const int IsCompleteFieldNumber = 4;

	private bool IsComplete_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameCSSMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> UserIds => UserIds_;

	[DebuggerNonUserCode]
	public RepeatedField<string> DisplayUserIds => DisplayUserIds_;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsComplete
	{
		get
		{
			return IsComplete_;
		}
		set
		{
			IsComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSMissionInfo(ProBotGameCSSMissionInfo _1)
		: this()
	{
		UserIds_ = _1.UserIds_.Clone();
		DisplayUserIds_ = _1.DisplayUserIds_.Clone();
		Id_ = _1.Id_;
		IsComplete_ = _1.IsComplete_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSMissionInfo Clone()
	{
		return new ProBotGameCSSMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameCSSMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameCSSMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!UserIds_.Equals(_1.UserIds_))
		{
			return false;
		}
		if (!DisplayUserIds_.Equals(_1.DisplayUserIds_))
		{
			return false;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (IsComplete != _1.IsComplete)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UserIds_.GetHashCode();
		num ^= DisplayUserIds_.GetHashCode();
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsComplete)
		{
			num ^= IsComplete.GetHashCode();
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
		UserIds_.WriteTo(_1, _repeated_UserIds_codec);
		DisplayUserIds_.WriteTo(_1, _repeated_DisplayUserIds_codec);
		if (Id != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Id);
		}
		if (IsComplete)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsComplete);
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
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		num += DisplayUserIds_.CalculateSize(_repeated_DisplayUserIds_codec);
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsComplete)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameCSSMissionInfo _1)
	{
		if (_1 != null)
		{
			UserIds_.Add(_1.UserIds_);
			DisplayUserIds_.Add(_1.DisplayUserIds_);
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.IsComplete)
			{
				IsComplete = _1.IsComplete;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 10u:
				UserIds_.AddEntriesFrom(_1, _repeated_UserIds_codec);
				break;
			case 18u:
				DisplayUserIds_.AddEntriesFrom(_1, _repeated_DisplayUserIds_codec);
				break;
			case 24u:
				Id = _1.ReadInt32();
				break;
			case 32u:
				IsComplete = _1.ReadBool();
				break;
			}
		}
	}
}
