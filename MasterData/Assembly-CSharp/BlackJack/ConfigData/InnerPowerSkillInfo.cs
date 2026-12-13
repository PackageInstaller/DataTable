using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class InnerPowerSkillInfo : IMessage<InnerPowerSkillInfo>, IMessage, IEquatable<InnerPowerSkillInfo>, IDeepCloneable<InnerPowerSkillInfo>
{
	private static readonly MessageParser<InnerPowerSkillInfo> _parser = new MessageParser<InnerPowerSkillInfo>(() => new InnerPowerSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int IsActiveFieldNumber = 2;

	private bool IsActive_;

	public const int MainFieldNumber = 3;

	private int Main_;

	public const int S1FieldNumber = 4;

	private int S1_;

	public const int S2FieldNumber = 5;

	private int S2_;

	[DebuggerNonUserCode]
	public static MessageParser<InnerPowerSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(123);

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
	public int Main
	{
		get
		{
			return Main_;
		}
		set
		{
			Main_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int S1
	{
		get
		{
			return S1_;
		}
		set
		{
			S1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int S2
	{
		get
		{
			return S2_;
		}
		set
		{
			S2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InnerPowerSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public InnerPowerSkillInfo(InnerPowerSkillInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		IsActive_ = _1.IsActive_;
		Main_ = _1.Main_;
		S1_ = _1.S1_;
		S2_ = _1.S2_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public InnerPowerSkillInfo Clone()
	{
		return new InnerPowerSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as InnerPowerSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(InnerPowerSkillInfo _1)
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
		if (IsActive != _1.IsActive)
		{
			return false;
		}
		if (Main != _1.Main)
		{
			return false;
		}
		if (S1 != _1.S1)
		{
			return false;
		}
		if (S2 != _1.S2)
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
		if (IsActive)
		{
			num ^= IsActive.GetHashCode();
		}
		if (Main != 0)
		{
			num ^= Main.GetHashCode();
		}
		if (S1 != 0)
		{
			num ^= S1.GetHashCode();
		}
		if (S2 != 0)
		{
			num ^= S2.GetHashCode();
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
		if (IsActive)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsActive);
		}
		if (Main != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Main);
		}
		if (S1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(S1);
		}
		if (S2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(S2);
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
		if (IsActive)
		{
			num += 2;
		}
		if (Main != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Main);
		}
		if (S1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(S1);
		}
		if (S2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(S2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(InnerPowerSkillInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.IsActive)
			{
				IsActive = _1.IsActive;
			}
			if (_1.Main != 0)
			{
				Main = _1.Main;
			}
			if (_1.S1 != 0)
			{
				S1 = _1.S1;
			}
			if (_1.S2 != 0)
			{
				S2 = _1.S2;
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
				IsActive = _1.ReadBool();
				break;
			case 24u:
				Main = _1.ReadInt32();
				break;
			case 32u:
				S1 = _1.ReadInt32();
				break;
			case 40u:
				S2 = _1.ReadInt32();
				break;
			}
		}
	}
}
