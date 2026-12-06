using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPLAEPGOBMC : IMessage<JPLAEPGOBMC>, IMessage, IEquatable<JPLAEPGOBMC>, IDeepCloneable<JPLAEPGOBMC>, IBufferMessage
{
	private static readonly MessageParser<JPLAEPGOBMC> MMNJJHHIGGP = new MessageParser<JPLAEPGOBMC>(() => new JPLAEPGOBMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AAENMGGDLOC = 1;

	private static readonly FieldCodec<uint> MENNCCBGPNK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HKFPPIELGEO = new RepeatedField<uint>();

	public const int CGFJNLJOGLE = 2;

	private uint AFHEJLGIDKB;

	public const int BONGOPICDIA = 3;

	private uint OFCGOIDAPBF;

	public const int FPBFEMEAENC = 4;

	private long FFBDCNBGFPM;

	public const int DAOBDGNPGCM = 5;

	private bool FFIJCAKGMGD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JPLAEPGOBMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NNINJKGIHNM.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JIOLBPBKNIG => HKFPPIELGEO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MAGLNDLMBOE
	{
		get
		{
			return OFCGOIDAPBF;
		}
		set
		{
			OFCGOIDAPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GIHKAGKCKEL
	{
		get
		{
			return FFBDCNBGFPM;
		}
		set
		{
			FFBDCNBGFPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ONNJFJKGKBA
	{
		get
		{
			return FFIJCAKGMGD;
		}
		set
		{
			FFIJCAKGMGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JPLAEPGOBMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HKFPPIELGEO.Add(FAGMGGJEEDO.HKFPPIELGEO);
			if (FAGMGGJEEDO.ABJMHMEFHOE != 0)
			{
				ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
			}
			if (FAGMGGJEEDO.MAGLNDLMBOE != 0)
			{
				MAGLNDLMBOE = FAGMGGJEEDO.MAGLNDLMBOE;
			}
			if (FAGMGGJEEDO.GIHKAGKCKEL != 0L)
			{
				GIHKAGKCKEL = FAGMGGJEEDO.GIHKAGKCKEL;
			}
			if (FAGMGGJEEDO.ONNJFJKGKBA)
			{
				ONNJFJKGKBA = FAGMGGJEEDO.ONNJFJKGKBA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HKFPPIELGEO.GetHashCode();
		if (ABJMHMEFHOE != 0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (MAGLNDLMBOE != 0)
		{
			num ^= MAGLNDLMBOE.GetHashCode();
		}
		if (GIHKAGKCKEL != 0L)
		{
			num ^= GIHKAGKCKEL.GetHashCode();
		}
		if (ONNJFJKGKBA)
		{
			num ^= ONNJFJKGKBA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HKFPPIELGEO.WriteTo(ref PIDKCNDGKEF, MENNCCBGPNK);
		if (ABJMHMEFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ABJMHMEFHOE);
		}
		if (MAGLNDLMBOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MAGLNDLMBOE);
		}
		if (GIHKAGKCKEL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(GIHKAGKCKEL);
		}
		if (ONNJFJKGKBA)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ONNJFJKGKBA);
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
	public JPLAEPGOBMC(JPLAEPGOBMC FAGMGGJEEDO)
		: this()
	{
		HKFPPIELGEO = FAGMGGJEEDO.HKFPPIELGEO.Clone();
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		OFCGOIDAPBF = FAGMGGJEEDO.OFCGOIDAPBF;
		FFBDCNBGFPM = FAGMGGJEEDO.FFBDCNBGFPM;
		FFIJCAKGMGD = FAGMGGJEEDO.FFIJCAKGMGD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPLAEPGOBMC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JPLAEPGOBMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HKFPPIELGEO.Equals(FAGMGGJEEDO.HKFPPIELGEO))
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (MAGLNDLMBOE != FAGMGGJEEDO.MAGLNDLMBOE)
		{
			return false;
		}
		if (GIHKAGKCKEL != FAGMGGJEEDO.GIHKAGKCKEL)
		{
			return false;
		}
		if (ONNJFJKGKBA != FAGMGGJEEDO.ONNJFJKGKBA)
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
	public JPLAEPGOBMC Clone()
	{
		return new JPLAEPGOBMC(this);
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
			case 10u:
				HKFPPIELGEO.AddEntriesFrom(ref NJLELAOLJLP, MENNCCBGPNK);
				break;
			case 16u:
				ABJMHMEFHOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MAGLNDLMBOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GIHKAGKCKEL = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				ONNJFJKGKBA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPLAEPGOBMC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HKFPPIELGEO.CalculateSize(MENNCCBGPNK);
		if (ABJMHMEFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABJMHMEFHOE);
		}
		if (MAGLNDLMBOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGLNDLMBOE);
		}
		if (GIHKAGKCKEL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GIHKAGKCKEL);
		}
		if (ONNJFJKGKBA)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
