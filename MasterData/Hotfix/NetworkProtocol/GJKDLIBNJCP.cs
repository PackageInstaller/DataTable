using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GJKDLIBNJCP : IMessage<GJKDLIBNJCP>, IMessage, IEquatable<GJKDLIBNJCP>, IDeepCloneable<GJKDLIBNJCP>, IBufferMessage
{
	private static readonly MessageParser<GJKDLIBNJCP> MMNJJHHIGGP = new MessageParser<GJKDLIBNJCP>(() => new GJKDLIBNJCP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int MCGEEJCKCIN = 2;

	private string MOJDMFPJKEK = "";

	public const int HFAODOKLFNG = 3;

	private int KCKBHDMGJIJ;

	public const int AIPFHAADEGO = 4;

	private string LDDHMCCCLFF = "";

	public const int NCEIKIBGLKJ = 5;

	private string CNCCEDDFCBF = "";

	public const int HGJCDJJFKBL = 6;

	private static readonly MapField<string, string>.Codec ANPFHCMAJMO = new MapField<string, string>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 50u);

	private readonly MapField<string, string> EHMIKEGNCBN = new MapField<string, string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GJKDLIBNJCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string DEEIONGGHAC
	{
		get
		{
			return MOJDMFPJKEK;
		}
		set
		{
			MOJDMFPJKEK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JFDOOOPJLKG
	{
		get
		{
			return KCKBHDMGJIJ;
		}
		set
		{
			KCKBHDMGJIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JHBBDHCGLNE
	{
		get
		{
			return LDDHMCCCLFF;
		}
		set
		{
			LDDHMCCCLFF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BIODCILOLDO
	{
		get
		{
			return CNCCEDDFCBF;
		}
		set
		{
			CNCCEDDFCBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> JBPKOOELFGF => EHMIKEGNCBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJKDLIBNJCP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (DEEIONGGHAC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DEEIONGGHAC);
		}
		if (JFDOOOPJLKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JFDOOOPJLKG);
		}
		if (JHBBDHCGLNE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHBBDHCGLNE);
		}
		if (BIODCILOLDO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BIODCILOLDO);
		}
		num += EHMIKEGNCBN.CalculateSize(ANPFHCMAJMO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GJKDLIBNJCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.DEEIONGGHAC.Length != 0)
			{
				DEEIONGGHAC = FAGMGGJEEDO.DEEIONGGHAC;
			}
			if (FAGMGGJEEDO.JFDOOOPJLKG != 0)
			{
				JFDOOOPJLKG = FAGMGGJEEDO.JFDOOOPJLKG;
			}
			if (FAGMGGJEEDO.JHBBDHCGLNE.Length != 0)
			{
				JHBBDHCGLNE = FAGMGGJEEDO.JHBBDHCGLNE;
			}
			if (FAGMGGJEEDO.BIODCILOLDO.Length != 0)
			{
				BIODCILOLDO = FAGMGGJEEDO.BIODCILOLDO;
			}
			EHMIKEGNCBN.Add(FAGMGGJEEDO.EHMIKEGNCBN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJKDLIBNJCP(GJKDLIBNJCP FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		MOJDMFPJKEK = FAGMGGJEEDO.MOJDMFPJKEK;
		KCKBHDMGJIJ = FAGMGGJEEDO.KCKBHDMGJIJ;
		LDDHMCCCLFF = FAGMGGJEEDO.LDDHMCCCLFF;
		CNCCEDDFCBF = FAGMGGJEEDO.CNCCEDDFCBF;
		EHMIKEGNCBN = FAGMGGJEEDO.EHMIKEGNCBN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				DEEIONGGHAC = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				JFDOOOPJLKG = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				JHBBDHCGLNE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BIODCILOLDO = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				EHMIKEGNCBN.AddEntriesFrom(ref NJLELAOLJLP, ANPFHCMAJMO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (DEEIONGGHAC.Length != 0)
		{
			num ^= DEEIONGGHAC.GetHashCode();
		}
		if (JFDOOOPJLKG != 0)
		{
			num ^= JFDOOOPJLKG.GetHashCode();
		}
		if (JHBBDHCGLNE.Length != 0)
		{
			num ^= JHBBDHCGLNE.GetHashCode();
		}
		if (BIODCILOLDO.Length != 0)
		{
			num ^= BIODCILOLDO.GetHashCode();
		}
		num ^= JBPKOOELFGF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (DEEIONGGHAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DEEIONGGHAC);
		}
		if (JFDOOOPJLKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(JFDOOOPJLKG);
		}
		if (JHBBDHCGLNE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JHBBDHCGLNE);
		}
		if (BIODCILOLDO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BIODCILOLDO);
		}
		EHMIKEGNCBN.WriteTo(ref PIDKCNDGKEF, ANPFHCMAJMO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJKDLIBNJCP Clone()
	{
		return new GJKDLIBNJCP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJKDLIBNJCP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GJKDLIBNJCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (DEEIONGGHAC != FAGMGGJEEDO.DEEIONGGHAC)
		{
			return false;
		}
		if (JFDOOOPJLKG != FAGMGGJEEDO.JFDOOOPJLKG)
		{
			return false;
		}
		if (JHBBDHCGLNE != FAGMGGJEEDO.JHBBDHCGLNE)
		{
			return false;
		}
		if (BIODCILOLDO != FAGMGGJEEDO.BIODCILOLDO)
		{
			return false;
		}
		if (!JBPKOOELFGF.Equals(FAGMGGJEEDO.JBPKOOELFGF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
