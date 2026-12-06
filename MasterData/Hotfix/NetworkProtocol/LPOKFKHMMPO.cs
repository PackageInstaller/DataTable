using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LPOKFKHMMPO : IMessage<LPOKFKHMMPO>, IMessage, IEquatable<LPOKFKHMMPO>, IDeepCloneable<LPOKFKHMMPO>, IBufferMessage
{
	private static readonly MessageParser<LPOKFKHMMPO> MMNJJHHIGGP = new MessageParser<LPOKFKHMMPO>(() => new LPOKFKHMMPO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int LNEFCNIKHOF = 2;

	private uint EKILIILMAJL;

	public const int PKMOPLNBKPP = 3;

	private uint MEMPEBPBHGO;

	public const int JJJEBPPIDJG = 4;

	private long KMDGDPEOECB;

	public const int EBDDKFGKPGM = 5;

	private uint DDPEHDPNLLM;

	public const int CFACPAMHJEE = 6;

	private KGLGPOBFABJ FHJJCKEMDJB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LPOKFKHMMPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(30);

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DJJLILLNKDF
	{
		get
		{
			return EKILIILMAJL;
		}
		set
		{
			EKILIILMAJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NBJEJPIKNFM
	{
		get
		{
			return MEMPEBPBHGO;
		}
		set
		{
			MEMPEBPBHGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long EEJOMFGPPLE
	{
		get
		{
			return KMDGDPEOECB;
		}
		set
		{
			KMDGDPEOECB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FCAIELCBINH
	{
		get
		{
			return DDPEHDPNLLM;
		}
		set
		{
			DDPEHDPNLLM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KGLGPOBFABJ IECIINGBPCE
	{
		get
		{
			return FHJJCKEMDJB;
		}
		set
		{
			FHJJCKEMDJB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LPOKFKHMMPO(LPOKFKHMMPO FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		EKILIILMAJL = FAGMGGJEEDO.EKILIILMAJL;
		MEMPEBPBHGO = FAGMGGJEEDO.MEMPEBPBHGO;
		KMDGDPEOECB = FAGMGGJEEDO.KMDGDPEOECB;
		DDPEHDPNLLM = FAGMGGJEEDO.DDPEHDPNLLM;
		FHJJCKEMDJB = ((FAGMGGJEEDO.FHJJCKEMDJB != null) ? FAGMGGJEEDO.FHJJCKEMDJB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPOKFKHMMPO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DJJLILLNKDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NBJEJPIKNFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EEJOMFGPPLE = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				FCAIELCBINH = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (FHJJCKEMDJB == null)
				{
					IECIINGBPCE = new KGLGPOBFABJ();
				}
				NJLELAOLJLP.ReadMessage(IECIINGBPCE);
				break;
			}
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
	public void MergeFrom(LPOKFKHMMPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.DJJLILLNKDF != 0)
		{
			DJJLILLNKDF = FAGMGGJEEDO.DJJLILLNKDF;
		}
		if (FAGMGGJEEDO.NBJEJPIKNFM != 0)
		{
			NBJEJPIKNFM = FAGMGGJEEDO.NBJEJPIKNFM;
		}
		if (FAGMGGJEEDO.EEJOMFGPPLE != 0L)
		{
			EEJOMFGPPLE = FAGMGGJEEDO.EEJOMFGPPLE;
		}
		if (FAGMGGJEEDO.FCAIELCBINH != 0)
		{
			FCAIELCBINH = FAGMGGJEEDO.FCAIELCBINH;
		}
		if (FAGMGGJEEDO.FHJJCKEMDJB != null)
		{
			if (FHJJCKEMDJB == null)
			{
				IECIINGBPCE = new KGLGPOBFABJ();
			}
			IECIINGBPCE.MergeFrom(FAGMGGJEEDO.IECIINGBPCE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LPOKFKHMMPO Clone()
	{
		return new LPOKFKHMMPO(this);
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
		if (DJJLILLNKDF != 0)
		{
			num ^= DJJLILLNKDF.GetHashCode();
		}
		if (NBJEJPIKNFM != 0)
		{
			num ^= NBJEJPIKNFM.GetHashCode();
		}
		if (EEJOMFGPPLE != 0L)
		{
			num ^= EEJOMFGPPLE.GetHashCode();
		}
		if (FCAIELCBINH != 0)
		{
			num ^= FCAIELCBINH.GetHashCode();
		}
		if (FHJJCKEMDJB != null)
		{
			num ^= IECIINGBPCE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		if (DJJLILLNKDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DJJLILLNKDF);
		}
		if (NBJEJPIKNFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NBJEJPIKNFM);
		}
		if (EEJOMFGPPLE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(EEJOMFGPPLE);
		}
		if (FCAIELCBINH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FCAIELCBINH);
		}
		if (FHJJCKEMDJB != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(IECIINGBPCE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LPOKFKHMMPO()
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
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (DJJLILLNKDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJJLILLNKDF);
		}
		if (NBJEJPIKNFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBJEJPIKNFM);
		}
		if (EEJOMFGPPLE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EEJOMFGPPLE);
		}
		if (FCAIELCBINH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCAIELCBINH);
		}
		if (FHJJCKEMDJB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IECIINGBPCE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LPOKFKHMMPO FAGMGGJEEDO)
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
		if (DJJLILLNKDF != FAGMGGJEEDO.DJJLILLNKDF)
		{
			return false;
		}
		if (NBJEJPIKNFM != FAGMGGJEEDO.NBJEJPIKNFM)
		{
			return false;
		}
		if (EEJOMFGPPLE != FAGMGGJEEDO.EEJOMFGPPLE)
		{
			return false;
		}
		if (FCAIELCBINH != FAGMGGJEEDO.FCAIELCBINH)
		{
			return false;
		}
		if (!object.Equals(IECIINGBPCE, FAGMGGJEEDO.IECIINGBPCE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
