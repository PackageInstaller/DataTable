using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AAOIPOBLOAN : IMessage<AAOIPOBLOAN>, IMessage, IEquatable<AAOIPOBLOAN>, IDeepCloneable<AAOIPOBLOAN>, IBufferMessage
{
	private static readonly MessageParser<AAOIPOBLOAN> MMNJJHHIGGP = new MessageParser<AAOIPOBLOAN>(() => new AAOIPOBLOAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KADEALCILOG = 1;

	private uint DECEIHBIIIP;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int ODMOBJFGBHD = 3;

	private uint KECCIEELIMJ;

	public const int KOKJLPMBNGO = 4;

	private uint CMFNAKIIIFJ;

	public const int EMCOFFLBHPF = 5;

	private uint PJJGEKAAIGK;

	public const int PJMDAACLLLI = 6;

	private uint BOIFIBIGJHD;

	public const int NIHNOCKBDPG = 7;

	private uint JMBBMBOMCKB;

	public const int JCPFIHABGJF = 8;

	private uint EBCFFIJJPBG;

	public const int KDNDIOKOEIB = 9;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int EHCKLAIJLIP = 10;

	private string GNGOECLEAAH = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AAOIPOBLOAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(62);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JGHHHOCNOJN
	{
		get
		{
			return PJJGEKAAIGK;
		}
		set
		{
			PJJGEKAAIGK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CDMPNDFNAMH
	{
		get
		{
			return BOIFIBIGJHD;
		}
		set
		{
			BOIFIBIGJHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJCJGJMKAGE
	{
		get
		{
			return JMBBMBOMCKB;
		}
		set
		{
			JMBBMBOMCKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OPAEIHICLBN
	{
		get
		{
			return GNGOECLEAAH;
		}
		set
		{
			GNGOECLEAAH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAOIPOBLOAN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AAOIPOBLOAN FAGMGGJEEDO)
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
		if (IKHBLFKNIOG != FAGMGGJEEDO.IKHBLFKNIOG)
		{
			return false;
		}
		if (DBAPMIOAOKB != FAGMGGJEEDO.DBAPMIOAOKB)
		{
			return false;
		}
		if (JGHHHOCNOJN != FAGMGGJEEDO.JGHHHOCNOJN)
		{
			return false;
		}
		if (CDMPNDFNAMH != FAGMGGJEEDO.CDMPNDFNAMH)
		{
			return false;
		}
		if (MJCJGJMKAGE != FAGMGGJEEDO.MJCJGJMKAGE)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (OPAEIHICLBN != FAGMGGJEEDO.OPAEIHICLBN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOIPOBLOAN Clone()
	{
		return new AAOIPOBLOAN(this);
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
		if (IKHBLFKNIOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKHBLFKNIOG);
		}
		if (DBAPMIOAOKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBAPMIOAOKB);
		}
		if (JGHHHOCNOJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGHHHOCNOJN);
		}
		if (CDMPNDFNAMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDMPNDFNAMH);
		}
		if (MJCJGJMKAGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJCJGJMKAGE);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (OPAEIHICLBN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPAEIHICLBN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AAOIPOBLOAN FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.IKHBLFKNIOG != 0)
			{
				IKHBLFKNIOG = FAGMGGJEEDO.IKHBLFKNIOG;
			}
			if (FAGMGGJEEDO.DBAPMIOAOKB != 0)
			{
				DBAPMIOAOKB = FAGMGGJEEDO.DBAPMIOAOKB;
			}
			if (FAGMGGJEEDO.JGHHHOCNOJN != 0)
			{
				JGHHHOCNOJN = FAGMGGJEEDO.JGHHHOCNOJN;
			}
			if (FAGMGGJEEDO.CDMPNDFNAMH != 0)
			{
				CDMPNDFNAMH = FAGMGGJEEDO.CDMPNDFNAMH;
			}
			if (FAGMGGJEEDO.MJCJGJMKAGE != 0)
			{
				MJCJGJMKAGE = FAGMGGJEEDO.MJCJGJMKAGE;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			if (FAGMGGJEEDO.OPAEIHICLBN.Length != 0)
			{
				OPAEIHICLBN = FAGMGGJEEDO.OPAEIHICLBN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOIPOBLOAN(AAOIPOBLOAN FAGMGGJEEDO)
		: this()
	{
		DECEIHBIIIP = FAGMGGJEEDO.DECEIHBIIIP;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		KECCIEELIMJ = FAGMGGJEEDO.KECCIEELIMJ;
		CMFNAKIIIFJ = FAGMGGJEEDO.CMFNAKIIIFJ;
		PJJGEKAAIGK = FAGMGGJEEDO.PJJGEKAAIGK;
		BOIFIBIGJHD = FAGMGGJEEDO.BOIFIBIGJHD;
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		GNGOECLEAAH = FAGMGGJEEDO.GNGOECLEAAH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAOIPOBLOAN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (IKHBLFKNIOG != 0)
		{
			num ^= IKHBLFKNIOG.GetHashCode();
		}
		if (DBAPMIOAOKB != 0)
		{
			num ^= DBAPMIOAOKB.GetHashCode();
		}
		if (JGHHHOCNOJN != 0)
		{
			num ^= JGHHHOCNOJN.GetHashCode();
		}
		if (CDMPNDFNAMH != 0)
		{
			num ^= CDMPNDFNAMH.GetHashCode();
		}
		if (MJCJGJMKAGE != 0)
		{
			num ^= MJCJGJMKAGE.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (OPAEIHICLBN.Length != 0)
		{
			num ^= OPAEIHICLBN.GetHashCode();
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
		if (IKHBLFKNIOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IKHBLFKNIOG);
		}
		if (DBAPMIOAOKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DBAPMIOAOKB);
		}
		if (JGHHHOCNOJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JGHHHOCNOJN);
		}
		if (CDMPNDFNAMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CDMPNDFNAMH);
		}
		if (MJCJGJMKAGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MJCJGJMKAGE);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		if (OPAEIHICLBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(OPAEIHICLBN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				BMLEAEAAOPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IKHBLFKNIOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DBAPMIOAOKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JGHHHOCNOJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CDMPNDFNAMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MJCJGJMKAGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 82u:
				OPAEIHICLBN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
