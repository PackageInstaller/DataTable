using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LNMFAEBAMKH : IMessage<LNMFAEBAMKH>, IMessage, IEquatable<LNMFAEBAMKH>, IDeepCloneable<LNMFAEBAMKH>, IBufferMessage
{
	private static readonly MessageParser<LNMFAEBAMKH> MMNJJHHIGGP = new MessageParser<LNMFAEBAMKH>(() => new LNMFAEBAMKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDIPGJHAHFF = 1;

	private uint IICIJBFGAHB;

	public const int IIEEOEHMNHL = 2;

	private uint DGBMPPDGKIH;

	public const int IKJAOCHHBLL = 3;

	private uint GECIKMJPMPM;

	public const int JFMBBKLNPKM = 4;

	private uint LDMPMAHEHBK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LNMFAEBAMKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(97);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBFPHJHAAGA
	{
		get
		{
			return IICIJBFGAHB;
		}
		set
		{
			IICIJBFGAHB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACAMGOPNKFN
	{
		get
		{
			return DGBMPPDGKIH;
		}
		set
		{
			DGBMPPDGKIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OGFAGNAKGEP
	{
		get
		{
			return GECIKMJPMPM;
		}
		set
		{
			GECIKMJPMPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GNIOBKHENIO
	{
		get
		{
			return LDMPMAHEHBK;
		}
		set
		{
			LDMPMAHEHBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				OBFPHJHAAGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ACAMGOPNKFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OGFAGNAKGEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GNIOBKHENIO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNMFAEBAMKH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNMFAEBAMKH(LNMFAEBAMKH FAGMGGJEEDO)
		: this()
	{
		IICIJBFGAHB = FAGMGGJEEDO.IICIJBFGAHB;
		DGBMPPDGKIH = FAGMGGJEEDO.DGBMPPDGKIH;
		GECIKMJPMPM = FAGMGGJEEDO.GECIKMJPMPM;
		LDMPMAHEHBK = FAGMGGJEEDO.LDMPMAHEHBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBFPHJHAAGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBFPHJHAAGA);
		}
		if (ACAMGOPNKFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACAMGOPNKFN);
		}
		if (OGFAGNAKGEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OGFAGNAKGEP);
		}
		if (GNIOBKHENIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GNIOBKHENIO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNMFAEBAMKH Clone()
	{
		return new LNMFAEBAMKH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBFPHJHAAGA != 0)
		{
			num ^= OBFPHJHAAGA.GetHashCode();
		}
		if (ACAMGOPNKFN != 0)
		{
			num ^= ACAMGOPNKFN.GetHashCode();
		}
		if (OGFAGNAKGEP != 0)
		{
			num ^= OGFAGNAKGEP.GetHashCode();
		}
		if (GNIOBKHENIO != 0)
		{
			num ^= GNIOBKHENIO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNMFAEBAMKH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OBFPHJHAAGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBFPHJHAAGA);
		}
		if (ACAMGOPNKFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACAMGOPNKFN);
		}
		if (OGFAGNAKGEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGFAGNAKGEP);
		}
		if (GNIOBKHENIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNIOBKHENIO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LNMFAEBAMKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBFPHJHAAGA != FAGMGGJEEDO.OBFPHJHAAGA)
		{
			return false;
		}
		if (ACAMGOPNKFN != FAGMGGJEEDO.ACAMGOPNKFN)
		{
			return false;
		}
		if (OGFAGNAKGEP != FAGMGGJEEDO.OGFAGNAKGEP)
		{
			return false;
		}
		if (GNIOBKHENIO != FAGMGGJEEDO.GNIOBKHENIO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LNMFAEBAMKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBFPHJHAAGA != 0)
			{
				OBFPHJHAAGA = FAGMGGJEEDO.OBFPHJHAAGA;
			}
			if (FAGMGGJEEDO.ACAMGOPNKFN != 0)
			{
				ACAMGOPNKFN = FAGMGGJEEDO.ACAMGOPNKFN;
			}
			if (FAGMGGJEEDO.OGFAGNAKGEP != 0)
			{
				OGFAGNAKGEP = FAGMGGJEEDO.OGFAGNAKGEP;
			}
			if (FAGMGGJEEDO.GNIOBKHENIO != 0)
			{
				GNIOBKHENIO = FAGMGGJEEDO.GNIOBKHENIO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
