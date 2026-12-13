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
	public ProCTriditionalStyleLevelInfo(ProCTriditionalStyleLevelInfo _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		FirstPass_ = _1.FirstPass_;
		HisTopProps_ = _1.HisTopProps_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleLevelInfo Clone()
	{
		return new ProCTriditionalStyleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCTriditionalStyleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCTriditionalStyleLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (FirstPass != _1.FirstPass)
		{
			return false;
		}
		if (!HisTopProps_.Equals(_1.HisTopProps_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (FirstPass)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(FirstPass);
		}
		HisTopProps_.WriteTo(_1, _repeated_HisTopProps_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProCTriditionalStyleLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.FirstPass)
			{
				FirstPass = _1.FirstPass;
			}
			HisTopProps_.Add(_1.HisTopProps_);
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				FirstPass = _1.ReadBool();
				break;
			case 26u:
				HisTopProps_.AddEntriesFrom(_1, _repeated_HisTopProps_codec);
				break;
			}
		}
	}
}
