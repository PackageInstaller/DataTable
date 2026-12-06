using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BGPPBPIBLCI : FNJFJGIKAEC, IMessage<BGPPBPIBLCI>, IMessage, IEquatable<BGPPBPIBLCI>, IDeepCloneable<BGPPBPIBLCI>
{
	private static readonly MessageParser<BGPPBPIBLCI> MMNJJHHIGGP = new MessageParser<BGPPBPIBLCI>(() => new BGPPBPIBLCI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FJPIBFPEHHA = 2;

	private uint IIGDPCJFFKC;

	public const int NHFHKOFEEPO = 3;

	private uint POBOFKGCMNF;

	public const int CFHMLKICJEH = 4;

	private uint HIBHJIBPBAA;

	public const int EKHGPLOFKJL = 5;

	private uint BOEENOFLIHB;

	[DebuggerNonUserCode]
	public static MessageParser<BGPPBPIBLCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunStateSpreadConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PBMJPIBAMED
	{
		get
		{
			return IIGDPCJFFKC;
		}
		set
		{
			IIGDPCJFFKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHHLCLHMEHC
	{
		get
		{
			return POBOFKGCMNF;
		}
		set
		{
			POBOFKGCMNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HAMIHNMFPNK
	{
		get
		{
			return HIBHJIBPBAA;
		}
		set
		{
			HIBHJIBPBAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKBPBNPDNPC
	{
		get
		{
			return BOEENOFLIHB;
		}
		set
		{
			BOEENOFLIHB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BOCIAADKMDF => PBMJPIBAMED;

	public uint LFJHBEGILAP => DHHLCLHMEHC;

	public uint ONHHOJIDHEC => HAMIHNMFPNK;

	public uint FIHPDNBDPLM => OKBPBNPDNPC;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PBMJPIBAMED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBMJPIBAMED);
		}
		if (DHHLCLHMEHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHHLCLHMEHC);
		}
		if (HAMIHNMFPNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAMIHNMFPNK);
		}
		if (OKBPBNPDNPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKBPBNPDNPC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BGPPBPIBLCI Clone()
	{
		return new BGPPBPIBLCI(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(BGPPBPIBLCI FAGMGGJEEDO)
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
		if (PBMJPIBAMED != FAGMGGJEEDO.PBMJPIBAMED)
		{
			return false;
		}
		if (DHHLCLHMEHC != FAGMGGJEEDO.DHHLCLHMEHC)
		{
			return false;
		}
		if (HAMIHNMFPNK != FAGMGGJEEDO.HAMIHNMFPNK)
		{
			return false;
		}
		if (OKBPBNPDNPC != FAGMGGJEEDO.OKBPBNPDNPC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PBMJPIBAMED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PBMJPIBAMED);
		}
		if (DHHLCLHMEHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DHHLCLHMEHC);
		}
		if (HAMIHNMFPNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HAMIHNMFPNK);
		}
		if (OKBPBNPDNPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OKBPBNPDNPC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BGPPBPIBLCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PBMJPIBAMED != 0)
			{
				PBMJPIBAMED = FAGMGGJEEDO.PBMJPIBAMED;
			}
			if (FAGMGGJEEDO.DHHLCLHMEHC != 0)
			{
				DHHLCLHMEHC = FAGMGGJEEDO.DHHLCLHMEHC;
			}
			if (FAGMGGJEEDO.HAMIHNMFPNK != 0)
			{
				HAMIHNMFPNK = FAGMGGJEEDO.HAMIHNMFPNK;
			}
			if (FAGMGGJEEDO.OKBPBNPDNPC != 0)
			{
				OKBPBNPDNPC = FAGMGGJEEDO.OKBPBNPDNPC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PBMJPIBAMED != 0)
		{
			num ^= PBMJPIBAMED.GetHashCode();
		}
		if (DHHLCLHMEHC != 0)
		{
			num ^= DHHLCLHMEHC.GetHashCode();
		}
		if (HAMIHNMFPNK != 0)
		{
			num ^= HAMIHNMFPNK.GetHashCode();
		}
		if (OKBPBNPDNPC != 0)
		{
			num ^= OKBPBNPDNPC.GetHashCode();
		}
		return num;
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
				PBMJPIBAMED = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DHHLCLHMEHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HAMIHNMFPNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OKBPBNPDNPC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BGPPBPIBLCI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGPPBPIBLCI);
	}

	[DebuggerNonUserCode]
	public BGPPBPIBLCI(BGPPBPIBLCI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IIGDPCJFFKC = FAGMGGJEEDO.IIGDPCJFFKC;
		POBOFKGCMNF = FAGMGGJEEDO.POBOFKGCMNF;
		HIBHJIBPBAA = FAGMGGJEEDO.HIBHJIBPBAA;
		BOEENOFLIHB = FAGMGGJEEDO.BOEENOFLIHB;
	}
}
