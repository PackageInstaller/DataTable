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
	public SBSectHuanShouSaveSnapshotReq(SBSectHuanShouSaveSnapshotReq p1)
		: this()
	{
		SlotPrefabSaveInfos_ = p1.SlotPrefabSaveInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveSnapshotReq Clone()
	{
		return new SBSectHuanShouSaveSnapshotReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouSaveSnapshotReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouSaveSnapshotReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!SlotPrefabSaveInfos_.Equals(p1.SlotPrefabSaveInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		SlotPrefabSaveInfos_.WriteTo(p1, _repeated_SlotPrefabSaveInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SBSectHuanShouSaveSnapshotReq p1)
	{
		if (p1 != null)
		{
			SlotPrefabSaveInfos_.Add(p1.SlotPrefabSaveInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				SlotPrefabSaveInfos_.AddEntriesFrom(p1, _repeated_SlotPrefabSaveInfos_codec);
			}
		}
	}
}
