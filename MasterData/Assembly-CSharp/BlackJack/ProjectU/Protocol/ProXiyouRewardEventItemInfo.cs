using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouRewardEventItemInfo : IMessage<ProXiyouRewardEventItemInfo>, IMessage, IEquatable<ProXiyouRewardEventItemInfo>, IDeepCloneable<ProXiyouRewardEventItemInfo>
{
	private static readonly MessageParser<ProXiyouRewardEventItemInfo> _parser = new MessageParser<ProXiyouRewardEventItemInfo>(() => new ProXiyouRewardEventItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private int Type_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int RelicsFieldNumber = 4;

	private static readonly FieldCodec<ProXiyouRelicInfo> _repeated_Relics_codec = FieldCodec.ForMessage(34u, ProXiyouRelicInfo.Parser);

	private readonly RepeatedField<ProXiyouRelicInfo> Relics_ = new RepeatedField<ProXiyouRelicInfo>();

	public const int IsSelectFieldNumber = 5;

	private bool IsSelect_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouRewardEventItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(364);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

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
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouRelicInfo> Relics => Relics_;

	[DebuggerNonUserCode]
	public bool IsSelect
	{
		get
		{
			return IsSelect_;
		}
		set
		{
			IsSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouRewardEventItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouRewardEventItemInfo(ProXiyouRewardEventItemInfo _1)
		: this()
	{
		Type_ = _1.Type_;
		Id_ = _1.Id_;
		Count_ = _1.Count_;
		Relics_ = _1.Relics_.Clone();
		IsSelect_ = _1.IsSelect_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouRewardEventItemInfo Clone()
	{
		return new ProXiyouRewardEventItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouRewardEventItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouRewardEventItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (!Relics_.Equals(_1.Relics_))
		{
			return false;
		}
		if (IsSelect != _1.IsSelect)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= Relics_.GetHashCode();
		if (IsSelect)
		{
			num ^= IsSelect.GetHashCode();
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
		if (Type != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Type);
		}
		if (Id != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Id);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Count);
		}
		Relics_.WriteTo(_1, _repeated_Relics_codec);
		if (IsSelect)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsSelect);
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
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += Relics_.CalculateSize(_repeated_Relics_codec);
		if (IsSelect)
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
	public void MergeFrom(ProXiyouRewardEventItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Type != 0)
			{
				Type = _1.Type;
			}
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			Relics_.Add(_1.Relics_);
			if (_1.IsSelect)
			{
				IsSelect = _1.IsSelect;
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
				Type = _1.ReadInt32();
				break;
			case 16u:
				Id = _1.ReadInt32();
				break;
			case 24u:
				Count = _1.ReadInt32();
				break;
			case 34u:
				Relics_.AddEntriesFrom(_1, _repeated_Relics_codec);
				break;
			case 40u:
				IsSelect = _1.ReadBool();
				break;
			}
		}
	}
}
