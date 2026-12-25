using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeCharacterDailyMissionRefreshInfo : IMessage<ProHomeCharacterDailyMissionRefreshInfo>, IMessage, IEquatable<ProHomeCharacterDailyMissionRefreshInfo>, IDeepCloneable<ProHomeCharacterDailyMissionRefreshInfo>
{
	private static readonly MessageParser<ProHomeCharacterDailyMissionRefreshInfo> _parser = new MessageParser<ProHomeCharacterDailyMissionRefreshInfo>(() => new ProHomeCharacterDailyMissionRefreshInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int NewMissionIdFieldNumber = 2;

	private int NewMissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeCharacterDailyMissionRefreshInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(67);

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
	public ProHomeCharacterDailyMissionRefreshInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeCharacterDailyMissionRefreshInfo(ProHomeCharacterDailyMissionRefreshInfo p1)
		: this()
	{
		CharacterId_ = p1.CharacterId_;
		NewMissionId_ = p1.NewMissionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeCharacterDailyMissionRefreshInfo Clone()
	{
		return new ProHomeCharacterDailyMissionRefreshInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeCharacterDailyMissionRefreshInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeCharacterDailyMissionRefreshInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (NewMissionId != p1.NewMissionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		if (CharacterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharacterId);
		}
		if (NewMissionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(NewMissionId);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (NewMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewMissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeCharacterDailyMissionRefreshInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.NewMissionId != 0)
			{
				NewMissionId = p1.NewMissionId;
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
				CharacterId = p1.ReadInt32();
				break;
			case 16u:
				NewMissionId = p1.ReadInt32();
				break;
			}
		}
	}
}
