using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NNPHAKDKIAH : IMessage<NNPHAKDKIAH>, IMessage, IEquatable<NNPHAKDKIAH>, IDeepCloneable<NNPHAKDKIAH>, IBufferMessage
{
	private static readonly MessageParser<NNPHAKDKIAH> MMNJJHHIGGP = new MessageParser<NNPHAKDKIAH>(() => new NNPHAKDKIAH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JGGGFLKIDGM = 1;

	private uint PFILIFOKECD;

	public const int LKPBJFDBGIJ = 2;

	private static readonly FieldCodec<CEAEFDODDFO> CDJAKNNAJPL = FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL);

	private readonly RepeatedField<CEAEFDODDFO> BBNALJPIKLN = new RepeatedField<CEAEFDODDFO>();

	public const int JMCJEGIBDFJ = 3;

	private AAOGAKBJMDP ENNAGGKPKNC;

	public const int POIFPJFOANP = 4;

	private uint GDMMNPJNBGL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NNPHAKDKIAH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(110);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GMGEDDECHJL
	{
		get
		{
			return PFILIFOKECD;
		}
		set
		{
			PFILIFOKECD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CEAEFDODDFO> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GIDDDLJFHOE
	{
		get
		{
			return GDMMNPJNBGL;
		}
		set
		{
			GDMMNPJNBGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNPHAKDKIAH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNPHAKDKIAH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNPHAKDKIAH(NNPHAKDKIAH FAGMGGJEEDO)
		: this()
	{
		PFILIFOKECD = FAGMGGJEEDO.PFILIFOKECD;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		GDMMNPJNBGL = FAGMGGJEEDO.GDMMNPJNBGL;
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
	public bool Equals(NNPHAKDKIAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GMGEDDECHJL != FAGMGGJEEDO.GMGEDDECHJL)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (GIDDDLJFHOE != FAGMGGJEEDO.GIDDDLJFHOE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNPHAKDKIAH Clone()
	{
		return new NNPHAKDKIAH(this);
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
				GMGEDDECHJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 26u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 32u:
				GIDDDLJFHOE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GMGEDDECHJL != 0)
		{
			num ^= GMGEDDECHJL.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (GIDDDLJFHOE != 0)
		{
			num ^= GIDDDLJFHOE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NNPHAKDKIAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GMGEDDECHJL != 0)
		{
			GMGEDDECHJL = FAGMGGJEEDO.GMGEDDECHJL;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new AAOGAKBJMDP();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.GIDDDLJFHOE != 0)
		{
			GIDDDLJFHOE = FAGMGGJEEDO.GIDDDLJFHOE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GMGEDDECHJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GMGEDDECHJL);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (GIDDDLJFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GIDDDLJFHOE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (GMGEDDECHJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMGEDDECHJL);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (GIDDDLJFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIDDDLJFHOE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
