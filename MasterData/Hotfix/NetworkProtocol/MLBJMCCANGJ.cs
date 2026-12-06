using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MLBJMCCANGJ : IMessage<MLBJMCCANGJ>, IMessage, IEquatable<MLBJMCCANGJ>, IDeepCloneable<MLBJMCCANGJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MLBJMCCANGJ> MMNJJHHIGGP = new MessageParser<MLBJMCCANGJ>(() => new MLBJMCCANGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int FONLCNPNFKO = 2;

	private uint MOBOGLPGJMH;

	public const int BDGGDCNFBAA = 3;

	private uint GJMCACDIKGO;

	public const int LGPCFGBBGOD = 4;

	private OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM NLPAJGABLHA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MLBJMCCANGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OKKOOLHAJIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
		}
		if (HJAMBANEMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HJAMBANEMFE);
		}
		if (MKACNEEAPKN != OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)MKACNEEAPKN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MLBJMCCANGJ FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLBJMCCANGJ);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MLBJMCCANGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLBJMCCANGJ()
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
	public MLBJMCCANGJ Clone()
	{
		return new MLBJMCCANGJ(this);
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
				OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MKACNEEAPKN = (OFNEGFFMPLO.CDCCBFNLLIC.ANNJFJIICDM)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11156u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLBJMCCANGJ(MLBJMCCANGJ FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		NLPAJGABLHA = FAGMGGJEEDO.NLPAJGABLHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
