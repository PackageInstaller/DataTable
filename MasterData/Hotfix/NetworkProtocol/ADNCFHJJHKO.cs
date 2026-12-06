using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ADNCFHJJHKO : IMessage<ADNCFHJJHKO>, IMessage, IEquatable<ADNCFHJJHKO>, IDeepCloneable<ADNCFHJJHKO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ADNCFHJJHKO> MMNJJHHIGGP = new MessageParser<ADNCFHJJHKO>(() => new ADNCFHJJHKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MFBDMMOGJJL = 1;

	private uint MDHKIKLLPEI;

	public const int ELOGJFGPNIB = 2;

	private int DNBFOFGEOBF;

	public const int NDBMAGALECM = 3;

	private int HFMGFGPKPHD;

	public const int JNINPFNIBCF = 4;

	private int CGNBKNJAELN;

	public const int HCFPKANEKKE = 5;

	private int PFDFOHAPHKM;

	public const int GKCDCNKKPJI = 6;

	private bool MIEOBOJHHBO;

	public const int JKGFACKKACP = 7;

	private uint HBKCMAECECF;

	public const int NNMMDOOOHPL = 8;

	private ulong BFKNCMFJMDH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ADNCFHJJHKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(135);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKLMPILBICA
	{
		get
		{
			return MDHKIKLLPEI;
		}
		set
		{
			MDHKIKLLPEI = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[Obsolete]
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

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[Obsolete]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LNJNEDCEIMG
	{
		get
		{
			return MIEOBOJHHBO;
		}
		set
		{
			MIEOBOJHHBO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FEKLIJBAEAJ
	{
		get
		{
			return HBKCMAECECF;
		}
		set
		{
			HBKCMAECECF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EDMJDJNPBIL
	{
		get
		{
			return BFKNCMFJMDH;
		}
		set
		{
			BFKNCMFJMDH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IKLMPILBICA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKLMPILBICA);
		}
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
		if (LNJNEDCEIMG)
		{
			num += 2;
		}
		if (FEKLIJBAEAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEKLIJBAEAJ);
		}
		if (EDMJDJNPBIL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EDMJDJNPBIL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKLMPILBICA != 0)
		{
			num ^= IKLMPILBICA.GetHashCode();
		}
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
		if (LNJNEDCEIMG)
		{
			num ^= LNJNEDCEIMG.GetHashCode();
		}
		if (FEKLIJBAEAJ != 0)
		{
			num ^= FEKLIJBAEAJ.GetHashCode();
		}
		if (EDMJDJNPBIL != 0L)
		{
			num ^= EDMJDJNPBIL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ADNCFHJJHKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IKLMPILBICA != FAGMGGJEEDO.IKLMPILBICA)
		{
			return false;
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
		if (LNJNEDCEIMG != FAGMGGJEEDO.LNJNEDCEIMG)
		{
			return false;
		}
		if (FEKLIJBAEAJ != FAGMGGJEEDO.FEKLIJBAEAJ)
		{
			return false;
		}
		if (EDMJDJNPBIL != FAGMGGJEEDO.EDMJDJNPBIL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADNCFHJJHKO Clone()
	{
		return new ADNCFHJJHKO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADNCFHJJHKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IKLMPILBICA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IKLMPILBICA);
		}
		if (ABLIGHJLCFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ABLIGHJLCFC);
		}
		if (ONPFKGBAJEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ONPFKGBAJEE);
		}
		if (JJMLPJIAGIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JJMLPJIAGIK);
		}
		if (NEFGIKJACNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(NEFGIKJACNO);
		}
		if (LNJNEDCEIMG)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(LNJNEDCEIMG);
		}
		if (FEKLIJBAEAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FEKLIJBAEAJ);
		}
		if (EDMJDJNPBIL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt64(EDMJDJNPBIL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29146u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ADNCFHJJHKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IKLMPILBICA != 0)
			{
				IKLMPILBICA = FAGMGGJEEDO.IKLMPILBICA;
			}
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
			if (FAGMGGJEEDO.LNJNEDCEIMG)
			{
				LNJNEDCEIMG = FAGMGGJEEDO.LNJNEDCEIMG;
			}
			if (FAGMGGJEEDO.FEKLIJBAEAJ != 0)
			{
				FEKLIJBAEAJ = FAGMGGJEEDO.FEKLIJBAEAJ;
			}
			if (FAGMGGJEEDO.EDMJDJNPBIL != 0L)
			{
				EDMJDJNPBIL = FAGMGGJEEDO.EDMJDJNPBIL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADNCFHJJHKO(ADNCFHJJHKO FAGMGGJEEDO)
		: this()
	{
		MDHKIKLLPEI = FAGMGGJEEDO.MDHKIKLLPEI;
		DNBFOFGEOBF = FAGMGGJEEDO.DNBFOFGEOBF;
		HFMGFGPKPHD = FAGMGGJEEDO.HFMGFGPKPHD;
		CGNBKNJAELN = FAGMGGJEEDO.CGNBKNJAELN;
		PFDFOHAPHKM = FAGMGGJEEDO.PFDFOHAPHKM;
		MIEOBOJHHBO = FAGMGGJEEDO.MIEOBOJHHBO;
		HBKCMAECECF = FAGMGGJEEDO.HBKCMAECECF;
		BFKNCMFJMDH = FAGMGGJEEDO.BFKNCMFJMDH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				IKLMPILBICA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ABLIGHJLCFC = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				ONPFKGBAJEE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JJMLPJIAGIK = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				NEFGIKJACNO = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				LNJNEDCEIMG = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				FEKLIJBAEAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EDMJDJNPBIL = NJLELAOLJLP.ReadUInt64();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADNCFHJJHKO()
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
