using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldGridInfo : IMessage<ProMajorBattleFieldGridInfo>, IMessage, IEquatable<ProMajorBattleFieldGridInfo>, IDeepCloneable<ProMajorBattleFieldGridInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldGridInfo> _parser = new MessageParser<ProMajorBattleFieldGridInfo>(() => new ProMajorBattleFieldGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int GridIdFieldNumber = 1;

	private int GridId_;

	public const int OwnerFieldNumber = 2;

	private int Owner_;

	public const int BattleSceneOverrideConfIdFieldNumber = 3;

	private int BattleSceneOverrideConfId_;

	public const int StaticEffectIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_StaticEffectIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> StaticEffectIds_ = new RepeatedField<int>();

	public const int DynamicEffectsFieldNumber = 5;

	private static readonly FieldCodec<ProMajorBattleFieldGridEffectStateInfo> _repeated_DynamicEffects_codec = FieldCodec.ForMessage(42u, ProMajorBattleFieldGridEffectStateInfo.Parser);

	private readonly RepeatedField<ProMajorBattleFieldGridEffectStateInfo> DynamicEffects_ = new RepeatedField<ProMajorBattleFieldGridEffectStateInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GridId
	{
		get
		{
			return GridId_;
		}
		set
		{
			GridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Owner
	{
		get
		{
			return Owner_;
		}
		set
		{
			Owner_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneOverrideConfId
	{
		get
		{
			return BattleSceneOverrideConfId_;
		}
		set
		{
			BattleSceneOverrideConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> StaticEffectIds => StaticEffectIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProMajorBattleFieldGridEffectStateInfo> DynamicEffects => DynamicEffects_;

	[DebuggerNonUserCode]
	public ProMajorBattleFieldGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldGridInfo(ProMajorBattleFieldGridInfo p1)
		: this()
	{
		GridId_ = p1.GridId_;
		Owner_ = p1.Owner_;
		BattleSceneOverrideConfId_ = p1.BattleSceneOverrideConfId_;
		StaticEffectIds_ = p1.StaticEffectIds_.Clone();
		DynamicEffects_ = p1.DynamicEffects_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldGridInfo Clone()
	{
		return new ProMajorBattleFieldGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldGridInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GridId != p1.GridId)
		{
			return false;
		}
		if (Owner != p1.Owner)
		{
			return false;
		}
		if (BattleSceneOverrideConfId != p1.BattleSceneOverrideConfId)
		{
			return false;
		}
		if (!StaticEffectIds_.Equals(p1.StaticEffectIds_))
		{
			return false;
		}
		if (!DynamicEffects_.Equals(p1.DynamicEffects_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GridId != 0)
		{
			num ^= GridId.GetHashCode();
		}
		if (Owner != 0)
		{
			num ^= Owner.GetHashCode();
		}
		if (BattleSceneOverrideConfId != 0)
		{
			num ^= BattleSceneOverrideConfId.GetHashCode();
		}
		num ^= StaticEffectIds_.GetHashCode();
		num ^= DynamicEffects_.GetHashCode();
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
		if (GridId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GridId);
		}
		if (Owner != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Owner);
		}
		if (BattleSceneOverrideConfId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneOverrideConfId);
		}
		StaticEffectIds_.WriteTo(p1, _repeated_StaticEffectIds_codec);
		DynamicEffects_.WriteTo(p1, _repeated_DynamicEffects_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridId);
		}
		if (Owner != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Owner);
		}
		if (BattleSceneOverrideConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneOverrideConfId);
		}
		num += StaticEffectIds_.CalculateSize(_repeated_StaticEffectIds_codec);
		num += DynamicEffects_.CalculateSize(_repeated_DynamicEffects_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMajorBattleFieldGridInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GridId != 0)
			{
				GridId = p1.GridId;
			}
			if (p1.Owner != 0)
			{
				Owner = p1.Owner;
			}
			if (p1.BattleSceneOverrideConfId != 0)
			{
				BattleSceneOverrideConfId = p1.BattleSceneOverrideConfId;
			}
			StaticEffectIds_.Add(p1.StaticEffectIds_);
			DynamicEffects_.Add(p1.DynamicEffects_);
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
				GridId = p1.ReadInt32();
				break;
			case 16u:
				Owner = p1.ReadInt32();
				break;
			case 24u:
				BattleSceneOverrideConfId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				StaticEffectIds_.AddEntriesFrom(p1, _repeated_StaticEffectIds_codec);
				break;
			case 42u:
				DynamicEffects_.AddEntriesFrom(p1, _repeated_DynamicEffects_codec);
				break;
			}
		}
	}
}
