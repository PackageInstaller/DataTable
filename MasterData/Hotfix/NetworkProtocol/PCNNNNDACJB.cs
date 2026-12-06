using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PCNNNNDACJB : IMessage<PCNNNNDACJB>, IMessage, IEquatable<PCNNNNDACJB>, IDeepCloneable<PCNNNNDACJB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PCNNNNDACJB> MMNJJHHIGGP = new MessageParser<PCNNNNDACJB>(() => new PCNNNNDACJB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IHILEHLCADF = 1;

	private MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO AALNFNGBMLP;

	public const int PFAIEOGHEFB = 2;

	private string DHCIKAOHIOG = "";

	public const int DEINPPDCHKA = 3;

	private OIHFCFDHHEC MOEILLAAMFC;

	public const int KAEEDAEDHEN = 4;

	private int JPCIIILBPEA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PCNNNNDACJB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(72);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO FKDGELDHGHP
	{
		get
		{
			return AALNFNGBMLP;
		}
		set
		{
			AALNFNGBMLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string IMHLMEHMCFE
	{
		get
		{
			return DHCIKAOHIOG;
		}
		set
		{
			DHCIKAOHIOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIHFCFDHHEC HBCDMCHLCLP
	{
		get
		{
			return MOEILLAAMFC;
		}
		set
		{
			MOEILLAAMFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LFDHCCJNFJG
	{
		get
		{
			return JPCIIILBPEA;
		}
		set
		{
			JPCIIILBPEA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCNNNNDACJB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FKDGELDHGHP != MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FKDGELDHGHP);
		}
		if (IMHLMEHMCFE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMHLMEHMCFE);
		}
		if (MOEILLAAMFC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HBCDMCHLCLP);
		}
		if (LFDHCCJNFJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LFDHCCJNFJG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCNNNNDACJB(PCNNNNDACJB FAGMGGJEEDO)
		: this()
	{
		AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
		DHCIKAOHIOG = FAGMGGJEEDO.DHCIKAOHIOG;
		MOEILLAAMFC = ((FAGMGGJEEDO.MOEILLAAMFC != null) ? FAGMGGJEEDO.MOEILLAAMFC.Clone() : null);
		JPCIIILBPEA = FAGMGGJEEDO.JPCIIILBPEA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 20008u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCNNNNDACJB Clone()
	{
		return new PCNNNNDACJB(this);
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
			case 8u:
				FKDGELDHGHP = (MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				IMHLMEHMCFE = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (MOEILLAAMFC == null)
				{
					HBCDMCHLCLP = new OIHFCFDHHEC();
				}
				NJLELAOLJLP.ReadMessage(HBCDMCHLCLP);
				break;
			case 32u:
				LFDHCCJNFJG = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FKDGELDHGHP != MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.Normal)
		{
			num ^= FKDGELDHGHP.GetHashCode();
		}
		if (IMHLMEHMCFE.Length != 0)
		{
			num ^= IMHLMEHMCFE.GetHashCode();
		}
		if (MOEILLAAMFC != null)
		{
			num ^= HBCDMCHLCLP.GetHashCode();
		}
		if (LFDHCCJNFJG != 0)
		{
			num ^= LFDHCCJNFJG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FKDGELDHGHP != MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)FKDGELDHGHP);
		}
		if (IMHLMEHMCFE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IMHLMEHMCFE);
		}
		if (MOEILLAAMFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HBCDMCHLCLP);
		}
		if (LFDHCCJNFJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(LFDHCCJNFJG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PCNNNNDACJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
		{
			return false;
		}
		if (IMHLMEHMCFE != FAGMGGJEEDO.IMHLMEHMCFE)
		{
			return false;
		}
		if (!object.Equals(HBCDMCHLCLP, FAGMGGJEEDO.HBCDMCHLCLP))
		{
			return false;
		}
		if (LFDHCCJNFJG != FAGMGGJEEDO.LFDHCCJNFJG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PCNNNNDACJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FKDGELDHGHP != MAJJKGOBIAC.LCJGKPGCDHA.AGAANHMLNFO.Normal)
		{
			FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
		}
		if (FAGMGGJEEDO.IMHLMEHMCFE.Length != 0)
		{
			IMHLMEHMCFE = FAGMGGJEEDO.IMHLMEHMCFE;
		}
		if (FAGMGGJEEDO.MOEILLAAMFC != null)
		{
			if (MOEILLAAMFC == null)
			{
				HBCDMCHLCLP = new OIHFCFDHHEC();
			}
			HBCDMCHLCLP.MergeFrom(FAGMGGJEEDO.HBCDMCHLCLP);
		}
		if (FAGMGGJEEDO.LFDHCCJNFJG != 0)
		{
			LFDHCCJNFJG = FAGMGGJEEDO.LFDHCCJNFJG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCNNNNDACJB()
	{
	}
}
