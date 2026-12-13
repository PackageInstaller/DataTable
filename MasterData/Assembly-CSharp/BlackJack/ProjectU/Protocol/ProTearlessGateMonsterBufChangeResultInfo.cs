using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateMonsterBufChangeResultInfo : IMessage<ProTearlessGateMonsterBufChangeResultInfo>, IMessage, IEquatable<ProTearlessGateMonsterBufChangeResultInfo>, IDeepCloneable<ProTearlessGateMonsterBufChangeResultInfo>
{
	private static readonly MessageParser<ProTearlessGateMonsterBufChangeResultInfo> _parser = new MessageParser<ProTearlessGateMonsterBufChangeResultInfo>(() => new ProTearlessGateMonsterBufChangeResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo BasicResultInfo_;

	public const int IsAddFieldNumber = 2;

	private bool IsAdd_;

	public const int BufIdFieldNumber = 3;

	private int BufId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateMonsterBufChangeResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo BasicResultInfo
	{
		get
		{
			return BasicResultInfo_;
		}
		set
		{
			BasicResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAdd
	{
		get
		{
			return IsAdd_;
		}
		set
		{
			IsAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BufId
	{
		get
		{
			return BufId_;
		}
		set
		{
			BufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateMonsterBufChangeResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateMonsterBufChangeResultInfo(ProTearlessGateMonsterBufChangeResultInfo _1)
		: this()
	{
		BasicResultInfo_ = ((_1.BasicResultInfo_ != null) ? _1.BasicResultInfo_.Clone() : null);
		IsAdd_ = _1.IsAdd_;
		BufId_ = _1.BufId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateMonsterBufChangeResultInfo Clone()
	{
		return new ProTearlessGateMonsterBufChangeResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateMonsterBufChangeResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateMonsterBufChangeResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicResultInfo, _1.BasicResultInfo))
		{
			return false;
		}
		if (IsAdd != _1.IsAdd)
		{
			return false;
		}
		if (BufId != _1.BufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicResultInfo_ != null)
		{
			num ^= BasicResultInfo.GetHashCode();
		}
		if (IsAdd)
		{
			num ^= IsAdd.GetHashCode();
		}
		if (BufId != 0)
		{
			num ^= BufId.GetHashCode();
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
		if (BasicResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicResultInfo);
		}
		if (IsAdd)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsAdd);
		}
		if (BufId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BufId);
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
		if (BasicResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicResultInfo);
		}
		if (IsAdd)
		{
			num += 2;
		}
		if (BufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateMonsterBufChangeResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicResultInfo_ != null)
		{
			if (BasicResultInfo_ == null)
			{
				BasicResultInfo_ = new ProTearlessGateResultInfo();
			}
			BasicResultInfo.MergeFrom(_1.BasicResultInfo);
		}
		if (_1.IsAdd)
		{
			IsAdd = _1.IsAdd;
		}
		if (_1.BufId != 0)
		{
			BufId = _1.BufId;
		}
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
			case 10u:
				if (BasicResultInfo_ == null)
				{
					BasicResultInfo_ = new ProTearlessGateResultInfo();
				}
				_1.ReadMessage(BasicResultInfo_);
				break;
			case 16u:
				IsAdd = _1.ReadBool();
				break;
			case 24u:
				BufId = _1.ReadInt32();
				break;
			}
		}
	}
}
