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
	public ConfigDataMusicalNoteSoundEffectVO(ConfigDataMusicalNoteSoundEffectVO _1)
		: this()
	{
		ID_ = _1.ID_;
		Left_ = _1.Left_;
		Right_ = _1.Right_;
		Pair_ = _1.Pair_;
		ComboLeft_ = _1.ComboLeft_;
		ComboRight_ = _1.ComboRight_;
		LeftLongDown_ = _1.LeftLongDown_;
		LeftLongUp_ = _1.LeftLongUp_;
		RightLongDown_ = _1.RightLongDown_;
		RightLongUp_ = _1.RightLongUp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteSoundEffectVO Clone()
	{
		return new ConfigDataMusicalNoteSoundEffectVO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMusicalNoteSoundEffectVO);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalNoteSoundEffectVO _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Left != _1.Left)
		{
			return false;
		}
		if (Right != _1.Right)
		{
			return false;
		}
		if (Pair != _1.Pair)
		{
			return false;
		}
		if (ComboLeft != _1.ComboLeft)
		{
			return false;
		}
		if (ComboRight != _1.ComboRight)
		{
			return false;
		}
		if (LeftLongDown != _1.LeftLongDown)
		{
			return false;
		}
		if (LeftLongUp != _1.LeftLongUp)
		{
			return false;
		}
		if (RightLongDown != _1.RightLongDown)
		{
			return false;
		}
		if (RightLongUp != _1.RightLongUp)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Left.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Left);
		}
		if (Right.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Right);
		}
		if (Pair.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Pair);
		}
		if (ComboLeft.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ComboLeft);
		}
		if (ComboRight.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ComboRight);
		}
		if (LeftLongDown.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(LeftLongDown);
		}
		if (LeftLongUp.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(LeftLongUp);
		}
		if (RightLongDown.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(RightLongDown);
		}
		if (RightLongUp.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(RightLongUp);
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
	public void MergeFrom(ConfigDataMusicalNoteSoundEffectVO _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Left.Length != 0)
			{
				Left = _1.Left;
			}
			if (_1.Right.Length != 0)
			{
				Right = _1.Right;
			}
			if (_1.Pair.Length != 0)
			{
				Pair = _1.Pair;
			}
			if (_1.ComboLeft.Length != 0)
			{
				ComboLeft = _1.ComboLeft;
			}
			if (_1.ComboRight.Length != 0)
			{
				ComboRight = _1.ComboRight;
			}
			if (_1.LeftLongDown.Length != 0)
			{
				LeftLongDown = _1.LeftLongDown;
			}
			if (_1.LeftLongUp.Length != 0)
			{
				LeftLongUp = _1.LeftLongUp;
			}
			if (_1.RightLongDown.Length != 0)
			{
				RightLongDown = _1.RightLongDown;
			}
			if (_1.RightLongUp.Length != 0)
			{
				RightLongUp = _1.RightLongUp;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				Left = string.Intern(_1.ReadString());
				break;
			case 34u:
				Right = string.Intern(_1.ReadString());
				break;
			case 42u:
				Pair = string.Intern(_1.ReadString());
				break;
			case 50u:
				ComboLeft = string.Intern(_1.ReadString());
				break;
			case 58u:
				ComboRight = string.Intern(_1.ReadString());
				break;
			case 66u:
				LeftLongDown = string.Intern(_1.ReadString());
				break;
			case 74u:
				LeftLongUp = string.Intern(_1.ReadString());
				break;
			case 82u:
				RightLongDown = string.Intern(_1.ReadString());
				break;
			case 90u:
				RightLongUp = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
