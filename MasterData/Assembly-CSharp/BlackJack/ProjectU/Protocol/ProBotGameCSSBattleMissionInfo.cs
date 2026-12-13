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
	public ProBotGameCSSBattleMissionInfo(ProBotGameCSSBattleMissionInfo _1)
		: this()
	{
		UserIds_ = _1.UserIds_.Clone();
		Id_ = _1.Id_;
		IsComplete_ = _1.IsComplete_;
		UserScores_ = _1.UserScores_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameCSSBattleMissionInfo Clone()
	{
		return new ProBotGameCSSBattleMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameCSSBattleMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameCSSBattleMissionInfo _1)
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
		if (Id != _1.Id)
		{
			return false;
		}
		if (IsComplete != _1.IsComplete)
		{
			return false;
		}
		if (!UserScores.Equals(_1.UserScores))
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
	public void WriteTo(CodedOutputStream _1)
	{
		UserIds_.WriteTo(_1, _repeated_UserIds_codec);
		if (Id != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Id);
		}
		if (IsComplete)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsComplete);
		}
		UserScores_.WriteTo(_1, _map_UserScores_codec);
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
	public void MergeFrom(ProBotGameCSSBattleMissionInfo _1)
	{
		if (_1 != null)
		{
			UserIds_.Add(_1.UserIds_);
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.IsComplete)
			{
				IsComplete = _1.IsComplete;
			}
			UserScores_.Add(_1.UserScores_);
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
			case 16u:
				Id = _1.ReadInt32();
				break;
			case 24u:
				IsComplete = _1.ReadBool();
				break;
			case 34u:
				UserScores_.AddEntriesFrom(_1, _map_UserScores_codec);
				break;
			}
		}
	}
}
