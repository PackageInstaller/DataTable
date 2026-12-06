using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GJJPCOCCAGC : FNJFJGIKAEC, IMessage<GJJPCOCCAGC>, IMessage, IEquatable<GJJPCOCCAGC>, IDeepCloneable<GJJPCOCCAGC>
{
	private static readonly MessageParser<GJJPCOCCAGC> MMNJJHHIGGP = new MessageParser<GJJPCOCCAGC>(() => new GJJPCOCCAGC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GFMCFFIBJAO = 2;

	private string GJMLECLOIOD = "";

	public const int MJBPDGNDJGN = 3;

	private string HEGLOHLJPIK = "";

	public const int FLLCGMDLBEJ = 4;

	private string MOBFOCPFCIF = "";

	public const int EOHEDGBLBHD = 5;

	private JPKBLHJDOAI EAHJFPAKIOH;

	[DebuggerNonUserCode]
	public static MessageParser<GJJPCOCCAGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DropShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LFPLAOOIIHC
	{
		get
		{
			return GJMLECLOIOD;
		}
		set
		{
			GJMLECLOIOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FHIAFEIBEND
	{
		get
		{
			return MOBFOCPFCIF;
		}
		set
		{
			MOBFOCPFCIF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DEMILDDLMBN => LFPLAOOIIHC;

	public string DJDIEELCCBG => CEHCLFNIAGB;

	public string MPHOLGDFEIP => FHIAFEIBEND;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJJPCOCCAGC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			num ^= LFPLAOOIIHC.GetHashCode();
		}
		if (CEHCLFNIAGB.Length != 0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		if (FHIAFEIBEND.Length != 0)
		{
			num ^= FHIAFEIBEND.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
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
		if (LFPLAOOIIHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFPLAOOIIHC);
		}
		if (CEHCLFNIAGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CEHCLFNIAGB);
		}
		if (FHIAFEIBEND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FHIAFEIBEND);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GJJPCOCCAGC FAGMGGJEEDO)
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
		if (LFPLAOOIIHC != FAGMGGJEEDO.LFPLAOOIIHC)
		{
			return false;
		}
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		if (FHIAFEIBEND != FAGMGGJEEDO.FHIAFEIBEND)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFPLAOOIIHC);
		}
		if (CEHCLFNIAGB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CEHCLFNIAGB);
		}
		if (FHIAFEIBEND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FHIAFEIBEND);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJJPCOCCAGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LFPLAOOIIHC.Length != 0)
		{
			LFPLAOOIIHC = FAGMGGJEEDO.LFPLAOOIIHC;
		}
		if (FAGMGGJEEDO.CEHCLFNIAGB.Length != 0)
		{
			CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
		}
		if (FAGMGGJEEDO.FHIAFEIBEND.Length != 0)
		{
			FHIAFEIBEND = FAGMGGJEEDO.FHIAFEIBEND;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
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
			case 18u:
				LFPLAOOIIHC = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				FHIAFEIBEND = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GJJPCOCCAGC()
	{
	}

	[DebuggerNonUserCode]
	public GJJPCOCCAGC(GJJPCOCCAGC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GJMLECLOIOD = FAGMGGJEEDO.GJMLECLOIOD;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
		MOBFOCPFCIF = FAGMGGJEEDO.MOBFOCPFCIF;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GJJPCOCCAGC Clone()
	{
		return new GJJPCOCCAGC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
