using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class CombatCmdAttack : IMessage<CombatCmdAttack>, IMessage, IEquatable<CombatCmdAttack>, IDeepCloneable<CombatCmdAttack>
{
	private static readonly MessageParser<CombatCmdAttack> _parser = new MessageParser<CombatCmdAttack>(() => new CombatCmdAttack());

	private UnknownFieldSet _unknownFields;

	public const int SkillActionIdFieldNumber = 1;

	private int skillActionId_;

	public const int TargetFieldNumber = 2;

	private uint target_;

	public const int HitBoxPathFieldNumber = 3;

	private string hitBoxPath_ = "";

	public const int RefDirFieldNumber = 4;

	private Vector3 refDir_;

	[DebuggerNonUserCode]
	public static MessageParser<CombatCmdAttack> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SkillActionId
	{
		get
		{
			return skillActionId_;
		}
		set
		{
			skillActionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint Target
	{
		get
		{
			return target_;
		}
		set
		{
			target_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HitBoxPath
	{
		get
		{
			return hitBoxPath_;
		}
		set
		{
			hitBoxPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public Vector3 RefDir
	{
		get
		{
			return refDir_;
		}
		set
		{
			refDir_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdAttack()
	{
	}

	[DebuggerNonUserCode]
	public CombatCmdAttack(CombatCmdAttack other)
		: this()
	{
		skillActionId_ = other.skillActionId_;
		target_ = other.target_;
		hitBoxPath_ = other.hitBoxPath_;
		refDir_ = ((other.refDir_ != null) ? other.refDir_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CombatCmdAttack Clone()
	{
		return new CombatCmdAttack(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CombatCmdAttack);
	}

	[DebuggerNonUserCode]
	public bool Equals(CombatCmdAttack other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkillActionId != other.SkillActionId)
		{
			return false;
		}
		if (Target != other.Target)
		{
			return false;
		}
		if (HitBoxPath != other.HitBoxPath)
		{
			return false;
		}
		if (!object.Equals(RefDir, other.RefDir))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SkillActionId != 0)
		{
			num ^= SkillActionId.GetHashCode();
		}
		if (Target != 0)
		{
			num ^= Target.GetHashCode();
		}
		if (HitBoxPath.Length != 0)
		{
			num ^= HitBoxPath.GetHashCode();
		}
		if (refDir_ != null)
		{
			num ^= RefDir.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (SkillActionId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SkillActionId);
		}
		if (Target != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Target);
		}
		if (HitBoxPath.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(HitBoxPath);
		}
		if (refDir_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(RefDir);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SkillActionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillActionId);
		}
		if (Target != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Target);
		}
		if (HitBoxPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HitBoxPath);
		}
		if (refDir_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RefDir);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CombatCmdAttack other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SkillActionId != 0)
		{
			SkillActionId = other.SkillActionId;
		}
		if (other.Target != 0)
		{
			Target = other.Target;
		}
		if (other.HitBoxPath.Length != 0)
		{
			HitBoxPath = other.HitBoxPath;
		}
		if (other.refDir_ != null)
		{
			if (refDir_ == null)
			{
				RefDir = new Vector3();
			}
			RefDir.MergeFrom(other.RefDir);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				SkillActionId = input.ReadInt32();
				break;
			case 16u:
				Target = input.ReadUInt32();
				break;
			case 26u:
				HitBoxPath = input.ReadString();
				break;
			case 34u:
				if (refDir_ == null)
				{
					RefDir = new Vector3();
				}
				input.ReadMessage(RefDir);
				break;
			}
		}
	}
}
