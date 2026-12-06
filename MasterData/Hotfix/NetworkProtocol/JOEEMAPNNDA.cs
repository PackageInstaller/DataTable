using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOEEMAPNNDA : IMessage<JOEEMAPNNDA>, IMessage, IEquatable<JOEEMAPNNDA>, IDeepCloneable<JOEEMAPNNDA>, IBufferMessage
{
	private static readonly MessageParser<JOEEMAPNNDA> MMNJJHHIGGP = new MessageParser<JOEEMAPNNDA>(() => new JOEEMAPNNDA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CHJNFBEDOKO = 1;

	private uint FIDPALKDNDO;

	public const int PFLHKMKEIPJ = 2;

	private static readonly FieldCodec<OJKEJHNPFEH> EICDNHIGGNL = FieldCodec.ForMessage(18u, OJKEJHNPFEH.IDHIIDONIOL);

	private readonly RepeatedField<OJKEJHNPFEH> NIHGCGJIOPB = new RepeatedField<OJKEJHNPFEH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JOEEMAPNNDA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(35);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJEJKELCHAB
	{
		get
		{
			return FIDPALKDNDO;
		}
		set
		{
			FIDPALKDNDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OJKEJHNPFEH> NMDEIGADJOP => NIHGCGJIOPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJEJKELCHAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJEJKELCHAB);
		}
		NIHGCGJIOPB.WriteTo(ref PIDKCNDGKEF, EICDNHIGGNL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MJEJKELCHAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJEJKELCHAB);
		}
		num += NIHGCGJIOPB.CalculateSize(EICDNHIGGNL);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (MJEJKELCHAB != 0)
		{
			num ^= MJEJKELCHAB.GetHashCode();
		}
		num ^= NIHGCGJIOPB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JOEEMAPNNDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJEJKELCHAB != FAGMGGJEEDO.MJEJKELCHAB)
		{
			return false;
		}
		if (!NIHGCGJIOPB.Equals(FAGMGGJEEDO.NIHGCGJIOPB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOEEMAPNNDA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOEEMAPNNDA Clone()
	{
		return new JOEEMAPNNDA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				MJEJKELCHAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NIHGCGJIOPB.AddEntriesFrom(ref NJLELAOLJLP, EICDNHIGGNL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JOEEMAPNNDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJEJKELCHAB != 0)
			{
				MJEJKELCHAB = FAGMGGJEEDO.MJEJKELCHAB;
			}
			NIHGCGJIOPB.Add(FAGMGGJEEDO.NIHGCGJIOPB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOEEMAPNNDA(JOEEMAPNNDA FAGMGGJEEDO)
		: this()
	{
		FIDPALKDNDO = FAGMGGJEEDO.FIDPALKDNDO;
		NIHGCGJIOPB = FAGMGGJEEDO.NIHGCGJIOPB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOEEMAPNNDA()
	{
	}
}
