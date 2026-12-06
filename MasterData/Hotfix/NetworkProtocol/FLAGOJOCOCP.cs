using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FLAGOJOCOCP : IMessage<FLAGOJOCOCP>, IMessage, IEquatable<FLAGOJOCOCP>, IDeepCloneable<FLAGOJOCOCP>, IBufferMessage
{
	private static readonly MessageParser<FLAGOJOCOCP> MMNJJHHIGGP = new MessageParser<FLAGOJOCOCP>(() => new FLAGOJOCOCP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int DKKFNKIGCNM = 2;

	private uint FCCODJNKGOL;

	public const int HJCPHHHECFB = 3;

	private uint KJJDFGAMGPD;

	public const int FDLLAOOLOAP = 4;

	private uint HICACKMEGOP;

	public const int HDLMDJKPPLK = 5;

	private uint MIOIFGPHPEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FLAGOJOCOCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(33);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ONLHLGKBBMF
	{
		get
		{
			return FCCODJNKGOL;
		}
		set
		{
			FCCODJNKGOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ONNLINLLCNM
	{
		get
		{
			return KJJDFGAMGPD;
		}
		set
		{
			KJJDFGAMGPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GBIMGJHEMNI
	{
		get
		{
			return HICACKMEGOP;
		}
		set
		{
			HICACKMEGOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMLLHAMHPFL
	{
		get
		{
			return MIOIFGPHPEB;
		}
		set
		{
			MIOIFGPHPEB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLAGOJOCOCP()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FLAGOJOCOCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (ONLHLGKBBMF != FAGMGGJEEDO.ONLHLGKBBMF)
		{
			return false;
		}
		if (ONNLINLLCNM != FAGMGGJEEDO.ONNLINLLCNM)
		{
			return false;
		}
		if (GBIMGJHEMNI != FAGMGGJEEDO.GBIMGJHEMNI)
		{
			return false;
		}
		if (PMLLHAMHPFL != FAGMGGJEEDO.PMLLHAMHPFL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLAGOJOCOCP Clone()
	{
		return new FLAGOJOCOCP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ONLHLGKBBMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ONNLINLLCNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GBIMGJHEMNI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PMLLHAMHPFL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLAGOJOCOCP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (ONLHLGKBBMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONLHLGKBBMF);
		}
		if (ONNLINLLCNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONNLINLLCNM);
		}
		if (GBIMGJHEMNI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBIMGJHEMNI);
		}
		if (PMLLHAMHPFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMLLHAMHPFL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (ONLHLGKBBMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ONLHLGKBBMF);
		}
		if (ONNLINLLCNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ONNLINLLCNM);
		}
		if (GBIMGJHEMNI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GBIMGJHEMNI);
		}
		if (PMLLHAMHPFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PMLLHAMHPFL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (ONLHLGKBBMF != 0)
		{
			num ^= ONLHLGKBBMF.GetHashCode();
		}
		if (ONNLINLLCNM != 0)
		{
			num ^= ONNLINLLCNM.GetHashCode();
		}
		if (GBIMGJHEMNI != 0)
		{
			num ^= GBIMGJHEMNI.GetHashCode();
		}
		if (PMLLHAMHPFL != 0)
		{
			num ^= PMLLHAMHPFL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FLAGOJOCOCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.ONLHLGKBBMF != 0)
			{
				ONLHLGKBBMF = FAGMGGJEEDO.ONLHLGKBBMF;
			}
			if (FAGMGGJEEDO.ONNLINLLCNM != 0)
			{
				ONNLINLLCNM = FAGMGGJEEDO.ONNLINLLCNM;
			}
			if (FAGMGGJEEDO.GBIMGJHEMNI != 0)
			{
				GBIMGJHEMNI = FAGMGGJEEDO.GBIMGJHEMNI;
			}
			if (FAGMGGJEEDO.PMLLHAMHPFL != 0)
			{
				PMLLHAMHPFL = FAGMGGJEEDO.PMLLHAMHPFL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLAGOJOCOCP(FLAGOJOCOCP FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FCCODJNKGOL = FAGMGGJEEDO.FCCODJNKGOL;
		KJJDFGAMGPD = FAGMGGJEEDO.KJJDFGAMGPD;
		HICACKMEGOP = FAGMGGJEEDO.HICACKMEGOP;
		MIOIFGPHPEB = FAGMGGJEEDO.MIOIFGPHPEB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
