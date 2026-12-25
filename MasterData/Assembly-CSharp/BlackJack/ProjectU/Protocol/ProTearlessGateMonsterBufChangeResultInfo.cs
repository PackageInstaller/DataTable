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
	public ProTearlessGateMonsterBufChangeResultInfo(ProTearlessGateMonsterBufChangeResultInfo p1)
		: this()
	{
		BasicResultInfo_ = ((p1.BasicResultInfo_ != null) ? p1.BasicResultInfo_.Clone() : null);
		IsAdd_ = p1.IsAdd_;
		BufId_ = p1.BufId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateMonsterBufChangeResultInfo Clone()
	{
		return new ProTearlessGateMonsterBufChangeResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateMonsterBufChangeResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateMonsterBufChangeResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicResultInfo, p1.BasicResultInfo))
		{
			return false;
		}
		if (IsAdd != p1.IsAdd)
		{
			return false;
		}
		if (BufId != p1.BufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BasicResultInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicResultInfo);
		}
		if (IsAdd)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsAdd);
		}
		if (BufId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BufId);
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
	public void MergeFrom(ProTearlessGateMonsterBufChangeResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicResultInfo_ != null)
		{
			if (BasicResultInfo_ == null)
			{
				BasicResultInfo_ = new ProTearlessGateResultInfo();
			}
			BasicResultInfo.MergeFrom(p1.BasicResultInfo);
		}
		if (p1.IsAdd)
		{
			IsAdd = p1.IsAdd;
		}
		if (p1.BufId != 0)
		{
			BufId = p1.BufId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (BasicResultInfo_ == null)
				{
					BasicResultInfo_ = new ProTearlessGateResultInfo();
				}
				p1.ReadMessage(BasicResultInfo_);
				break;
			case 16u:
				IsAdd = p1.ReadBool();
				break;
			case 24u:
				BufId = p1.ReadInt32();
				break;
			}
		}
	}
}
