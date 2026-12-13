using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWeaponOutSideEnhanceInfo : IMessage<ProWeaponOutSideEnhanceInfo>, IMessage, IEquatable<ProWeaponOutSideEnhanceInfo>, IDeepCloneable<ProWeaponOutSideEnhanceInfo>
{
	private static readonly MessageParser<ProWeaponOutSideEnhanceInfo> _parser = new MessageParser<ProWeaponOutSideEnhanceInfo>(() => new ProWeaponOutSideEnhanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int SourceFieldNumber = 1;

	private int Source_;

	public const int SourceExtInfoFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_SourceExtInfo_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> SourceExtInfo_ = new RepeatedField<ProDictionary>();

	public const int BufIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> BufIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProWeaponOutSideEnhanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Source
	{
		get
		{
			return Source_;
		}
		set
		{
			Source_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> SourceExtInfo => SourceExtInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public ProWeaponOutSideEnhanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWeaponOutSideEnhanceInfo(ProWeaponOutSideEnhanceInfo _1)
		: this()
	{
		Source_ = _1.Source_;
		SourceExtInfo_ = _1.SourceExtInfo_.Clone();
		BufIds_ = _1.BufIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWeaponOutSideEnhanceInfo Clone()
	{
		return new ProWeaponOutSideEnhanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWeaponOutSideEnhanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWeaponOutSideEnhanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Source != _1.Source)
		{
			return false;
		}
		if (!SourceExtInfo_.Equals(_1.SourceExtInfo_))
		{
			return false;
		}
		if (!BufIds_.Equals(_1.BufIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Source != 0)
		{
			num ^= Source.GetHashCode();
		}
		num ^= SourceExtInfo_.GetHashCode();
		num ^= BufIds_.GetHashCode();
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
		if (Source != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Source);
		}
		SourceExtInfo_.WriteTo(_1, _repeated_SourceExtInfo_codec);
		BufIds_.WriteTo(_1, _repeated_BufIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Source != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Source);
		}
		num += SourceExtInfo_.CalculateSize(_repeated_SourceExtInfo_codec);
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWeaponOutSideEnhanceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Source != 0)
			{
				Source = _1.Source;
			}
			SourceExtInfo_.Add(_1.SourceExtInfo_);
			BufIds_.Add(_1.BufIds_);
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
				Source = _1.ReadInt32();
				break;
			case 18u:
				SourceExtInfo_.AddEntriesFrom(_1, _repeated_SourceExtInfo_codec);
				break;
			case 24u:
			case 26u:
				BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
				break;
			}
		}
	}
}
