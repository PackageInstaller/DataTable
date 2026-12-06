using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHHBKKFCLNP : global::LINLNMOMNGG<FACMDGPPBHF>, IMessage<CHHBKKFCLNP>, IMessage, IEquatable<CHHBKKFCLNP>, IDeepCloneable<CHHBKKFCLNP>
{
	private static readonly MessageParser<CHHBKKFCLNP> MMNJJHHIGGP = new MessageParser<CHHBKKFCLNP>(() => new CHHBKKFCLNP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FACMDGPPBHF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FACMDGPPBHF.IDHIIDONIOL);

	private readonly RepeatedField<FACMDGPPBHF> LOMMLHFDEBO = new RepeatedField<FACMDGPPBHF>();

	[DebuggerNonUserCode]
	public static MessageParser<CHHBKKFCLNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FACMDGPPBHF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHHBKKFCLNP);
	}

	[DebuggerNonUserCode]
	public CHHBKKFCLNP(CHHBKKFCLNP FAGMGGJEEDO)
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
	public void MergeFrom(CHHBKKFCLNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CHHBKKFCLNP FAGMGGJEEDO)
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
	public CHHBKKFCLNP()
	{
	}

	public override RepeatedField<FACMDGPPBHF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public CHHBKKFCLNP Clone()
	{
		return new CHHBKKFCLNP(this);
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
}
