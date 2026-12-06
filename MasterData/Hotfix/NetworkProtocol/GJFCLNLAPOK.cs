using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GJFCLNLAPOK : IMessage<GJFCLNLAPOK>, IMessage, IEquatable<GJFCLNLAPOK>, IDeepCloneable<GJFCLNLAPOK>, IBufferMessage
{
	private static readonly MessageParser<GJFCLNLAPOK> MMNJJHHIGGP = new MessageParser<GJFCLNLAPOK>(() => new GJFCLNLAPOK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FAJAKBGJFKC = 1;

	private KEODDBIBANI GPDKLIIJFHF;

	public const int LIBOCPCNOKM = 2;

	private bool IHEGDAPJDEF;

	public const int DDHAGAJKEMK = 3;

	private int EEHKGPCDJJP;

	public const int PHEKPEGLOGJ = 4;

	private int KINGCDADPFM;

	public const int DNBEMJFHGLB = 5;

	private uint EJNLGPOEKDO;

	public const int JCIKEIACBMB = 6;

	private bool CCLENFAHOAI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GJFCLNLAPOK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEODDBIBANI JEIHABHDHOH
	{
		get
		{
			return GPDKLIIJFHF;
		}
		set
		{
			GPDKLIIJFHF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EJEIOJLGPKF
	{
		get
		{
			return IHEGDAPJDEF;
		}
		set
		{
			IHEGDAPJDEF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NKADKGAMLLJ
	{
		get
		{
			return EEHKGPCDJJP;
		}
		set
		{
			EEHKGPCDJJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int EOJEDEBMOLB
	{
		get
		{
			return KINGCDADPFM;
		}
		set
		{
			KINGCDADPFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HMBAIKJEIPK
	{
		get
		{
			return EJNLGPOEKDO;
		}
		set
		{
			EJNLGPOEKDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OAEPHCKLCKE
	{
		get
		{
			return CCLENFAHOAI;
		}
		set
		{
			CCLENFAHOAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJFCLNLAPOK()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GPDKLIIJFHF != null)
		{
			num ^= JEIHABHDHOH.GetHashCode();
		}
		if (EJEIOJLGPKF)
		{
			num ^= EJEIOJLGPKF.GetHashCode();
		}
		if (NKADKGAMLLJ != 0)
		{
			num ^= NKADKGAMLLJ.GetHashCode();
		}
		if (EOJEDEBMOLB != 0)
		{
			num ^= EOJEDEBMOLB.GetHashCode();
		}
		if (HMBAIKJEIPK != 0)
		{
			num ^= HMBAIKJEIPK.GetHashCode();
		}
		if (OAEPHCKLCKE)
		{
			num ^= OAEPHCKLCKE.GetHashCode();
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
		if (GPDKLIIJFHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JEIHABHDHOH);
		}
		if (EJEIOJLGPKF)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(EJEIOJLGPKF);
		}
		if (NKADKGAMLLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(NKADKGAMLLJ);
		}
		if (EOJEDEBMOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(EOJEDEBMOLB);
		}
		if (HMBAIKJEIPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HMBAIKJEIPK);
		}
		if (OAEPHCKLCKE)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(OAEPHCKLCKE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 10u:
				if (GPDKLIIJFHF == null)
				{
					JEIHABHDHOH = new KEODDBIBANI();
				}
				NJLELAOLJLP.ReadMessage(JEIHABHDHOH);
				break;
			case 16u:
				EJEIOJLGPKF = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				NKADKGAMLLJ = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				EOJEDEBMOLB = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				HMBAIKJEIPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OAEPHCKLCKE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJFCLNLAPOK(GJFCLNLAPOK FAGMGGJEEDO)
		: this()
	{
		GPDKLIIJFHF = ((FAGMGGJEEDO.GPDKLIIJFHF != null) ? FAGMGGJEEDO.GPDKLIIJFHF.Clone() : null);
		IHEGDAPJDEF = FAGMGGJEEDO.IHEGDAPJDEF;
		EEHKGPCDJJP = FAGMGGJEEDO.EEHKGPCDJJP;
		KINGCDADPFM = FAGMGGJEEDO.KINGCDADPFM;
		EJNLGPOEKDO = FAGMGGJEEDO.EJNLGPOEKDO;
		CCLENFAHOAI = FAGMGGJEEDO.CCLENFAHOAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GJFCLNLAPOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPDKLIIJFHF != null)
		{
			if (GPDKLIIJFHF == null)
			{
				JEIHABHDHOH = new KEODDBIBANI();
			}
			JEIHABHDHOH.MergeFrom(FAGMGGJEEDO.JEIHABHDHOH);
		}
		if (FAGMGGJEEDO.EJEIOJLGPKF)
		{
			EJEIOJLGPKF = FAGMGGJEEDO.EJEIOJLGPKF;
		}
		if (FAGMGGJEEDO.NKADKGAMLLJ != 0)
		{
			NKADKGAMLLJ = FAGMGGJEEDO.NKADKGAMLLJ;
		}
		if (FAGMGGJEEDO.EOJEDEBMOLB != 0)
		{
			EOJEDEBMOLB = FAGMGGJEEDO.EOJEDEBMOLB;
		}
		if (FAGMGGJEEDO.HMBAIKJEIPK != 0)
		{
			HMBAIKJEIPK = FAGMGGJEEDO.HMBAIKJEIPK;
		}
		if (FAGMGGJEEDO.OAEPHCKLCKE)
		{
			OAEPHCKLCKE = FAGMGGJEEDO.OAEPHCKLCKE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPDKLIIJFHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEIHABHDHOH);
		}
		if (EJEIOJLGPKF)
		{
			num += 2;
		}
		if (NKADKGAMLLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NKADKGAMLLJ);
		}
		if (EOJEDEBMOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EOJEDEBMOLB);
		}
		if (HMBAIKJEIPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMBAIKJEIPK);
		}
		if (OAEPHCKLCKE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJFCLNLAPOK Clone()
	{
		return new GJFCLNLAPOK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJFCLNLAPOK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GJFCLNLAPOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JEIHABHDHOH, FAGMGGJEEDO.JEIHABHDHOH))
		{
			return false;
		}
		if (EJEIOJLGPKF != FAGMGGJEEDO.EJEIOJLGPKF)
		{
			return false;
		}
		if (NKADKGAMLLJ != FAGMGGJEEDO.NKADKGAMLLJ)
		{
			return false;
		}
		if (EOJEDEBMOLB != FAGMGGJEEDO.EOJEDEBMOLB)
		{
			return false;
		}
		if (HMBAIKJEIPK != FAGMGGJEEDO.HMBAIKJEIPK)
		{
			return false;
		}
		if (OAEPHCKLCKE != FAGMGGJEEDO.OAEPHCKLCKE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
