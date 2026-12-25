using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameCSSBattleMissionInfo : IMessage<ProBotGameCSSBattleMissionInfo>, IMessage, IEquatable<ProBotGameCSSBattleMissionInfo>, IDeepCloneable<ProBotGameCSSBattleMissionInfo>
{
	private static readonly MessageParser<ProBotGameCSSBattleMissionInfo> _parser = new MessageParser<ProBotGameCSSBattleMissionInfo>(() => new ProBotGameCSSBattleMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int IsCompleteFieldNumber = 3;

	private bool IsComplete_;

	public const int UserScoresFieldNumber = 4;

	private static readonly MapField<string, int>.Codec _map_UserScores_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<string, int> UserScores_ = new MapField<string, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameCSSBattleMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> UserIds => UserIds_;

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
	public MapField<string, int> UserScores => UserScores_;

	[DebuggerNonUserCode]
	public ProBotGameCSSBattleMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSBattleMissionInfo(ProBotGameCSSBattleMissionInfo p1)
		: this()
	{
		UserIds_ = p1.UserIds_.Clone();
		Id_ = p1.Id_;
		IsComplete_ = p1.IsComplete_;
		UserScores_ = p1.UserScores_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSBattleMissionInfo Clone()
	{
		return new ProBotGameCSSBattleMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameCSSBattleMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameCSSBattleMissionInfo p1)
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
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsComplete != p1.IsComplete)
		{
			return false;
		}
		if (!UserScores.Equals(p1.UserScores))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsComplete)
		{
			num ^= IsComplete.GetHashCode();
		}
		num ^= UserScores.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (IsComplete)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsComplete);
		}
		UserScores_.WriteTo(p1, _map_UserScores_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsComplete)
		{
			num += 2;
		}
		num += UserScores_.CalculateSize(_map_UserScores_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameCSSBattleMissionInfo p1)
	{
		if (p1 != null)
		{
			UserIds_.Add(p1.UserIds_);
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsComplete)
			{
				IsComplete = p1.IsComplete;
			}
			UserScores_.Add(p1.UserScores_);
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
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 24u:
				IsComplete = p1.ReadBool();
				break;
			case 34u:
				UserScores_.AddEntriesFrom(p1, _map_UserScores_codec);
				break;
			}
		}
	}
}
