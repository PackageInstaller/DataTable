using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDIFANEBOIN : global::LINLNMOMNGG<LCKLPHAEICP>, IMessage<DDIFANEBOIN>, IMessage, IEquatable<DDIFANEBOIN>, IDeepCloneable<DDIFANEBOIN>
{
	private static readonly MessageParser<DDIFANEBOIN> MMNJJHHIGGP = new MessageParser<DDIFANEBOIN>(() => new DDIFANEBOIN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LCKLPHAEICP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LCKLPHAEICP.IDHIIDONIOL);

	private readonly RepeatedField<LCKLPHAEICP> LOMMLHFDEBO = new RepeatedField<LCKLPHAEICP>();

	[DebuggerNonUserCode]
	public static MessageParser<DDIFANEBOIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunSpineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LCKLPHAEICP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DDIFANEBOIN Clone()
	{
		return new DDIFANEBOIN(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public DDIFANEBOIN(DDIFANEBOIN FAGMGGJEEDO)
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
	public void MergeFrom(DDIFANEBOIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDIFANEBOIN);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDIFANEBOIN FAGMGGJEEDO)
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

	public override RepeatedField<LCKLPHAEICP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DDIFANEBOIN()
	{
	}
}
