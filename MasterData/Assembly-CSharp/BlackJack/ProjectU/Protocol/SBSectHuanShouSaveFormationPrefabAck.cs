using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouSaveFormationPrefabAck : IMessage<SBSectHuanShouSaveFormationPrefabAck>, IMessage, IEquatable<SBSectHuanShouSaveFormationPrefabAck>, IDeepCloneable<SBSectHuanShouSaveFormationPrefabAck>
{
	private static readonly MessageParser<SBSectHuanShouSaveFormationPrefabAck> _parser = new MessageParser<SBSectHuanShouSaveFormationPrefabAck>(() => new SBSectHuanShouSaveFormationPrefabAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FormationPrefabIndexFieldNumber = 2;

	private int FormationPrefabIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouSaveFormationPrefabAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(37);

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
	public SBSectHuanShouSaveFormationPrefabAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveFormationPrefabAck(SBSectHuanShouSaveFormationPrefabAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FormationPrefabIndex_ = _1.FormationPrefabIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouSaveFormationPrefabAck Clone()
	{
		return new SBSectHuanShouSaveFormationPrefabAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouSaveFormationPrefabAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouSaveFormationPrefabAck _1)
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
		if (FormationPrefabIndex != _1.FormationPrefabIndex)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (FormationPrefabIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FormationPrefabIndex);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SBSectHuanShouSaveFormationPrefabAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FormationPrefabIndex != 0)
			{
				FormationPrefabIndex = _1.FormationPrefabIndex;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				FormationPrefabIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
