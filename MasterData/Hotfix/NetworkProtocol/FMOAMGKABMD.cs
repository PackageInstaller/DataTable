using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FMOAMGKABMD : IMessage<FMOAMGKABMD>, IMessage, IEquatable<FMOAMGKABMD>, IDeepCloneable<FMOAMGKABMD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FMOAMGKABMD> MMNJJHHIGGP = new MessageParser<FMOAMGKABMD>(() => new FMOAMGKABMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOPHDPGKELC = 1;

	private PJAPPINDLIE NEOAFFKAGNG;

	public const int FFCEDKJEOGD = 2;

	private static readonly MapField<uint, uint>.Codec GGCHMLJFDGA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> LJNFPEKJJKP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FMOAMGKABMD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJAPPINDLIE GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DDFIFHBONLF => LJNFPEKJJKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		num += LJNFPEKJJKP.CalculateSize(GGCHMLJFDGA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FMOAMGKABMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new PJAPPINDLIE();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		LJNFPEKJJKP.Add(FAGMGGJEEDO.LJNFPEKJJKP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new PJAPPINDLIE();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			case 18u:
				LJNFPEKJJKP.AddEntriesFrom(ref NJLELAOLJLP, GGCHMLJFDGA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11627u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMOAMGKABMD(FMOAMGKABMD FAGMGGJEEDO)
		: this()
	{
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		LJNFPEKJJKP = FAGMGGJEEDO.LJNFPEKJJKP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMOAMGKABMD Clone()
	{
		return new FMOAMGKABMD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMOAMGKABMD()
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
	public bool Equals(FMOAMGKABMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (!DDFIFHBONLF.Equals(FAGMGGJEEDO.DDFIFHBONLF))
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
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		num ^= DDFIFHBONLF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		LJNFPEKJJKP.WriteTo(ref PIDKCNDGKEF, GGCHMLJFDGA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMOAMGKABMD);
	}
}
