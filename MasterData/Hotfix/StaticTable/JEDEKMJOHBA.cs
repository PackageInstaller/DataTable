using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEDEKMJOHBA : FNJFJGIKAEC, IMessage<JEDEKMJOHBA>, IMessage, IEquatable<JEDEKMJOHBA>, IDeepCloneable<JEDEKMJOHBA>
{
	private static readonly MessageParser<JEDEKMJOHBA> MMNJJHHIGGP = new MessageParser<JEDEKMJOHBA>(() => new JEDEKMJOHBA());

	public const int CIKGPPNMCNP = 1;

	private uint MKPFFKDDHEB;

	public const int IDKJDAPJPHB = 2;

	private uint OPDBAGNEFNA;

	public const int PLPMLJHECNI = 3;

	private JPKBLHJDOAI HAHCJIBNKJJ;

	public const int PMBBMAADFMF = 4;

	private string HJOOPHLJGEK = "";

	public const int OFKPCPDGCEM = 5;

	private static readonly FieldCodec<uint> IEIDNELELOC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IFCIPGCFLDJ = new RepeatedField<uint>();

	public const int BHHLPKEAHOB = 6;

	private static readonly MapField<uint, uint>.Codec GDJGNHMKEMM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> DEEDLEFHPGF = new MapField<uint, uint>();

	public const int FFKACOFJOON = 7;

	private JPKBLHJDOAI GCOJKJMPJHD;

	[DebuggerNonUserCode]
	public static MessageParser<JEDEKMJOHBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2StaffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JMPIDLEGGNB
	{
		get
		{
			return MKPFFKDDHEB;
		}
		set
		{
			MKPFFKDDHEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCIHFIHLCJL
	{
		get
		{
			return OPDBAGNEFNA;
		}
		set
		{
			OPDBAGNEFNA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CMKFHMKCAMA
	{
		get
		{
			return HAHCJIBNKJJ;
		}
		set
		{
			HAHCJIBNKJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string LKELOCFPIEO
	{
		get
		{
			return HJOOPHLJGEK;
		}
		set
		{
			HJOOPHLJGEK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OBDAFOGHPIO => IFCIPGCFLDJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> FJDPNMJCOOH => DEEDLEFHPGF;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IOHEOHCJJKO
	{
		get
		{
			return GCOJKJMPJHD;
		}
		set
		{
			GCOJKJMPJHD = value;
		}
	}

	public uint AIPMEHDLOGA => JMPIDLEGGNB;

	public uint MJGMHOHPELL => HCIHFIHLCJL;

	public JPKBLHJDOAI GOHECCOMGAD => CMKFHMKCAMA;

	public string HLEPGNIEJEC => LKELOCFPIEO;

	public RepeatedField<uint> NKFDEMCELGA => OBDAFOGHPIO;

	public MapField<uint, uint> FKLGFNEJOPK => FJDPNMJCOOH;

	public JPKBLHJDOAI KMHPIHHPOOO => IOHEOHCJJKO;

	[DebuggerNonUserCode]
	public void MergeFrom(JEDEKMJOHBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JMPIDLEGGNB != 0)
		{
			JMPIDLEGGNB = FAGMGGJEEDO.JMPIDLEGGNB;
		}
		if (FAGMGGJEEDO.HCIHFIHLCJL != 0)
		{
			HCIHFIHLCJL = FAGMGGJEEDO.HCIHFIHLCJL;
		}
		if (FAGMGGJEEDO.HAHCJIBNKJJ != null)
		{
			if (HAHCJIBNKJJ == null)
			{
				HAHCJIBNKJJ = new JPKBLHJDOAI();
			}
			CMKFHMKCAMA.MergeFrom(FAGMGGJEEDO.CMKFHMKCAMA);
		}
		if (FAGMGGJEEDO.LKELOCFPIEO.Length != 0)
		{
			LKELOCFPIEO = FAGMGGJEEDO.LKELOCFPIEO;
		}
		IFCIPGCFLDJ.Add(FAGMGGJEEDO.IFCIPGCFLDJ);
		DEEDLEFHPGF.Add(FAGMGGJEEDO.DEEDLEFHPGF);
		if (FAGMGGJEEDO.GCOJKJMPJHD != null)
		{
			if (GCOJKJMPJHD == null)
			{
				GCOJKJMPJHD = new JPKBLHJDOAI();
			}
			IOHEOHCJJKO.MergeFrom(FAGMGGJEEDO.IOHEOHCJJKO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JEDEKMJOHBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JMPIDLEGGNB != FAGMGGJEEDO.JMPIDLEGGNB)
		{
			return false;
		}
		if (HCIHFIHLCJL != FAGMGGJEEDO.HCIHFIHLCJL)
		{
			return false;
		}
		if (!object.Equals(CMKFHMKCAMA, FAGMGGJEEDO.CMKFHMKCAMA))
		{
			return false;
		}
		if (LKELOCFPIEO != FAGMGGJEEDO.LKELOCFPIEO)
		{
			return false;
		}
		if (!IFCIPGCFLDJ.Equals(FAGMGGJEEDO.IFCIPGCFLDJ))
		{
			return false;
		}
		if (!FJDPNMJCOOH.Equals(FAGMGGJEEDO.FJDPNMJCOOH))
		{
			return false;
		}
		if (!object.Equals(IOHEOHCJJKO, FAGMGGJEEDO.IOHEOHCJJKO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JMPIDLEGGNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JMPIDLEGGNB);
		}
		if (HCIHFIHLCJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HCIHFIHLCJL);
		}
		if (HAHCJIBNKJJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CMKFHMKCAMA);
		}
		if (LKELOCFPIEO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(LKELOCFPIEO);
		}
		IFCIPGCFLDJ.WriteTo(PIDKCNDGKEF, IEIDNELELOC);
		DEEDLEFHPGF.WriteTo(PIDKCNDGKEF, GDJGNHMKEMM);
		if (GCOJKJMPJHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(IOHEOHCJJKO);
		}
	}

	[DebuggerNonUserCode]
	public JEDEKMJOHBA Clone()
	{
		return new JEDEKMJOHBA(this);
	}

	public override long GetID()
	{
		return JMPIDLEGGNB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEDEKMJOHBA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JMPIDLEGGNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMPIDLEGGNB);
		}
		if (HCIHFIHLCJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCIHFIHLCJL);
		}
		if (HAHCJIBNKJJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CMKFHMKCAMA);
		}
		if (LKELOCFPIEO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LKELOCFPIEO);
		}
		num += IFCIPGCFLDJ.CalculateSize(IEIDNELELOC);
		num += DEEDLEFHPGF.CalculateSize(GDJGNHMKEMM);
		if (GCOJKJMPJHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IOHEOHCJJKO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JEDEKMJOHBA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JEDEKMJOHBA(JEDEKMJOHBA FAGMGGJEEDO)
		: this()
	{
		MKPFFKDDHEB = FAGMGGJEEDO.MKPFFKDDHEB;
		OPDBAGNEFNA = FAGMGGJEEDO.OPDBAGNEFNA;
		CMKFHMKCAMA = ((FAGMGGJEEDO.HAHCJIBNKJJ != null) ? FAGMGGJEEDO.CMKFHMKCAMA.Clone() : null);
		HJOOPHLJGEK = FAGMGGJEEDO.HJOOPHLJGEK;
		IFCIPGCFLDJ = FAGMGGJEEDO.IFCIPGCFLDJ.Clone();
		DEEDLEFHPGF = FAGMGGJEEDO.DEEDLEFHPGF.Clone();
		IOHEOHCJJKO = ((FAGMGGJEEDO.GCOJKJMPJHD != null) ? FAGMGGJEEDO.IOHEOHCJJKO.Clone() : null);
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
				JMPIDLEGGNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HCIHFIHLCJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (HAHCJIBNKJJ == null)
				{
					HAHCJIBNKJJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HAHCJIBNKJJ);
				break;
			case 34u:
				LKELOCFPIEO = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				IFCIPGCFLDJ.AddEntriesFrom(NJLELAOLJLP, IEIDNELELOC);
				break;
			case 50u:
				DEEDLEFHPGF.AddEntriesFrom(NJLELAOLJLP, GDJGNHMKEMM);
				break;
			case 58u:
				if (GCOJKJMPJHD == null)
				{
					GCOJKJMPJHD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCOJKJMPJHD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JMPIDLEGGNB != 0)
		{
			num ^= JMPIDLEGGNB.GetHashCode();
		}
		if (HCIHFIHLCJL != 0)
		{
			num ^= HCIHFIHLCJL.GetHashCode();
		}
		if (HAHCJIBNKJJ != null)
		{
			num ^= CMKFHMKCAMA.GetHashCode();
		}
		if (LKELOCFPIEO.Length != 0)
		{
			num ^= LKELOCFPIEO.GetHashCode();
		}
		num ^= IFCIPGCFLDJ.GetHashCode();
		num ^= FJDPNMJCOOH.GetHashCode();
		if (GCOJKJMPJHD != null)
		{
			num ^= IOHEOHCJJKO.GetHashCode();
		}
		return num;
	}
}
