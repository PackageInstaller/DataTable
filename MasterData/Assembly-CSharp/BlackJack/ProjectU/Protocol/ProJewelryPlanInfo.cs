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
	public ProJewelryPlanInfo(ProJewelryPlanInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		Index_ = _1.Index_;
		Name_ = _1.Name_;
		JewelryIds_ = _1.JewelryIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJewelryPlanInfo Clone()
	{
		return new ProJewelryPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProJewelryPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJewelryPlanInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (!JewelryIds_.Equals(_1.JewelryIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		JewelryIds_.WriteTo(_1, _repeated_JewelryIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProJewelryPlanInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			JewelryIds_.Add(_1.JewelryIds_);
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			case 26u:
				Name = _1.ReadString();
				break;
			case 32u:
			case 34u:
				JewelryIds_.AddEntriesFrom(_1, _repeated_JewelryIds_codec);
				break;
			}
		}
	}
}
