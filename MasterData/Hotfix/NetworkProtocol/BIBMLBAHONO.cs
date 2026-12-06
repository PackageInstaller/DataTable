using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BIBMLBAHONO : IMessage<BIBMLBAHONO>, IMessage, IEquatable<BIBMLBAHONO>, IDeepCloneable<BIBMLBAHONO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BIBMLBAHONO> MMNJJHHIGGP = new MessageParser<BIBMLBAHONO>(() => new BIBMLBAHONO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHNCPAAJGLM = 3;

	private static readonly MapField<uint, NCLIIKPBGEM>.Codec POBBCMJAPJO = new MapField<uint, NCLIIKPBGEM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NCLIIKPBGEM.IDHIIDONIOL), 26u);

	private readonly MapField<uint, NCLIIKPBGEM> ADGHJCANHNB = new MapField<uint, NCLIIKPBGEM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BIBMLBAHONO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(144);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NCLIIKPBGEM> DJNBHOBFNNP => ADGHJCANHNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ADGHJCANHNB.CalculateSize(POBBCMJAPJO);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ADGHJCANHNB.WriteTo(ref PIDKCNDGKEF, POBBCMJAPJO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIBMLBAHONO()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 24016u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 26)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				ADGHJCANHNB.AddEntriesFrom(ref NJLELAOLJLP, POBBCMJAPJO);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIBMLBAHONO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIBMLBAHONO(BIBMLBAHONO FAGMGGJEEDO)
		: this()
	{
		ADGHJCANHNB = FAGMGGJEEDO.ADGHJCANHNB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BIBMLBAHONO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DJNBHOBFNNP.Equals(FAGMGGJEEDO.DJNBHOBFNNP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DJNBHOBFNNP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BIBMLBAHONO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ADGHJCANHNB.Add(FAGMGGJEEDO.ADGHJCANHNB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIBMLBAHONO Clone()
	{
		return new BIBMLBAHONO(this);
	}
}
