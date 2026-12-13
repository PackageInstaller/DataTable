using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouGlobalInfo : IMessage<ProXiyouGlobalInfo>, IMessage, IEquatable<ProXiyouGlobalInfo>, IDeepCloneable<ProXiyouGlobalInfo>
{
	private static readonly MessageParser<ProXiyouGlobalInfo> _parser = new MessageParser<ProXiyouGlobalInfo>(() => new ProXiyouGlobalInfo());

	private UnknownFieldSet _unknownFields;

	public const int GameConfIdFieldNumber = 1;

	private int GameConfId_;

	public const int HighestPassedLevelFieldNumber = 2;

	private int HighestPassedLevel_;

	public const int UnlockedInitRelicIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UnlockedInitRelicIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> UnlockedInitRelicIds_ = new RepeatedField<int>();

	public const int UnlockedInitMonsterRefinerIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UnlockedInitMonsterRefinerIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> UnlockedInitMonsterRefinerIds_ = new RepeatedField<int>();

	public const int UnlockedCanByCardPackIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UnlockedCanByCardPackIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> UnlockedCanByCardPackIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouGlobalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(372);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameConfId
	{
		get
		{
			return GameConfId_;
		}
		set
		{
			GameConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighestPassedLevel
	{
		get
		{
			return HighestPassedLevel_;
		}
		set
		{
			HighestPassedLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedInitRelicIds => UnlockedInitRelicIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedInitMonsterRefinerIds => UnlockedInitMonsterRefinerIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedCanByCardPackIds => UnlockedCanByCardPackIds_;

	[DebuggerNonUserCode]
	public ProXiyouGlobalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouGlobalInfo(ProXiyouGlobalInfo _1)
		: this()
	{
		GameConfId_ = _1.GameConfId_;
		HighestPassedLevel_ = _1.HighestPassedLevel_;
		UnlockedInitRelicIds_ = _1.UnlockedInitRelicIds_.Clone();
		UnlockedInitMonsterRefinerIds_ = _1.UnlockedInitMonsterRefinerIds_.Clone();
		UnlockedCanByCardPackIds_ = _1.UnlockedCanByCardPackIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouGlobalInfo Clone()
	{
		return new ProXiyouGlobalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouGlobalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouGlobalInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameConfId != _1.GameConfId)
		{
			return false;
		}
		if (HighestPassedLevel != _1.HighestPassedLevel)
		{
			return false;
		}
		if (!UnlockedInitRelicIds_.Equals(_1.UnlockedInitRelicIds_))
		{
			return false;
		}
		if (!UnlockedInitMonsterRefinerIds_.Equals(_1.UnlockedInitMonsterRefinerIds_))
		{
			return false;
		}
		if (!UnlockedCanByCardPackIds_.Equals(_1.UnlockedCanByCardPackIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameConfId != 0)
		{
			num ^= GameConfId.GetHashCode();
		}
		if (HighestPassedLevel != 0)
		{
			num ^= HighestPassedLevel.GetHashCode();
		}
		num ^= UnlockedInitRelicIds_.GetHashCode();
		num ^= UnlockedInitMonsterRefinerIds_.GetHashCode();
		num ^= UnlockedCanByCardPackIds_.GetHashCode();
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
		if (GameConfId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GameConfId);
		}
		if (HighestPassedLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HighestPassedLevel);
		}
		UnlockedInitRelicIds_.WriteTo(_1, _repeated_UnlockedInitRelicIds_codec);
		UnlockedInitMonsterRefinerIds_.WriteTo(_1, _repeated_UnlockedInitMonsterRefinerIds_codec);
		UnlockedCanByCardPackIds_.WriteTo(_1, _repeated_UnlockedCanByCardPackIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameConfId);
		}
		if (HighestPassedLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestPassedLevel);
		}
		num += UnlockedInitRelicIds_.CalculateSize(_repeated_UnlockedInitRelicIds_codec);
		num += UnlockedInitMonsterRefinerIds_.CalculateSize(_repeated_UnlockedInitMonsterRefinerIds_codec);
		num += UnlockedCanByCardPackIds_.CalculateSize(_repeated_UnlockedCanByCardPackIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouGlobalInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GameConfId != 0)
			{
				GameConfId = _1.GameConfId;
			}
			if (_1.HighestPassedLevel != 0)
			{
				HighestPassedLevel = _1.HighestPassedLevel;
			}
			UnlockedInitRelicIds_.Add(_1.UnlockedInitRelicIds_);
			UnlockedInitMonsterRefinerIds_.Add(_1.UnlockedInitMonsterRefinerIds_);
			UnlockedCanByCardPackIds_.Add(_1.UnlockedCanByCardPackIds_);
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
			case 8u:
				GameConfId = _1.ReadInt32();
				break;
			case 16u:
				HighestPassedLevel = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				UnlockedInitRelicIds_.AddEntriesFrom(_1, _repeated_UnlockedInitRelicIds_codec);
				break;
			case 32u:
			case 34u:
				UnlockedInitMonsterRefinerIds_.AddEntriesFrom(_1, _repeated_UnlockedInitMonsterRefinerIds_codec);
				break;
			case 40u:
			case 42u:
				UnlockedCanByCardPackIds_.AddEntriesFrom(_1, _repeated_UnlockedCanByCardPackIds_codec);
				break;
			}
		}
	}
}
