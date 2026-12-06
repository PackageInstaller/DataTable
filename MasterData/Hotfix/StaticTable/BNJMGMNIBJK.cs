using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNJMGMNIBJK : global::LINLNMOMNGG<JPPMOGKMHEO>, IMessage<BNJMGMNIBJK>, IMessage, IEquatable<BNJMGMNIBJK>, IDeepCloneable<BNJMGMNIBJK>
{
	private static readonly MessageParser<BNJMGMNIBJK> MMNJJHHIGGP = new MessageParser<BNJMGMNIBJK>(() => new BNJMGMNIBJK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JPPMOGKMHEO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JPPMOGKMHEO.IDHIIDONIOL);

	private readonly RepeatedField<JPPMOGKMHEO> LOMMLHFDEBO = new RepeatedField<JPPMOGKMHEO>();

	[DebuggerNonUserCode]
	public static MessageParser<BNJMGMNIBJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanIngameBuffReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JPPMOGKMHEO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JPPMOGKMHEO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNJMGMNIBJK);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNJMGMNIBJK FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BNJMGMNIBJK(BNJMGMNIBJK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BNJMGMNIBJK()
	{
	}

	[DebuggerNonUserCode]
	public BNJMGMNIBJK Clone()
	{
		return new BNJMGMNIBJK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public void MergeFrom(BNJMGMNIBJK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
