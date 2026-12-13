using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuRuProBattleStartAck : IMessage<JiuRuProBattleStartAck>, IMessage, IEquatable<JiuRuProBattleStartAck>, IDeepCloneable<JiuRuProBattleStartAck>
{
	private static readonly MessageParser<JiuRuProBattleStartAck> _parser = new MessageParser<JiuRuProBattleStartAck>(() => new JiuRuProBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int AffixIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AffixIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AffixIds_ = new RepeatedField<int>();

	public const int BeginInfoFieldNumber = 5;

	private ProBattleBeginInfo BeginInfo_;

	public const int BattleSceneIdFieldNumber = 6;

	private int BattleSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuRuProBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuRuProReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixIds => AffixIds_;

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BeginInfo
	{
		get
		{
			return BeginInfo_;
		}
		set
		{
			BeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleStartAck(JiuRuProBattleStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ActivityId_ = _1.ActivityId_;
		Level_ = _1.Level_;
		AffixIds_ = _1.AffixIds_.Clone();
		BeginInfo_ = ((_1.BeginInfo_ != null) ? _1.BeginInfo_.Clone() : null);
		BattleSceneId_ = _1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleStartAck Clone()
	{
		return new JiuRuProBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JiuRuProBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuRuProBattleStartAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!AffixIds_.Equals(_1.AffixIds_))
		{
			return false;
		}
		if (!object.Equals(BeginInfo, _1.BeginInfo))
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= AffixIds_.GetHashCode();
		if (BeginInfo_ != null)
		{
			num ^= BeginInfo.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		AffixIds_.WriteTo(_1, _repeated_AffixIds_codec);
		if (BeginInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(BeginInfo);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleSceneId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += AffixIds_.CalculateSize(_repeated_AffixIds_codec);
		if (BeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BeginInfo);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuRuProBattleStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		AffixIds_.Add(_1.AffixIds_);
		if (_1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(_1.BeginInfo);
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				AffixIds_.AddEntriesFrom(_1, _repeated_AffixIds_codec);
				break;
			case 42u:
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				_1.ReadMessage(BeginInfo_);
				break;
			case 48u:
				BattleSceneId = _1.ReadInt32();
				break;
			}
		}
	}
}
