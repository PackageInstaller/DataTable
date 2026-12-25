using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRedPointSystemInfo : IMessage<ProRedPointSystemInfo>, IMessage, IEquatable<ProRedPointSystemInfo>, IDeepCloneable<ProRedPointSystemInfo>
{
	private static readonly MessageParser<ProRedPointSystemInfo> _parser = new MessageParser<ProRedPointSystemInfo>(() => new ProRedPointSystemInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharsSetUpInfoFieldNumber = 1;

	private ProRedPointCharSetUpInfo CharsSetUpInfo_;

	public const int CharSetupInitedFieldNumber = 2;

	private bool CharSetupInited_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRedPointSystemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProRedPointCharSetUpInfo CharsSetUpInfo
	{
		get
		{
			return CharsSetUpInfo_;
		}
		set
		{
			CharsSetUpInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CharSetupInited
	{
		get
		{
			return CharSetupInited_;
		}
		set
		{
			CharSetupInited_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRedPointSystemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRedPointSystemInfo(ProRedPointSystemInfo p1)
		: this()
	{
		CharsSetUpInfo_ = ((p1.CharsSetUpInfo_ != null) ? p1.CharsSetUpInfo_.Clone() : null);
		CharSetupInited_ = p1.CharSetupInited_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRedPointSystemInfo Clone()
	{
		return new ProRedPointSystemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRedPointSystemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRedPointSystemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(CharsSetUpInfo, p1.CharsSetUpInfo))
		{
			return false;
		}
		if (CharSetupInited != p1.CharSetupInited)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharsSetUpInfo_ != null)
		{
			num ^= CharsSetUpInfo.GetHashCode();
		}
		if (CharSetupInited)
		{
			num ^= CharSetupInited.GetHashCode();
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
		if (CharsSetUpInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(CharsSetUpInfo);
		}
		if (CharSetupInited)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(CharSetupInited);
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
		if (CharsSetUpInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharsSetUpInfo);
		}
		if (CharSetupInited)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRedPointSystemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CharsSetUpInfo_ != null)
		{
			if (CharsSetUpInfo_ == null)
			{
				CharsSetUpInfo_ = new ProRedPointCharSetUpInfo();
			}
			CharsSetUpInfo.MergeFrom(p1.CharsSetUpInfo);
		}
		if (p1.CharSetupInited)
		{
			CharSetupInited = p1.CharSetupInited;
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
				if (CharsSetUpInfo_ == null)
				{
					CharsSetUpInfo_ = new ProRedPointCharSetUpInfo();
				}
				p1.ReadMessage(CharsSetUpInfo_);
				break;
			case 16u:
				CharSetupInited = p1.ReadBool();
				break;
			}
		}
	}
}
