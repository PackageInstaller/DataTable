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
	public ProTeamSummary(ProTeamSummary p1)
		: this()
	{
		Summary_ = ((p1.Summary_ != null) ? p1.Summary_.Clone() : null);
		ShowCharId_ = p1.ShowCharId_;
		WeaponId_ = p1.WeaponId_;
		WeaponGrade_ = p1.WeaponGrade_;
		HaveSecretsBuff_ = p1.HaveSecretsBuff_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeamSummary Clone()
	{
		return new ProTeamSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTeamSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeamSummary p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Summary, p1.Summary))
		{
			return false;
		}
		if (ShowCharId != p1.ShowCharId)
		{
			return false;
		}
		if (WeaponId != p1.WeaponId)
		{
			return false;
		}
		if (WeaponGrade != p1.WeaponGrade)
		{
			return false;
		}
		if (HaveSecretsBuff != p1.HaveSecretsBuff)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Summary_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Summary);
		}
		if (ShowCharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ShowCharId);
		}
		if (WeaponId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WeaponId);
		}
		if (WeaponGrade != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WeaponGrade);
		}
		if (HaveSecretsBuff)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(HaveSecretsBuff);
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
	public void MergeFrom(ProTeamSummary p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Summary_ != null)
		{
			if (Summary_ == null)
			{
				Summary_ = new ProUserSummary();
			}
			Summary.MergeFrom(p1.Summary);
		}
		if (p1.ShowCharId != 0)
		{
			ShowCharId = p1.ShowCharId;
		}
		if (p1.WeaponId != 0)
		{
			WeaponId = p1.WeaponId;
		}
		if (p1.WeaponGrade != 0)
		{
			WeaponGrade = p1.WeaponGrade;
		}
		if (p1.HaveSecretsBuff)
		{
			HaveSecretsBuff = p1.HaveSecretsBuff;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (Summary_ == null)
				{
					Summary_ = new ProUserSummary();
				}
				p1.ReadMessage(Summary_);
				break;
			case 16u:
				ShowCharId = p1.ReadInt32();
				break;
			case 24u:
				WeaponId = p1.ReadInt32();
				break;
			case 32u:
				WeaponGrade = p1.ReadInt32();
				break;
			case 40u:
				HaveSecretsBuff = p1.ReadBool();
				break;
			}
		}
	}
}
