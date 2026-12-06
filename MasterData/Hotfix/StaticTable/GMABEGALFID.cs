using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GMABEGALFID : FNJFJGIKAEC, IMessage<GMABEGALFID>, IMessage, IEquatable<GMABEGALFID>, IDeepCloneable<GMABEGALFID>
{
	private static readonly MessageParser<GMABEGALFID> MMNJJHHIGGP = new MessageParser<GMABEGALFID>(() => new GMABEGALFID());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int LBJKMHODGIL = 2;

	private static readonly FieldCodec<uint> IBKHLPNMHDD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FHCKLNIGHNE = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IPJBOBNGBLI = 4;

	private bool DOHBHPAGOOP;

	public const int IKCCMHHCBKA = 5;

	private string JADCAHKNINO = "";

	[DebuggerNonUserCode]
	public static MessageParser<GMABEGALFID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantDevelopReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DJEANNMBGAM => FHCKLNIGHNE;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public bool KJHOPPCNDIF
	{
		get
		{
			return DOHBHPAGOOP;
		}
		set
		{
			DOHBHPAGOOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string FLPCHNAGDLG
	{
		get
		{
			return JADCAHKNINO;
		}
		set
		{
			JADCAHKNINO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> LPPGMCFOACF => DJEANNMBGAM;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public bool AKBNDLFBFLC => KJHOPPCNDIF;

	public string DOEDNPPGCON => FLPCHNAGDLG;

	[DebuggerNonUserCode]
	public GMABEGALFID(GMABEGALFID FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		FHCKLNIGHNE = FAGMGGJEEDO.FHCKLNIGHNE.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DOHBHPAGOOP = FAGMGGJEEDO.DOHBHPAGOOP;
		JADCAHKNINO = FAGMGGJEEDO.JADCAHKNINO;
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += FHCKLNIGHNE.CalculateSize(IBKHLPNMHDD);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KJHOPPCNDIF)
		{
			num += 2;
		}
		if (FLPCHNAGDLG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FLPCHNAGDLG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		FHCKLNIGHNE.WriteTo(PIDKCNDGKEF, IBKHLPNMHDD);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KJHOPPCNDIF)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(KJHOPPCNDIF);
		}
		if (FLPCHNAGDLG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FLPCHNAGDLG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GMABEGALFID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!FHCKLNIGHNE.Equals(FAGMGGJEEDO.FHCKLNIGHNE))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (KJHOPPCNDIF != FAGMGGJEEDO.KJHOPPCNDIF)
		{
			return false;
		}
		if (FLPCHNAGDLG != FAGMGGJEEDO.FLPCHNAGDLG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMABEGALFID);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GMABEGALFID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		FHCKLNIGHNE.Add(FAGMGGJEEDO.FHCKLNIGHNE);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KJHOPPCNDIF)
		{
			KJHOPPCNDIF = FAGMGGJEEDO.KJHOPPCNDIF;
		}
		if (FAGMGGJEEDO.FLPCHNAGDLG.Length != 0)
		{
			FLPCHNAGDLG = FAGMGGJEEDO.FLPCHNAGDLG;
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
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= FHCKLNIGHNE.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KJHOPPCNDIF)
		{
			num ^= KJHOPPCNDIF.GetHashCode();
		}
		if (FLPCHNAGDLG.Length != 0)
		{
			num ^= FLPCHNAGDLG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GMABEGALFID Clone()
	{
		return new GMABEGALFID(this);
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FHCKLNIGHNE.AddEntriesFrom(NJLELAOLJLP, IBKHLPNMHDD);
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
				KJHOPPCNDIF = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				FLPCHNAGDLG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GMABEGALFID()
	{
	}
}
