using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LJPPBEKAOIL : IMessage<LJPPBEKAOIL>, IMessage, IEquatable<LJPPBEKAOIL>, IDeepCloneable<LJPPBEKAOIL>, IBufferMessage
{
	private static readonly MessageParser<LJPPBEKAOIL> MMNJJHHIGGP = new MessageParser<LJPPBEKAOIL>(() => new LJPPBEKAOIL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFEHHDENKNL = 1;

	private bool ABINIBEJIOK;

	public const int PKGNGPPHMIP = 2;

	private bool DNKJIOMJPMI;

	public const int ICHFHFLBADP = 3;

	private uint BBHMMIFHAEB;

	public const int KBKFMBLMDAI = 4;

	private uint FLHACPALPJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LJPPBEKAOIL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FGFLJALLNNH
	{
		get
		{
			return ABINIBEJIOK;
		}
		set
		{
			ABINIBEJIOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LNFIBBILBBP
	{
		get
		{
			return DNKJIOMJPMI;
		}
		set
		{
			DNKJIOMJPMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DNBAJNPCNAC
	{
		get
		{
			return BBHMMIFHAEB;
		}
		set
		{
			BBHMMIFHAEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GHCENHKAJGF
	{
		get
		{
			return FLHACPALPJI;
		}
		set
		{
			FLHACPALPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LJPPBEKAOIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGFLJALLNNH != FAGMGGJEEDO.FGFLJALLNNH)
		{
			return false;
		}
		if (LNFIBBILBBP != FAGMGGJEEDO.LNFIBBILBBP)
		{
			return false;
		}
		if (DNBAJNPCNAC != FAGMGGJEEDO.DNBAJNPCNAC)
		{
			return false;
		}
		if (GHCENHKAJGF != FAGMGGJEEDO.GHCENHKAJGF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FGFLJALLNNH)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(FGFLJALLNNH);
		}
		if (LNFIBBILBBP)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LNFIBBILBBP);
		}
		if (DNBAJNPCNAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DNBAJNPCNAC);
		}
		if (GHCENHKAJGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GHCENHKAJGF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public int CalculateSize()
	{
		int num = 0;
		if (FGFLJALLNNH)
		{
			num += 2;
		}
		if (LNFIBBILBBP)
		{
			num += 2;
		}
		if (DNBAJNPCNAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNBAJNPCNAC);
		}
		if (GHCENHKAJGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHCENHKAJGF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LJPPBEKAOIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGFLJALLNNH)
			{
				FGFLJALLNNH = FAGMGGJEEDO.FGFLJALLNNH;
			}
			if (FAGMGGJEEDO.LNFIBBILBBP)
			{
				LNFIBBILBBP = FAGMGGJEEDO.LNFIBBILBBP;
			}
			if (FAGMGGJEEDO.DNBAJNPCNAC != 0)
			{
				DNBAJNPCNAC = FAGMGGJEEDO.DNBAJNPCNAC;
			}
			if (FAGMGGJEEDO.GHCENHKAJGF != 0)
			{
				GHCENHKAJGF = FAGMGGJEEDO.GHCENHKAJGF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJPPBEKAOIL(LJPPBEKAOIL FAGMGGJEEDO)
		: this()
	{
		ABINIBEJIOK = FAGMGGJEEDO.ABINIBEJIOK;
		DNKJIOMJPMI = FAGMGGJEEDO.DNKJIOMJPMI;
		BBHMMIFHAEB = FAGMGGJEEDO.BBHMMIFHAEB;
		FLHACPALPJI = FAGMGGJEEDO.FLHACPALPJI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJPPBEKAOIL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FGFLJALLNNH)
		{
			num ^= FGFLJALLNNH.GetHashCode();
		}
		if (LNFIBBILBBP)
		{
			num ^= LNFIBBILBBP.GetHashCode();
		}
		if (DNBAJNPCNAC != 0)
		{
			num ^= DNBAJNPCNAC.GetHashCode();
		}
		if (GHCENHKAJGF != 0)
		{
			num ^= GHCENHKAJGF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJPPBEKAOIL()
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
				FGFLJALLNNH = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				LNFIBBILBBP = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				DNBAJNPCNAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GHCENHKAJGF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJPPBEKAOIL Clone()
	{
		return new LJPPBEKAOIL(this);
	}
}
