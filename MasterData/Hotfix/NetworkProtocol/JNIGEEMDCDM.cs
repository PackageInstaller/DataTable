using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class JNIGEEMDCDM : IMessage<JNIGEEMDCDM>, IMessage, IEquatable<JNIGEEMDCDM>, IDeepCloneable<JNIGEEMDCDM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JNIGEEMDCDM> MMNJJHHIGGP = new MessageParser<JNIGEEMDCDM>(() => new JNIGEEMDCDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GOMKDOADGLI = 1;

	private static readonly FieldCodec<LPOBJHFFNGC> PEKHDDPBONK = FieldCodec.ForMessage(10u, LPOBJHFFNGC.IDHIIDONIOL);

	private readonly RepeatedField<LPOBJHFFNGC> KMBHFNOKILM = new RepeatedField<LPOBJHFFNGC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JNIGEEMDCDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneGunReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LPOBJHFFNGC> BOGGAAAKMCA => KMBHFNOKILM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNIGEEMDCDM Clone()
	{
		return new JNIGEEMDCDM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KMBHFNOKILM.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JNIGEEMDCDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KMBHFNOKILM.Add(FAGMGGJEEDO.KMBHFNOKILM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNIGEEMDCDM(JNIGEEMDCDM FAGMGGJEEDO)
		: this()
	{
		KMBHFNOKILM = FAGMGGJEEDO.KMBHFNOKILM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNIGEEMDCDM()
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
		num += KMBHFNOKILM.CalculateSize(PEKHDDPBONK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				KMBHFNOKILM.AddEntriesFrom(ref NJLELAOLJLP, PEKHDDPBONK);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JNIGEEMDCDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KMBHFNOKILM.Equals(FAGMGGJEEDO.KMBHFNOKILM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNIGEEMDCDM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KMBHFNOKILM.WriteTo(ref PIDKCNDGKEF, PEKHDDPBONK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21004u;
	}
}
