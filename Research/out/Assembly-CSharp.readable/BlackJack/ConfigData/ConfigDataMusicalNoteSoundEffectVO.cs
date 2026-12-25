using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMusicalNoteSoundEffectVO : IMessage<ConfigDataMusicalNoteSoundEffectVO>, IMessage, IEquatable<ConfigDataMusicalNoteSoundEffectVO>, IDeepCloneable<ConfigDataMusicalNoteSoundEffectVO>
{
	private static readonly MessageParser<ConfigDataMusicalNoteSoundEffectVO> _parser = new MessageParser<ConfigDataMusicalNoteSoundEffectVO>(() => new ConfigDataMusicalNoteSoundEffectVO());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LeftFieldNumber = 3;

	private string Left_ = "";

	public const int RightFieldNumber = 4;

	private string Right_ = "";

	public const int PairFieldNumber = 5;

	private string Pair_ = "";

	public const int ComboLeftFieldNumber = 6;

	private string ComboLeft_ = "";

	public const int ComboRightFieldNumber = 7;

	private string ComboRight_ = "";

	public const int LeftLongDownFieldNumber = 8;

	private string LeftLongDown_ = "";

	public const int LeftLongUpFieldNumber = 9;

	private string LeftLongUp_ = "";

	public const int RightLongDownFieldNumber = 10;

	private string RightLongDown_ = "";

	public const int RightLongUpFieldNumber = 11;

	private string RightLongUp_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMusicalNoteSoundEffectVO> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMusicalNoteSoundEffectVOReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Left
	{
		get
		{
			return Left_;
		}
		set
		{
			Left_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Right
	{
		get
		{
			return Right_;
		}
		set
		{
			Right_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Pair
	{
		get
		{
			return Pair_;
		}
		set
		{
			Pair_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ComboLeft
	{
		get
		{
			return ComboLeft_;
		}
		set
		{
			ComboLeft_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ComboRight
	{
		get
		{
			return ComboRight_;
		}
		set
		{
			ComboRight_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LeftLongDown
	{
		get
		{
			return LeftLongDown_;
		}
		set
		{
			LeftLongDown_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LeftLongUp
	{
		get
		{
			return LeftLongUp_;
		}
		set
		{
			LeftLongUp_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RightLongDown
	{
		get
		{
			return RightLongDown_;
		}
		set
		{
			RightLongDown_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RightLongUp
	{
		get
		{
			return RightLongUp_;
		}
		set
		{
			RightLongUp_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteSoundEffectVO()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteSoundEffectVO(ConfigDataMusicalNoteSoundEffectVO p1)
		: this()
	{
		ID_ = p1.ID_;
		Left_ = p1.Left_;
		Right_ = p1.Right_;
		Pair_ = p1.Pair_;
		ComboLeft_ = p1.ComboLeft_;
		ComboRight_ = p1.ComboRight_;
		LeftLongDown_ = p1.LeftLongDown_;
		LeftLongUp_ = p1.LeftLongUp_;
		RightLongDown_ = p1.RightLongDown_;
		RightLongUp_ = p1.RightLongUp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteSoundEffectVO Clone()
	{
		return new ConfigDataMusicalNoteSoundEffectVO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMusicalNoteSoundEffectVO);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalNoteSoundEffectVO p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Left != p1.Left)
		{
			return false;
		}
		if (Right != p1.Right)
		{
			return false;
		}
		if (Pair != p1.Pair)
		{
			return false;
		}
		if (ComboLeft != p1.ComboLeft)
		{
			return false;
		}
		if (ComboRight != p1.ComboRight)
		{
			return false;
		}
		if (LeftLongDown != p1.LeftLongDown)
		{
			return false;
		}
		if (LeftLongUp != p1.LeftLongUp)
		{
			return false;
		}
		if (RightLongDown != p1.RightLongDown)
		{
			return false;
		}
		if (RightLongUp != p1.RightLongUp)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Left.Length != 0)
		{
			num ^= Left.GetHashCode();
		}
		if (Right.Length != 0)
		{
			num ^= Right.GetHashCode();
		}
		if (Pair.Length != 0)
		{
			num ^= Pair.GetHashCode();
		}
		if (ComboLeft.Length != 0)
		{
			num ^= ComboLeft.GetHashCode();
		}
		if (ComboRight.Length != 0)
		{
			num ^= ComboRight.GetHashCode();
		}
		if (LeftLongDown.Length != 0)
		{
			num ^= LeftLongDown.GetHashCode();
		}
		if (LeftLongUp.Length != 0)
		{
			num ^= LeftLongUp.GetHashCode();
		}
		if (RightLongDown.Length != 0)
		{
			num ^= RightLongDown.GetHashCode();
		}
		if (RightLongUp.Length != 0)
		{
			num ^= RightLongUp.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Left.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Left);
		}
		if (Right.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Right);
		}
		if (Pair.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Pair);
		}
		if (ComboLeft.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ComboLeft);
		}
		if (ComboRight.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ComboRight);
		}
		if (LeftLongDown.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(LeftLongDown);
		}
		if (LeftLongUp.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(LeftLongUp);
		}
		if (RightLongDown.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(RightLongDown);
		}
		if (RightLongUp.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(RightLongUp);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Left.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Left);
		}
		if (Right.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Right);
		}
		if (Pair.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Pair);
		}
		if (ComboLeft.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ComboLeft);
		}
		if (ComboRight.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ComboRight);
		}
		if (LeftLongDown.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LeftLongDown);
		}
		if (LeftLongUp.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LeftLongUp);
		}
		if (RightLongDown.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RightLongDown);
		}
		if (RightLongUp.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RightLongUp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMusicalNoteSoundEffectVO p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Left.Length != 0)
			{
				Left = p1.Left;
			}
			if (p1.Right.Length != 0)
			{
				Right = p1.Right;
			}
			if (p1.Pair.Length != 0)
			{
				Pair = p1.Pair;
			}
			if (p1.ComboLeft.Length != 0)
			{
				ComboLeft = p1.ComboLeft;
			}
			if (p1.ComboRight.Length != 0)
			{
				ComboRight = p1.ComboRight;
			}
			if (p1.LeftLongDown.Length != 0)
			{
				LeftLongDown = p1.LeftLongDown;
			}
			if (p1.LeftLongUp.Length != 0)
			{
				LeftLongUp = p1.LeftLongUp;
			}
			if (p1.RightLongDown.Length != 0)
			{
				RightLongDown = p1.RightLongDown;
			}
			if (p1.RightLongUp.Length != 0)
			{
				RightLongUp = p1.RightLongUp;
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
				ID = p1.ReadInt32();
				break;
			case 26u:
				Left = string.Intern(p1.ReadString());
				break;
			case 34u:
				Right = string.Intern(p1.ReadString());
				break;
			case 42u:
				Pair = string.Intern(p1.ReadString());
				break;
			case 50u:
				ComboLeft = string.Intern(p1.ReadString());
				break;
			case 58u:
				ComboRight = string.Intern(p1.ReadString());
				break;
			case 66u:
				LeftLongDown = string.Intern(p1.ReadString());
				break;
			case 74u:
				LeftLongUp = string.Intern(p1.ReadString());
				break;
			case 82u:
				RightLongDown = string.Intern(p1.ReadString());
				break;
			case 90u:
				RightLongUp = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
