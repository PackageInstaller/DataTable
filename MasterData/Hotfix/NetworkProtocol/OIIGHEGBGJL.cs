using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OIIGHEGBGJL : IMessage<OIIGHEGBGJL>, IMessage, IEquatable<OIIGHEGBGJL>, IDeepCloneable<OIIGHEGBGJL>, IBufferMessage
{
	private static readonly MessageParser<OIIGHEGBGJL> MMNJJHHIGGP = new MessageParser<OIIGHEGBGJL>(() => new OIIGHEGBGJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOIOGDNJEHF = 1;

	private static readonly FieldCodec<DLFHIPAGKMJ> LNDJOAKKJCH = FieldCodec.ForMessage(10u, DLFHIPAGKMJ.IDHIIDONIOL);

	private readonly RepeatedField<DLFHIPAGKMJ> PAKENEKAKDI = new RepeatedField<DLFHIPAGKMJ>();

	public const int JHGBGBBBHBP = 2;

	private static readonly FieldCodec<uint> MGAKBIAOFII = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HIEECHNKBDP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OIIGHEGBGJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DLFHIPAGKMJ> EAELNAFGCHL => PAKENEKAKDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OIKDPABGGBG => HIEECHNKBDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIIGHEGBGJL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIIGHEGBGJL Clone()
	{
		return new OIIGHEGBGJL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OIIGHEGBGJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PAKENEKAKDI.Equals(FAGMGGJEEDO.PAKENEKAKDI))
		{
			return false;
		}
		if (!HIEECHNKBDP.Equals(FAGMGGJEEDO.HIEECHNKBDP))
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
	public int CalculateSize()
	{
		int num = 0;
		num += PAKENEKAKDI.CalculateSize(LNDJOAKKJCH);
		num += HIEECHNKBDP.CalculateSize(MGAKBIAOFII);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PAKENEKAKDI.GetHashCode();
		num ^= HIEECHNKBDP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIIGHEGBGJL(OIIGHEGBGJL FAGMGGJEEDO)
		: this()
	{
		PAKENEKAKDI = FAGMGGJEEDO.PAKENEKAKDI.Clone();
		HIEECHNKBDP = FAGMGGJEEDO.HIEECHNKBDP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OIIGHEGBGJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PAKENEKAKDI.Add(FAGMGGJEEDO.PAKENEKAKDI);
			HIEECHNKBDP.Add(FAGMGGJEEDO.HIEECHNKBDP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				PAKENEKAKDI.AddEntriesFrom(ref NJLELAOLJLP, LNDJOAKKJCH);
				break;
			case 16u:
			case 18u:
				HIEECHNKBDP.AddEntriesFrom(ref NJLELAOLJLP, MGAKBIAOFII);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIIGHEGBGJL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PAKENEKAKDI.WriteTo(ref PIDKCNDGKEF, LNDJOAKKJCH);
		HIEECHNKBDP.WriteTo(ref PIDKCNDGKEF, MGAKBIAOFII);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
