using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProJewelryPlanInfo : IMessage<ProJewelryPlanInfo>, IMessage, IEquatable<ProJewelryPlanInfo>, IDeepCloneable<ProJewelryPlanInfo>
{
	private static readonly MessageParser<ProJewelryPlanInfo> _parser = new MessageParser<ProJewelryPlanInfo>(() => new ProJewelryPlanInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int JewelryIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_JewelryIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> JewelryIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProJewelryPlanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(321);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> JewelryIds => JewelryIds_;

	[DebuggerNonUserCode]
	public ProJewelryPlanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProJewelryPlanInfo(ProJewelryPlanInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Index_ = p1.Index_;
		Name_ = p1.Name_;
		JewelryIds_ = p1.JewelryIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJewelryPlanInfo Clone()
	{
		return new ProJewelryPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProJewelryPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJewelryPlanInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (!JewelryIds_.Equals(p1.JewelryIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= JewelryIds_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		JewelryIds_.WriteTo(p1, _repeated_JewelryIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += JewelryIds_.CalculateSize(_repeated_JewelryIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProJewelryPlanInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			JewelryIds_.Add(p1.JewelryIds_);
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			case 26u:
				Name = p1.ReadString();
				break;
			case 32u:
			case 34u:
				JewelryIds_.AddEntriesFrom(p1, _repeated_JewelryIds_codec);
				break;
			}
		}
	}
}
