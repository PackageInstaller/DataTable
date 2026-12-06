using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DJJPBIEPNPB : IMessage<DJJPBIEPNPB>, IMessage, IEquatable<DJJPBIEPNPB>, IDeepCloneable<DJJPBIEPNPB>, IBufferMessage
{
	private static readonly MessageParser<DJJPBIEPNPB> MMNJJHHIGGP = new MessageParser<DJJPBIEPNPB>(() => new DJJPBIEPNPB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IANOLGFDEKC = 1;

	private static readonly MapField<uint, bool>.Codec MPMPGLDCGBG = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> JDBPIABIBLG = new MapField<uint, bool>();

	public const int KKNECDAMFAN = 2;

	private uint OEHDEBOFLIA;

	public const int DIKBGPCLGPD = 3;

	private static readonly MapField<uint, bool>.Codec LMPGNFOKEBF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> NLPLBOEFLNB = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DJJPBIEPNPB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> HLPCBDKGKKE => JDBPIABIBLG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CKMCPIOEDOB
	{
		get
		{
			return OEHDEBOFLIA;
		}
		set
		{
			OEHDEBOFLIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> HHHEDFJBIKC => NLPLBOEFLNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JDBPIABIBLG.WriteTo(ref PIDKCNDGKEF, MPMPGLDCGBG);
		if (CKMCPIOEDOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CKMCPIOEDOB);
		}
		NLPLBOEFLNB.WriteTo(ref PIDKCNDGKEF, LMPGNFOKEBF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JDBPIABIBLG.CalculateSize(MPMPGLDCGBG);
		if (CKMCPIOEDOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKMCPIOEDOB);
		}
		num += NLPLBOEFLNB.CalculateSize(LMPGNFOKEBF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
				JDBPIABIBLG.AddEntriesFrom(ref NJLELAOLJLP, MPMPGLDCGBG);
				break;
			case 16u:
				CKMCPIOEDOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NLPLBOEFLNB.AddEntriesFrom(ref NJLELAOLJLP, LMPGNFOKEBF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DJJPBIEPNPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HLPCBDKGKKE.Equals(FAGMGGJEEDO.HLPCBDKGKKE))
		{
			return false;
		}
		if (CKMCPIOEDOB != FAGMGGJEEDO.CKMCPIOEDOB)
		{
			return false;
		}
		if (!HHHEDFJBIKC.Equals(FAGMGGJEEDO.HHHEDFJBIKC))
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
		num ^= HLPCBDKGKKE.GetHashCode();
		if (CKMCPIOEDOB != 0)
		{
			num ^= CKMCPIOEDOB.GetHashCode();
		}
		num ^= HHHEDFJBIKC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DJJPBIEPNPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JDBPIABIBLG.Add(FAGMGGJEEDO.JDBPIABIBLG);
			if (FAGMGGJEEDO.CKMCPIOEDOB != 0)
			{
				CKMCPIOEDOB = FAGMGGJEEDO.CKMCPIOEDOB;
			}
			NLPLBOEFLNB.Add(FAGMGGJEEDO.NLPLBOEFLNB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJJPBIEPNPB Clone()
	{
		return new DJJPBIEPNPB(this);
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
		return Equals(FAGMGGJEEDO as DJJPBIEPNPB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJJPBIEPNPB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJJPBIEPNPB(DJJPBIEPNPB FAGMGGJEEDO)
		: this()
	{
		JDBPIABIBLG = FAGMGGJEEDO.JDBPIABIBLG.Clone();
		OEHDEBOFLIA = FAGMGGJEEDO.OEHDEBOFLIA;
		NLPLBOEFLNB = FAGMGGJEEDO.NLPLBOEFLNB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
