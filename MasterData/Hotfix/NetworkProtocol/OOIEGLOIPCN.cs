using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OOIEGLOIPCN : IMessage<OOIEGLOIPCN>, IMessage, IEquatable<OOIEGLOIPCN>, IDeepCloneable<OOIEGLOIPCN>, IBufferMessage
{
	private static readonly MessageParser<OOIEGLOIPCN> MMNJJHHIGGP = new MessageParser<OOIEGLOIPCN>(() => new OOIEGLOIPCN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IAOMFBALPAN = 1;

	private NJMGPBBOCHA MKMCALFLDCH;

	public const int JJNNHNPLHLA = 2;

	private long ANKGGAPGFMG;

	public const int BDBCEPLDELL = 3;

	private uint GDMBFCKHGAA;

	public const int NNFOODMMAEJ = 4;

	private uint ALEDANPLJAI;

	public const int FCGAMPBBNOL = 5;

	private int DLJDEEMDEBK;

	public const int ONOEJCBAJIG = 6;

	private int LPPHMLGIHPC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OOIEGLOIPCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJMGPBBOCHA EMELMHEJHPF
	{
		get
		{
			return MKMCALFLDCH;
		}
		set
		{
			MKMCALFLDCH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLGAMPAGFCE
	{
		get
		{
			return ANKGGAPGFMG;
		}
		set
		{
			ANKGGAPGFMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LHPMJICHMEA
	{
		get
		{
			return GDMBFCKHGAA;
		}
		set
		{
			GDMBFCKHGAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HDBOGLEHEPF
	{
		get
		{
			return ALEDANPLJAI;
		}
		set
		{
			ALEDANPLJAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ECPHDCOPOIK
	{
		get
		{
			return DLJDEEMDEBK;
		}
		set
		{
			DLJDEEMDEBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MBACKPBDABK
	{
		get
		{
			return LPPHMLGIHPC;
		}
		set
		{
			LPPHMLGIHPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIEGLOIPCN Clone()
	{
		return new OOIEGLOIPCN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIEGLOIPCN()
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
		if (MKMCALFLDCH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EMELMHEJHPF);
		}
		if (OLGAMPAGFCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(OLGAMPAGFCE);
		}
		if (LHPMJICHMEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LHPMJICHMEA);
		}
		if (HDBOGLEHEPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HDBOGLEHEPF);
		}
		if (ECPHDCOPOIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(ECPHDCOPOIK);
		}
		if (MBACKPBDABK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(MBACKPBDABK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MKMCALFLDCH != null)
		{
			num ^= EMELMHEJHPF.GetHashCode();
		}
		if (OLGAMPAGFCE != 0L)
		{
			num ^= OLGAMPAGFCE.GetHashCode();
		}
		if (LHPMJICHMEA != 0)
		{
			num ^= LHPMJICHMEA.GetHashCode();
		}
		if (HDBOGLEHEPF != 0)
		{
			num ^= HDBOGLEHEPF.GetHashCode();
		}
		if (ECPHDCOPOIK != 0)
		{
			num ^= ECPHDCOPOIK.GetHashCode();
		}
		if (MBACKPBDABK != 0)
		{
			num ^= MBACKPBDABK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOIEGLOIPCN(OOIEGLOIPCN FAGMGGJEEDO)
		: this()
	{
		MKMCALFLDCH = ((FAGMGGJEEDO.MKMCALFLDCH != null) ? FAGMGGJEEDO.MKMCALFLDCH.Clone() : null);
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		GDMBFCKHGAA = FAGMGGJEEDO.GDMBFCKHGAA;
		ALEDANPLJAI = FAGMGGJEEDO.ALEDANPLJAI;
		DLJDEEMDEBK = FAGMGGJEEDO.DLJDEEMDEBK;
		LPPHMLGIHPC = FAGMGGJEEDO.LPPHMLGIHPC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OOIEGLOIPCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EMELMHEJHPF, FAGMGGJEEDO.EMELMHEJHPF))
		{
			return false;
		}
		if (OLGAMPAGFCE != FAGMGGJEEDO.OLGAMPAGFCE)
		{
			return false;
		}
		if (LHPMJICHMEA != FAGMGGJEEDO.LHPMJICHMEA)
		{
			return false;
		}
		if (HDBOGLEHEPF != FAGMGGJEEDO.HDBOGLEHEPF)
		{
			return false;
		}
		if (ECPHDCOPOIK != FAGMGGJEEDO.ECPHDCOPOIK)
		{
			return false;
		}
		if (MBACKPBDABK != FAGMGGJEEDO.MBACKPBDABK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MKMCALFLDCH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMELMHEJHPF);
		}
		if (OLGAMPAGFCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLGAMPAGFCE);
		}
		if (LHPMJICHMEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHPMJICHMEA);
		}
		if (HDBOGLEHEPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDBOGLEHEPF);
		}
		if (ECPHDCOPOIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ECPHDCOPOIK);
		}
		if (MBACKPBDABK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MBACKPBDABK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OOIEGLOIPCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MKMCALFLDCH != null)
		{
			if (MKMCALFLDCH == null)
			{
				EMELMHEJHPF = new NJMGPBBOCHA();
			}
			EMELMHEJHPF.MergeFrom(FAGMGGJEEDO.EMELMHEJHPF);
		}
		if (FAGMGGJEEDO.OLGAMPAGFCE != 0L)
		{
			OLGAMPAGFCE = FAGMGGJEEDO.OLGAMPAGFCE;
		}
		if (FAGMGGJEEDO.LHPMJICHMEA != 0)
		{
			LHPMJICHMEA = FAGMGGJEEDO.LHPMJICHMEA;
		}
		if (FAGMGGJEEDO.HDBOGLEHEPF != 0)
		{
			HDBOGLEHEPF = FAGMGGJEEDO.HDBOGLEHEPF;
		}
		if (FAGMGGJEEDO.ECPHDCOPOIK != 0)
		{
			ECPHDCOPOIK = FAGMGGJEEDO.ECPHDCOPOIK;
		}
		if (FAGMGGJEEDO.MBACKPBDABK != 0)
		{
			MBACKPBDABK = FAGMGGJEEDO.MBACKPBDABK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 10u:
				if (MKMCALFLDCH == null)
				{
					EMELMHEJHPF = new NJMGPBBOCHA();
				}
				NJLELAOLJLP.ReadMessage(EMELMHEJHPF);
				break;
			case 16u:
				OLGAMPAGFCE = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				LHPMJICHMEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HDBOGLEHEPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ECPHDCOPOIK = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MBACKPBDABK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOIEGLOIPCN);
	}
}
