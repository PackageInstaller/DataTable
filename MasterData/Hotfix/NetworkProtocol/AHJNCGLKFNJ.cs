using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AHJNCGLKFNJ : IMessage<AHJNCGLKFNJ>, IMessage, IEquatable<AHJNCGLKFNJ>, IDeepCloneable<AHJNCGLKFNJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AHJNCGLKFNJ> MMNJJHHIGGP = new MessageParser<AHJNCGLKFNJ>(() => new AHJNCGLKFNJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOKHHPFIGCI = 1;

	private ulong AJEBBHMNIJD;

	public const int NOFOOCMELHL = 2;

	private static readonly FieldCodec<GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF> GEKGLGKHGBI = FieldCodec.ForMessage(18u, GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF.IDHIIDONIOL);

	private readonly RepeatedField<GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF> GBGPLEHNEID = new RepeatedField<GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF>();

	public const int FDELAJOIECE = 3;

	private static readonly FieldCodec<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF> KDCOOFEEAGK = FieldCodec.ForMessage(26u, PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.IDHIIDONIOL);

	private readonly RepeatedField<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF> BFPNPOCNICF = new RepeatedField<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AHJNCGLKFNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(73);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HGHBNPOAOEP
	{
		get
		{
			return AJEBBHMNIJD;
		}
		set
		{
			AJEBBHMNIJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF> NEPGIDBICHN => GBGPLEHNEID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF> FFAHJOPCPBL => BFPNPOCNICF;

	public uint KGGCAEPMFHB()
	{
		return 20003u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AHJNCGLKFNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HGHBNPOAOEP != FAGMGGJEEDO.HGHBNPOAOEP)
		{
			return false;
		}
		if (!GBGPLEHNEID.Equals(FAGMGGJEEDO.GBGPLEHNEID))
		{
			return false;
		}
		if (!BFPNPOCNICF.Equals(FAGMGGJEEDO.BFPNPOCNICF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HGHBNPOAOEP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HGHBNPOAOEP);
		}
		num += GBGPLEHNEID.CalculateSize(GEKGLGKHGBI);
		num += BFPNPOCNICF.CalculateSize(KDCOOFEEAGK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HGHBNPOAOEP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(HGHBNPOAOEP);
		}
		GBGPLEHNEID.WriteTo(ref PIDKCNDGKEF, GEKGLGKHGBI);
		BFPNPOCNICF.WriteTo(ref PIDKCNDGKEF, KDCOOFEEAGK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHJNCGLKFNJ(AHJNCGLKFNJ FAGMGGJEEDO)
		: this()
	{
		AJEBBHMNIJD = FAGMGGJEEDO.AJEBBHMNIJD;
		GBGPLEHNEID = FAGMGGJEEDO.GBGPLEHNEID.Clone();
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF.Clone();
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
	public AHJNCGLKFNJ Clone()
	{
		return new AHJNCGLKFNJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HGHBNPOAOEP != 0L)
		{
			num ^= HGHBNPOAOEP.GetHashCode();
		}
		num ^= GBGPLEHNEID.GetHashCode();
		num ^= BFPNPOCNICF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AHJNCGLKFNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HGHBNPOAOEP != 0L)
			{
				HGHBNPOAOEP = FAGMGGJEEDO.HGHBNPOAOEP;
			}
			GBGPLEHNEID.Add(FAGMGGJEEDO.GBGPLEHNEID);
			BFPNPOCNICF.Add(FAGMGGJEEDO.BFPNPOCNICF);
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
			case 8u:
				HGHBNPOAOEP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				GBGPLEHNEID.AddEntriesFrom(ref NJLELAOLJLP, GEKGLGKHGBI);
				break;
			case 26u:
				BFPNPOCNICF.AddEntriesFrom(ref NJLELAOLJLP, KDCOOFEEAGK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHJNCGLKFNJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHJNCGLKFNJ);
	}
}
