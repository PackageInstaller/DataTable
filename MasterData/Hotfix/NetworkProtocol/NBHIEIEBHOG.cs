using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NBHIEIEBHOG : IMessage<NBHIEIEBHOG>, IMessage, IEquatable<NBHIEIEBHOG>, IDeepCloneable<NBHIEIEBHOG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NBHIEIEBHOG> MMNJJHHIGGP = new MessageParser<NBHIEIEBHOG>(() => new NBHIEIEBHOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PPJJGIEGIDP = 1;

	private static readonly MapField<uint, GCAMDDBFMEA>.Codec AENIEKLEFEP = new MapField<uint, GCAMDDBFMEA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GCAMDDBFMEA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GCAMDDBFMEA> FCPCKGBGGHG = new MapField<uint, GCAMDDBFMEA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NBHIEIEBHOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GCAMDDBFMEA> EDDPKIBLOND => FCPCKGBGGHG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NBHIEIEBHOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EDDPKIBLOND.Equals(FAGMGGJEEDO.EDDPKIBLOND))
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
		num ^= EDDPKIBLOND.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBHIEIEBHOG Clone()
	{
		return new NBHIEIEBHOG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FCPCKGBGGHG.CalculateSize(AENIEKLEFEP);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBHIEIEBHOG(NBHIEIEBHOG FAGMGGJEEDO)
		: this()
	{
		FCPCKGBGGHG = FAGMGGJEEDO.FCPCKGBGGHG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				FCPCKGBGGHG.AddEntriesFrom(ref NJLELAOLJLP, AENIEKLEFEP);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23017u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBHIEIEBHOG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FCPCKGBGGHG.WriteTo(ref PIDKCNDGKEF, AENIEKLEFEP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBHIEIEBHOG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NBHIEIEBHOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FCPCKGBGGHG.Add(FAGMGGJEEDO.FCPCKGBGGHG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
