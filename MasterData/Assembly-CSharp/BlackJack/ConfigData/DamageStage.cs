using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class DamageStage : IMessage<DamageStage>, IMessage, IEquatable<DamageStage>, IDeepCloneable<DamageStage>
{
	private static readonly MessageParser<DamageStage> _parser = new MessageParser<DamageStage>(() => new DamageStage());

	private UnknownFieldSet _unknownFields;

	public const int DamageUpLimitFieldNumber = 1;

	private int DamageUpLimit_;

	public const int DamageLevelStateFieldNumber = 2;

	private string DamageLevelState_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<DamageStage> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(74);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DamageUpLimit
	{
		get
		{
			return DamageUpLimit_;
		}
		set
		{
			DamageUpLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DamageLevelState
	{
		get
		{
			return DamageLevelState_;
		}
		set
		{
			DamageLevelState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public DamageStage()
	{
	}

	[DebuggerNonUserCode]
	public DamageStage(DamageStage _1)
		: this()
	{
		DamageUpLimit_ = _1.DamageUpLimit_;
		DamageLevelState_ = _1.DamageLevelState_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DamageStage Clone()
	{
		return new DamageStage(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DamageStage);
	}

	[DebuggerNonUserCode]
	public bool Equals(DamageStage _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DamageUpLimit != _1.DamageUpLimit)
		{
			return false;
		}
		if (DamageLevelState != _1.DamageLevelState)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DamageUpLimit != 0)
		{
			num ^= DamageUpLimit.GetHashCode();
		}
		if (DamageLevelState.Length != 0)
		{
			num ^= DamageLevelState.GetHashCode();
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
		if (DamageUpLimit != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DamageUpLimit);
		}
		if (DamageLevelState.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(DamageLevelState);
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
		if (DamageUpLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageUpLimit);
		}
		if (DamageLevelState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DamageLevelState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DamageStage _1)
	{
		if (_1 != null)
		{
			if (_1.DamageUpLimit != 0)
			{
				DamageUpLimit = _1.DamageUpLimit;
			}
			if (_1.DamageLevelState.Length != 0)
			{
				DamageLevelState = _1.DamageLevelState;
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
				DamageUpLimit = _1.ReadInt32();
				break;
			case 18u:
				DamageLevelState = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
