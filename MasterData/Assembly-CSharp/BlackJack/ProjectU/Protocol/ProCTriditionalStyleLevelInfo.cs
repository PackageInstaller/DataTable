using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCTriditionalStyleLevelInfo : IMessage<ProCTriditionalStyleLevelInfo>, IMessage, IEquatable<ProCTriditionalStyleLevelInfo>, IDeepCloneable<ProCTriditionalStyleLevelInfo>
{
	private static readonly MessageParser<ProCTriditionalStyleLevelInfo> _parser = new MessageParser<ProCTriditionalStyleLevelInfo>(() => new ProCTriditionalStyleLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int FirstPassFieldNumber = 2;

	private bool FirstPass_;

	public const int HisTopPropsFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_HisTopProps_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> HisTopProps_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCTriditionalStyleLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CTriditionalStyleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FirstPass
	{
		get
		{
			return FirstPass_;
		}
		set
		{
			FirstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> HisTopProps => HisTopProps_;

	[DebuggerNonUserCode]
	public ProCTriditionalStyleLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleLevelInfo(ProCTriditionalStyleLevelInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		FirstPass_ = p1.FirstPass_;
		HisTopProps_ = p1.HisTopProps_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleLevelInfo Clone()
	{
		return new ProCTriditionalStyleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCTriditionalStyleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCTriditionalStyleLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (FirstPass != p1.FirstPass)
		{
			return false;
		}
		if (!HisTopProps_.Equals(p1.HisTopProps_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (FirstPass)
		{
			num ^= FirstPass.GetHashCode();
		}
		num ^= HisTopProps_.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (FirstPass)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(FirstPass);
		}
		HisTopProps_.WriteTo(p1, _repeated_HisTopProps_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (FirstPass)
		{
			num += 2;
		}
		num += HisTopProps_.CalculateSize(_repeated_HisTopProps_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCTriditionalStyleLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.FirstPass)
			{
				FirstPass = p1.FirstPass;
			}
			HisTopProps_.Add(p1.HisTopProps_);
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				FirstPass = p1.ReadBool();
				break;
			case 26u:
				HisTopProps_.AddEntriesFrom(p1, _repeated_HisTopProps_codec);
				break;
			}
		}
	}
}
