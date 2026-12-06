using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NDIBAADCHIL : FNJFJGIKAEC, IMessage<NDIBAADCHIL>, IMessage, IEquatable<NDIBAADCHIL>, IDeepCloneable<NDIBAADCHIL>
{
	private static readonly MessageParser<NDIBAADCHIL> MMNJJHHIGGP = new MessageParser<NDIBAADCHIL>(() => new NDIBAADCHIL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NPODHDAMNOI = 2;

	private uint HMIBAMICFIK;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int JOGMAPECBPI = 4;

	private uint ADILGLJIKOL;

	public const int DHCBGCOEBOH = 5;

	private uint HPOLOKHEMFF;

	[DebuggerNonUserCode]
	public static MessageParser<NDIBAADCHIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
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
	public uint KMOADEHGHGO
	{
		get
		{
			return HMIBAMICFIK;
		}
		set
		{
			HMIBAMICFIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCIGDBDIPKC
	{
		get
		{
			return ADILGLJIKOL;
		}
		set
		{
			ADILGLJIKOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EEFPLKDGMNN
	{
		get
		{
			return HPOLOKHEMFF;
		}
		set
		{
			HPOLOKHEMFF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KNKKOKLLMCC => KMOADEHGHGO;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CHLOOJCBMLD => MCIGDBDIPKC;

	public uint PCNAKPDGOJJ => EEFPLKDGMNN;

	[DebuggerNonUserCode]
	public NDIBAADCHIL Clone()
	{
		return new NDIBAADCHIL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NDIBAADCHIL FAGMGGJEEDO)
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
		if (KMOADEHGHGO != FAGMGGJEEDO.KMOADEHGHGO)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (MCIGDBDIPKC != FAGMGGJEEDO.MCIGDBDIPKC)
		{
			return false;
		}
		if (EEFPLKDGMNN != FAGMGGJEEDO.EEFPLKDGMNN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KMOADEHGHGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MCIGDBDIPKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EEFPLKDGMNN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDIBAADCHIL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KMOADEHGHGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KMOADEHGHGO);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (MCIGDBDIPKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MCIGDBDIPKC);
		}
		if (EEFPLKDGMNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EEFPLKDGMNN);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NDIBAADCHIL(NDIBAADCHIL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMIBAMICFIK = FAGMGGJEEDO.HMIBAMICFIK;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ADILGLJIKOL = FAGMGGJEEDO.ADILGLJIKOL;
		HPOLOKHEMFF = FAGMGGJEEDO.HPOLOKHEMFF;
	}

	[DebuggerNonUserCode]
	public NDIBAADCHIL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KMOADEHGHGO != 0)
		{
			num ^= KMOADEHGHGO.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (MCIGDBDIPKC != 0)
		{
			num ^= MCIGDBDIPKC.GetHashCode();
		}
		if (EEFPLKDGMNN != 0)
		{
			num ^= EEFPLKDGMNN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KMOADEHGHGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMOADEHGHGO);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (MCIGDBDIPKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCIGDBDIPKC);
		}
		if (EEFPLKDGMNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEFPLKDGMNN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NDIBAADCHIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KMOADEHGHGO != 0)
			{
				KMOADEHGHGO = FAGMGGJEEDO.KMOADEHGHGO;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.MCIGDBDIPKC != 0)
			{
				MCIGDBDIPKC = FAGMGGJEEDO.MCIGDBDIPKC;
			}
			if (FAGMGGJEEDO.EEFPLKDGMNN != 0)
			{
				EEFPLKDGMNN = FAGMGGJEEDO.EEFPLKDGMNN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
