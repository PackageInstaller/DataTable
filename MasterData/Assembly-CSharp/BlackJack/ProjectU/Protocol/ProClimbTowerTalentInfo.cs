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
	public ProClimbTowerTalentInfo(ProClimbTowerTalentInfo _1)
		: this()
	{
		TalentPoints_ = _1.TalentPoints_;
		UsedTalentPoints_ = _1.UsedTalentPoints_;
		UnlockedIds_ = _1.UnlockedIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTalentInfo Clone()
	{
		return new ProClimbTowerTalentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerTalentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerTalentInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TalentPoints != _1.TalentPoints)
		{
			return false;
		}
		if (UsedTalentPoints != _1.UsedTalentPoints)
		{
			return false;
		}
		if (!UnlockedIds_.Equals(_1.UnlockedIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TalentPoints != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TalentPoints);
		}
		if (UsedTalentPoints != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UsedTalentPoints);
		}
		UnlockedIds_.WriteTo(_1, _repeated_UnlockedIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProClimbTowerTalentInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TalentPoints != 0)
			{
				TalentPoints = _1.TalentPoints;
			}
			if (_1.UsedTalentPoints != 0)
			{
				UsedTalentPoints = _1.UsedTalentPoints;
			}
			UnlockedIds_.Add(_1.UnlockedIds_);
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
				TalentPoints = _1.ReadInt32();
				break;
			case 16u:
				UsedTalentPoints = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				UnlockedIds_.AddEntriesFrom(_1, _repeated_UnlockedIds_codec);
				break;
			}
		}
	}
}
