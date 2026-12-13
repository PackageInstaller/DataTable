using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouSaveSnapshotReq : IMessage<SBSectHuanShouSaveSnapshotReq>, IMessage, IEquatable<SBSectHuanShouSaveSnapshotReq>, IDeepCloneable<SBSectHuanShouSaveSnapshotReq>
{
	private static readonly MessageParser<SBSectHuanShouSaveSnapshotReq> _parser = new MessageParser<SBSectHuanShouSaveSnapshotReq>(() => new SBSectHuanShouSaveSnapshotReq());

	private UnknownFieldSet _unknownFields;

	public const int SlotPrefabSaveInfosFieldNumber = 1;

	private static readonly FieldCodec<ProDictionary> _repeated_SlotPrefabSaveInfos_codec = FieldCodec.ForMessage(10u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> SlotPrefabSaveInfos_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouSaveSnapshotReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> SlotPrefabSaveInfos => SlotPrefabSaveInfos_;

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveSnapshotReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveSnapshotReq(SBSectHuanShouSaveSnapshotReq _1)
		: this()
	{
		SlotPrefabSaveInfos_ = _1.SlotPrefabSaveInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveSnapshotReq Clone()
	{
		return new SBSectHuanShouSaveSnapshotReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouSaveSnapshotReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouSaveSnapshotReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		num += SlotPrefabSaveInfos_.CalculateSize(_repeated_SlotPrefabSaveInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouSaveSnapshotReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				SlotPrefabSaveInfos_.AddEntriesFrom(_1, _repeated_SlotPrefabSaveInfos_codec);
			}
		}
	}
}
