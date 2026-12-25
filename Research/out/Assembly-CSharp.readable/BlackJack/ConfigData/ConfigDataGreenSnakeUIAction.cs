using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGreenSnakeUIAction : IMessage<ConfigDataGreenSnakeUIAction>, IMessage, IEquatable<ConfigDataGreenSnakeUIAction>, IDeepCloneable<ConfigDataGreenSnakeUIAction>
{
	private static readonly MessageParser<ConfigDataGreenSnakeUIAction> _parser = new MessageParser<ConfigDataGreenSnakeUIAction>(() => new ConfigDataGreenSnakeUIAction());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BgAnimationFieldNumber = 3;

	private string BgAnimation_ = "";

	public const int FontAnimationFieldNumber = 4;

	private string FontAnimation_ = "";

	public const int LeftActorResFieldNumber = 5;

	private string LeftActorRes_ = "";

	public const int RightActorResFieldNumber = 6;

	private string RightActorRes_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGreenSnakeUIAction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGreenSnakeUIActionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BgAnimation
	{
		get
		{
			return BgAnimation_;
		}
		set
		{
			BgAnimation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FontAnimation
	{
		get
		{
			return FontAnimation_;
		}
		set
		{
			FontAnimation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LeftActorRes
	{
		get
		{
			return LeftActorRes_;
		}
		set
		{
			LeftActorRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RightActorRes
	{
		get
		{
			return RightActorRes_;
		}
		set
		{
			RightActorRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGreenSnakeUIAction()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGreenSnakeUIAction(ConfigDataGreenSnakeUIAction p1)
		: this()
	{
		ID_ = p1.ID_;
		BgAnimation_ = p1.BgAnimation_;
		FontAnimation_ = p1.FontAnimation_;
		LeftActorRes_ = p1.LeftActorRes_;
		RightActorRes_ = p1.RightActorRes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGreenSnakeUIAction Clone()
	{
		return new ConfigDataGreenSnakeUIAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGreenSnakeUIAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGreenSnakeUIAction p1)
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
		if (BgAnimation != p1.BgAnimation)
		{
			return false;
		}
		if (FontAnimation != p1.FontAnimation)
		{
			return false;
		}
		if (LeftActorRes != p1.LeftActorRes)
		{
			return false;
		}
		if (RightActorRes != p1.RightActorRes)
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
		if (BgAnimation.Length != 0)
		{
			num ^= BgAnimation.GetHashCode();
		}
		if (FontAnimation.Length != 0)
		{
			num ^= FontAnimation.GetHashCode();
		}
		if (LeftActorRes.Length != 0)
		{
			num ^= LeftActorRes.GetHashCode();
		}
		if (RightActorRes.Length != 0)
		{
			num ^= RightActorRes.GetHashCode();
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
		if (BgAnimation.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(BgAnimation);
		}
		if (FontAnimation.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(FontAnimation);
		}
		if (LeftActorRes.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(LeftActorRes);
		}
		if (RightActorRes.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(RightActorRes);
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
		if (BgAnimation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BgAnimation);
		}
		if (FontAnimation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FontAnimation);
		}
		if (LeftActorRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LeftActorRes);
		}
		if (RightActorRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RightActorRes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGreenSnakeUIAction p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BgAnimation.Length != 0)
			{
				BgAnimation = p1.BgAnimation;
			}
			if (p1.FontAnimation.Length != 0)
			{
				FontAnimation = p1.FontAnimation;
			}
			if (p1.LeftActorRes.Length != 0)
			{
				LeftActorRes = p1.LeftActorRes;
			}
			if (p1.RightActorRes.Length != 0)
			{
				RightActorRes = p1.RightActorRes;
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
				BgAnimation = string.Intern(p1.ReadString());
				break;
			case 34u:
				FontAnimation = string.Intern(p1.ReadString());
				break;
			case 42u:
				LeftActorRes = string.Intern(p1.ReadString());
				break;
			case 50u:
				RightActorRes = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
