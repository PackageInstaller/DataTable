using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HKJJBOEJBAJ : FNJFJGIKAEC, IMessage<HKJJBOEJBAJ>, IMessage, IEquatable<HKJJBOEJBAJ>, IDeepCloneable<HKJJBOEJBAJ>
{
	private static readonly MessageParser<HKJJBOEJBAJ> MMNJJHHIGGP = new MessageParser<HKJJBOEJBAJ>(() => new HKJJBOEJBAJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFJJDDOEBAP = 2;

	private uint HJPHIGGLCOB;

	public const int JKDIFLCEFCE = 3;

	private uint AJCAOLCPKLJ;

	public const int KFMPMPKEFNC = 4;

	private string MFCDAAJJPHK = "";

	public const int OBINIPCKJAP = 5;

	private uint JHKMFMOEOBE;

	public const int OMPJOCIIFCN = 6;

	private uint JDOJIDJBIAK;

	public const int CBDPJIFFFHD = 7;

	private uint OLBGJIDJPIG;

	public const int FMIKDBHAOAP = 8;

	private uint LPHNDIJBJEI;

	public const int JMFGAGAJGHB = 9;

	private string PDAJEMGOAPN = "";

	public const int FIPMOLCEBBC = 10;

	private uint EHIFLJMAMBK;

	[DebuggerNonUserCode]
	public static MessageParser<HKJJBOEJBAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormRoomReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANDPFPIJAN
	{
		get
		{
			return HJPHIGGLCOB;
		}
		set
		{
			HJPHIGGLCOB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FCHEDIPLFHF
	{
		get
		{
			return MFCDAAJJPHK;
		}
		set
		{
			MFCDAAJJPHK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AINENEGIJOC
	{
		get
		{
			return JHKMFMOEOBE;
		}
		set
		{
			JHKMFMOEOBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LINEPPGAIOD
	{
		get
		{
			return JDOJIDJBIAK;
		}
		set
		{
			JDOJIDJBIAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CPPALAJHHOH
	{
		get
		{
			return OLBGJIDJPIG;
		}
		set
		{
			OLBGJIDJPIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFJIOBGMEHN
	{
		get
		{
			return LPHNDIJBJEI;
		}
		set
		{
			LPHNDIJBJEI = value;
		}
	}

	[DebuggerNonUserCode]
	public string MMMLIAIPKLM
	{
		get
		{
			return PDAJEMGOAPN;
		}
		set
		{
			PDAJEMGOAPN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HPCACJFFBEO
	{
		get
		{
			return EHIFLJMAMBK;
		}
		set
		{
			EHIFLJMAMBK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HDBIFGGEIDB => BANDPFPIJAN;

	public uint FDDMBOMMIPI => BDFOCHGIHLA;

	public string NAIMIILIFKG => FCHEDIPLFHF;

	public uint LIEKOGHMAEM => AINENEGIJOC;

	public uint BFEHOPINGIG => LINEPPGAIOD;

	public uint GJGBELFBLOA => CPPALAJHHOH;

	public uint MOONMGFDFBL => NFJIOBGMEHN;

	public string LIANLGOOKAB => MMMLIAIPKLM;

	public uint OPPJNJOMFNK => HPCACJFFBEO;

	[DebuggerNonUserCode]
	public void MergeFrom(HKJJBOEJBAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANDPFPIJAN != 0)
			{
				BANDPFPIJAN = FAGMGGJEEDO.BANDPFPIJAN;
			}
			if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
			{
				BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
			}
			if (FAGMGGJEEDO.FCHEDIPLFHF.Length != 0)
			{
				FCHEDIPLFHF = FAGMGGJEEDO.FCHEDIPLFHF;
			}
			if (FAGMGGJEEDO.AINENEGIJOC != 0)
			{
				AINENEGIJOC = FAGMGGJEEDO.AINENEGIJOC;
			}
			if (FAGMGGJEEDO.LINEPPGAIOD != 0)
			{
				LINEPPGAIOD = FAGMGGJEEDO.LINEPPGAIOD;
			}
			if (FAGMGGJEEDO.CPPALAJHHOH != 0)
			{
				CPPALAJHHOH = FAGMGGJEEDO.CPPALAJHHOH;
			}
			if (FAGMGGJEEDO.NFJIOBGMEHN != 0)
			{
				NFJIOBGMEHN = FAGMGGJEEDO.NFJIOBGMEHN;
			}
			if (FAGMGGJEEDO.MMMLIAIPKLM.Length != 0)
			{
				MMMLIAIPKLM = FAGMGGJEEDO.MMMLIAIPKLM;
			}
			if (FAGMGGJEEDO.HPCACJFFBEO != 0)
			{
				HPCACJFFBEO = FAGMGGJEEDO.HPCACJFFBEO;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANDPFPIJAN);
		}
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		if (FCHEDIPLFHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FCHEDIPLFHF);
		}
		if (AINENEGIJOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AINENEGIJOC);
		}
		if (LINEPPGAIOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LINEPPGAIOD);
		}
		if (CPPALAJHHOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CPPALAJHHOH);
		}
		if (NFJIOBGMEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NFJIOBGMEHN);
		}
		if (MMMLIAIPKLM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(MMMLIAIPKLM);
		}
		if (HPCACJFFBEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HPCACJFFBEO);
		}
	}

	[DebuggerNonUserCode]
	public HKJJBOEJBAJ Clone()
	{
		return new HKJJBOEJBAJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HKJJBOEJBAJ FAGMGGJEEDO)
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
		if (BANDPFPIJAN != FAGMGGJEEDO.BANDPFPIJAN)
		{
			return false;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (FCHEDIPLFHF != FAGMGGJEEDO.FCHEDIPLFHF)
		{
			return false;
		}
		if (AINENEGIJOC != FAGMGGJEEDO.AINENEGIJOC)
		{
			return false;
		}
		if (LINEPPGAIOD != FAGMGGJEEDO.LINEPPGAIOD)
		{
			return false;
		}
		if (CPPALAJHHOH != FAGMGGJEEDO.CPPALAJHHOH)
		{
			return false;
		}
		if (NFJIOBGMEHN != FAGMGGJEEDO.NFJIOBGMEHN)
		{
			return false;
		}
		if (MMMLIAIPKLM != FAGMGGJEEDO.MMMLIAIPKLM)
		{
			return false;
		}
		if (HPCACJFFBEO != FAGMGGJEEDO.HPCACJFFBEO)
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
				BANDPFPIJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FCHEDIPLFHF = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				AINENEGIJOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LINEPPGAIOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CPPALAJHHOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				NFJIOBGMEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				MMMLIAIPKLM = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				HPCACJFFBEO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BANDPFPIJAN != 0)
		{
			num ^= BANDPFPIJAN.GetHashCode();
		}
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (FCHEDIPLFHF.Length != 0)
		{
			num ^= FCHEDIPLFHF.GetHashCode();
		}
		if (AINENEGIJOC != 0)
		{
			num ^= AINENEGIJOC.GetHashCode();
		}
		if (LINEPPGAIOD != 0)
		{
			num ^= LINEPPGAIOD.GetHashCode();
		}
		if (CPPALAJHHOH != 0)
		{
			num ^= CPPALAJHHOH.GetHashCode();
		}
		if (NFJIOBGMEHN != 0)
		{
			num ^= NFJIOBGMEHN.GetHashCode();
		}
		if (MMMLIAIPKLM.Length != 0)
		{
			num ^= MMMLIAIPKLM.GetHashCode();
		}
		if (HPCACJFFBEO != 0)
		{
			num ^= HPCACJFFBEO.GetHashCode();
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
		if (BANDPFPIJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANDPFPIJAN);
		}
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		if (FCHEDIPLFHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCHEDIPLFHF);
		}
		if (AINENEGIJOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AINENEGIJOC);
		}
		if (LINEPPGAIOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LINEPPGAIOD);
		}
		if (CPPALAJHHOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPPALAJHHOH);
		}
		if (NFJIOBGMEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFJIOBGMEHN);
		}
		if (MMMLIAIPKLM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MMMLIAIPKLM);
		}
		if (HPCACJFFBEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPCACJFFBEO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKJJBOEJBAJ);
	}

	[DebuggerNonUserCode]
	public HKJJBOEJBAJ(HKJJBOEJBAJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJPHIGGLCOB = FAGMGGJEEDO.HJPHIGGLCOB;
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		MFCDAAJJPHK = FAGMGGJEEDO.MFCDAAJJPHK;
		JHKMFMOEOBE = FAGMGGJEEDO.JHKMFMOEOBE;
		JDOJIDJBIAK = FAGMGGJEEDO.JDOJIDJBIAK;
		OLBGJIDJPIG = FAGMGGJEEDO.OLBGJIDJPIG;
		LPHNDIJBJEI = FAGMGGJEEDO.LPHNDIJBJEI;
		PDAJEMGOAPN = FAGMGGJEEDO.PDAJEMGOAPN;
		EHIFLJMAMBK = FAGMGGJEEDO.EHIFLJMAMBK;
	}

	[DebuggerNonUserCode]
	public HKJJBOEJBAJ()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
