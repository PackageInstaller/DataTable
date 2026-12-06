using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CILOMMIAMEI : FNJFJGIKAEC, IMessage<CILOMMIAMEI>, IMessage, IEquatable<CILOMMIAMEI>, IDeepCloneable<CILOMMIAMEI>
{
	private static readonly MessageParser<CILOMMIAMEI> MMNJJHHIGGP = new MessageParser<CILOMMIAMEI>(() => new CILOMMIAMEI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MKCBGJIIGOI = 2;

	private uint CLPCHHENAMK;

	public const int KFDMBOGKPAG = 3;

	private uint FLBKMPHKMMK;

	public const int OLKBFIGCHCP = 4;

	private JPKBLHJDOAI CCODHGKAEHK;

	public const int FMPIBHLABBL = 5;

	private string CPEFDPAHJKL = "";

	public const int LGJGEALGIBK = 6;

	private uint JCGGNJMJEHE;

	public const int OJHLCIJBAKP = 7;

	private static readonly FieldCodec<uint> DAPBABCFBJO = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> ADEEBBNAEJE = new RepeatedField<uint>();

	public const int MBGCGDFCBMD = 8;

	private static readonly FieldCodec<uint> JIMDMEIGAGN = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> MLGEJAFDCBM = new RepeatedField<uint>();

	public const int OGABDJGGHPO = 9;

	private JHCFGJPMEPJ DCGNBMJNAKL;

	[DebuggerNonUserCode]
	public static MessageParser<CILOMMIAMEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2GradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JHNKHJBCFJM
	{
		get
		{
			return CLPCHHENAMK;
		}
		set
		{
			CLPCHHENAMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DJABACCPEIB
	{
		get
		{
			return CCODHGKAEHK;
		}
		set
		{
			CCODHGKAEHK = value;
		}
	}

	[DebuggerNonUserCode]
	public string MLGDDLNOKAI
	{
		get
		{
			return CPEFDPAHJKL;
		}
		set
		{
			CPEFDPAHJKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KJDGFOJPJCL => ADEEBBNAEJE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ODOOGKNMLHD => MLGEJAFDCBM;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ DABNOEPPGIB
	{
		get
		{
			return DCGNBMJNAKL;
		}
		set
		{
			DCGNBMJNAKL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KIAHDDCCKFI => JHNKHJBCFJM;

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public JPKBLHJDOAI LBAHFFPMGPP => DJABACCPEIB;

	public string HEKAPLDLAML => MLGDDLNOKAI;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public RepeatedField<uint> OAECAMNLCID => KJDGFOJPJCL;

	public RepeatedField<uint> LKOBCJJMNGH => ODOOGKNMLHD;

	public JHCFGJPMEPJ OHDGDCALNGB => DABNOEPPGIB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JHNKHJBCFJM != 0)
		{
			num ^= JHNKHJBCFJM.GetHashCode();
		}
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (CCODHGKAEHK != null)
		{
			num ^= DJABACCPEIB.GetHashCode();
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num ^= MLGDDLNOKAI.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= ADEEBBNAEJE.GetHashCode();
		num ^= MLGEJAFDCBM.GetHashCode();
		if (DCGNBMJNAKL != null)
		{
			num ^= DABNOEPPGIB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CILOMMIAMEI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CILOMMIAMEI FAGMGGJEEDO)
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
		if (JHNKHJBCFJM != FAGMGGJEEDO.JHNKHJBCFJM)
		{
			return false;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (!object.Equals(DJABACCPEIB, FAGMGGJEEDO.DJABACCPEIB))
		{
			return false;
		}
		if (MLGDDLNOKAI != FAGMGGJEEDO.MLGDDLNOKAI)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!ADEEBBNAEJE.Equals(FAGMGGJEEDO.ADEEBBNAEJE))
		{
			return false;
		}
		if (!MLGEJAFDCBM.Equals(FAGMGGJEEDO.MLGEJAFDCBM))
		{
			return false;
		}
		if (!object.Equals(DABNOEPPGIB, FAGMGGJEEDO.DABNOEPPGIB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CILOMMIAMEI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CILOMMIAMEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JHNKHJBCFJM != 0)
		{
			JHNKHJBCFJM = FAGMGGJEEDO.JHNKHJBCFJM;
		}
		if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
		{
			OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
		}
		if (FAGMGGJEEDO.CCODHGKAEHK != null)
		{
			if (CCODHGKAEHK == null)
			{
				CCODHGKAEHK = new JPKBLHJDOAI();
			}
			DJABACCPEIB.MergeFrom(FAGMGGJEEDO.DJABACCPEIB);
		}
		if (FAGMGGJEEDO.MLGDDLNOKAI.Length != 0)
		{
			MLGDDLNOKAI = FAGMGGJEEDO.MLGDDLNOKAI;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		ADEEBBNAEJE.Add(FAGMGGJEEDO.ADEEBBNAEJE);
		MLGEJAFDCBM.Add(FAGMGGJEEDO.MLGEJAFDCBM);
		if (FAGMGGJEEDO.DCGNBMJNAKL != null)
		{
			if (DCGNBMJNAKL == null)
			{
				DCGNBMJNAKL = new JHCFGJPMEPJ();
			}
			DABNOEPPGIB.MergeFrom(FAGMGGJEEDO.DABNOEPPGIB);
		}
	}

	[DebuggerNonUserCode]
	public CILOMMIAMEI(CILOMMIAMEI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CLPCHHENAMK = FAGMGGJEEDO.CLPCHHENAMK;
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		DJABACCPEIB = ((FAGMGGJEEDO.CCODHGKAEHK != null) ? FAGMGGJEEDO.DJABACCPEIB.Clone() : null);
		CPEFDPAHJKL = FAGMGGJEEDO.CPEFDPAHJKL;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		ADEEBBNAEJE = FAGMGGJEEDO.ADEEBBNAEJE.Clone();
		MLGEJAFDCBM = FAGMGGJEEDO.MLGEJAFDCBM.Clone();
		DABNOEPPGIB = ((FAGMGGJEEDO.DCGNBMJNAKL != null) ? FAGMGGJEEDO.DABNOEPPGIB.Clone() : null);
	}

	[DebuggerNonUserCode]
	public CILOMMIAMEI Clone()
	{
		return new CILOMMIAMEI(this);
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
				JHNKHJBCFJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (CCODHGKAEHK == null)
				{
					CCODHGKAEHK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CCODHGKAEHK);
				break;
			case 42u:
				MLGDDLNOKAI = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				ADEEBBNAEJE.AddEntriesFrom(NJLELAOLJLP, DAPBABCFBJO);
				break;
			case 64u:
			case 66u:
				MLGEJAFDCBM.AddEntriesFrom(NJLELAOLJLP, JIMDMEIGAGN);
				break;
			case 74u:
				if (DCGNBMJNAKL == null)
				{
					DCGNBMJNAKL = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(DCGNBMJNAKL);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JHNKHJBCFJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JHNKHJBCFJM);
		}
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (CCODHGKAEHK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DJABACCPEIB);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MLGDDLNOKAI);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		ADEEBBNAEJE.WriteTo(PIDKCNDGKEF, DAPBABCFBJO);
		MLGEJAFDCBM.WriteTo(PIDKCNDGKEF, JIMDMEIGAGN);
		if (DCGNBMJNAKL != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(DABNOEPPGIB);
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
		if (JHNKHJBCFJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNKHJBCFJM);
		}
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (CCODHGKAEHK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DJABACCPEIB);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MLGDDLNOKAI);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += ADEEBBNAEJE.CalculateSize(DAPBABCFBJO);
		num += MLGEJAFDCBM.CalculateSize(JIMDMEIGAGN);
		if (DCGNBMJNAKL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DABNOEPPGIB);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
