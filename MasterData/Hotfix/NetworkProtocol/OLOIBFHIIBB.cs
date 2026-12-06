using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OLOIBFHIIBB : IMessage<OLOIBFHIIBB>, IMessage, IEquatable<OLOIBFHIIBB>, IDeepCloneable<OLOIBFHIIBB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OLOIBFHIIBB> MMNJJHHIGGP = new MessageParser<OLOIBFHIIBB>(() => new OLOIBFHIIBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJIGNKNGJOP = 1;

	private uint CMMCFNOOJNE;

	public const int JGAHKHCNEDE = 2;

	private static readonly MapField<uint, JGEGFEPOJHO>.Codec KEGPCEPFPIG = new MapField<uint, JGEGFEPOJHO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGEGFEPOJHO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, JGEGFEPOJHO> FELOFLBDIFD = new MapField<uint, JGEGFEPOJHO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OLOIBFHIIBB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(68);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint OOICCOGNDMN
	{
		get
		{
			return CMMCFNOOJNE;
		}
		set
		{
			CMMCFNOOJNE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JGEGFEPOJHO> KEMHFDEBDOK => FELOFLBDIFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLOIBFHIIBB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OOICCOGNDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOICCOGNDMN);
		}
		FELOFLBDIFD.WriteTo(ref PIDKCNDGKEF, KEGPCEPFPIG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OLOIBFHIIBB Clone()
	{
		return new OLOIBFHIIBB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOICCOGNDMN != 0)
		{
			num ^= OOICCOGNDMN.GetHashCode();
		}
		num ^= KEMHFDEBDOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OLOIBFHIIBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOICCOGNDMN != FAGMGGJEEDO.OOICCOGNDMN)
		{
			return false;
		}
		if (!KEMHFDEBDOK.Equals(FAGMGGJEEDO.KEMHFDEBDOK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12563u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OOICCOGNDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOICCOGNDMN);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLOIBFHIIBB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLOIBFHIIBB(OLOIBFHIIBB FAGMGGJEEDO)
		: this()
	{
		CMMCFNOOJNE = FAGMGGJEEDO.CMMCFNOOJNE;
		FELOFLBDIFD = FAGMGGJEEDO.FELOFLBDIFD.Clone();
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
				OOICCOGNDMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				FELOFLBDIFD.AddEntriesFrom(ref NJLELAOLJLP, KEGPCEPFPIG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OLOIBFHIIBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOICCOGNDMN != 0)
			{
				OOICCOGNDMN = FAGMGGJEEDO.OOICCOGNDMN;
			}
			FELOFLBDIFD.Add(FAGMGGJEEDO.FELOFLBDIFD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
