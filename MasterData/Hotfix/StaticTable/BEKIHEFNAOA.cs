using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEKIHEFNAOA : FNJFJGIKAEC, IMessage<BEKIHEFNAOA>, IMessage, IEquatable<BEKIHEFNAOA>, IDeepCloneable<BEKIHEFNAOA>
{
	private static readonly MessageParser<BEKIHEFNAOA> MMNJJHHIGGP = new MessageParser<BEKIHEFNAOA>(() => new BEKIHEFNAOA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CAGBDCFIJBJ = 2;

	private uint HEJFCIHMCHG;

	public const int DLCPOBCOMDI = 3;

	private static readonly FieldCodec<uint> FMKHJKACHCO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PAHMONNHAAH = new RepeatedField<uint>();

	public const int FDKNNLFPBCM = 4;

	private JPKBLHJDOAI PMMDDCMPDMK;

	public const int CCBFJGJCHBN = 5;

	private uint GMIPOBICKMA;

	public const int BMABHPFPAIO = 6;

	private bool FHMBMCFICNP;

	[DebuggerNonUserCode]
	public static MessageParser<BEKIHEFNAOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FJBHLDKGPEO
	{
		get
		{
			return HEJFCIHMCHG;
		}
		set
		{
			HEJFCIHMCHG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OFHDNCKBNJE => PAHMONNHAAH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OLEONHEBKMF
	{
		get
		{
			return PMMDDCMPDMK;
		}
		set
		{
			PMMDDCMPDMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AGGCOGFMJDJ
	{
		get
		{
			return GMIPOBICKMA;
		}
		set
		{
			GMIPOBICKMA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CKLJAMODEJA
	{
		get
		{
			return FHMBMCFICNP;
		}
		set
		{
			FHMBMCFICNP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOBNLBNFJHA => FJBHLDKGPEO;

	public RepeatedField<uint> IHGOFJFEELA => OFHDNCKBNJE;

	public JPKBLHJDOAI NHAMKOLJALB => OLEONHEBKMF;

	public uint KPADBLELODA => AGGCOGFMJDJ;

	public bool NDLKFOIFFAM => CKLJAMODEJA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEKIHEFNAOA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FJBHLDKGPEO != 0)
		{
			num ^= FJBHLDKGPEO.GetHashCode();
		}
		num ^= PAHMONNHAAH.GetHashCode();
		if (PMMDDCMPDMK != null)
		{
			num ^= OLEONHEBKMF.GetHashCode();
		}
		if (AGGCOGFMJDJ != 0)
		{
			num ^= AGGCOGFMJDJ.GetHashCode();
		}
		if (CKLJAMODEJA)
		{
			num ^= CKLJAMODEJA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BEKIHEFNAOA(BEKIHEFNAOA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HEJFCIHMCHG = FAGMGGJEEDO.HEJFCIHMCHG;
		PAHMONNHAAH = FAGMGGJEEDO.PAHMONNHAAH.Clone();
		OLEONHEBKMF = ((FAGMGGJEEDO.PMMDDCMPDMK != null) ? FAGMGGJEEDO.OLEONHEBKMF.Clone() : null);
		GMIPOBICKMA = FAGMGGJEEDO.GMIPOBICKMA;
		FHMBMCFICNP = FAGMGGJEEDO.FHMBMCFICNP;
	}

	[DebuggerNonUserCode]
	public bool Equals(BEKIHEFNAOA FAGMGGJEEDO)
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
		if (FJBHLDKGPEO != FAGMGGJEEDO.FJBHLDKGPEO)
		{
			return false;
		}
		if (!PAHMONNHAAH.Equals(FAGMGGJEEDO.PAHMONNHAAH))
		{
			return false;
		}
		if (!object.Equals(OLEONHEBKMF, FAGMGGJEEDO.OLEONHEBKMF))
		{
			return false;
		}
		if (AGGCOGFMJDJ != FAGMGGJEEDO.AGGCOGFMJDJ)
		{
			return false;
		}
		if (CKLJAMODEJA != FAGMGGJEEDO.CKLJAMODEJA)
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
				FJBHLDKGPEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				PAHMONNHAAH.AddEntriesFrom(NJLELAOLJLP, FMKHJKACHCO);
				break;
			case 34u:
				if (PMMDDCMPDMK == null)
				{
					PMMDDCMPDMK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PMMDDCMPDMK);
				break;
			case 40u:
				AGGCOGFMJDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CKLJAMODEJA = NJLELAOLJLP.ReadBool();
				break;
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
		if (FJBHLDKGPEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FJBHLDKGPEO);
		}
		PAHMONNHAAH.WriteTo(PIDKCNDGKEF, FMKHJKACHCO);
		if (PMMDDCMPDMK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OLEONHEBKMF);
		}
		if (AGGCOGFMJDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AGGCOGFMJDJ);
		}
		if (CKLJAMODEJA)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(CKLJAMODEJA);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BEKIHEFNAOA Clone()
	{
		return new BEKIHEFNAOA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEKIHEFNAOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FJBHLDKGPEO != 0)
		{
			FJBHLDKGPEO = FAGMGGJEEDO.FJBHLDKGPEO;
		}
		PAHMONNHAAH.Add(FAGMGGJEEDO.PAHMONNHAAH);
		if (FAGMGGJEEDO.PMMDDCMPDMK != null)
		{
			if (PMMDDCMPDMK == null)
			{
				PMMDDCMPDMK = new JPKBLHJDOAI();
			}
			OLEONHEBKMF.MergeFrom(FAGMGGJEEDO.OLEONHEBKMF);
		}
		if (FAGMGGJEEDO.AGGCOGFMJDJ != 0)
		{
			AGGCOGFMJDJ = FAGMGGJEEDO.AGGCOGFMJDJ;
		}
		if (FAGMGGJEEDO.CKLJAMODEJA)
		{
			CKLJAMODEJA = FAGMGGJEEDO.CKLJAMODEJA;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FJBHLDKGPEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJBHLDKGPEO);
		}
		num += PAHMONNHAAH.CalculateSize(FMKHJKACHCO);
		if (PMMDDCMPDMK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OLEONHEBKMF);
		}
		if (AGGCOGFMJDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGGCOGFMJDJ);
		}
		if (CKLJAMODEJA)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BEKIHEFNAOA()
	{
	}
}
