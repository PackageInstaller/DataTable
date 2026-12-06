using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CBODFOLEIPG : IMessage<CBODFOLEIPG>, IMessage, IEquatable<CBODFOLEIPG>, IDeepCloneable<CBODFOLEIPG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CBODFOLEIPG> MMNJJHHIGGP = new MessageParser<CBODFOLEIPG>(() => new CBODFOLEIPG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FNHMMFJLFEO = 3;

	private uint NFKCCBGBOFE;

	public const int OLELFKJAJEO = 10;

	private AAOGAKBJMDP LIFKCPAMMNO;

	public const int JMCJEGIBDFJ = 11;

	private AAOGAKBJMDP ENNAGGKPKNC;

	public const int JEOLHCBJKEK = 12;

	private static readonly FieldCodec<ulong> ABIMNBNHMJD = FieldCodec.ForUInt64(98u);

	private readonly RepeatedField<ulong> IIDPMHDJDCO = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CBODFOLEIPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MBMOHNNDCME
	{
		get
		{
			return NFKCCBGBOFE;
		}
		set
		{
			NFKCCBGBOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAOGAKBJMDP HJPKPEDKABM
	{
		get
		{
			return LIFKCPAMMNO;
		}
		set
		{
			LIFKCPAMMNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAOGAKBJMDP HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> GJOCDJLDMNJ => IIDPMHDJDCO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MBMOHNNDCME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MBMOHNNDCME);
		}
		if (LIFKCPAMMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		IIDPMHDJDCO.WriteTo(ref PIDKCNDGKEF, ABIMNBNHMJD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MBMOHNNDCME != 0)
		{
			num ^= MBMOHNNDCME.GetHashCode();
		}
		if (LIFKCPAMMNO != null)
		{
			num ^= HJPKPEDKABM.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		num ^= IIDPMHDJDCO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBODFOLEIPG Clone()
	{
		return new CBODFOLEIPG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CBODFOLEIPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MBMOHNNDCME != FAGMGGJEEDO.MBMOHNNDCME)
		{
			return false;
		}
		if (!object.Equals(HJPKPEDKABM, FAGMGGJEEDO.HJPKPEDKABM))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!IIDPMHDJDCO.Equals(FAGMGGJEEDO.IIDPMHDJDCO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBODFOLEIPG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBODFOLEIPG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBODFOLEIPG(CBODFOLEIPG FAGMGGJEEDO)
		: this()
	{
		NFKCCBGBOFE = FAGMGGJEEDO.NFKCCBGBOFE;
		LIFKCPAMMNO = ((FAGMGGJEEDO.LIFKCPAMMNO != null) ? FAGMGGJEEDO.LIFKCPAMMNO.Clone() : null);
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		IIDPMHDJDCO = FAGMGGJEEDO.IIDPMHDJDCO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 24u:
				MBMOHNNDCME = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (LIFKCPAMMNO == null)
				{
					HJPKPEDKABM = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HJPKPEDKABM);
				break;
			case 90u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 96u:
			case 98u:
				IIDPMHDJDCO.AddEntriesFrom(ref NJLELAOLJLP, ABIMNBNHMJD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CBODFOLEIPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MBMOHNNDCME != 0)
		{
			MBMOHNNDCME = FAGMGGJEEDO.MBMOHNNDCME;
		}
		if (FAGMGGJEEDO.LIFKCPAMMNO != null)
		{
			if (LIFKCPAMMNO == null)
			{
				HJPKPEDKABM = new AAOGAKBJMDP();
			}
			HJPKPEDKABM.MergeFrom(FAGMGGJEEDO.HJPKPEDKABM);
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new AAOGAKBJMDP();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		IIDPMHDJDCO.Add(FAGMGGJEEDO.IIDPMHDJDCO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12107u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MBMOHNNDCME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBMOHNNDCME);
		}
		if (LIFKCPAMMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		num += IIDPMHDJDCO.CalculateSize(ABIMNBNHMJD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
