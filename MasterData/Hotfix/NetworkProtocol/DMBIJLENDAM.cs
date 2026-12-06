using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DMBIJLENDAM : IMessage<DMBIJLENDAM>, IMessage, IEquatable<DMBIJLENDAM>, IDeepCloneable<DMBIJLENDAM>, IBufferMessage
{
	private static readonly MessageParser<DMBIJLENDAM> MMNJJHHIGGP = new MessageParser<DMBIJLENDAM>(() => new DMBIJLENDAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHLFOJFGMPG = 1;

	private static readonly MapField<uint, HMGNKIMGGFL>.Codec FDBKMEGNIEB = new MapField<uint, HMGNKIMGGFL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HMGNKIMGGFL.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HMGNKIMGGFL> GCEKPKBAFIE = new MapField<uint, HMGNKIMGGFL>();

	public const int DBMJLBFFNNO = 2;

	private static readonly FieldCodec<DGNNDCPHAGO> EJMDHILEBKJ = FieldCodec.ForMessage(18u, DGNNDCPHAGO.IDHIIDONIOL);

	private readonly RepeatedField<DGNNDCPHAGO> ODFOIILIEHK = new RepeatedField<DGNNDCPHAGO>();

	public const int PPGAEALIMFM = 7;

	private bool JJPAFPNIFDK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DMBIJLENDAM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HMGNKIMGGFL> PPNJMOLLKIJ => GCEKPKBAFIE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DGNNDCPHAGO> GFCCACDNNNN => ODFOIILIEHK;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EBHKAMIIPNN
	{
		get
		{
			return JJPAFPNIFDK;
		}
		set
		{
			JJPAFPNIFDK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DMBIJLENDAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PPNJMOLLKIJ.Equals(FAGMGGJEEDO.PPNJMOLLKIJ))
		{
			return false;
		}
		if (!ODFOIILIEHK.Equals(FAGMGGJEEDO.ODFOIILIEHK))
		{
			return false;
		}
		if (EBHKAMIIPNN != FAGMGGJEEDO.EBHKAMIIPNN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DMBIJLENDAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GCEKPKBAFIE.Add(FAGMGGJEEDO.GCEKPKBAFIE);
			ODFOIILIEHK.Add(FAGMGGJEEDO.ODFOIILIEHK);
			if (FAGMGGJEEDO.EBHKAMIIPNN)
			{
				EBHKAMIIPNN = FAGMGGJEEDO.EBHKAMIIPNN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GCEKPKBAFIE.CalculateSize(FDBKMEGNIEB);
		num += ODFOIILIEHK.CalculateSize(EJMDHILEBKJ);
		if (EBHKAMIIPNN)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMBIJLENDAM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PPNJMOLLKIJ.GetHashCode();
		num ^= ODFOIILIEHK.GetHashCode();
		if (EBHKAMIIPNN)
		{
			num ^= EBHKAMIIPNN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMBIJLENDAM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMBIJLENDAM Clone()
	{
		return new DMBIJLENDAM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMBIJLENDAM(DMBIJLENDAM FAGMGGJEEDO)
		: this()
	{
		GCEKPKBAFIE = FAGMGGJEEDO.GCEKPKBAFIE.Clone();
		ODFOIILIEHK = FAGMGGJEEDO.ODFOIILIEHK.Clone();
		JJPAFPNIFDK = FAGMGGJEEDO.JJPAFPNIFDK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GCEKPKBAFIE.WriteTo(ref PIDKCNDGKEF, FDBKMEGNIEB);
		ODFOIILIEHK.WriteTo(ref PIDKCNDGKEF, EJMDHILEBKJ);
		if (EBHKAMIIPNN)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(EBHKAMIIPNN);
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
			case 10u:
				GCEKPKBAFIE.AddEntriesFrom(ref NJLELAOLJLP, FDBKMEGNIEB);
				break;
			case 18u:
				ODFOIILIEHK.AddEntriesFrom(ref NJLELAOLJLP, EJMDHILEBKJ);
				break;
			case 56u:
				EBHKAMIIPNN = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
