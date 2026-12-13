using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeCharacterDailyMissionUpdateInfo : IMessage<ProHomeCharacterDailyMissionUpdateInfo>, IMessage, IEquatable<ProHomeCharacterDailyMissionUpdateInfo>, IDeepCloneable<ProHomeCharacterDailyMissionUpdateInfo>
{
	private static readonly MessageParser<ProHomeCharacterDailyMissionUpdateInfo> _parser = new MessageParser<ProHomeCharacterDailyMissionUpdateInfo>(() => new ProHomeCharacterDailyMissionUpdateInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int NewMissionIdFieldNumber = 2;

	private int NewMissionId_;

	public const int IsCompleteFieldNumber = 3;

	private bool IsComplete_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeCharacterDailyMissionUpdateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewMissionId
	{
		get
		{
			return NewMissionId_;
		}
		set
		{
			NewMissionId_ = value;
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
	public ProHomeCharacterDailyMissionUpdateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeCharacterDailyMissionUpdateInfo(ProHomeCharacterDailyMissionUpdateInfo _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		NewMissionId_ = _1.NewMissionId_;
		IsComplete_ = _1.IsComplete_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeCharacterDailyMissionUpdateInfo Clone()
	{
		return new ProHomeCharacterDailyMissionUpdateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeCharacterDailyMissionUpdateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeCharacterDailyMissionUpdateInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (NewMissionId != _1.NewMissionId)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (NewMissionId != 0)
		{
			num ^= NewMissionId.GetHashCode();
		}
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		if (NewMissionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(NewMissionId);
		}
		if (IsComplete)
		{
			_1.WriteRawTag(24);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (NewMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewMissionId);
		}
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
	public void MergeFrom(ProHomeCharacterDailyMissionUpdateInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.NewMissionId != 0)
			{
				NewMissionId = _1.NewMissionId;
			}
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
				CharacterId = _1.ReadInt32();
				break;
			case 16u:
				NewMissionId = _1.ReadInt32();
				break;
			case 24u:
				IsComplete = _1.ReadBool();
				break;
			}
		}
	}
}
