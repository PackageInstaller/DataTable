using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIEGLFOPNPO : IMessage<NIEGLFOPNPO>, IMessage, IEquatable<NIEGLFOPNPO>, IDeepCloneable<NIEGLFOPNPO>, IBufferMessage
{
	public enum JANCCAFEAMM
	{
		None = 0,
		HandmadeCommon = 2
	}

	private static readonly MessageParser<NIEGLFOPNPO> MMNJJHHIGGP = new MessageParser<NIEGLFOPNPO>(() => new NIEGLFOPNPO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHNKJFHHPAO = 1;

	private uint JPEACKOPFCP;

	public const int LJMOABGOCLN = 2;

	private object HNPCIJCPDIB;

	private JANCCAFEAMM EHCJABGIIKL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIEGLFOPNPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GCOIMLPPGIH
	{
		get
		{
			return JPEACKOPFCP;
		}
		set
		{
			JPEACKOPFCP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCLJEPDBCKH DLNKGDOLBNG
	{
		get
		{
			if (EHCJABGIIKL != JANCCAFEAMM.HandmadeCommon)
			{
				return null;
			}
			return (PCLJEPDBCKH)HNPCIJCPDIB;
		}
		set
		{
			HNPCIJCPDIB = value;
			EHCJABGIIKL = ((value != null) ? JANCCAFEAMM.HandmadeCommon : JANCCAFEAMM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JANCCAFEAMM LPCPBIHKGHA => EHCJABGIIKL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIEGLFOPNPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GCOIMLPPGIH != FAGMGGJEEDO.GCOIMLPPGIH)
		{
			return false;
		}
		if (!object.Equals(DLNKGDOLBNG, FAGMGGJEEDO.DLNKGDOLBNG))
		{
			return false;
		}
		if (LPCPBIHKGHA != FAGMGGJEEDO.LPCPBIHKGHA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GCOIMLPPGIH != 0)
		{
			num ^= GCOIMLPPGIH.GetHashCode();
		}
		if (EHCJABGIIKL == JANCCAFEAMM.HandmadeCommon)
		{
			num ^= DLNKGDOLBNG.GetHashCode();
		}
		num ^= (int)EHCJABGIIKL;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GCOIMLPPGIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCOIMLPPGIH);
		}
		if (EHCJABGIIKL == JANCCAFEAMM.HandmadeCommon)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLNKGDOLBNG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIEGLFOPNPO(NIEGLFOPNPO FAGMGGJEEDO)
		: this()
	{
		JPEACKOPFCP = FAGMGGJEEDO.JPEACKOPFCP;
		JANCCAFEAMM jANCCAFEAMM = FAGMGGJEEDO.LPCPBIHKGHA;
		if (jANCCAFEAMM == JANCCAFEAMM.HandmadeCommon)
		{
			DLNKGDOLBNG = FAGMGGJEEDO.DLNKGDOLBNG.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIEGLFOPNPO Clone()
	{
		return new NIEGLFOPNPO(this);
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
				GCOIMLPPGIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				PCLJEPDBCKH pCLJEPDBCKH = new PCLJEPDBCKH();
				if (EHCJABGIIKL == JANCCAFEAMM.HandmadeCommon)
				{
					pCLJEPDBCKH.MergeFrom(DLNKGDOLBNG);
				}
				NJLELAOLJLP.ReadMessage(pCLJEPDBCKH);
				DLNKGDOLBNG = pCLJEPDBCKH;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GCOIMLPPGIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GCOIMLPPGIH);
		}
		if (EHCJABGIIKL == JANCCAFEAMM.HandmadeCommon)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DLNKGDOLBNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIEGLFOPNPO()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIEGLFOPNPO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NIEGLFOPNPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GCOIMLPPGIH != 0)
		{
			GCOIMLPPGIH = FAGMGGJEEDO.GCOIMLPPGIH;
		}
		JANCCAFEAMM jANCCAFEAMM = FAGMGGJEEDO.LPCPBIHKGHA;
		if (jANCCAFEAMM == JANCCAFEAMM.HandmadeCommon)
		{
			if (DLNKGDOLBNG == null)
			{
				DLNKGDOLBNG = new PCLJEPDBCKH();
			}
			DLNKGDOLBNG.MergeFrom(FAGMGGJEEDO.DLNKGDOLBNG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void OBJJLHEJNCP()
	{
		EHCJABGIIKL = JANCCAFEAMM.None;
		HNPCIJCPDIB = null;
	}
}
