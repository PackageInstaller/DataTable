using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerTalentInfo : IMessage<ProClimbTowerTalentInfo>, IMessage, IEquatable<ProClimbTowerTalentInfo>, IDeepCloneable<ProClimbTowerTalentInfo>
{
	private static readonly MessageParser<ProClimbTowerTalentInfo> _parser = new MessageParser<ProClimbTowerTalentInfo>(() => new ProClimbTowerTalentInfo());

	private UnknownFieldSet _unknownFields;

	public const int TalentPointsFieldNumber = 1;

	private int TalentPoints_;

	public const int UsedTalentPointsFieldNumber = 2;

	private int UsedTalentPoints_;

	public const int UnlockedIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UnlockedIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> UnlockedIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerTalentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(219);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TalentPoints
	{
		get
		{
			return TalentPoints_;
		}
		set
		{
			TalentPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UsedTalentPoints
	{
		get
		{
			return UsedTalentPoints_;
		}
		set
		{
			UsedTalentPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedIds => UnlockedIds_;

	[DebuggerNonUserCode]
	public ProClimbTowerTalentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTalentInfo(ProClimbTowerTalentInfo p1)
		: this()
	{
		TalentPoints_ = p1.TalentPoints_;
		UsedTalentPoints_ = p1.UsedTalentPoints_;
		UnlockedIds_ = p1.UnlockedIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTalentInfo Clone()
	{
		return new ProClimbTowerTalentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerTalentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerTalentInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TalentPoints != p1.TalentPoints)
		{
			return false;
		}
		if (UsedTalentPoints != p1.UsedTalentPoints)
		{
			return false;
		}
		if (!UnlockedIds_.Equals(p1.UnlockedIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TalentPoints != 0)
		{
			num ^= TalentPoints.GetHashCode();
		}
		if (UsedTalentPoints != 0)
		{
			num ^= UsedTalentPoints.GetHashCode();
		}
		num ^= UnlockedIds_.GetHashCode();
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
		if (TalentPoints != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TalentPoints);
		}
		if (UsedTalentPoints != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(UsedTalentPoints);
		}
		UnlockedIds_.WriteTo(p1, _repeated_UnlockedIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TalentPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentPoints);
		}
		if (UsedTalentPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedTalentPoints);
		}
		num += UnlockedIds_.CalculateSize(_repeated_UnlockedIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerTalentInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TalentPoints != 0)
			{
				TalentPoints = p1.TalentPoints;
			}
			if (p1.UsedTalentPoints != 0)
			{
				UsedTalentPoints = p1.UsedTalentPoints;
			}
			UnlockedIds_.Add(p1.UnlockedIds_);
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
				TalentPoints = p1.ReadInt32();
				break;
			case 16u:
				UsedTalentPoints = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				UnlockedIds_.AddEntriesFrom(p1, _repeated_UnlockedIds_codec);
				break;
			}
		}
	}
}
