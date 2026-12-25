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
	public ProBotGameCSSMissionInfo(ProBotGameCSSMissionInfo p1)
		: this()
	{
		UserIds_ = p1.UserIds_.Clone();
		DisplayUserIds_ = p1.DisplayUserIds_.Clone();
		Id_ = p1.Id_;
		IsComplete_ = p1.IsComplete_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSMissionInfo Clone()
	{
		return new ProBotGameCSSMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameCSSMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameCSSMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!UserIds_.Equals(p1.UserIds_))
		{
			return false;
		}
		if (!DisplayUserIds_.Equals(p1.DisplayUserIds_))
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsComplete != p1.IsComplete)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		UserIds_.WriteTo(p1, _repeated_UserIds_codec);
		DisplayUserIds_.WriteTo(p1, _repeated_DisplayUserIds_codec);
		if (Id != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Id);
		}
		if (IsComplete)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsComplete);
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
	public void MergeFrom(ProBotGameCSSMissionInfo p1)
	{
		if (p1 != null)
		{
			UserIds_.Add(p1.UserIds_);
			DisplayUserIds_.Add(p1.DisplayUserIds_);
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsComplete)
			{
				IsComplete = p1.IsComplete;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 10u:
				UserIds_.AddEntriesFrom(p1, _repeated_UserIds_codec);
				break;
			case 18u:
				DisplayUserIds_.AddEntriesFrom(p1, _repeated_DisplayUserIds_codec);
				break;
			case 24u:
				Id = p1.ReadInt32();
				break;
			case 32u:
				IsComplete = p1.ReadBool();
				break;
			}
		}
	}
}
