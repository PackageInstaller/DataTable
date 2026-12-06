using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PHFHLPOCEAP : FNJFJGIKAEC, IMessage<PHFHLPOCEAP>, IMessage, IEquatable<PHFHLPOCEAP>, IDeepCloneable<PHFHLPOCEAP>
{
	private static readonly MessageParser<PHFHLPOCEAP> MMNJJHHIGGP = new MessageParser<PHFHLPOCEAP>(() => new PHFHLPOCEAP());

	public const int BBEHEEFOCOE = 1;

	private int KKJNPKKOGNM;

	public const int BOPFDIPKJIC = 2;

	private int CAAIEHKLKOP;

	public const int CDJEBGPIPAA = 3;

	private int ODHOAJKGDAE;

	public const int LPIFGOHCPNK = 4;

	private int PHEBNMKKHKC;

	public const int PJDOPGDPOIM = 5;

	private int OCFGFJMFCFC;

	public const int BADLBBHEPIP = 6;

	private uint DPBDJMMOOMJ;

	public const int LEDFODDOAPG = 7;

	private int OLGCDBKIFGG;

	[DebuggerNonUserCode]
	public static MessageParser<PHFHLPOCEAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PersonalInformationGlobalConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int GMNAABLKBEM
	{
		get
		{
			return KKJNPKKOGNM;
		}
		set
		{
			KKJNPKKOGNM = value;
		}
	}

	[DebuggerNonUserCode]
	public int CLIHPIGGHPK
	{
		get
		{
			return CAAIEHKLKOP;
		}
		set
		{
			CAAIEHKLKOP = value;
		}
	}

	[DebuggerNonUserCode]
	public int ADMACNDLJEF
	{
		get
		{
			return ODHOAJKGDAE;
		}
		set
		{
			ODHOAJKGDAE = value;
		}
	}

	[DebuggerNonUserCode]
	public int MLNLEJLGIKF
	{
		get
		{
			return PHEBNMKKHKC;
		}
		set
		{
			PHEBNMKKHKC = value;
		}
	}

	[DebuggerNonUserCode]
	public int NOGMBAJNEGD
	{
		get
		{
			return OCFGFJMFCFC;
		}
		set
		{
			OCFGFJMFCFC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCFOHMCEPNE
	{
		get
		{
			return DPBDJMMOOMJ;
		}
		set
		{
			DPBDJMMOOMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JIHBPOFIFMI
	{
		get
		{
			return OLGCDBKIFGG;
		}
		set
		{
			OLGCDBKIFGG = value;
		}
	}

	[DebuggerNonUserCode]
	public PHFHLPOCEAP()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PHFHLPOCEAP Clone()
	{
		return new PHFHLPOCEAP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GMNAABLKBEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GMNAABLKBEM);
		}
		if (CLIHPIGGHPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CLIHPIGGHPK);
		}
		if (ADMACNDLJEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ADMACNDLJEF);
		}
		if (MLNLEJLGIKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MLNLEJLGIKF);
		}
		if (NOGMBAJNEGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NOGMBAJNEGD);
		}
		if (GCFOHMCEPNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCFOHMCEPNE);
		}
		if (JIHBPOFIFMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JIHBPOFIFMI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GMNAABLKBEM != 0)
		{
			num ^= GMNAABLKBEM.GetHashCode();
		}
		if (CLIHPIGGHPK != 0)
		{
			num ^= CLIHPIGGHPK.GetHashCode();
		}
		if (ADMACNDLJEF != 0)
		{
			num ^= ADMACNDLJEF.GetHashCode();
		}
		if (MLNLEJLGIKF != 0)
		{
			num ^= MLNLEJLGIKF.GetHashCode();
		}
		if (NOGMBAJNEGD != 0)
		{
			num ^= NOGMBAJNEGD.GetHashCode();
		}
		if (GCFOHMCEPNE != 0)
		{
			num ^= GCFOHMCEPNE.GetHashCode();
		}
		if (JIHBPOFIFMI != 0)
		{
			num ^= JIHBPOFIFMI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GMNAABLKBEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(GMNAABLKBEM);
		}
		if (CLIHPIGGHPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CLIHPIGGHPK);
		}
		if (ADMACNDLJEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ADMACNDLJEF);
		}
		if (MLNLEJLGIKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(MLNLEJLGIKF);
		}
		if (NOGMBAJNEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(NOGMBAJNEGD);
		}
		if (GCFOHMCEPNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GCFOHMCEPNE);
		}
		if (JIHBPOFIFMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(JIHBPOFIFMI);
		}
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public PHFHLPOCEAP(PHFHLPOCEAP FAGMGGJEEDO)
		: this()
	{
		KKJNPKKOGNM = FAGMGGJEEDO.KKJNPKKOGNM;
		CAAIEHKLKOP = FAGMGGJEEDO.CAAIEHKLKOP;
		ODHOAJKGDAE = FAGMGGJEEDO.ODHOAJKGDAE;
		PHEBNMKKHKC = FAGMGGJEEDO.PHEBNMKKHKC;
		OCFGFJMFCFC = FAGMGGJEEDO.OCFGFJMFCFC;
		DPBDJMMOOMJ = FAGMGGJEEDO.DPBDJMMOOMJ;
		OLGCDBKIFGG = FAGMGGJEEDO.OLGCDBKIFGG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PHFHLPOCEAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GMNAABLKBEM != 0)
			{
				GMNAABLKBEM = FAGMGGJEEDO.GMNAABLKBEM;
			}
			if (FAGMGGJEEDO.CLIHPIGGHPK != 0)
			{
				CLIHPIGGHPK = FAGMGGJEEDO.CLIHPIGGHPK;
			}
			if (FAGMGGJEEDO.ADMACNDLJEF != 0)
			{
				ADMACNDLJEF = FAGMGGJEEDO.ADMACNDLJEF;
			}
			if (FAGMGGJEEDO.MLNLEJLGIKF != 0)
			{
				MLNLEJLGIKF = FAGMGGJEEDO.MLNLEJLGIKF;
			}
			if (FAGMGGJEEDO.NOGMBAJNEGD != 0)
			{
				NOGMBAJNEGD = FAGMGGJEEDO.NOGMBAJNEGD;
			}
			if (FAGMGGJEEDO.GCFOHMCEPNE != 0)
			{
				GCFOHMCEPNE = FAGMGGJEEDO.GCFOHMCEPNE;
			}
			if (FAGMGGJEEDO.JIHBPOFIFMI != 0)
			{
				JIHBPOFIFMI = FAGMGGJEEDO.JIHBPOFIFMI;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PHFHLPOCEAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GMNAABLKBEM != FAGMGGJEEDO.GMNAABLKBEM)
		{
			return false;
		}
		if (CLIHPIGGHPK != FAGMGGJEEDO.CLIHPIGGHPK)
		{
			return false;
		}
		if (ADMACNDLJEF != FAGMGGJEEDO.ADMACNDLJEF)
		{
			return false;
		}
		if (MLNLEJLGIKF != FAGMGGJEEDO.MLNLEJLGIKF)
		{
			return false;
		}
		if (NOGMBAJNEGD != FAGMGGJEEDO.NOGMBAJNEGD)
		{
			return false;
		}
		if (GCFOHMCEPNE != FAGMGGJEEDO.GCFOHMCEPNE)
		{
			return false;
		}
		if (JIHBPOFIFMI != FAGMGGJEEDO.JIHBPOFIFMI)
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
				GMNAABLKBEM = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				CLIHPIGGHPK = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				ADMACNDLJEF = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				MLNLEJLGIKF = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				NOGMBAJNEGD = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				GCFOHMCEPNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JIHBPOFIFMI = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHFHLPOCEAP);
	}
}
