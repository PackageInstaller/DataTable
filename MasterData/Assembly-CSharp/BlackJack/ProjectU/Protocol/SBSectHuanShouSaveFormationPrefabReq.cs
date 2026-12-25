using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouSaveFormationPrefabReq : IMessage<SBSectHuanShouSaveFormationPrefabReq>, IMessage, IEquatable<SBSectHuanShouSaveFormationPrefabReq>, IDeepCloneable<SBSectHuanShouSaveFormationPrefabReq>
{
	private static readonly MessageParser<SBSectHuanShouSaveFormationPrefabReq> _parser = new MessageParser<SBSectHuanShouSaveFormationPrefabReq>(() => new SBSectHuanShouSaveFormationPrefabReq());

	private UnknownFieldSet _unknownFields;

	public const int FormationPrefabIndexFieldNumber = 1;

	private int FormationPrefabIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouSaveFormationPrefabReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FormationPrefabIndex
	{
		get
		{
			return FormationPrefabIndex_;
		}
		set
		{
			FormationPrefabIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveFormationPrefabReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveFormationPrefabReq(SBSectHuanShouSaveFormationPrefabReq p1)
		: this()
	{
		FormationPrefabIndex_ = p1.FormationPrefabIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveFormationPrefabReq Clone()
	{
		return new SBSectHuanShouSaveFormationPrefabReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouSaveFormationPrefabReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouSaveFormationPrefabReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FormationPrefabIndex != p1.FormationPrefabIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FormationPrefabIndex != 0)
		{
			num ^= FormationPrefabIndex.GetHashCode();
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
		if (FormationPrefabIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FormationPrefabIndex);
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
		if (FormationPrefabIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationPrefabIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouSaveFormationPrefabReq p1)
	{
		if (p1 != null)
		{
			if (p1.FormationPrefabIndex != 0)
			{
				FormationPrefabIndex = p1.FormationPrefabIndex;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				FormationPrefabIndex = p1.ReadInt32();
			}
		}
	}
}
