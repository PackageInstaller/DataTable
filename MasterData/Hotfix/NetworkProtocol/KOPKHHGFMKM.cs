using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KOPKHHGFMKM : IMessage<KOPKHHGFMKM>, IMessage, IEquatable<KOPKHHGFMKM>, IDeepCloneable<KOPKHHGFMKM>, IBufferMessage
{
	private static readonly MessageParser<KOPKHHGFMKM> MMNJJHHIGGP = new MessageParser<KOPKHHGFMKM>(() => new KOPKHHGFMKM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ELOGJFGPNIB = 1;

	private int DNBFOFGEOBF;

	public const int NDBMAGALECM = 2;

	private int HFMGFGPKPHD;

	public const int JNINPFNIBCF = 3;

	private int CGNBKNJAELN;

	public const int HCFPKANEKKE = 4;

	private int PFDFOHAPHKM;

	public const int LCHDOIHDIAO = 5;

	private int IFHJNOOAIAN;

	public const int IEPNBHIKBLL = 6;

	private int ODCKFCFDEIB;

	public const int DGBGLGOOCGF = 7;

	private int BCPCIIPGFLH;

	public const int PEONMMKBJDB = 8;

	private int PEFAFIKHPHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KOPKHHGFMKM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ABLIGHJLCFC
	{
		get
		{
			return DNBFOFGEOBF;
		}
		set
		{
			DNBFOFGEOBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ONPFKGBAJEE
	{
		get
		{
			return HFMGFGPKPHD;
		}
		set
		{
			HFMGFGPKPHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JJMLPJIAGIK
	{
		get
		{
			return CGNBKNJAELN;
		}
		set
		{
			CGNBKNJAELN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NEFGIKJACNO
	{
		get
		{
			return PFDFOHAPHKM;
		}
		set
		{
			PFDFOHAPHKM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BKAGELEJOMP
	{
		get
		{
			return IFHJNOOAIAN;
		}
		set
		{
			IFHJNOOAIAN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NFEHKHNFADN
	{
		get
		{
			return ODCKFCFDEIB;
		}
		set
		{
			ODCKFCFDEIB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OINGFHDOEDE
	{
		get
		{
			return BCPCIIPGFLH;
		}
		set
		{
			BCPCIIPGFLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DKIPFMJIFJJ
	{
		get
		{
			return PEFAFIKHPHK;
		}
		set
		{
			PEFAFIKHPHK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KOPKHHGFMKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ABLIGHJLCFC != FAGMGGJEEDO.ABLIGHJLCFC)
		{
			return false;
		}
		if (ONPFKGBAJEE != FAGMGGJEEDO.ONPFKGBAJEE)
		{
			return false;
		}
		if (JJMLPJIAGIK != FAGMGGJEEDO.JJMLPJIAGIK)
		{
			return false;
		}
		if (NEFGIKJACNO != FAGMGGJEEDO.NEFGIKJACNO)
		{
			return false;
		}
		if (BKAGELEJOMP != FAGMGGJEEDO.BKAGELEJOMP)
		{
			return false;
		}
		if (NFEHKHNFADN != FAGMGGJEEDO.NFEHKHNFADN)
		{
			return false;
		}
		if (OINGFHDOEDE != FAGMGGJEEDO.OINGFHDOEDE)
		{
			return false;
		}
		if (DKIPFMJIFJJ != FAGMGGJEEDO.DKIPFMJIFJJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ABLIGHJLCFC != 0)
		{
			num ^= ABLIGHJLCFC.GetHashCode();
		}
		if (ONPFKGBAJEE != 0)
		{
			num ^= ONPFKGBAJEE.GetHashCode();
		}
		if (JJMLPJIAGIK != 0)
		{
			num ^= JJMLPJIAGIK.GetHashCode();
		}
		if (NEFGIKJACNO != 0)
		{
			num ^= NEFGIKJACNO.GetHashCode();
		}
		if (BKAGELEJOMP != 0)
		{
			num ^= BKAGELEJOMP.GetHashCode();
		}
		if (NFEHKHNFADN != 0)
		{
			num ^= NFEHKHNFADN.GetHashCode();
		}
		if (OINGFHDOEDE != 0)
		{
			num ^= OINGFHDOEDE.GetHashCode();
		}
		if (DKIPFMJIFJJ != 0)
		{
			num ^= DKIPFMJIFJJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOPKHHGFMKM Clone()
	{
		return new KOPKHHGFMKM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ABLIGHJLCFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ABLIGHJLCFC);
		}
		if (ONPFKGBAJEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ONPFKGBAJEE);
		}
		if (JJMLPJIAGIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JJMLPJIAGIK);
		}
		if (NEFGIKJACNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NEFGIKJACNO);
		}
		if (BKAGELEJOMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BKAGELEJOMP);
		}
		if (NFEHKHNFADN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NFEHKHNFADN);
		}
		if (OINGFHDOEDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OINGFHDOEDE);
		}
		if (DKIPFMJIFJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DKIPFMJIFJJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KOPKHHGFMKM(KOPKHHGFMKM FAGMGGJEEDO)
		: this()
	{
		DNBFOFGEOBF = FAGMGGJEEDO.DNBFOFGEOBF;
		HFMGFGPKPHD = FAGMGGJEEDO.HFMGFGPKPHD;
		CGNBKNJAELN = FAGMGGJEEDO.CGNBKNJAELN;
		PFDFOHAPHKM = FAGMGGJEEDO.PFDFOHAPHKM;
		IFHJNOOAIAN = FAGMGGJEEDO.IFHJNOOAIAN;
		ODCKFCFDEIB = FAGMGGJEEDO.ODCKFCFDEIB;
		BCPCIIPGFLH = FAGMGGJEEDO.BCPCIIPGFLH;
		PEFAFIKHPHK = FAGMGGJEEDO.PEFAFIKHPHK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KOPKHHGFMKM()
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
		return Equals(FAGMGGJEEDO as KOPKHHGFMKM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KOPKHHGFMKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ABLIGHJLCFC != 0)
			{
				ABLIGHJLCFC = FAGMGGJEEDO.ABLIGHJLCFC;
			}
			if (FAGMGGJEEDO.ONPFKGBAJEE != 0)
			{
				ONPFKGBAJEE = FAGMGGJEEDO.ONPFKGBAJEE;
			}
			if (FAGMGGJEEDO.JJMLPJIAGIK != 0)
			{
				JJMLPJIAGIK = FAGMGGJEEDO.JJMLPJIAGIK;
			}
			if (FAGMGGJEEDO.NEFGIKJACNO != 0)
			{
				NEFGIKJACNO = FAGMGGJEEDO.NEFGIKJACNO;
			}
			if (FAGMGGJEEDO.BKAGELEJOMP != 0)
			{
				BKAGELEJOMP = FAGMGGJEEDO.BKAGELEJOMP;
			}
			if (FAGMGGJEEDO.NFEHKHNFADN != 0)
			{
				NFEHKHNFADN = FAGMGGJEEDO.NFEHKHNFADN;
			}
			if (FAGMGGJEEDO.OINGFHDOEDE != 0)
			{
				OINGFHDOEDE = FAGMGGJEEDO.OINGFHDOEDE;
			}
			if (FAGMGGJEEDO.DKIPFMJIFJJ != 0)
			{
				DKIPFMJIFJJ = FAGMGGJEEDO.DKIPFMJIFJJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				ABLIGHJLCFC = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				ONPFKGBAJEE = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				JJMLPJIAGIK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				NEFGIKJACNO = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				BKAGELEJOMP = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				NFEHKHNFADN = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				OINGFHDOEDE = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				DKIPFMJIFJJ = NJLELAOLJLP.ReadInt32();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ABLIGHJLCFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(ABLIGHJLCFC);
		}
		if (ONPFKGBAJEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ONPFKGBAJEE);
		}
		if (JJMLPJIAGIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(JJMLPJIAGIK);
		}
		if (NEFGIKJACNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(NEFGIKJACNO);
		}
		if (BKAGELEJOMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(BKAGELEJOMP);
		}
		if (NFEHKHNFADN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(NFEHKHNFADN);
		}
		if (OINGFHDOEDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(OINGFHDOEDE);
		}
		if (DKIPFMJIFJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(DKIPFMJIFJJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
