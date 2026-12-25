using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProNoviceMissionInfo : IMessage<ProNoviceMissionInfo>, IMessage, IEquatable<ProNoviceMissionInfo>, IDeepCloneable<ProNoviceMissionInfo>
{
	[Serializable]
	[DebuggerNonUserCode]
	public static class Types
	{
		[Serializable]
		public sealed class NoviceStageInfo : IMessage<NoviceStageInfo>, IMessage, IEquatable<NoviceStageInfo>, IDeepCloneable<NoviceStageInfo>
		{
			private static readonly MessageParser<NoviceStageInfo> _parser = new MessageParser<NoviceStageInfo>(() => new NoviceStageInfo());

			private UnknownFieldSet _unknownFields;

			public const int StageIdFieldNumber = 1;

			private int StageId_;

			public const int StatusFieldNumber = 2;

			private bool Status_;

			[DebuggerNonUserCode]
			public static MessageParser<NoviceStageInfo> Parser => _parser;

			[DebuggerNonUserCode]
			public static MessageDescriptor Descriptor => ProNoviceMissionInfo.Descriptor.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			public int StageId
			{
				get
				{
					return StageId_;
				}
				set
				{
					StageId_ = value;
				}
			}

			[DebuggerNonUserCode]
			public bool Status
			{
				get
				{
					return Status_;
				}
				set
				{
					Status_ = value;
				}
			}

			[DebuggerNonUserCode]
			public NoviceStageInfo()
			{
			}

			[DebuggerNonUserCode]
			public NoviceStageInfo(NoviceStageInfo p1)
				: this()
			{
				StageId_ = p1.StageId_;
				Status_ = p1.Status_;
				_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
			}

			[DebuggerNonUserCode]
			public NoviceStageInfo Clone()
			{
				return new NoviceStageInfo(this);
			}

			[DebuggerNonUserCode]
			public override bool Equals(object p1)
			{
				return Equals(p1 as NoviceStageInfo);
			}

			[DebuggerNonUserCode]
			public bool Equals(NoviceStageInfo p1)
			{
				if (p1 == null)
				{
					return false;
				}
				if (p1 == this)
				{
					return true;
				}
				if (StageId != p1.StageId)
				{
					return false;
				}
				if (Status != p1.Status)
				{
					return false;
				}
				return object.Equals(_unknownFields, p1._unknownFields);
			}

			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (StageId != 0)
				{
					num ^= StageId.GetHashCode();
				}
				if (Status)
				{
					num ^= Status.GetHashCode();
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
				if (StageId != 0)
				{
					p1.WriteRawTag(8);
					p1.WriteInt32(StageId);
				}
				if (Status)
				{
					p1.WriteRawTag(16);
					p1.WriteBool(Status);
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
				if (StageId != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(StageId);
				}
				if (Status)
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
			public void MergeFrom(NoviceStageInfo p1)
			{
				if (p1 != null)
				{
					if (p1.StageId != 0)
					{
						StageId = p1.StageId;
					}
					if (p1.Status)
					{
						Status = p1.Status;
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
					case 8u:
						StageId = p1.ReadInt32();
						break;
					case 16u:
						Status = p1.ReadBool();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<ProNoviceMissionInfo> _parser = new MessageParser<ProNoviceMissionInfo>(() => new ProNoviceMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int NoviceScoreFieldNumber = 1;

	private int NoviceScore_;

	public const int RewardStatusFieldNumber = 2;

	private static readonly FieldCodec<Types.NoviceStageInfo> _repeated_RewardStatus_codec = FieldCodec.ForMessage(18u, Types.NoviceStageInfo.Parser);

	private readonly RepeatedField<Types.NoviceStageInfo> RewardStatus_ = new RepeatedField<Types.NoviceStageInfo>();

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int ExtraRewardsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ExtraRewards_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ExtraRewards_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProNoviceMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(108);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int NoviceScore
	{
		get
		{
			return NoviceScore_;
		}
		set
		{
			NoviceScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Types.NoviceStageInfo> RewardStatus => RewardStatus_;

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
	public RepeatedField<int> ExtraRewards => ExtraRewards_;

	[DebuggerNonUserCode]
	public ProNoviceMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProNoviceMissionInfo(ProNoviceMissionInfo p1)
		: this()
	{
		NoviceScore_ = p1.NoviceScore_;
		RewardStatus_ = p1.RewardStatus_.Clone();
		GroupId_ = p1.GroupId_;
		ExtraRewards_ = p1.ExtraRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProNoviceMissionInfo Clone()
	{
		return new ProNoviceMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProNoviceMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProNoviceMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (NoviceScore != p1.NoviceScore)
		{
			return false;
		}
		if (!RewardStatus_.Equals(p1.RewardStatus_))
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!ExtraRewards_.Equals(p1.ExtraRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NoviceScore != 0)
		{
			num ^= NoviceScore.GetHashCode();
		}
		num ^= RewardStatus_.GetHashCode();
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= ExtraRewards_.GetHashCode();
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
		if (NoviceScore != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(NoviceScore);
		}
		RewardStatus_.WriteTo(p1, _repeated_RewardStatus_codec);
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		ExtraRewards_.WriteTo(p1, _repeated_ExtraRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NoviceScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoviceScore);
		}
		num += RewardStatus_.CalculateSize(_repeated_RewardStatus_codec);
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += ExtraRewards_.CalculateSize(_repeated_ExtraRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProNoviceMissionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.NoviceScore != 0)
			{
				NoviceScore = p1.NoviceScore;
			}
			RewardStatus_.Add(p1.RewardStatus_);
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			ExtraRewards_.Add(p1.ExtraRewards_);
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
			case 8u:
				NoviceScore = p1.ReadInt32();
				break;
			case 18u:
				RewardStatus_.AddEntriesFrom(p1, _repeated_RewardStatus_codec);
				break;
			case 24u:
				GroupId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ExtraRewards_.AddEntriesFrom(p1, _repeated_ExtraRewards_codec);
				break;
			}
		}
	}
}
