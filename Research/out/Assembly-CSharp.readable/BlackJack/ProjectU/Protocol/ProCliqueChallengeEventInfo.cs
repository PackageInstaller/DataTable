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
	public ProCliqueChallengeEventInfo(ProCliqueChallengeEventInfo p1)
		: this()
	{
		CliqueType_ = p1.CliqueType_;
		LevelId_ = p1.LevelId_;
		CharIds_ = p1.CharIds_.Clone();
		IsComplete_ = p1.IsComplete_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeEventInfo Clone()
	{
		return new ProCliqueChallengeEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCliqueChallengeEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CliqueType != p1.CliqueType)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!CharIds_.Equals(p1.CharIds_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CliqueType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CliqueType);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		CharIds_.WriteTo(p1, _repeated_CharIds_codec);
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
	public void MergeFrom(ProCliqueChallengeEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CliqueType != 0)
			{
				CliqueType = p1.CliqueType;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			CharIds_.Add(p1.CharIds_);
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
			case 8u:
				CliqueType = p1.ReadInt32();
				break;
			case 16u:
				LevelId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
				break;
			case 32u:
				IsComplete = p1.ReadBool();
				break;
			}
		}
	}
}
