using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class FJPJFBGBNKL : IMessage<FJPJFBGBNKL>, IMessage, IEquatable<FJPJFBGBNKL>, IDeepCloneable<FJPJFBGBNKL>, IBufferMessage
{
	private static readonly MessageParser<FJPJFBGBNKL> MMNJJHHIGGP = new MessageParser<FJPJFBGBNKL>(() => new FJPJFBGBNKL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFKLECCBDGP = 1;

	private JPEDFOIMGAC PENFAAJFOMJ;

	public const int IPHCLHJHPJD = 2;

	private static readonly MapField<uint, IOIPMMCFMGI>.Codec HAMEHMPGCOE = new MapField<uint, IOIPMMCFMGI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IOIPMMCFMGI.IDHIIDONIOL), 18u);

	private readonly MapField<uint, IOIPMMCFMGI> PKMPPKGOMLI = new MapField<uint, IOIPMMCFMGI>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FJPJFBGBNKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UavReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPEDFOIMGAC CACGPGKNONM
	{
		get
		{
			return PENFAAJFOMJ;
		}
		set
		{
			PENFAAJFOMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IOIPMMCFMGI> DMJGGPAEOOF => PKMPPKGOMLI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJPJFBGBNKL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PENFAAJFOMJ != null)
		{
			num ^= CACGPGKNONM.GetHashCode();
		}
		num ^= DMJGGPAEOOF.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FJPJFBGBNKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(CACGPGKNONM, FAGMGGJEEDO.CACGPGKNONM))
		{
			return false;
		}
		if (!DMJGGPAEOOF.Equals(FAGMGGJEEDO.DMJGGPAEOOF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (PENFAAJFOMJ == null)
				{
					CACGPGKNONM = new JPEDFOIMGAC();
				}
				NJLELAOLJLP.ReadMessage(CACGPGKNONM);
				break;
			case 18u:
				PKMPPKGOMLI.AddEntriesFrom(ref NJLELAOLJLP, HAMEHMPGCOE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FJPJFBGBNKL(FJPJFBGBNKL FAGMGGJEEDO)
		: this()
	{
		PENFAAJFOMJ = ((FAGMGGJEEDO.PENFAAJFOMJ != null) ? FAGMGGJEEDO.PENFAAJFOMJ.Clone() : null);
		PKMPPKGOMLI = FAGMGGJEEDO.PKMPPKGOMLI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PENFAAJFOMJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(CACGPGKNONM);
		}
		PKMPPKGOMLI.WriteTo(ref PIDKCNDGKEF, HAMEHMPGCOE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJPJFBGBNKL Clone()
	{
		return new FJPJFBGBNKL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FJPJFBGBNKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PENFAAJFOMJ != null)
		{
			if (PENFAAJFOMJ == null)
			{
				CACGPGKNONM = new JPEDFOIMGAC();
			}
			CACGPGKNONM.MergeFrom(FAGMGGJEEDO.CACGPGKNONM);
		}
		PKMPPKGOMLI.Add(FAGMGGJEEDO.PKMPPKGOMLI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJPJFBGBNKL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PENFAAJFOMJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CACGPGKNONM);
		}
		num += PKMPPKGOMLI.CalculateSize(HAMEHMPGCOE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
