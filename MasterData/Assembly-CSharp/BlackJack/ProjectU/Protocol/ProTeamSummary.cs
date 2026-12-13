using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTeamSummary : IMessage<ProTeamSummary>, IMessage, IEquatable<ProTeamSummary>, IDeepCloneable<ProTeamSummary>
{
	private static readonly MessageParser<ProTeamSummary> _parser = new MessageParser<ProTeamSummary>(() => new ProTeamSummary());

	private UnknownFieldSet _unknownFields;

	public const int SummaryFieldNumber = 1;

	private ProUserSummary Summary_;

	public const int ShowCharIdFieldNumber = 2;

	private int ShowCharId_;

	public const int WeaponIdFieldNumber = 3;

	private int WeaponId_;

	public const int WeaponGradeFieldNumber = 4;

	private int WeaponGrade_;

	public const int HaveSecretsBuffFieldNumber = 5;

	private bool HaveSecretsBuff_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTeamSummary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary Summary
	{
		get
		{
			return Summary_;
		}
		set
		{
			Summary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowCharId
	{
		get
		{
			return ShowCharId_;
		}
		set
		{
			ShowCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponId
	{
		get
		{
			return WeaponId_;
		}
		set
		{
			WeaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponGrade
	{
		get
		{
			return WeaponGrade_;
		}
		set
		{
			WeaponGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HaveSecretsBuff
	{
		get
		{
			return HaveSecretsBuff_;
		}
		set
		{
			HaveSecretsBuff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTeamSummary()
	{
	}

	[DebuggerNonUserCode]
	public ProTeamSummary(ProTeamSummary _1)
		: this()
	{
		Summary_ = ((_1.Summary_ != null) ? _1.Summary_.Clone() : null);
		ShowCharId_ = _1.ShowCharId_;
		WeaponId_ = _1.WeaponId_;
		WeaponGrade_ = _1.WeaponGrade_;
		HaveSecretsBuff_ = _1.HaveSecretsBuff_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeamSummary Clone()
	{
		return new ProTeamSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTeamSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeamSummary _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Summary, _1.Summary))
		{
			return false;
		}
		if (ShowCharId != _1.ShowCharId)
		{
			return false;
		}
		if (WeaponId != _1.WeaponId)
		{
			return false;
		}
		if (WeaponGrade != _1.WeaponGrade)
		{
			return false;
		}
		if (HaveSecretsBuff != _1.HaveSecretsBuff)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Summary_ != null)
		{
			num ^= Summary.GetHashCode();
		}
		if (ShowCharId != 0)
		{
			num ^= ShowCharId.GetHashCode();
		}
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (WeaponGrade != 0)
		{
			num ^= WeaponGrade.GetHashCode();
		}
		if (HaveSecretsBuff)
		{
			num ^= HaveSecretsBuff.GetHashCode();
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
		if (Summary_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Summary);
		}
		if (ShowCharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ShowCharId);
		}
		if (WeaponId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WeaponId);
		}
		if (WeaponGrade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(WeaponGrade);
		}
		if (HaveSecretsBuff)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(HaveSecretsBuff);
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
		if (Summary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Summary);
		}
		if (ShowCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowCharId);
		}
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (WeaponGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponGrade);
		}
		if (HaveSecretsBuff)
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
	public void MergeFrom(ProTeamSummary _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Summary_ != null)
		{
			if (Summary_ == null)
			{
				Summary_ = new ProUserSummary();
			}
			Summary.MergeFrom(_1.Summary);
		}
		if (_1.ShowCharId != 0)
		{
			ShowCharId = _1.ShowCharId;
		}
		if (_1.WeaponId != 0)
		{
			WeaponId = _1.WeaponId;
		}
		if (_1.WeaponGrade != 0)
		{
			WeaponGrade = _1.WeaponGrade;
		}
		if (_1.HaveSecretsBuff)
		{
			HaveSecretsBuff = _1.HaveSecretsBuff;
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
			case 10u:
				if (Summary_ == null)
				{
					Summary_ = new ProUserSummary();
				}
				_1.ReadMessage(Summary_);
				break;
			case 16u:
				ShowCharId = _1.ReadInt32();
				break;
			case 24u:
				WeaponId = _1.ReadInt32();
				break;
			case 32u:
				WeaponGrade = _1.ReadInt32();
				break;
			case 40u:
				HaveSecretsBuff = _1.ReadBool();
				break;
			}
		}
	}
}
