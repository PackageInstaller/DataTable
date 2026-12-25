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
	public JiuRuProBattleStartAck(JiuRuProBattleStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ActivityId_ = p1.ActivityId_;
		Level_ = p1.Level_;
		AffixIds_ = p1.AffixIds_.Clone();
		BeginInfo_ = ((p1.BeginInfo_ != null) ? p1.BeginInfo_.Clone() : null);
		BattleSceneId_ = p1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleStartAck Clone()
	{
		return new JiuRuProBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuRuProBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuRuProBattleStartAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!AffixIds_.Equals(p1.AffixIds_))
		{
			return false;
		}
		if (!object.Equals(BeginInfo, p1.BeginInfo))
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		AffixIds_.WriteTo(p1, _repeated_AffixIds_codec);
		if (BeginInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(BeginInfo);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleSceneId);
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
	public void MergeFrom(JiuRuProBattleStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		AffixIds_.Add(p1.AffixIds_);
		if (p1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(p1.BeginInfo);
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				AffixIds_.AddEntriesFrom(p1, _repeated_AffixIds_codec);
				break;
			case 42u:
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BeginInfo_);
				break;
			case 48u:
				BattleSceneId = p1.ReadInt32();
				break;
			}
		}
	}
}
