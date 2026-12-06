using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GOBOMDIAJGA : IMessage<GOBOMDIAJGA>, IMessage, IEquatable<GOBOMDIAJGA>, IDeepCloneable<GOBOMDIAJGA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GOBOMDIAJGA> MMNJJHHIGGP = new MessageParser<GOBOMDIAJGA>(() => new GOBOMDIAJGA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKGBIMMJFME = 1;

	private static readonly MapField<uint, GFGHHIANIGG>.Codec PALKNHFHAJD = new MapField<uint, GFGHHIANIGG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GFGHHIANIGG.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GFGHHIANIGG> EJLBNPGPJAF = new MapField<uint, GFGHHIANIGG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GOBOMDIAJGA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(92);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GFGHHIANIGG> BKBOJJGDJMC => EJLBNPGPJAF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GOBOMDIAJGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EJLBNPGPJAF.Add(FAGMGGJEEDO.EJLBNPGPJAF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOBOMDIAJGA()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 12181u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOBOMDIAJGA(GOBOMDIAJGA FAGMGGJEEDO)
		: this()
	{
		EJLBNPGPJAF = FAGMGGJEEDO.EJLBNPGPJAF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BKBOJJGDJMC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += EJLBNPGPJAF.CalculateSize(PALKNHFHAJD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EJLBNPGPJAF.WriteTo(ref PIDKCNDGKEF, PALKNHFHAJD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GOBOMDIAJGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BKBOJJGDJMC.Equals(FAGMGGJEEDO.BKBOJJGDJMC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOBOMDIAJGA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				EJLBNPGPJAF.AddEntriesFrom(ref NJLELAOLJLP, PALKNHFHAJD);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOBOMDIAJGA Clone()
	{
		return new GOBOMDIAJGA(this);
	}
}
