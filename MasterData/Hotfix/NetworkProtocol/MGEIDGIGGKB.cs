using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MGEIDGIGGKB : IMessage<MGEIDGIGGKB>, IMessage, IEquatable<MGEIDGIGGKB>, IDeepCloneable<MGEIDGIGGKB>, IBufferMessage
{
	private static readonly MessageParser<MGEIDGIGGKB> MMNJJHHIGGP = new MessageParser<MGEIDGIGGKB>(() => new MGEIDGIGGKB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KGAPDNNELLH = 1;

	private uint OGAHMFHPCEC;

	public const int NFFKLFNKNMN = 2;

	private ulong CFKNGNGLEOK;

	public const int AEGMNJNCKKI = 3;

	private uint GBOKOPJKOKD;

	public const int CDCJFIMABMF = 4;

	private uint NDGJHBDJHEN;

	public const int MHOHCGEBDIE = 5;

	private uint PHPEMOKLHAD;

	public const int ACACKLOGADK = 6;

	private uint GPPENDGGJCI;

	public const int NADGKFFIINF = 7;

	private uint BCALNAANBBN;

	public const int INFKJLKKJFO = 8;

	private uint EEPJCKODEHL;

	public const int GEKIJDLNMJG = 9;

	private bool EOIEBFOKCNB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MGEIDGIGGKB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(104);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKPFKAGLMBB
	{
		get
		{
			return OGAHMFHPCEC;
		}
		set
		{
			OGAHMFHPCEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong LMCEFIBOBLK
	{
		get
		{
			return CFKNGNGLEOK;
		}
		set
		{
			CFKNGNGLEOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFCMEJCNCJO
	{
		get
		{
			return GBOKOPJKOKD;
		}
		set
		{
			GBOKOPJKOKD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint POFEKKHJBJG
	{
		get
		{
			return NDGJHBDJHEN;
		}
		set
		{
			NDGJHBDJHEN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DGCLLDNGBKL
	{
		get
		{
			return PHPEMOKLHAD;
		}
		set
		{
			PHPEMOKLHAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AGJANNOCDPE
	{
		get
		{
			return GPPENDGGJCI;
		}
		set
		{
			GPPENDGGJCI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PGJDCHOKFFP
	{
		get
		{
			return BCALNAANBBN;
		}
		set
		{
			BCALNAANBBN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LIIFHJBJMEN
	{
		get
		{
			return EEPJCKODEHL;
		}
		set
		{
			EEPJCKODEHL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FFGEEHBDIFI
	{
		get
		{
			return EOIEBFOKCNB;
		}
		set
		{
			EOIEBFOKCNB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGEIDGIGGKB);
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
			case 8u:
				GKPFKAGLMBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LMCEFIBOBLK = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				PFCMEJCNCJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				POFEKKHJBJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DGCLLDNGBKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AGJANNOCDPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PGJDCHOKFFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LIIFHJBJMEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				FFGEEHBDIFI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GKPFKAGLMBB != 0)
		{
			num ^= GKPFKAGLMBB.GetHashCode();
		}
		if (LMCEFIBOBLK != 0L)
		{
			num ^= LMCEFIBOBLK.GetHashCode();
		}
		if (PFCMEJCNCJO != 0)
		{
			num ^= PFCMEJCNCJO.GetHashCode();
		}
		if (POFEKKHJBJG != 0)
		{
			num ^= POFEKKHJBJG.GetHashCode();
		}
		if (DGCLLDNGBKL != 0)
		{
			num ^= DGCLLDNGBKL.GetHashCode();
		}
		if (AGJANNOCDPE != 0)
		{
			num ^= AGJANNOCDPE.GetHashCode();
		}
		if (PGJDCHOKFFP != 0)
		{
			num ^= PGJDCHOKFFP.GetHashCode();
		}
		if (LIIFHJBJMEN != 0)
		{
			num ^= LIIFHJBJMEN.GetHashCode();
		}
		if (FFGEEHBDIFI)
		{
			num ^= FFGEEHBDIFI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MGEIDGIGGKB()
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
	public MGEIDGIGGKB(MGEIDGIGGKB FAGMGGJEEDO)
		: this()
	{
		OGAHMFHPCEC = FAGMGGJEEDO.OGAHMFHPCEC;
		CFKNGNGLEOK = FAGMGGJEEDO.CFKNGNGLEOK;
		GBOKOPJKOKD = FAGMGGJEEDO.GBOKOPJKOKD;
		NDGJHBDJHEN = FAGMGGJEEDO.NDGJHBDJHEN;
		PHPEMOKLHAD = FAGMGGJEEDO.PHPEMOKLHAD;
		GPPENDGGJCI = FAGMGGJEEDO.GPPENDGGJCI;
		BCALNAANBBN = FAGMGGJEEDO.BCALNAANBBN;
		EEPJCKODEHL = FAGMGGJEEDO.EEPJCKODEHL;
		EOIEBFOKCNB = FAGMGGJEEDO.EOIEBFOKCNB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GKPFKAGLMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(LMCEFIBOBLK);
		}
		if (PFCMEJCNCJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PFCMEJCNCJO);
		}
		if (POFEKKHJBJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(POFEKKHJBJG);
		}
		if (DGCLLDNGBKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DGCLLDNGBKL);
		}
		if (AGJANNOCDPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AGJANNOCDPE);
		}
		if (PGJDCHOKFFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PGJDCHOKFFP);
		}
		if (LIIFHJBJMEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LIIFHJBJMEN);
		}
		if (FFGEEHBDIFI)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(FFGEEHBDIFI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGEIDGIGGKB Clone()
	{
		return new MGEIDGIGGKB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MGEIDGIGGKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GKPFKAGLMBB != FAGMGGJEEDO.GKPFKAGLMBB)
		{
			return false;
		}
		if (LMCEFIBOBLK != FAGMGGJEEDO.LMCEFIBOBLK)
		{
			return false;
		}
		if (PFCMEJCNCJO != FAGMGGJEEDO.PFCMEJCNCJO)
		{
			return false;
		}
		if (POFEKKHJBJG != FAGMGGJEEDO.POFEKKHJBJG)
		{
			return false;
		}
		if (DGCLLDNGBKL != FAGMGGJEEDO.DGCLLDNGBKL)
		{
			return false;
		}
		if (AGJANNOCDPE != FAGMGGJEEDO.AGJANNOCDPE)
		{
			return false;
		}
		if (PGJDCHOKFFP != FAGMGGJEEDO.PGJDCHOKFFP)
		{
			return false;
		}
		if (LIIFHJBJMEN != FAGMGGJEEDO.LIIFHJBJMEN)
		{
			return false;
		}
		if (FFGEEHBDIFI != FAGMGGJEEDO.FFGEEHBDIFI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MGEIDGIGGKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GKPFKAGLMBB != 0)
			{
				GKPFKAGLMBB = FAGMGGJEEDO.GKPFKAGLMBB;
			}
			if (FAGMGGJEEDO.LMCEFIBOBLK != 0L)
			{
				LMCEFIBOBLK = FAGMGGJEEDO.LMCEFIBOBLK;
			}
			if (FAGMGGJEEDO.PFCMEJCNCJO != 0)
			{
				PFCMEJCNCJO = FAGMGGJEEDO.PFCMEJCNCJO;
			}
			if (FAGMGGJEEDO.POFEKKHJBJG != 0)
			{
				POFEKKHJBJG = FAGMGGJEEDO.POFEKKHJBJG;
			}
			if (FAGMGGJEEDO.DGCLLDNGBKL != 0)
			{
				DGCLLDNGBKL = FAGMGGJEEDO.DGCLLDNGBKL;
			}
			if (FAGMGGJEEDO.AGJANNOCDPE != 0)
			{
				AGJANNOCDPE = FAGMGGJEEDO.AGJANNOCDPE;
			}
			if (FAGMGGJEEDO.PGJDCHOKFFP != 0)
			{
				PGJDCHOKFFP = FAGMGGJEEDO.PGJDCHOKFFP;
			}
			if (FAGMGGJEEDO.LIIFHJBJMEN != 0)
			{
				LIIFHJBJMEN = FAGMGGJEEDO.LIIFHJBJMEN;
			}
			if (FAGMGGJEEDO.FFGEEHBDIFI)
			{
				FFGEEHBDIFI = FAGMGGJEEDO.FFGEEHBDIFI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GKPFKAGLMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LMCEFIBOBLK);
		}
		if (PFCMEJCNCJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFCMEJCNCJO);
		}
		if (POFEKKHJBJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POFEKKHJBJG);
		}
		if (DGCLLDNGBKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGCLLDNGBKL);
		}
		if (AGJANNOCDPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGJANNOCDPE);
		}
		if (PGJDCHOKFFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGJDCHOKFFP);
		}
		if (LIIFHJBJMEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIIFHJBJMEN);
		}
		if (FFGEEHBDIFI)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
