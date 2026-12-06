using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ABELPDGFOMP : IMessage<ABELPDGFOMP>, IMessage, IEquatable<ABELPDGFOMP>, IDeepCloneable<ABELPDGFOMP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ABELPDGFOMP> MMNJJHHIGGP = new MessageParser<ABELPDGFOMP>(() => new ABELPDGFOMP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 4;

	private uint LEEGEFDPOFE;

	public const int DMOFCIEGJMJ = 2;

	private bool JIMKFPAPJNE;

	public const int AOMFEELIAMI = 3;

	private BELNHMPKJFP JOAMJMMGLNE;

	public const int LJBIJJGOFLL = 5;

	private long OMAJABJDNOB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ABELPDGFOMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CIHOBLAFLGL
	{
		get
		{
			return JIMKFPAPJNE;
		}
		set
		{
			JIMKFPAPJNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BELNHMPKJFP DPKKCNDIHKI
	{
		get
		{
			return JOAMJMMGLNE;
		}
		set
		{
			JOAMJMMGLNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABELPDGFOMP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (CIHOBLAFLGL)
		{
			num ^= CIHOBLAFLGL.GetHashCode();
		}
		if (JOAMJMMGLNE != null)
		{
			num ^= DPKKCNDIHKI.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12505u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (CIHOBLAFLGL)
		{
			num += 2;
		}
		if (JOAMJMMGLNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPKKCNDIHKI);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABELPDGFOMP(ABELPDGFOMP FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		JIMKFPAPJNE = FAGMGGJEEDO.JIMKFPAPJNE;
		JOAMJMMGLNE = ((FAGMGGJEEDO.JOAMJMMGLNE != null) ? FAGMGGJEEDO.JOAMJMMGLNE.Clone() : null);
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ABELPDGFOMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.CIHOBLAFLGL)
		{
			CIHOBLAFLGL = FAGMGGJEEDO.CIHOBLAFLGL;
		}
		if (FAGMGGJEEDO.JOAMJMMGLNE != null)
		{
			if (JOAMJMMGLNE == null)
			{
				DPKKCNDIHKI = new BELNHMPKJFP();
			}
			DPKKCNDIHKI.MergeFrom(FAGMGGJEEDO.DPKKCNDIHKI);
		}
		if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
		{
			OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CIHOBLAFLGL)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CIHOBLAFLGL);
		}
		if (JOAMJMMGLNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DPKKCNDIHKI);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABELPDGFOMP Clone()
	{
		return new ABELPDGFOMP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ABELPDGFOMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (CIHOBLAFLGL != FAGMGGJEEDO.CIHOBLAFLGL)
		{
			return false;
		}
		if (!object.Equals(DPKKCNDIHKI, FAGMGGJEEDO.DPKKCNDIHKI))
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 16u:
				CIHOBLAFLGL = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				if (JOAMJMMGLNE == null)
				{
					DPKKCNDIHKI = new BELNHMPKJFP();
				}
				NJLELAOLJLP.ReadMessage(DPKKCNDIHKI);
				break;
			case 32u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			}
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABELPDGFOMP()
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
}
