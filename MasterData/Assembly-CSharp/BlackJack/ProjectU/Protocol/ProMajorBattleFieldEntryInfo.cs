using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldEntryInfo : IMessage<ProMajorBattleFieldEntryInfo>, IMessage, IEquatable<ProMajorBattleFieldEntryInfo>, IDeepCloneable<ProMajorBattleFieldEntryInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldEntryInfo> _parser = new MessageParser<ProMajorBattleFieldEntryInfo>(() => new ProMajorBattleFieldEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int IsCompletedFieldNumber = 2;

	private bool IsCompleted_;

	public const int AnecdoteRewardStatesFieldNumber = 3;

	private static readonly MapField<int, bool>.Codec _map_AnecdoteRewardStates_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 26u);

	private readonly MapField<int, bool> AnecdoteRewardStates_ = new MapField<int, bool>();

	public const int PerformanceRewardStatesFieldNumber = 4;

	private static readonly MapField<int, bool>.Codec _map_PerformanceRewardStates_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 34u);

	private readonly MapField<int, bool> PerformanceRewardStates_ = new MapField<int, bool>();

	public const int CurrentRunFieldNumber = 5;

	private ProMajorBattleFieldRunInfo CurrentRun_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCompleted
	{
		get
		{
			return IsCompleted_;
		}
		set
		{
			IsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, bool> AnecdoteRewardStates => AnecdoteRewardStates_;

	[DebuggerNonUserCode]
	public MapField<int, bool> PerformanceRewardStates => PerformanceRewardStates_;

	[DebuggerNonUserCode]
	public ProMajorBattleFieldRunInfo CurrentRun
	{
		get
		{
			return CurrentRun_;
		}
		set
		{
			CurrentRun_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldEntryInfo(ProMajorBattleFieldEntryInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		IsCompleted_ = p1.IsCompleted_;
		AnecdoteRewardStates_ = p1.AnecdoteRewardStates_.Clone();
		PerformanceRewardStates_ = p1.PerformanceRewardStates_.Clone();
		CurrentRun_ = ((p1.CurrentRun_ != null) ? p1.CurrentRun_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldEntryInfo Clone()
	{
		return new ProMajorBattleFieldEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (!AnecdoteRewardStates.Equals(p1.AnecdoteRewardStates))
		{
			return false;
		}
		if (!PerformanceRewardStates.Equals(p1.PerformanceRewardStates))
		{
			return false;
		}
		if (!object.Equals(CurrentRun, p1.CurrentRun))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		num ^= AnecdoteRewardStates.GetHashCode();
		num ^= PerformanceRewardStates.GetHashCode();
		if (CurrentRun_ != null)
		{
			num ^= CurrentRun.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (IsCompleted)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsCompleted);
		}
		AnecdoteRewardStates_.WriteTo(p1, _map_AnecdoteRewardStates_codec);
		PerformanceRewardStates_.WriteTo(p1, _map_PerformanceRewardStates_codec);
		if (CurrentRun_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CurrentRun);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (IsCompleted)
		{
			num += 2;
		}
		num += AnecdoteRewardStates_.CalculateSize(_map_AnecdoteRewardStates_codec);
		num += PerformanceRewardStates_.CalculateSize(_map_PerformanceRewardStates_codec);
		if (CurrentRun_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurrentRun);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMajorBattleFieldEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.IsCompleted)
		{
			IsCompleted = p1.IsCompleted;
		}
		AnecdoteRewardStates_.Add(p1.AnecdoteRewardStates_);
		PerformanceRewardStates_.Add(p1.PerformanceRewardStates_);
		if (p1.CurrentRun_ != null)
		{
			if (CurrentRun_ == null)
			{
				CurrentRun_ = new ProMajorBattleFieldRunInfo();
			}
			CurrentRun.MergeFrom(p1.CurrentRun);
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				IsCompleted = p1.ReadBool();
				break;
			case 26u:
				AnecdoteRewardStates_.AddEntriesFrom(p1, _map_AnecdoteRewardStates_codec);
				break;
			case 34u:
				PerformanceRewardStates_.AddEntriesFrom(p1, _map_PerformanceRewardStates_codec);
				break;
			case 42u:
				if (CurrentRun_ == null)
				{
					CurrentRun_ = new ProMajorBattleFieldRunInfo();
				}
				p1.ReadMessage(CurrentRun_);
				break;
			}
		}
	}
}
