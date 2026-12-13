using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DunHuangMuralDataSectionNtf : IMessage<DunHuangMuralDataSectionNtf>, IMessage, IEquatable<DunHuangMuralDataSectionNtf>, IDeepCloneable<DunHuangMuralDataSectionNtf>
{
	private static readonly MessageParser<DunHuangMuralDataSectionNtf> _parser = new MessageParser<DunHuangMuralDataSectionNtf>(() => new DunHuangMuralDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int DunHuangMuralInfoFieldNumber = 2;

	private ProDunHuangMuralInfo DunHuangMuralInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<DunHuangMuralDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(62);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDunHuangMuralInfo DunHuangMuralInfo
	{
		get
		{
			return DunHuangMuralInfo_;
		}
		set
		{
			DunHuangMuralInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DunHuangMuralDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public DunHuangMuralDataSectionNtf(DunHuangMuralDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		DunHuangMuralInfo_ = ((_1.DunHuangMuralInfo_ != null) ? _1.DunHuangMuralInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DunHuangMuralDataSectionNtf Clone()
	{
		return new DunHuangMuralDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DunHuangMuralDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DunHuangMuralDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!object.Equals(DunHuangMuralInfo, _1.DunHuangMuralInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (DunHuangMuralInfo_ != null)
		{
			num ^= DunHuangMuralInfo.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (DunHuangMuralInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(DunHuangMuralInfo);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (DunHuangMuralInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DunHuangMuralInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DunHuangMuralDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.DunHuangMuralInfo_ != null)
		{
			if (DunHuangMuralInfo_ == null)
			{
				DunHuangMuralInfo_ = new ProDunHuangMuralInfo();
			}
			DunHuangMuralInfo.MergeFrom(_1.DunHuangMuralInfo);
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 18u:
				if (DunHuangMuralInfo_ == null)
				{
					DunHuangMuralInfo_ = new ProDunHuangMuralInfo();
				}
				_1.ReadMessage(DunHuangMuralInfo_);
				break;
			}
		}
	}
}
