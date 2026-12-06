using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class KFKDGCECOED : IMessage<KFKDGCECOED>, IMessage, IEquatable<KFKDGCECOED>, IDeepCloneable<KFKDGCECOED>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KFKDGCECOED> MMNJJHHIGGP = new MessageParser<KFKDGCECOED>(() => new KFKDGCECOED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KKNGHPDOJJP = 1;

	private static readonly FieldCodec<ONCKMMEMKED> KOBJCFBHOJJ = FieldCodec.ForMessage(10u, ONCKMMEMKED.IDHIIDONIOL);

	private readonly RepeatedField<ONCKMMEMKED> HFCHPDOGCFG = new RepeatedField<ONCKMMEMKED>();

	public const int NNCOGHCKDGP = 2;

	private bool BPBHFEONPJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KFKDGCECOED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneGunReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ONCKMMEMKED> IEDCOHHHLFK => HFCHPDOGCFG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CHBJNOKBBNG
	{
		get
		{
			return BPBHFEONPJI;
		}
		set
		{
			BPBHFEONPJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HFCHPDOGCFG.CalculateSize(KOBJCFBHOJJ);
		if (CHBJNOKBBNG)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFKDGCECOED()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFKDGCECOED Clone()
	{
		return new KFKDGCECOED(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21008u;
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
				HFCHPDOGCFG.AddEntriesFrom(ref NJLELAOLJLP, KOBJCFBHOJJ);
				break;
			case 16u:
				CHBJNOKBBNG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KFKDGCECOED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HFCHPDOGCFG.Add(FAGMGGJEEDO.HFCHPDOGCFG);
			if (FAGMGGJEEDO.CHBJNOKBBNG)
			{
				CHBJNOKBBNG = FAGMGGJEEDO.CHBJNOKBBNG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KFKDGCECOED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HFCHPDOGCFG.Equals(FAGMGGJEEDO.HFCHPDOGCFG))
		{
			return false;
		}
		if (CHBJNOKBBNG != FAGMGGJEEDO.CHBJNOKBBNG)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFKDGCECOED(KFKDGCECOED FAGMGGJEEDO)
		: this()
	{
		HFCHPDOGCFG = FAGMGGJEEDO.HFCHPDOGCFG.Clone();
		BPBHFEONPJI = FAGMGGJEEDO.BPBHFEONPJI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFKDGCECOED);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HFCHPDOGCFG.WriteTo(ref PIDKCNDGKEF, KOBJCFBHOJJ);
		if (CHBJNOKBBNG)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CHBJNOKBBNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HFCHPDOGCFG.GetHashCode();
		if (CHBJNOKBBNG)
		{
			num ^= CHBJNOKBBNG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
