using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FBCCDJPKNDN : IMessage<FBCCDJPKNDN>, IMessage, IEquatable<FBCCDJPKNDN>, IDeepCloneable<FBCCDJPKNDN>, IBufferMessage
{
	private static readonly MessageParser<FBCCDJPKNDN> MMNJJHHIGGP = new MessageParser<FBCCDJPKNDN>(() => new FBCCDJPKNDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KADEALCILOG = 1;

	private uint DECEIHBIIIP;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int EOEDNLPKEPN = 3;

	private uint GDIMJDDPNKK;

	public const int ODMOBJFGBHD = 4;

	private uint KECCIEELIMJ;

	public const int KOKJLPMBNGO = 5;

	private uint CMFNAKIIIFJ;

	public const int FENJECLGIKM = 6;

	private uint PIBMFDMCAEA;

	public const int CFIKHIBCKCI = 7;

	private string LOJNGGLGEEC = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FBCCDJPKNDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(61);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BMLEAEAAOPK
	{
		get
		{
			return DECEIHBIIIP;
		}
		set
		{
			DECEIHBIIIP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKHBLFKNIOG
	{
		get
		{
			return KECCIEELIMJ;
		}
		set
		{
			KECCIEELIMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DBAPMIOAOKB
	{
		get
		{
			return CMFNAKIIIFJ;
		}
		set
		{
			CMFNAKIIIFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HMPHPOLHKGI
	{
		get
		{
			return PIBMFDMCAEA;
		}
		set
		{
			PIBMFDMCAEA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				BMLEAEAAOPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IKHBLFKNIOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DBAPMIOAOKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HMPHPOLHKGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BMLEAEAAOPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMLEAEAAOPK);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (IKHBLFKNIOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKHBLFKNIOG);
		}
		if (DBAPMIOAOKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBAPMIOAOKB);
		}
		if (HMPHPOLHKGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMPHPOLHKGI);
		}
		if (NAEJIDJEDKH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NAEJIDJEDKH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBCCDJPKNDN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BMLEAEAAOPK != 0)
		{
			num ^= BMLEAEAAOPK.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (IKHBLFKNIOG != 0)
		{
			num ^= IKHBLFKNIOG.GetHashCode();
		}
		if (DBAPMIOAOKB != 0)
		{
			num ^= DBAPMIOAOKB.GetHashCode();
		}
		if (HMPHPOLHKGI != 0)
		{
			num ^= HMPHPOLHKGI.GetHashCode();
		}
		if (NAEJIDJEDKH.Length != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FBCCDJPKNDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMLEAEAAOPK != FAGMGGJEEDO.BMLEAEAAOPK)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (IKHBLFKNIOG != FAGMGGJEEDO.IKHBLFKNIOG)
		{
			return false;
		}
		if (DBAPMIOAOKB != FAGMGGJEEDO.DBAPMIOAOKB)
		{
			return false;
		}
		if (HMPHPOLHKGI != FAGMGGJEEDO.HMPHPOLHKGI)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBCCDJPKNDN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBCCDJPKNDN(FBCCDJPKNDN FAGMGGJEEDO)
		: this()
	{
		DECEIHBIIIP = FAGMGGJEEDO.DECEIHBIIIP;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		KECCIEELIMJ = FAGMGGJEEDO.KECCIEELIMJ;
		CMFNAKIIIFJ = FAGMGGJEEDO.CMFNAKIIIFJ;
		PIBMFDMCAEA = FAGMGGJEEDO.PIBMFDMCAEA;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BMLEAEAAOPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BMLEAEAAOPK);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (IKHBLFKNIOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IKHBLFKNIOG);
		}
		if (DBAPMIOAOKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DBAPMIOAOKB);
		}
		if (HMPHPOLHKGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HMPHPOLHKGI);
		}
		if (NAEJIDJEDKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NAEJIDJEDKH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBCCDJPKNDN Clone()
	{
		return new FBCCDJPKNDN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FBCCDJPKNDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BMLEAEAAOPK != 0)
			{
				BMLEAEAAOPK = FAGMGGJEEDO.BMLEAEAAOPK;
			}
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.IKHBLFKNIOG != 0)
			{
				IKHBLFKNIOG = FAGMGGJEEDO.IKHBLFKNIOG;
			}
			if (FAGMGGJEEDO.DBAPMIOAOKB != 0)
			{
				DBAPMIOAOKB = FAGMGGJEEDO.DBAPMIOAOKB;
			}
			if (FAGMGGJEEDO.HMPHPOLHKGI != 0)
			{
				HMPHPOLHKGI = FAGMGGJEEDO.HMPHPOLHKGI;
			}
			if (FAGMGGJEEDO.NAEJIDJEDKH.Length != 0)
			{
				NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
