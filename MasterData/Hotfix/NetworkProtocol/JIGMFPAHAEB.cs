using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JIGMFPAHAEB : IMessage<JIGMFPAHAEB>, IMessage, IEquatable<JIGMFPAHAEB>, IDeepCloneable<JIGMFPAHAEB>, IBufferMessage
{
	private static readonly MessageParser<JIGMFPAHAEB> MMNJJHHIGGP = new MessageParser<JIGMFPAHAEB>(() => new JIGMFPAHAEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHCNJCOFOMK = 1;

	private DJJPBIEPNPB OKMPFGBEAKK;

	public const int OPLJBKFPFFF = 2;

	private static readonly FieldCodec<HNMEMHLHHKK> HFDJJPDNFHF = FieldCodec.ForMessage(18u, HNMEMHLHHKK.IDHIIDONIOL);

	private readonly RepeatedField<HNMEMHLHHKK> NAOGBGPEKAN = new RepeatedField<HNMEMHLHHKK>();

	public const int DFPOEADCHPP = 3;

	private OJPKCLFPFNM JCIOMBLBLLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JIGMFPAHAEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJJPBIEPNPB EEJKJEEAIFF
	{
		get
		{
			return OKMPFGBEAKK;
		}
		set
		{
			OKMPFGBEAKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HNMEMHLHHKK> PCKGGIMNNOC => NAOGBGPEKAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJPKCLFPFNM HLIENOBLCGH
	{
		get
		{
			return JCIOMBLBLLL;
		}
		set
		{
			JCIOMBLBLLL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIGMFPAHAEB Clone()
	{
		return new JIGMFPAHAEB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OKMPFGBEAKK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEJKJEEAIFF);
		}
		num += NAOGBGPEKAN.CalculateSize(HFDJJPDNFHF);
		if (JCIOMBLBLLL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLIENOBLCGH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIGMFPAHAEB(JIGMFPAHAEB FAGMGGJEEDO)
		: this()
	{
		OKMPFGBEAKK = ((FAGMGGJEEDO.OKMPFGBEAKK != null) ? FAGMGGJEEDO.OKMPFGBEAKK.Clone() : null);
		NAOGBGPEKAN = FAGMGGJEEDO.NAOGBGPEKAN.Clone();
		JCIOMBLBLLL = ((FAGMGGJEEDO.JCIOMBLBLLL != null) ? FAGMGGJEEDO.JCIOMBLBLLL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (OKMPFGBEAKK == null)
				{
					EEJKJEEAIFF = new DJJPBIEPNPB();
				}
				NJLELAOLJLP.ReadMessage(EEJKJEEAIFF);
				break;
			case 18u:
				NAOGBGPEKAN.AddEntriesFrom(ref NJLELAOLJLP, HFDJJPDNFHF);
				break;
			case 26u:
				if (JCIOMBLBLLL == null)
				{
					HLIENOBLCGH = new OJPKCLFPFNM();
				}
				NJLELAOLJLP.ReadMessage(HLIENOBLCGH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OKMPFGBEAKK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EEJKJEEAIFF);
		}
		NAOGBGPEKAN.WriteTo(ref PIDKCNDGKEF, HFDJJPDNFHF);
		if (JCIOMBLBLLL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HLIENOBLCGH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JIGMFPAHAEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EEJKJEEAIFF, FAGMGGJEEDO.EEJKJEEAIFF))
		{
			return false;
		}
		if (!NAOGBGPEKAN.Equals(FAGMGGJEEDO.NAOGBGPEKAN))
		{
			return false;
		}
		if (!object.Equals(HLIENOBLCGH, FAGMGGJEEDO.HLIENOBLCGH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIGMFPAHAEB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OKMPFGBEAKK != null)
		{
			num ^= EEJKJEEAIFF.GetHashCode();
		}
		num ^= NAOGBGPEKAN.GetHashCode();
		if (JCIOMBLBLLL != null)
		{
			num ^= HLIENOBLCGH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JIGMFPAHAEB()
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
	public void MergeFrom(JIGMFPAHAEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OKMPFGBEAKK != null)
		{
			if (OKMPFGBEAKK == null)
			{
				EEJKJEEAIFF = new DJJPBIEPNPB();
			}
			EEJKJEEAIFF.MergeFrom(FAGMGGJEEDO.EEJKJEEAIFF);
		}
		NAOGBGPEKAN.Add(FAGMGGJEEDO.NAOGBGPEKAN);
		if (FAGMGGJEEDO.JCIOMBLBLLL != null)
		{
			if (JCIOMBLBLLL == null)
			{
				HLIENOBLCGH = new OJPKCLFPFNM();
			}
			HLIENOBLCGH.MergeFrom(FAGMGGJEEDO.HLIENOBLCGH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
