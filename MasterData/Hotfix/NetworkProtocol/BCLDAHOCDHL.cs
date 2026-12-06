using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BCLDAHOCDHL : IMessage<BCLDAHOCDHL>, IMessage, IEquatable<BCLDAHOCDHL>, IDeepCloneable<BCLDAHOCDHL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BCLDAHOCDHL> MMNJJHHIGGP = new MessageParser<BCLDAHOCDHL>(() => new BCLDAHOCDHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DNGFLOKMLED = 1;

	private static readonly FieldCodec<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> CAFADIKIAIE = FieldCodec.ForMessage(10u, HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO.IDHIIDONIOL);

	private readonly RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> ENLFDGAGGGD = new RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BCLDAHOCDHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(137);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> GOCDFGIIOJO => ENLFDGAGGGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCLDAHOCDHL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BCLDAHOCDHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ENLFDGAGGGD.Add(FAGMGGJEEDO.ENLFDGAGGGD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BCLDAHOCDHL(BCLDAHOCDHL FAGMGGJEEDO)
		: this()
	{
		ENLFDGAGGGD = FAGMGGJEEDO.ENLFDGAGGGD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BCLDAHOCDHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ENLFDGAGGGD.Equals(FAGMGGJEEDO.ENLFDGAGGGD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCLDAHOCDHL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ENLFDGAGGGD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ENLFDGAGGGD.CalculateSize(CAFADIKIAIE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCLDAHOCDHL Clone()
	{
		return new BCLDAHOCDHL(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 24012u;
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
				ENLFDGAGGGD.AddEntriesFrom(ref NJLELAOLJLP, CAFADIKIAIE);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ENLFDGAGGGD.WriteTo(ref PIDKCNDGKEF, CAFADIKIAIE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
