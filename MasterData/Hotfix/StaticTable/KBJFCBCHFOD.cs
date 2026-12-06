using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBJFCBCHFOD : FNJFJGIKAEC, IMessage<KBJFCBCHFOD>, IMessage, IEquatable<KBJFCBCHFOD>, IDeepCloneable<KBJFCBCHFOD>
{
	private static readonly MessageParser<KBJFCBCHFOD> MMNJJHHIGGP = new MessageParser<KBJFCBCHFOD>(() => new KBJFCBCHFOD());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int NCINFPFKICI = 2;

	private string JIOBJNKOKNA = "";

	public const int BGKOLIOFAJK = 3;

	private uint LFNJFGIMFHM;

	public const int OHBPMGCBGHN = 4;

	private static readonly MapField<uint, uint>.Codec LDGKBOGCHDC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> LIBBGMPKDBM = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KBJFCBCHFOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzPointDepotReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EPOBIAMKNCI => LIBBGMPKDBM;

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public uint LLKOLAIIBDB => MBBACMGANGM;

	public MapField<uint, uint> ICLLHIMNCHJ => EPOBIAMKNCI;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (MBBACMGANGM != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		return num ^ EPOBIAMKNCI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KBJFCBCHFOD(KBJFCBCHFOD FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		LIBBGMPKDBM = FAGMGGJEEDO.LIBBGMPKDBM.Clone();
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBJFCBCHFOD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (MBBACMGANGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MBBACMGANGM);
		}
		LIBBGMPKDBM.WriteTo(PIDKCNDGKEF, LDGKBOGCHDC);
	}

	[DebuggerNonUserCode]
	public KBJFCBCHFOD Clone()
	{
		return new KBJFCBCHFOD(this);
	}

	[DebuggerNonUserCode]
	public KBJFCBCHFOD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (MBBACMGANGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBBACMGANGM);
		}
		return num + LIBBGMPKDBM.CalculateSize(LDGKBOGCHDC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBJFCBCHFOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (!EPOBIAMKNCI.Equals(FAGMGGJEEDO.EPOBIAMKNCI))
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				MBBACMGANGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				LIBBGMPKDBM.AddEntriesFrom(NJLELAOLJLP, LDGKBOGCHDC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBJFCBCHFOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.MBBACMGANGM != 0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			LIBBGMPKDBM.Add(FAGMGGJEEDO.LIBBGMPKDBM);
		}
	}
}
