using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CFMEMLIJDBO : IMessage<CFMEMLIJDBO>, IMessage, IEquatable<CFMEMLIJDBO>, IDeepCloneable<CFMEMLIJDBO>, IBufferMessage
{
	private static readonly MessageParser<CFMEMLIJDBO> MMNJJHHIGGP = new MessageParser<CFMEMLIJDBO>(() => new CFMEMLIJDBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IAGHNFKNDMK = 1;

	private static readonly MapField<uint, NMKFJAGKOGN>.Codec MPAFFNKDPIJ = new MapField<uint, NMKFJAGKOGN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NMKFJAGKOGN.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NMKFJAGKOGN> NMKGIEDMGNG = new MapField<uint, NMKFJAGKOGN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CFMEMLIJDBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NMKFJAGKOGN> DAJFJKALPFM => NMKGIEDMGNG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFMEMLIJDBO()
	{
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
				NMKGIEDMGNG.AddEntriesFrom(ref NJLELAOLJLP, MPAFFNKDPIJ);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DAJFJKALPFM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFMEMLIJDBO(CFMEMLIJDBO FAGMGGJEEDO)
		: this()
	{
		NMKGIEDMGNG = FAGMGGJEEDO.NMKGIEDMGNG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CFMEMLIJDBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DAJFJKALPFM.Equals(FAGMGGJEEDO.DAJFJKALPFM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFMEMLIJDBO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CFMEMLIJDBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NMKGIEDMGNG.Add(FAGMGGJEEDO.NMKGIEDMGNG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NMKGIEDMGNG.CalculateSize(MPAFFNKDPIJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NMKGIEDMGNG.WriteTo(ref PIDKCNDGKEF, MPAFFNKDPIJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFMEMLIJDBO Clone()
	{
		return new CFMEMLIJDBO(this);
	}
}
