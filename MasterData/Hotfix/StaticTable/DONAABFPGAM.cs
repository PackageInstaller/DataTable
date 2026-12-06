using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DONAABFPGAM : FNJFJGIKAEC, IMessage<DONAABFPGAM>, IMessage, IEquatable<DONAABFPGAM>, IDeepCloneable<DONAABFPGAM>
{
	private static readonly MessageParser<DONAABFPGAM> MMNJJHHIGGP = new MessageParser<DONAABFPGAM>(() => new DONAABFPGAM());

	public const int FDELAJOIECE = 1;

	private uint BFPNPOCNICF;

	public const int ODNMALOHBNA = 2;

	private JPKBLHJDOAI CDOMFMPNBEC;

	public const int CCBNNDKDALM = 3;

	private string JBKBHPMHCGP = "";

	[DebuggerNonUserCode]
	public static MessageParser<DONAABFPGAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DGKHOLGDEGE
	{
		get
		{
			return CDOMFMPNBEC;
		}
		set
		{
			CDOMFMPNBEC = value;
		}
	}

	[DebuggerNonUserCode]
	public string EBEDEHFMJOH
	{
		get
		{
			return JBKBHPMHCGP;
		}
		set
		{
			JBKBHPMHCGP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint PGBOJOIBNEE => FFAHJOPCPBL;

	public JPKBLHJDOAI KMDMFCHLHAN => DGKHOLGDEGE;

	public string OFPJDENEGGC => EBEDEHFMJOH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FFAHJOPCPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FFAHJOPCPBL);
		}
		if (CDOMFMPNBEC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DGKHOLGDEGE);
		}
		if (EBEDEHFMJOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EBEDEHFMJOH);
		}
	}

	[DebuggerNonUserCode]
	public DONAABFPGAM Clone()
	{
		return new DONAABFPGAM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FFAHJOPCPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAHJOPCPBL);
		}
		if (CDOMFMPNBEC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGKHOLGDEGE);
		}
		if (EBEDEHFMJOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EBEDEHFMJOH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DONAABFPGAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FFAHJOPCPBL != FAGMGGJEEDO.FFAHJOPCPBL)
		{
			return false;
		}
		if (!object.Equals(DGKHOLGDEGE, FAGMGGJEEDO.DGKHOLGDEGE))
		{
			return false;
		}
		if (EBEDEHFMJOH != FAGMGGJEEDO.EBEDEHFMJOH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DONAABFPGAM(DONAABFPGAM FAGMGGJEEDO)
		: this()
	{
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF;
		DGKHOLGDEGE = ((FAGMGGJEEDO.CDOMFMPNBEC != null) ? FAGMGGJEEDO.DGKHOLGDEGE.Clone() : null);
		JBKBHPMHCGP = FAGMGGJEEDO.JBKBHPMHCGP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DONAABFPGAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FFAHJOPCPBL != 0)
		{
			FFAHJOPCPBL = FAGMGGJEEDO.FFAHJOPCPBL;
		}
		if (FAGMGGJEEDO.CDOMFMPNBEC != null)
		{
			if (CDOMFMPNBEC == null)
			{
				CDOMFMPNBEC = new JPKBLHJDOAI();
			}
			DGKHOLGDEGE.MergeFrom(FAGMGGJEEDO.DGKHOLGDEGE);
		}
		if (FAGMGGJEEDO.EBEDEHFMJOH.Length != 0)
		{
			EBEDEHFMJOH = FAGMGGJEEDO.EBEDEHFMJOH;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				FFAHJOPCPBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CDOMFMPNBEC == null)
				{
					CDOMFMPNBEC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CDOMFMPNBEC);
				break;
			case 26u:
				EBEDEHFMJOH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DONAABFPGAM()
	{
	}

	public override long GetID()
	{
		return FFAHJOPCPBL;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FFAHJOPCPBL != 0)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (CDOMFMPNBEC != null)
		{
			num ^= DGKHOLGDEGE.GetHashCode();
		}
		if (EBEDEHFMJOH.Length != 0)
		{
			num ^= EBEDEHFMJOH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DONAABFPGAM);
	}
}
