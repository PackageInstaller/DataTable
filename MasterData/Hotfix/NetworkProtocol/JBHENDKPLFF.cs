using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JBHENDKPLFF : IMessage<JBHENDKPLFF>, IMessage, IEquatable<JBHENDKPLFF>, IDeepCloneable<JBHENDKPLFF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JBHENDKPLFF> MMNJJHHIGGP = new MessageParser<JBHENDKPLFF>(() => new JBHENDKPLFF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOBABHBAJCM = 1;

	private ENAIMFJPCBI BHBLMIKHIKF;

	public const int JGAHKHCNEDE = 2;

	private static readonly MapField<uint, JGEGFEPOJHO>.Codec KEGPCEPFPIG = new MapField<uint, JGEGFEPOJHO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGEGFEPOJHO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, JGEGFEPOJHO> FELOFLBDIFD = new MapField<uint, JGEGFEPOJHO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JBHENDKPLFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(62);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENAIMFJPCBI DOBPJKAEKBP
	{
		get
		{
			return BHBLMIKHIKF;
		}
		set
		{
			BHBLMIKHIKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JGEGFEPOJHO> KEMHFDEBDOK => FELOFLBDIFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBHENDKPLFF Clone()
	{
		return new JBHENDKPLFF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BHBLMIKHIKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(DOBPJKAEKBP);
		}
		FELOFLBDIFD.WriteTo(ref PIDKCNDGKEF, KEGPCEPFPIG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBHENDKPLFF);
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
				if (BHBLMIKHIKF == null)
				{
					DOBPJKAEKBP = new ENAIMFJPCBI();
				}
				NJLELAOLJLP.ReadMessage(DOBPJKAEKBP);
				break;
			case 18u:
				FELOFLBDIFD.AddEntriesFrom(ref NJLELAOLJLP, KEGPCEPFPIG);
				break;
			}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JBHENDKPLFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BHBLMIKHIKF != null)
		{
			if (BHBLMIKHIKF == null)
			{
				DOBPJKAEKBP = new ENAIMFJPCBI();
			}
			DOBPJKAEKBP.MergeFrom(FAGMGGJEEDO.DOBPJKAEKBP);
		}
		FELOFLBDIFD.Add(FAGMGGJEEDO.FELOFLBDIFD);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBHENDKPLFF(JBHENDKPLFF FAGMGGJEEDO)
		: this()
	{
		BHBLMIKHIKF = ((FAGMGGJEEDO.BHBLMIKHIKF != null) ? FAGMGGJEEDO.BHBLMIKHIKF.Clone() : null);
		FELOFLBDIFD = FAGMGGJEEDO.FELOFLBDIFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BHBLMIKHIKF != null)
		{
			num ^= DOBPJKAEKBP.GetHashCode();
		}
		num ^= KEMHFDEBDOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12557u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BHBLMIKHIKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOBPJKAEKBP);
		}
		num += FELOFLBDIFD.CalculateSize(KEGPCEPFPIG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBHENDKPLFF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JBHENDKPLFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DOBPJKAEKBP, FAGMGGJEEDO.DOBPJKAEKBP))
		{
			return false;
		}
		if (!KEMHFDEBDOK.Equals(FAGMGGJEEDO.KEMHFDEBDOK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
