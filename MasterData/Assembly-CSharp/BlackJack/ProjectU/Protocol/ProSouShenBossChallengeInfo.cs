using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenBossChallengeInfo : IMessage<ProSouShenBossChallengeInfo>, IMessage, IEquatable<ProSouShenBossChallengeInfo>, IDeepCloneable<ProSouShenBossChallengeInfo>
{
	private static readonly MessageParser<ProSouShenBossChallengeInfo> _parser = new MessageParser<ProSouShenBossChallengeInfo>(() => new ProSouShenBossChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int UnlockedFieldNumber = 2;

	private bool Unlocked_;

	public const int DamageMaxFieldNumber = 3;

	private int DamageMax_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenBossChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Unlocked
	{
		get
		{
			return Unlocked_;
		}
		set
		{
			Unlocked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageMax
	{
		get
		{
			return DamageMax_;
		}
		set
		{
			DamageMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenBossChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenBossChallengeInfo(ProSouShenBossChallengeInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Unlocked_ = _1.Unlocked_;
		DamageMax_ = _1.DamageMax_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenBossChallengeInfo Clone()
	{
		return new ProSouShenBossChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenBossChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenBossChallengeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Unlocked != _1.Unlocked)
		{
			return false;
		}
		if (DamageMax != _1.DamageMax)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Unlocked)
		{
			num ^= Unlocked.GetHashCode();
		}
		if (DamageMax != 0)
		{
			num ^= DamageMax.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Unlocked)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Unlocked);
		}
		if (DamageMax != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DamageMax);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Unlocked)
		{
			num += 2;
		}
		if (DamageMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenBossChallengeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Unlocked)
			{
				Unlocked = _1.Unlocked;
			}
			if (_1.DamageMax != 0)
			{
				DamageMax = _1.DamageMax;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				Unlocked = _1.ReadBool();
				break;
			case 24u:
				DamageMax = _1.ReadInt32();
				break;
			}
		}
	}
}
