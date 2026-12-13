using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaSeasonInfo : IMessage<ConfigDataArenaSeasonInfo>, IMessage, IEquatable<ConfigDataArenaSeasonInfo>, IDeepCloneable<ConfigDataArenaSeasonInfo>
{
	public Dictionary<int, ConfigDataArenaSeasonLevelInfo> Level2Infos = new Dictionary<int, ConfigDataArenaSeasonLevelInfo>();

	public static List<ConfigDataArenaSeasonInfo> SeasonSortedByEndTime = new List<ConfigDataArenaSeasonInfo>();

	private static readonly MessageParser<ConfigDataArenaSeasonInfo> _parser = new MessageParser<ConfigDataArenaSeasonInfo>(() => new ConfigDataArenaSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EndTimeFromServerCreateFieldNumber = 3;

	private int EndTimeFromServerCreate_;

	public const int DefaultOwnMapIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DefaultOwnMapIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DefaultOwnMapIds_ = CommonFields.DefaultInts;

	public const int CurMapIdFieldNumber = 5;

	private int CurMapId_;

	public const int MapIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_MapIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> MapIds_ = CommonFields.DefaultInts;

	public const int StartMailIdFieldNumber = 7;

	private int StartMailId_;

	public const int EndNoticeMailIdFieldNumber = 8;

	private int EndNoticeMailId_;

	public const int NoticeTimeBeforeEndFieldNumber = 9;

	private int NoticeTimeBeforeEnd_;

	public const int EndMailIdFieldNumber = 10;

	private int EndMailId_;

	public const int SeasonTaskListFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_SeasonTaskList_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> SeasonTaskList_ = CommonFields.DefaultInts;

	public const int CopreationTaskListFieldNumber = 12;

	private static readonly FieldCodec<ArenaSeasonInfoCopreationTaskList> _repeated_CopreationTaskList_codec = FieldCodec.ForMessage(98u, ArenaSeasonInfoCopreationTaskList.Parser);

	private RepeatedField<ArenaSeasonInfoCopreationTaskList> CopreationTaskList_ = CommonFields.DefaultArenaSeasonInfoCopreationTaskLists;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaSeasonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EndTimeFromServerCreate
	{
		get
		{
			return EndTimeFromServerCreate_;
		}
		set
		{
			EndTimeFromServerCreate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DefaultOwnMapIds => DefaultOwnMapIds_;

	[DebuggerNonUserCode]
	public int CurMapId
	{
		get
		{
			return CurMapId_;
		}
		set
		{
			CurMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MapIds => MapIds_;

	[DebuggerNonUserCode]
	public int StartMailId
	{
		get
		{
			return StartMailId_;
		}
		set
		{
			StartMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndNoticeMailId
	{
		get
		{
			return EndNoticeMailId_;
		}
		set
		{
			EndNoticeMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NoticeTimeBeforeEnd
	{
		get
		{
			return NoticeTimeBeforeEnd_;
		}
		set
		{
			NoticeTimeBeforeEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndMailId
	{
		get
		{
			return EndMailId_;
		}
		set
		{
			EndMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SeasonTaskList => SeasonTaskList_;

	[DebuggerNonUserCode]
	public RepeatedField<ArenaSeasonInfoCopreationTaskList> CopreationTaskList => CopreationTaskList_;

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonInfo(ConfigDataArenaSeasonInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EndTimeFromServerCreate_ = _1.EndTimeFromServerCreate_;
		DefaultOwnMapIds_ = _1.DefaultOwnMapIds_.Clone();
		CurMapId_ = _1.CurMapId_;
		MapIds_ = _1.MapIds_.Clone();
		StartMailId_ = _1.StartMailId_;
		EndNoticeMailId_ = _1.EndNoticeMailId_;
		NoticeTimeBeforeEnd_ = _1.NoticeTimeBeforeEnd_;
		EndMailId_ = _1.EndMailId_;
		SeasonTaskList_ = _1.SeasonTaskList_.Clone();
		CopreationTaskList_ = _1.CopreationTaskList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaSeasonInfo Clone()
	{
		return new ConfigDataArenaSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataArenaSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaSeasonInfo _1)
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
		if (EndTimeFromServerCreate != _1.EndTimeFromServerCreate)
		{
			return false;
		}
		if (!DefaultOwnMapIds_.Equals(_1.DefaultOwnMapIds_))
		{
			return false;
		}
		if (CurMapId != _1.CurMapId)
		{
			return false;
		}
		if (!MapIds_.Equals(_1.MapIds_))
		{
			return false;
		}
		if (StartMailId != _1.StartMailId)
		{
			return false;
		}
		if (EndNoticeMailId != _1.EndNoticeMailId)
		{
			return false;
		}
		if (NoticeTimeBeforeEnd != _1.NoticeTimeBeforeEnd)
		{
			return false;
		}
		if (EndMailId != _1.EndMailId)
		{
			return false;
		}
		if (!SeasonTaskList_.Equals(_1.SeasonTaskList_))
		{
			return false;
		}
		if (!CopreationTaskList_.Equals(_1.CopreationTaskList_))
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
		if (EndTimeFromServerCreate != 0)
		{
			num ^= EndTimeFromServerCreate.GetHashCode();
		}
		num ^= DefaultOwnMapIds_.GetHashCode();
		if (CurMapId != 0)
		{
			num ^= CurMapId.GetHashCode();
		}
		num ^= MapIds_.GetHashCode();
		if (StartMailId != 0)
		{
			num ^= StartMailId.GetHashCode();
		}
		if (EndNoticeMailId != 0)
		{
			num ^= EndNoticeMailId.GetHashCode();
		}
		if (NoticeTimeBeforeEnd != 0)
		{
			num ^= NoticeTimeBeforeEnd.GetHashCode();
		}
		if (EndMailId != 0)
		{
			num ^= EndMailId.GetHashCode();
		}
		num ^= SeasonTaskList_.GetHashCode();
		num ^= CopreationTaskList_.GetHashCode();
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
		if (EndTimeFromServerCreate != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EndTimeFromServerCreate);
		}
		DefaultOwnMapIds_.WriteTo(_1, _repeated_DefaultOwnMapIds_codec);
		if (CurMapId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CurMapId);
		}
		MapIds_.WriteTo(_1, _repeated_MapIds_codec);
		if (StartMailId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(StartMailId);
		}
		if (EndNoticeMailId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EndNoticeMailId);
		}
		if (NoticeTimeBeforeEnd != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(NoticeTimeBeforeEnd);
		}
		if (EndMailId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(EndMailId);
		}
		SeasonTaskList_.WriteTo(_1, _repeated_SeasonTaskList_codec);
		CopreationTaskList_.WriteTo(_1, _repeated_CopreationTaskList_codec);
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
		if (EndTimeFromServerCreate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndTimeFromServerCreate);
		}
		num += DefaultOwnMapIds_.CalculateSize(_repeated_DefaultOwnMapIds_codec);
		if (CurMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurMapId);
		}
		num += MapIds_.CalculateSize(_repeated_MapIds_codec);
		if (StartMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartMailId);
		}
		if (EndNoticeMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndNoticeMailId);
		}
		if (NoticeTimeBeforeEnd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoticeTimeBeforeEnd);
		}
		if (EndMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndMailId);
		}
		num += SeasonTaskList_.CalculateSize(_repeated_SeasonTaskList_codec);
		num += CopreationTaskList_.CalculateSize(_repeated_CopreationTaskList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaSeasonInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EndTimeFromServerCreate != 0)
		{
			EndTimeFromServerCreate = _1.EndTimeFromServerCreate;
		}
		if (DefaultOwnMapIds_ == CommonFields.DefaultInts)
		{
			DefaultOwnMapIds_ = CommonFields.TempInts;
			DefaultOwnMapIds_.Add(_1.DefaultOwnMapIds_);
			if (DefaultOwnMapIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefaultOwnMapIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefaultOwnMapIds_.Add(_1.DefaultOwnMapIds_);
		}
		if (_1.CurMapId != 0)
		{
			CurMapId = _1.CurMapId;
		}
		if (MapIds_ == CommonFields.DefaultInts)
		{
			MapIds_ = CommonFields.TempInts;
			MapIds_.Add(_1.MapIds_);
			if (MapIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MapIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MapIds_.Add(_1.MapIds_);
		}
		if (_1.StartMailId != 0)
		{
			StartMailId = _1.StartMailId;
		}
		if (_1.EndNoticeMailId != 0)
		{
			EndNoticeMailId = _1.EndNoticeMailId;
		}
		if (_1.NoticeTimeBeforeEnd != 0)
		{
			NoticeTimeBeforeEnd = _1.NoticeTimeBeforeEnd;
		}
		if (_1.EndMailId != 0)
		{
			EndMailId = _1.EndMailId;
		}
		if (SeasonTaskList_ == CommonFields.DefaultInts)
		{
			SeasonTaskList_ = CommonFields.TempInts;
			SeasonTaskList_.Add(_1.SeasonTaskList_);
			if (SeasonTaskList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SeasonTaskList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SeasonTaskList_.Add(_1.SeasonTaskList_);
		}
		if (CopreationTaskList_ == CommonFields.DefaultArenaSeasonInfoCopreationTaskLists)
		{
			CopreationTaskList_ = CommonFields.TempArenaSeasonInfoCopreationTaskLists;
			CopreationTaskList_.Add(_1.CopreationTaskList_);
			if (CopreationTaskList_.Count != 0)
			{
				CommonFields.TempArenaSeasonInfoCopreationTaskLists = new RepeatedField<ArenaSeasonInfoCopreationTaskList>();
			}
			else
			{
				CopreationTaskList_ = CommonFields.DefaultArenaSeasonInfoCopreationTaskLists;
			}
		}
		else
		{
			CopreationTaskList_.Add(_1.CopreationTaskList_);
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
				EndTimeFromServerCreate = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (DefaultOwnMapIds_ == CommonFields.DefaultInts)
				{
					DefaultOwnMapIds_ = CommonFields.TempInts;
					DefaultOwnMapIds_.AddEntriesFrom(_1, _repeated_DefaultOwnMapIds_codec);
					if (DefaultOwnMapIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefaultOwnMapIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefaultOwnMapIds_.AddEntriesFrom(_1, _repeated_DefaultOwnMapIds_codec);
				}
				break;
			case 40u:
				CurMapId = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (MapIds_ == CommonFields.DefaultInts)
				{
					MapIds_ = CommonFields.TempInts;
					MapIds_.AddEntriesFrom(_1, _repeated_MapIds_codec);
					if (MapIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MapIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MapIds_.AddEntriesFrom(_1, _repeated_MapIds_codec);
				}
				break;
			case 56u:
				StartMailId = _1.ReadInt32();
				break;
			case 64u:
				EndNoticeMailId = _1.ReadInt32();
				break;
			case 72u:
				NoticeTimeBeforeEnd = _1.ReadInt32();
				break;
			case 80u:
				EndMailId = _1.ReadInt32();
				break;
			case 88u:
			case 90u:
				if (SeasonTaskList_ == CommonFields.DefaultInts)
				{
					SeasonTaskList_ = CommonFields.TempInts;
					SeasonTaskList_.AddEntriesFrom(_1, _repeated_SeasonTaskList_codec);
					if (SeasonTaskList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SeasonTaskList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SeasonTaskList_.AddEntriesFrom(_1, _repeated_SeasonTaskList_codec);
				}
				break;
			case 98u:
				if (CopreationTaskList_ == CommonFields.DefaultArenaSeasonInfoCopreationTaskLists)
				{
					CopreationTaskList_ = CommonFields.TempArenaSeasonInfoCopreationTaskLists;
					CopreationTaskList_.AddEntriesFrom(_1, _repeated_CopreationTaskList_codec);
					if (CopreationTaskList_.Count != 0)
					{
						CommonFields.TempArenaSeasonInfoCopreationTaskLists = new RepeatedField<ArenaSeasonInfoCopreationTaskList>();
					}
					else
					{
						CopreationTaskList_ = CommonFields.DefaultArenaSeasonInfoCopreationTaskLists;
					}
				}
				else
				{
					CopreationTaskList_.AddEntriesFrom(_1, _repeated_CopreationTaskList_codec);
				}
				break;
			}
		}
	}
}
