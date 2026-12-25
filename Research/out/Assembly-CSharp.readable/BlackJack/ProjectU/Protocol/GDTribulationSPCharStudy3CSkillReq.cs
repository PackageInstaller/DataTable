using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationSPCharStudy3CSkillReq : IMessage<GDTribulationSPCharStudy3CSkillReq>, IMessage, IEquatable<GDTribulationSPCharStudy3CSkillReq>, IDeepCloneable<GDTribulationSPCharStudy3CSkillReq>
{
	private static readonly MessageParser<GDTribulationSPCharStudy3CSkillReq> _parser = new MessageParser<GDTribulationSPCharStudy3CSkillReq>(() => new GDTribulationSPCharStudy3CSkillReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SPCharIdFieldNumber = 3;

	private int SPCharId_;

	public const int SkillIdFieldNumber = 4;

	private int SkillId_;

	public const int IsActiveFieldNumber = 5;

	private bool IsActive_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationSPCharStudy3CSkillReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SPCharId
	{
		get
		{
			return SPCharId_;
		}
		set
		{
			SPCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsActive
	{
		get
		{
			return IsActive_;
		}
		set
		{
			IsActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharStudy3CSkillReq()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharStudy3CSkillReq(GDTribulationSPCharStudy3CSkillReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		SPCharId_ = p1.SPCharId_;
		SkillId_ = p1.SkillId_;
		IsActive_ = p1.IsActive_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharStudy3CSkillReq Clone()
	{
		return new GDTribulationSPCharStudy3CSkillReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationSPCharStudy3CSkillReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationSPCharStudy3CSkillReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (SPCharId != p1.SPCharId)
		{
			return false;
		}
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (IsActive != p1.IsActive)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (SPCharId != 0)
		{
			num ^= SPCharId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (SPCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SPCharId);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SkillId);
		}
		if (IsActive)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsActive);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (SPCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SPCharId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (IsActive)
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
	public void MergeFrom(GDTribulationSPCharStudy3CSkillReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.SPCharId != 0)
			{
				SPCharId = p1.SPCharId;
			}
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
			}
			if (p1.IsActive)
			{
				IsActive = p1.IsActive;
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
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				SPCharId = p1.ReadInt32();
				break;
			case 32u:
				SkillId = p1.ReadInt32();
				break;
			case 40u:
				IsActive = p1.ReadBool();
				break;
			}
		}
	}
}
