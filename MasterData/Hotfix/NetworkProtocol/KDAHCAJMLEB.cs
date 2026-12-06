using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KDAHCAJMLEB : IMessage<KDAHCAJMLEB>, IMessage, IEquatable<KDAHCAJMLEB>, IDeepCloneable<KDAHCAJMLEB>, IBufferMessage
{
	private static readonly MessageParser<KDAHCAJMLEB> MMNJJHHIGGP = new MessageParser<KDAHCAJMLEB>(() => new KDAHCAJMLEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HAFLCJJNDID = 1;

	private uint AFHHJALAANA;

	public const int ABKEBCKHLEG = 2;

	private long EJBEAMICLLD;

	public const int BNHDAFAOCHG = 3;

	private static readonly MapField<uint, bool>.Codec BLKOOPIBLPL = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> JLPKPPGANNE = new MapField<uint, bool>();

	public const int EIGMAFNCPBH = 4;

	private bool ACFKMBGOLMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KDAHCAJMLEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DOPNCIPADBF
	{
		get
		{
			return AFHHJALAANA;
		}
		set
		{
			AFHHJALAANA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BIHJBIGOFFD
	{
		get
		{
			return EJBEAMICLLD;
		}
		set
		{
			EJBEAMICLLD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> OIHHCJJIKPL => JLPKPPGANNE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BNDGBIHPLDH
	{
		get
		{
			return ACFKMBGOLMI;
		}
		set
		{
			ACFKMBGOLMI = value;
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
				DOPNCIPADBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BIHJBIGOFFD = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				JLPKPPGANNE.AddEntriesFrom(ref NJLELAOLJLP, BLKOOPIBLPL);
				break;
			case 32u:
				BNDGBIHPLDH = NJLELAOLJLP.ReadBool();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DOPNCIPADBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DOPNCIPADBF);
		}
		if (BIHJBIGOFFD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(BIHJBIGOFFD);
		}
		JLPKPPGANNE.WriteTo(ref PIDKCNDGKEF, BLKOOPIBLPL);
		if (BNDGBIHPLDH)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(BNDGBIHPLDH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDAHCAJMLEB Clone()
	{
		return new KDAHCAJMLEB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDAHCAJMLEB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KDAHCAJMLEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DOPNCIPADBF != FAGMGGJEEDO.DOPNCIPADBF)
		{
			return false;
		}
		if (BIHJBIGOFFD != FAGMGGJEEDO.BIHJBIGOFFD)
		{
			return false;
		}
		if (!OIHHCJJIKPL.Equals(FAGMGGJEEDO.OIHHCJJIKPL))
		{
			return false;
		}
		if (BNDGBIHPLDH != FAGMGGJEEDO.BNDGBIHPLDH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DOPNCIPADBF != 0)
		{
			num ^= DOPNCIPADBF.GetHashCode();
		}
		if (BIHJBIGOFFD != 0L)
		{
			num ^= BIHJBIGOFFD.GetHashCode();
		}
		num ^= OIHHCJJIKPL.GetHashCode();
		if (BNDGBIHPLDH)
		{
			num ^= BNDGBIHPLDH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KDAHCAJMLEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DOPNCIPADBF != 0)
			{
				DOPNCIPADBF = FAGMGGJEEDO.DOPNCIPADBF;
			}
			if (FAGMGGJEEDO.BIHJBIGOFFD != 0L)
			{
				BIHJBIGOFFD = FAGMGGJEEDO.BIHJBIGOFFD;
			}
			JLPKPPGANNE.Add(FAGMGGJEEDO.JLPKPPGANNE);
			if (FAGMGGJEEDO.BNDGBIHPLDH)
			{
				BNDGBIHPLDH = FAGMGGJEEDO.BNDGBIHPLDH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDAHCAJMLEB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDAHCAJMLEB(KDAHCAJMLEB FAGMGGJEEDO)
		: this()
	{
		AFHHJALAANA = FAGMGGJEEDO.AFHHJALAANA;
		EJBEAMICLLD = FAGMGGJEEDO.EJBEAMICLLD;
		JLPKPPGANNE = FAGMGGJEEDO.JLPKPPGANNE.Clone();
		ACFKMBGOLMI = FAGMGGJEEDO.ACFKMBGOLMI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DOPNCIPADBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOPNCIPADBF);
		}
		if (BIHJBIGOFFD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BIHJBIGOFFD);
		}
		num += JLPKPPGANNE.CalculateSize(BLKOOPIBLPL);
		if (BNDGBIHPLDH)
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
