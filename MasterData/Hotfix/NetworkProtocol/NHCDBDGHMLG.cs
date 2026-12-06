using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHCDBDGHMLG : IMessage<NHCDBDGHMLG>, IMessage, IEquatable<NHCDBDGHMLG>, IDeepCloneable<NHCDBDGHMLG>, IBufferMessage
{
	private static readonly MessageParser<NHCDBDGHMLG> MMNJJHHIGGP = new MessageParser<NHCDBDGHMLG>(() => new NHCDBDGHMLG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MHMKHLLBLAG = 1;

	private JMIFFHFICEO BBFMEGMPIEK;

	public const int IGFIFPCMLMN = 3;

	private static readonly FieldCodec<FNMEMOPNLLJ> DFEFPELHKHE = FieldCodec.ForMessage(26u, FNMEMOPNLLJ.IDHIIDONIOL);

	private readonly RepeatedField<FNMEMOPNLLJ> GJMHOOKCBNC = new RepeatedField<FNMEMOPNLLJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NHCDBDGHMLG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMIFFHFICEO KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FNMEMOPNLLJ> JIGJBMGEHKN => GJMHOOKCBNC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NHCDBDGHMLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BBFMEGMPIEK != null)
		{
			if (BBFMEGMPIEK == null)
			{
				KKGEHCPMFDC = new JMIFFHFICEO();
			}
			KKGEHCPMFDC.MergeFrom(FAGMGGJEEDO.KKGEHCPMFDC);
		}
		GJMHOOKCBNC.Add(FAGMGGJEEDO.GJMHOOKCBNC);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				if (BBFMEGMPIEK == null)
				{
					KKGEHCPMFDC = new JMIFFHFICEO();
				}
				NJLELAOLJLP.ReadMessage(KKGEHCPMFDC);
				break;
			case 26u:
				GJMHOOKCBNC.AddEntriesFrom(ref NJLELAOLJLP, DFEFPELHKHE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BBFMEGMPIEK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKGEHCPMFDC);
		}
		num += GJMHOOKCBNC.CalculateSize(DFEFPELHKHE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHCDBDGHMLG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BBFMEGMPIEK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KKGEHCPMFDC);
		}
		GJMHOOKCBNC.WriteTo(ref PIDKCNDGKEF, DFEFPELHKHE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NHCDBDGHMLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KKGEHCPMFDC, FAGMGGJEEDO.KKGEHCPMFDC))
		{
			return false;
		}
		if (!GJMHOOKCBNC.Equals(FAGMGGJEEDO.GJMHOOKCBNC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHCDBDGHMLG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHCDBDGHMLG(NHCDBDGHMLG FAGMGGJEEDO)
		: this()
	{
		BBFMEGMPIEK = ((FAGMGGJEEDO.BBFMEGMPIEK != null) ? FAGMGGJEEDO.BBFMEGMPIEK.Clone() : null);
		GJMHOOKCBNC = FAGMGGJEEDO.GJMHOOKCBNC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BBFMEGMPIEK != null)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		num ^= GJMHOOKCBNC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public NHCDBDGHMLG Clone()
	{
		return new NHCDBDGHMLG(this);
	}
}
