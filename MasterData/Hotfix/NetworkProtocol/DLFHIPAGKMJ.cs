using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DLFHIPAGKMJ : IMessage<DLFHIPAGKMJ>, IMessage, IEquatable<DLFHIPAGKMJ>, IDeepCloneable<DLFHIPAGKMJ>, IBufferMessage
{
	private static readonly MessageParser<DLFHIPAGKMJ> MMNJJHHIGGP = new MessageParser<DLFHIPAGKMJ>(() => new DLFHIPAGKMJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int COJDKLGBOIM = 1;

	private uint PMMNMFLMOIF;

	public const int MPCMGFCKEEC = 2;

	private static readonly FieldCodec<OIIGHEGBGJL> GHBIPJDJHAN = FieldCodec.ForMessage(18u, OIIGHEGBGJL.IDHIIDONIOL);

	private readonly RepeatedField<OIIGHEGBGJL> EPCFPOBKKJP = new RepeatedField<OIIGHEGBGJL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DLFHIPAGKMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FCILFNOMKLC
	{
		get
		{
			return PMMNMFLMOIF;
		}
		set
		{
			PMMNMFLMOIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OIIGHEGBGJL> HLGICBKMINE => EPCFPOBKKJP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FCILFNOMKLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FCILFNOMKLC);
		}
		EPCFPOBKKJP.WriteTo(ref PIDKCNDGKEF, GHBIPJDJHAN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DLFHIPAGKMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FCILFNOMKLC != FAGMGGJEEDO.FCILFNOMKLC)
		{
			return false;
		}
		if (!EPCFPOBKKJP.Equals(FAGMGGJEEDO.EPCFPOBKKJP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLFHIPAGKMJ Clone()
	{
		return new DLFHIPAGKMJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FCILFNOMKLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCILFNOMKLC);
		}
		num += EPCFPOBKKJP.CalculateSize(GHBIPJDJHAN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLFHIPAGKMJ()
	{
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
				FCILFNOMKLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				EPCFPOBKKJP.AddEntriesFrom(ref NJLELAOLJLP, GHBIPJDJHAN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLFHIPAGKMJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FCILFNOMKLC != 0)
		{
			num ^= FCILFNOMKLC.GetHashCode();
		}
		num ^= EPCFPOBKKJP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLFHIPAGKMJ(DLFHIPAGKMJ FAGMGGJEEDO)
		: this()
	{
		PMMNMFLMOIF = FAGMGGJEEDO.PMMNMFLMOIF;
		EPCFPOBKKJP = FAGMGGJEEDO.EPCFPOBKKJP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DLFHIPAGKMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FCILFNOMKLC != 0)
			{
				FCILFNOMKLC = FAGMGGJEEDO.FCILFNOMKLC;
			}
			EPCFPOBKKJP.Add(FAGMGGJEEDO.EPCFPOBKKJP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
