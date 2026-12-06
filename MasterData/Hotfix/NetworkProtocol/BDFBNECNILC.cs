using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BDFBNECNILC : IMessage<BDFBNECNILC>, IMessage, IEquatable<BDFBNECNILC>, IDeepCloneable<BDFBNECNILC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BDFBNECNILC> MMNJJHHIGGP = new MessageParser<BDFBNECNILC>(() => new BDFBNECNILC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LLLJPIKJAPN = 1;

	private static readonly FieldCodec<HFMAAHBEEMP> OEPKDLBPCKM = FieldCodec.ForMessage(10u, HFMAAHBEEMP.IDHIIDONIOL);

	private readonly RepeatedField<HFMAAHBEEMP> PGNJGJFNECM = new RepeatedField<HFMAAHBEEMP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BDFBNECNILC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(106);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HFMAAHBEEMP> NAFMLNDGLNP => PGNJGJFNECM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += PGNJGJFNECM.CalculateSize(OEPKDLBPCKM);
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
		return Equals(FAGMGGJEEDO as BDFBNECNILC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFBNECNILC Clone()
	{
		return new BDFBNECNILC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PGNJGJFNECM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFBNECNILC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BDFBNECNILC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PGNJGJFNECM.Equals(FAGMGGJEEDO.PGNJGJFNECM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BDFBNECNILC(BDFBNECNILC FAGMGGJEEDO)
		: this()
	{
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BDFBNECNILC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 26055u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, OEPKDLBPCKM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, OEPKDLBPCKM);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
