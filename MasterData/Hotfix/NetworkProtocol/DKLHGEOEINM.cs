using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DKLHGEOEINM : IMessage<DKLHGEOEINM>, IMessage, IEquatable<DKLHGEOEINM>, IDeepCloneable<DKLHGEOEINM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DKLHGEOEINM> MMNJJHHIGGP = new MessageParser<DKLHGEOEINM>(() => new DKLHGEOEINM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FONLCNPNFKO = 1;

	private uint MOBOGLPGJMH;

	public const int BDGGDCNFBAA = 2;

	private uint GJMCACDIKGO;

	public const int LGPCFGBBGOD = 3;

	private OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM NLPAJGABLHA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DKLHGEOEINM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OKKOOLHAJIJ
	{
		get
		{
			return MOBOGLPGJMH;
		}
		set
		{
			MOBOGLPGJMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJAMBANEMFE
	{
		get
		{
			return GJMCACDIKGO;
		}
		set
		{
			GJMCACDIKGO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM MKACNEEAPKN
	{
		get
		{
			return NLPAJGABLHA;
		}
		set
		{
			NLPAJGABLHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKLHGEOEINM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OKKOOLHAJIJ != 0)
		{
			num ^= OKKOOLHAJIJ.GetHashCode();
		}
		if (HJAMBANEMFE != 0)
		{
			num ^= HJAMBANEMFE.GetHashCode();
		}
		if (MKACNEEAPKN != OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.None)
		{
			num ^= MKACNEEAPKN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLHGEOEINM(DKLHGEOEINM FAGMGGJEEDO)
		: this()
	{
		MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		NLPAJGABLHA = FAGMGGJEEDO.NLPAJGABLHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLHGEOEINM()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OKKOOLHAJIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
		}
		if (HJAMBANEMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HJAMBANEMFE);
		}
		if (MKACNEEAPKN != OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)MKACNEEAPKN);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MKACNEEAPKN = (OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLHGEOEINM Clone()
	{
		return new DKLHGEOEINM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DKLHGEOEINM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OKKOOLHAJIJ != FAGMGGJEEDO.OKKOOLHAJIJ)
		{
			return false;
		}
		if (HJAMBANEMFE != FAGMGGJEEDO.HJAMBANEMFE)
		{
			return false;
		}
		if (MKACNEEAPKN != FAGMGGJEEDO.MKACNEEAPKN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DKLHGEOEINM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OKKOOLHAJIJ != 0)
			{
				OKKOOLHAJIJ = FAGMGGJEEDO.OKKOOLHAJIJ;
			}
			if (FAGMGGJEEDO.HJAMBANEMFE != 0)
			{
				HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
			}
			if (FAGMGGJEEDO.MKACNEEAPKN != OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.None)
			{
				MKACNEEAPKN = FAGMGGJEEDO.MKACNEEAPKN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11157u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OKKOOLHAJIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKKOOLHAJIJ);
		}
		if (HJAMBANEMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJAMBANEMFE);
		}
		if (MKACNEEAPKN != OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MKACNEEAPKN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
