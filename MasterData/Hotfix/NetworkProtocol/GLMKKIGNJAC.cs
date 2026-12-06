using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GLMKKIGNJAC : IMessage<GLMKKIGNJAC>, IMessage, IEquatable<GLMKKIGNJAC>, IDeepCloneable<GLMKKIGNJAC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GLMKKIGNJAC> MMNJJHHIGGP = new MessageParser<GLMKKIGNJAC>(() => new GLMKKIGNJAC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHLLKGABKOE = 1;

	private uint DCAHDIFBIOI;

	public const int AGNPGPHKLIE = 2;

	private static readonly FieldCodec<BMJKLEPDHBI> KOHFONKEJBK = FieldCodec.ForMessage(18u, BMJKLEPDHBI.IDHIIDONIOL);

	private readonly RepeatedField<BMJKLEPDHBI> IMBJECEMFPI = new RepeatedField<BMJKLEPDHBI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GLMKKIGNJAC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NLFJFHKMJDB
	{
		get
		{
			return DCAHDIFBIOI;
		}
		set
		{
			DCAHDIFBIOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BMJKLEPDHBI> OLDCFFCHHMK => IMBJECEMFPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLMKKIGNJAC(GLMKKIGNJAC FAGMGGJEEDO)
		: this()
	{
		DCAHDIFBIOI = FAGMGGJEEDO.DCAHDIFBIOI;
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLMKKIGNJAC Clone()
	{
		return new GLMKKIGNJAC(this);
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
				NLFJFHKMJDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLMKKIGNJAC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLFJFHKMJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLFJFHKMJDB);
		}
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLMKKIGNJAC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLFJFHKMJDB != 0)
		{
			num ^= NLFJFHKMJDB.GetHashCode();
		}
		num ^= IMBJECEMFPI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 26018u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GLMKKIGNJAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLFJFHKMJDB != 0)
			{
				NLFJFHKMJDB = FAGMGGJEEDO.NLFJFHKMJDB;
			}
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GLMKKIGNJAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLFJFHKMJDB != FAGMGGJEEDO.NLFJFHKMJDB)
		{
			return false;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLFJFHKMJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLFJFHKMJDB);
		}
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
