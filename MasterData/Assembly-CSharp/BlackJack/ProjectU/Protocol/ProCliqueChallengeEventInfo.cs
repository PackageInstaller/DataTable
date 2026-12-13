using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCliqueChallengeEventInfo : IMessage<ProCliqueChallengeEventInfo>, IMessage, IEquatable<ProCliqueChallengeEventInfo>, IDeepCloneable<ProCliqueChallengeEventInfo>
{
	private static readonly MessageParser<ProCliqueChallengeEventInfo> _parser = new MessageParser<ProCliqueChallengeEventInfo>(() => new ProCliqueChallengeEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int CliqueTypeFieldNumber = 1;

	private int CliqueType_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int CharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	public const int IsCompleteFieldNumber = 4;

	private bool IsComplete_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCliqueChallengeEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(302);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CliqueType
	{
		get
		{
			return CliqueType_;
		}
		set
		{
			CliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIds => CharIds_;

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
	public ProCliqueChallengeEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeEventInfo(ProCliqueChallengeEventInfo _1)
		: this()
	{
		CliqueType_ = _1.CliqueType_;
		LevelId_ = _1.LevelId_;
		CharIds_ = _1.CharIds_.Clone();
		IsComplete_ = _1.IsComplete_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeEventInfo Clone()
	{
		return new ProCliqueChallengeEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCliqueChallengeEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CliqueType != _1.CliqueType)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (!CharIds_.Equals(_1.CharIds_))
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
		if (CliqueType != 0)
		{
			num ^= CliqueType.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= CharIds_.GetHashCode();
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
		if (CliqueType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CliqueType);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		CharIds_.WriteTo(_1, _repeated_CharIds_codec);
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
		if (CliqueType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueType);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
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
	public void MergeFrom(ProCliqueChallengeEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CliqueType != 0)
			{
				CliqueType = _1.CliqueType;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			CharIds_.Add(_1.CharIds_);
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
			case 8u:
				CliqueType = _1.ReadInt32();
				break;
			case 16u:
				LevelId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CharIds_.AddEntriesFrom(_1, _repeated_CharIds_codec);
				break;
			case 32u:
				IsComplete = _1.ReadBool();
				break;
			}
		}
	}
}
