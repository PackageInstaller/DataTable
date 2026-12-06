using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMBJHAPFLLD : global::LINLNMOMNGG<GPLIILIHENO>, IMessage<AMBJHAPFLLD>, IMessage, IEquatable<AMBJHAPFLLD>, IDeepCloneable<AMBJHAPFLLD>
{
	private static readonly MessageParser<AMBJHAPFLLD> MMNJJHHIGGP = new MessageParser<AMBJHAPFLLD>(() => new AMBJHAPFLLD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GPLIILIHENO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GPLIILIHENO.IDHIIDONIOL);

	private readonly RepeatedField<GPLIILIHENO> LOMMLHFDEBO = new RepeatedField<GPLIILIHENO>();

	[DebuggerNonUserCode]
	public static MessageParser<AMBJHAPFLLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookIllustrationsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GPLIILIHENO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AMBJHAPFLLD Clone()
	{
		return new AMBJHAPFLLD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMBJHAPFLLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<GPLIILIHENO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AMBJHAPFLLD(AMBJHAPFLLD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AMBJHAPFLLD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMBJHAPFLLD);
	}

	[DebuggerNonUserCode]
	public bool Equals(AMBJHAPFLLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}
}
