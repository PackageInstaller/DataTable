using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouOpenedCardPackInfo : IMessage<ProXiyouOpenedCardPackInfo>, IMessage, IEquatable<ProXiyouOpenedCardPackInfo>, IDeepCloneable<ProXiyouOpenedCardPackInfo>
{
	private static readonly MessageParser<ProXiyouOpenedCardPackInfo> _parser = new MessageParser<ProXiyouOpenedCardPackInfo>(() => new ProXiyouOpenedCardPackInfo());

	private UnknownFieldSet _unknownFields;

	public const int PackIdFieldNumber = 1;

	private int PackId_;

	public const int SelectCountFieldNumber = 2;

	private int SelectCount_;

	public const int PackCardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PackCards_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PackCards_ = new RepeatedField<int>();

	public const int IsLuckyFieldNumber = 4;

	private bool IsLucky_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouOpenedCardPackInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(371);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PackId
	{
		get
		{
			return PackId_;
		}
		set
		{
			PackId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectCount
	{
		get
		{
			return SelectCount_;
		}
		set
		{
			SelectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PackCards => PackCards_;

	[DebuggerNonUserCode]
	public bool IsLucky
	{
		get
		{
			return IsLucky_;
		}
		set
		{
			IsLucky_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouOpenedCardPackInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouOpenedCardPackInfo(ProXiyouOpenedCardPackInfo p1)
		: this()
	{
		PackId_ = p1.PackId_;
		SelectCount_ = p1.SelectCount_;
		PackCards_ = p1.PackCards_.Clone();
		IsLucky_ = p1.IsLucky_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouOpenedCardPackInfo Clone()
	{
		return new ProXiyouOpenedCardPackInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouOpenedCardPackInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouOpenedCardPackInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PackId != p1.PackId)
		{
			return false;
		}
		if (SelectCount != p1.SelectCount)
		{
			return false;
		}
		if (!PackCards_.Equals(p1.PackCards_))
		{
			return false;
		}
		if (IsLucky != p1.IsLucky)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PackId != 0)
		{
			num ^= PackId.GetHashCode();
		}
		if (SelectCount != 0)
		{
			num ^= SelectCount.GetHashCode();
		}
		num ^= PackCards_.GetHashCode();
		if (IsLucky)
		{
			num ^= IsLucky.GetHashCode();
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
		if (PackId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PackId);
		}
		if (SelectCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SelectCount);
		}
		PackCards_.WriteTo(p1, _repeated_PackCards_codec);
		if (IsLucky)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsLucky);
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
		if (PackId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PackId);
		}
		if (SelectCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCount);
		}
		num += PackCards_.CalculateSize(_repeated_PackCards_codec);
		if (IsLucky)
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
	public void MergeFrom(ProXiyouOpenedCardPackInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PackId != 0)
			{
				PackId = p1.PackId;
			}
			if (p1.SelectCount != 0)
			{
				SelectCount = p1.SelectCount;
			}
			PackCards_.Add(p1.PackCards_);
			if (p1.IsLucky)
			{
				IsLucky = p1.IsLucky;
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
			case 8u:
				PackId = p1.ReadInt32();
				break;
			case 16u:
				SelectCount = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				PackCards_.AddEntriesFrom(p1, _repeated_PackCards_codec);
				break;
			case 32u:
				IsLucky = p1.ReadBool();
				break;
			}
		}
	}
}
