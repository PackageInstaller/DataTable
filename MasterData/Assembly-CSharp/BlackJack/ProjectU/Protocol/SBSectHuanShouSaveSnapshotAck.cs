using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouSaveSnapshotAck : IMessage<SBSectHuanShouSaveSnapshotAck>, IMessage, IEquatable<SBSectHuanShouSaveSnapshotAck>, IDeepCloneable<SBSectHuanShouSaveSnapshotAck>
{
	private static readonly MessageParser<SBSectHuanShouSaveSnapshotAck> _parser = new MessageParser<SBSectHuanShouSaveSnapshotAck>(() => new SBSectHuanShouSaveSnapshotAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SlotPrefabSaveInfosFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_SlotPrefabSaveInfos_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> SlotPrefabSaveInfos_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouSaveSnapshotAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(31);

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
	public RepeatedField<ProDictionary> SlotPrefabSaveInfos => SlotPrefabSaveInfos_;

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveSnapshotAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveSnapshotAck(SBSectHuanShouSaveSnapshotAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SlotPrefabSaveInfos_ = _1.SlotPrefabSaveInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveSnapshotAck Clone()
	{
		return new SBSectHuanShouSaveSnapshotAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouSaveSnapshotAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouSaveSnapshotAck _1)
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
		if (!SlotPrefabSaveInfos_.Equals(_1.SlotPrefabSaveInfos_))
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
		num ^= SlotPrefabSaveInfos_.GetHashCode();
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
		SlotPrefabSaveInfos_.WriteTo(_1, _repeated_SlotPrefabSaveInfos_codec);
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
		num += SlotPrefabSaveInfos_.CalculateSize(_repeated_SlotPrefabSaveInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouSaveSnapshotAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			SlotPrefabSaveInfos_.Add(_1.SlotPrefabSaveInfos_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				SlotPrefabSaveInfos_.AddEntriesFrom(_1, _repeated_SlotPrefabSaveInfos_codec);
				break;
			}
		}
	}
}
