using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DJAHIMECEKP : IMessage<DJAHIMECEKP>, IMessage, IEquatable<DJAHIMECEKP>, IDeepCloneable<DJAHIMECEKP>, IBufferMessage
{
	private static readonly MessageParser<DJAHIMECEKP> MMNJJHHIGGP = new MessageParser<DJAHIMECEKP>(() => new DJAHIMECEKP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HBMLKNJBEBB = 1;

	private static readonly MapField<uint, MDBPMDKGCIF>.Codec BGOHNNLEELG = new MapField<uint, MDBPMDKGCIF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MDBPMDKGCIF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, MDBPMDKGCIF> PIELDBPCGAH = new MapField<uint, MDBPMDKGCIF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DJAHIMECEKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MDBPMDKGCIF> IMOGHHAFELJ => PIELDBPCGAH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJAHIMECEKP(DJAHIMECEKP FAGMGGJEEDO)
		: this()
	{
		PIELDBPCGAH = FAGMGGJEEDO.PIELDBPCGAH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PIELDBPCGAH.WriteTo(ref PIDKCNDGKEF, BGOHNNLEELG);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				PIELDBPCGAH.AddEntriesFrom(ref NJLELAOLJLP, BGOHNNLEELG);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJAHIMECEKP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IMOGHHAFELJ.GetHashCode();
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
	public void MergeFrom(DJAHIMECEKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PIELDBPCGAH.Add(FAGMGGJEEDO.PIELDBPCGAH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJAHIMECEKP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PIELDBPCGAH.CalculateSize(BGOHNNLEELG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJAHIMECEKP Clone()
	{
		return new DJAHIMECEKP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DJAHIMECEKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IMOGHHAFELJ.Equals(FAGMGGJEEDO.IMOGHHAFELJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
