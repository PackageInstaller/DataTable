using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulAddExpAck : IMessage<SoulAddExpAck>, IMessage, IEquatable<SoulAddExpAck>, IDeepCloneable<SoulAddExpAck>
{
	private static readonly MessageParser<SoulAddExpAck> _parser = new MessageParser<SoulAddExpAck>(() => new SoulAddExpAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PrincipalSoulFieldNumber = 2;

	private ProBagItemInfo PrincipalSoul_;

	public const int CommonMaterialsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CommonMaterials_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CommonMaterials_ = new RepeatedField<ProBagItemInfo>();

	public const int SoulMaterialInstanceIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_SoulMaterialInstanceIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> SoulMaterialInstanceIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulAddExpAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo PrincipalSoul
	{
		get
		{
			return PrincipalSoul_;
		}
		set
		{
			PrincipalSoul_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CommonMaterials => CommonMaterials_;

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulMaterialInstanceIds => SoulMaterialInstanceIds_;

	[DebuggerNonUserCode]
	public SoulAddExpAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulAddExpAck(SoulAddExpAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PrincipalSoul_ = ((_1.PrincipalSoul_ != null) ? _1.PrincipalSoul_.Clone() : null);
		CommonMaterials_ = _1.CommonMaterials_.Clone();
		SoulMaterialInstanceIds_ = _1.SoulMaterialInstanceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulAddExpAck Clone()
	{
		return new SoulAddExpAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulAddExpAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulAddExpAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(PrincipalSoul, _1.PrincipalSoul))
		{
			return false;
		}
		if (!CommonMaterials_.Equals(_1.CommonMaterials_))
		{
			return false;
		}
		if (!SoulMaterialInstanceIds_.Equals(_1.SoulMaterialInstanceIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (PrincipalSoul_ != null)
		{
			num ^= PrincipalSoul.GetHashCode();
		}
		num ^= CommonMaterials_.GetHashCode();
		num ^= SoulMaterialInstanceIds_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (PrincipalSoul_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(PrincipalSoul);
		}
		CommonMaterials_.WriteTo(_1, _repeated_CommonMaterials_codec);
		SoulMaterialInstanceIds_.WriteTo(_1, _repeated_SoulMaterialInstanceIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (PrincipalSoul_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PrincipalSoul);
		}
		num += CommonMaterials_.CalculateSize(_repeated_CommonMaterials_codec);
		num += SoulMaterialInstanceIds_.CalculateSize(_repeated_SoulMaterialInstanceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulAddExpAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.PrincipalSoul_ != null)
		{
			if (PrincipalSoul_ == null)
			{
				PrincipalSoul_ = new ProBagItemInfo();
			}
			PrincipalSoul.MergeFrom(_1.PrincipalSoul);
		}
		CommonMaterials_.Add(_1.CommonMaterials_);
		SoulMaterialInstanceIds_.Add(_1.SoulMaterialInstanceIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (PrincipalSoul_ == null)
				{
					PrincipalSoul_ = new ProBagItemInfo();
				}
				_1.ReadMessage(PrincipalSoul_);
				break;
			case 26u:
				CommonMaterials_.AddEntriesFrom(_1, _repeated_CommonMaterials_codec);
				break;
			case 32u:
			case 34u:
				SoulMaterialInstanceIds_.AddEntriesFrom(_1, _repeated_SoulMaterialInstanceIds_codec);
				break;
			}
		}
	}
}
