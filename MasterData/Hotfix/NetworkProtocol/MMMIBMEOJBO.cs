using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MMMIBMEOJBO : IMessage<MMMIBMEOJBO>, IMessage, IEquatable<MMMIBMEOJBO>, IDeepCloneable<MMMIBMEOJBO>, IBufferMessage
{
	private static readonly MessageParser<MMMIBMEOJBO> MMNJJHHIGGP = new MessageParser<MMMIBMEOJBO>(() => new MMMIBMEOJBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JIEJFCOHOBK = 2;

	private OEPNJIGLHHA PBNBELMDKBP;

	public const int OBNNPDMAGGC = 3;

	private FLLNEIMKAJA GKEPNCLFOEL;

	public const int PDBMIENLPFL = 4;

	private JGEJDADBKBG OIIGCILKHCN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MMMIBMEOJBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEPNJIGLHHA HBMCPFOFHOB
	{
		get
		{
			return PBNBELMDKBP;
		}
		set
		{
			PBNBELMDKBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLLNEIMKAJA IDNPKEMGKKM
	{
		get
		{
			return GKEPNCLFOEL;
		}
		set
		{
			GKEPNCLFOEL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGEJDADBKBG FAIEMMPCLDG
	{
		get
		{
			return OIIGCILKHCN;
		}
		set
		{
			OIIGCILKHCN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMMIBMEOJBO(MMMIBMEOJBO FAGMGGJEEDO)
		: this()
	{
		PBNBELMDKBP = FAGMGGJEEDO.PBNBELMDKBP;
		GKEPNCLFOEL = ((FAGMGGJEEDO.GKEPNCLFOEL != null) ? FAGMGGJEEDO.GKEPNCLFOEL.Clone() : null);
		OIIGCILKHCN = ((FAGMGGJEEDO.OIIGCILKHCN != null) ? FAGMGGJEEDO.OIIGCILKHCN.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMMIBMEOJBO Clone()
	{
		return new MMMIBMEOJBO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBMCPFOFHOB != OEPNJIGLHHA.None)
		{
			num ^= HBMCPFOFHOB.GetHashCode();
		}
		if (GKEPNCLFOEL != null)
		{
			num ^= IDNPKEMGKKM.GetHashCode();
		}
		if (OIIGCILKHCN != null)
		{
			num ^= FAIEMMPCLDG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MMMIBMEOJBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HBMCPFOFHOB != OEPNJIGLHHA.None)
		{
			HBMCPFOFHOB = FAGMGGJEEDO.HBMCPFOFHOB;
		}
		if (FAGMGGJEEDO.GKEPNCLFOEL != null)
		{
			if (GKEPNCLFOEL == null)
			{
				IDNPKEMGKKM = new FLLNEIMKAJA();
			}
			IDNPKEMGKKM.MergeFrom(FAGMGGJEEDO.IDNPKEMGKKM);
		}
		if (FAGMGGJEEDO.OIIGCILKHCN != null)
		{
			if (OIIGCILKHCN == null)
			{
				FAIEMMPCLDG = new JGEJDADBKBG();
			}
			FAIEMMPCLDG.MergeFrom(FAGMGGJEEDO.FAIEMMPCLDG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HBMCPFOFHOB != OEPNJIGLHHA.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HBMCPFOFHOB);
		}
		if (GKEPNCLFOEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IDNPKEMGKKM);
		}
		if (OIIGCILKHCN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FAIEMMPCLDG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MMMIBMEOJBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HBMCPFOFHOB != FAGMGGJEEDO.HBMCPFOFHOB)
		{
			return false;
		}
		if (!object.Equals(IDNPKEMGKKM, FAGMGGJEEDO.IDNPKEMGKKM))
		{
			return false;
		}
		if (!object.Equals(FAIEMMPCLDG, FAGMGGJEEDO.FAIEMMPCLDG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 16u:
				HBMCPFOFHOB = (OEPNJIGLHHA)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				if (GKEPNCLFOEL == null)
				{
					IDNPKEMGKKM = new FLLNEIMKAJA();
				}
				NJLELAOLJLP.ReadMessage(IDNPKEMGKKM);
				break;
			case 34u:
				if (OIIGCILKHCN == null)
				{
					FAIEMMPCLDG = new JGEJDADBKBG();
				}
				NJLELAOLJLP.ReadMessage(FAIEMMPCLDG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMMIBMEOJBO()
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
		if (HBMCPFOFHOB != OEPNJIGLHHA.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)HBMCPFOFHOB);
		}
		if (GKEPNCLFOEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IDNPKEMGKKM);
		}
		if (OIIGCILKHCN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FAIEMMPCLDG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMMIBMEOJBO);
	}
}
