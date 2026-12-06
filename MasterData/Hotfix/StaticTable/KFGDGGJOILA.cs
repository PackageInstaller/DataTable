using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KFGDGGJOILA : FNJFJGIKAEC, IMessage<KFGDGGJOILA>, IMessage, IEquatable<KFGDGGJOILA>, IDeepCloneable<KFGDGGJOILA>
{
	private static readonly MessageParser<KFGDGGJOILA> MMNJJHHIGGP = new MessageParser<KFGDGGJOILA>(() => new KFGDGGJOILA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CBJPOENHIHP = 2;

	private uint MJBCDIEELCI;

	public const int DDDIBKOKHKK = 3;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int FHGNPMMDGFH = 4;

	private JPKBLHJDOAI MMLHDJILLNE;

	public const int AEPCACLHIPL = 5;

	private string OCABMKKHOGM = "";

	public const int NEFNFDJALIN = 6;

	private string KJPNKEBDNPE = "";

	[DebuggerNonUserCode]
	public static MessageParser<KFGDGGJOILA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassRecommendReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BACOFLHIHAM
	{
		get
		{
			return MJBCDIEELCI;
		}
		set
		{
			MJBCDIEELCI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GIFGBOALACP
	{
		get
		{
			return MMLHDJILLNE;
		}
		set
		{
			MMLHDJILLNE = value;
		}
	}

	[DebuggerNonUserCode]
	public string IFNONMEJKOE
	{
		get
		{
			return OCABMKKHOGM;
		}
		set
		{
			OCABMKKHOGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLKLNEIEIJE => BACOFLHIHAM;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI JBKIOIDPABH => GIFGBOALACP;

	public string BOMCFIJHLCF => IFNONMEJKOE;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	[DebuggerNonUserCode]
	public void MergeFrom(KFGDGGJOILA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BACOFLHIHAM != 0)
		{
			BACOFLHIHAM = FAGMGGJEEDO.BACOFLHIHAM;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.MMLHDJILLNE != null)
		{
			if (MMLHDJILLNE == null)
			{
				MMLHDJILLNE = new JPKBLHJDOAI();
			}
			GIFGBOALACP.MergeFrom(FAGMGGJEEDO.GIFGBOALACP);
		}
		if (FAGMGGJEEDO.IFNONMEJKOE.Length != 0)
		{
			IFNONMEJKOE = FAGMGGJEEDO.IFNONMEJKOE;
		}
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BACOFLHIHAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BACOFLHIHAM);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (MMLHDJILLNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GIFGBOALACP);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IFNONMEJKOE);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BACOFLHIHAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BACOFLHIHAM);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (MMLHDJILLNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GIFGBOALACP);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IFNONMEJKOE);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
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
				BACOFLHIHAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 34u:
				if (MMLHDJILLNE == null)
				{
					MMLHDJILLNE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MMLHDJILLNE);
				break;
			case 42u:
				IFNONMEJKOE = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KFGDGGJOILA()
	{
	}

	[DebuggerNonUserCode]
	public KFGDGGJOILA Clone()
	{
		return new KFGDGGJOILA(this);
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
		if (BACOFLHIHAM != 0)
		{
			num ^= BACOFLHIHAM.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (MMLHDJILLNE != null)
		{
			num ^= GIFGBOALACP.GetHashCode();
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num ^= IFNONMEJKOE.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KFGDGGJOILA FAGMGGJEEDO)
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
		if (BACOFLHIHAM != FAGMGGJEEDO.BACOFLHIHAM)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!object.Equals(GIFGBOALACP, FAGMGGJEEDO.GIFGBOALACP))
		{
			return false;
		}
		if (IFNONMEJKOE != FAGMGGJEEDO.IFNONMEJKOE)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KFGDGGJOILA(KFGDGGJOILA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJBCDIEELCI = FAGMGGJEEDO.MJBCDIEELCI;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		GIFGBOALACP = ((FAGMGGJEEDO.MMLHDJILLNE != null) ? FAGMGGJEEDO.GIFGBOALACP.Clone() : null);
		OCABMKKHOGM = FAGMGGJEEDO.OCABMKKHOGM;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFGDGGJOILA);
	}
}
