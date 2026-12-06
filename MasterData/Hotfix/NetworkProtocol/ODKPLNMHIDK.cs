using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ODKPLNMHIDK : IMessage<ODKPLNMHIDK>, IMessage, IEquatable<ODKPLNMHIDK>, IDeepCloneable<ODKPLNMHIDK>, IBufferMessage
{
	private static readonly MessageParser<ODKPLNMHIDK> MMNJJHHIGGP = new MessageParser<ODKPLNMHIDK>(() => new ODKPLNMHIDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPFHIFBOMON = 2;

	private uint MPDGFGNCCCF;

	public const int DCADEEJFFHE = 3;

	private string EBBOMNENJGD = "";

	public const int DBFDPJMFONN = 4;

	private LFDNCDBCDAB FLFLKJJNAEH;

	public const int IBJKJIOECAF = 5;

	private GHAIJHLMINJ CKGOKHCINOG;

	public const int GFAHFGBPMMA = 6;

	private uint CIFFLEAPNKK;

	public const int GGKFBHKANLA = 7;

	private uint ANIGEPFCIAD;

	public const int KHGCHHBPAPE = 8;

	private uint CLHBFBKPKCO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ODKPLNMHIDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HLOBBFGOMMH
	{
		get
		{
			return EBBOMNENJGD;
		}
		set
		{
			EBBOMNENJGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFDNCDBCDAB FIBJGOPMPBK
	{
		get
		{
			return FLFLKJJNAEH;
		}
		set
		{
			FLFLKJJNAEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHAIJHLMINJ PJOFGPJCPND
	{
		get
		{
			return CKGOKHCINOG;
		}
		set
		{
			CKGOKHCINOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PBPNNJGLFPB
	{
		get
		{
			return CIFFLEAPNKK;
		}
		set
		{
			CIFFLEAPNKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PBOFKOCKLIM
	{
		get
		{
			return CLHBFBKPKCO;
		}
		set
		{
			CLHBFBKPKCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODKPLNMHIDK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HLOBBFGOMMH);
		}
		if (FLFLKJJNAEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FIBJGOPMPBK);
		}
		if (CKGOKHCINOG != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PJOFGPJCPND);
		}
		if (PBPNNJGLFPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PBPNNJGLFPB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (PBOFKOCKLIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PBOFKOCKLIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLOBBFGOMMH);
		}
		if (FLFLKJJNAEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FIBJGOPMPBK);
		}
		if (CKGOKHCINOG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PJOFGPJCPND);
		}
		if (PBPNNJGLFPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBPNNJGLFPB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (PBOFKOCKLIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBOFKOCKLIM);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ODKPLNMHIDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (HLOBBFGOMMH != FAGMGGJEEDO.HLOBBFGOMMH)
		{
			return false;
		}
		if (!object.Equals(FIBJGOPMPBK, FAGMGGJEEDO.FIBJGOPMPBK))
		{
			return false;
		}
		if (!object.Equals(PJOFGPJCPND, FAGMGGJEEDO.PJOFGPJCPND))
		{
			return false;
		}
		if (PBPNNJGLFPB != FAGMGGJEEDO.PBPNNJGLFPB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (PBOFKOCKLIM != FAGMGGJEEDO.PBOFKOCKLIM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ODKPLNMHIDK(ODKPLNMHIDK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		EBBOMNENJGD = FAGMGGJEEDO.EBBOMNENJGD;
		FLFLKJJNAEH = ((FAGMGGJEEDO.FLFLKJJNAEH != null) ? FAGMGGJEEDO.FLFLKJJNAEH.Clone() : null);
		CKGOKHCINOG = ((FAGMGGJEEDO.CKGOKHCINOG != null) ? FAGMGGJEEDO.CKGOKHCINOG.Clone() : null);
		CIFFLEAPNKK = FAGMGGJEEDO.CIFFLEAPNKK;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		CLHBFBKPKCO = FAGMGGJEEDO.CLHBFBKPKCO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			num ^= HLOBBFGOMMH.GetHashCode();
		}
		if (FLFLKJJNAEH != null)
		{
			num ^= FIBJGOPMPBK.GetHashCode();
		}
		if (CKGOKHCINOG != null)
		{
			num ^= PJOFGPJCPND.GetHashCode();
		}
		if (PBPNNJGLFPB != 0)
		{
			num ^= PBPNNJGLFPB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (PBOFKOCKLIM != 0)
		{
			num ^= PBOFKOCKLIM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ODKPLNMHIDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
		{
			NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
		}
		if (FAGMGGJEEDO.HLOBBFGOMMH.Length != 0)
		{
			HLOBBFGOMMH = FAGMGGJEEDO.HLOBBFGOMMH;
		}
		if (FAGMGGJEEDO.FLFLKJJNAEH != null)
		{
			if (FLFLKJJNAEH == null)
			{
				FIBJGOPMPBK = new LFDNCDBCDAB();
			}
			FIBJGOPMPBK.MergeFrom(FAGMGGJEEDO.FIBJGOPMPBK);
		}
		if (FAGMGGJEEDO.CKGOKHCINOG != null)
		{
			if (CKGOKHCINOG == null)
			{
				PJOFGPJCPND = new GHAIJHLMINJ();
			}
			PJOFGPJCPND.MergeFrom(FAGMGGJEEDO.PJOFGPJCPND);
		}
		if (FAGMGGJEEDO.PBPNNJGLFPB != 0)
		{
			PBPNNJGLFPB = FAGMGGJEEDO.PBPNNJGLFPB;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.PBOFKOCKLIM != 0)
		{
			PBOFKOCKLIM = FAGMGGJEEDO.PBOFKOCKLIM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HLOBBFGOMMH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (FLFLKJJNAEH == null)
				{
					FIBJGOPMPBK = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(FIBJGOPMPBK);
				break;
			case 42u:
				if (CKGOKHCINOG == null)
				{
					PJOFGPJCPND = new GHAIJHLMINJ();
				}
				NJLELAOLJLP.ReadMessage(PJOFGPJCPND);
				break;
			case 48u:
				PBPNNJGLFPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PBOFKOCKLIM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ODKPLNMHIDK Clone()
	{
		return new ODKPLNMHIDK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODKPLNMHIDK()
	{
	}
}
