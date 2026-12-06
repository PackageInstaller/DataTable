using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KMKNPDGPLOH : global::LINLNMOMNGG<CKDBDGAELKE>, IMessage<KMKNPDGPLOH>, IMessage, IEquatable<KMKNPDGPLOH>, IDeepCloneable<KMKNPDGPLOH>
{
	private static readonly MessageParser<KMKNPDGPLOH> MMNJJHHIGGP = new MessageParser<KMKNPDGPLOH>(() => new KMKNPDGPLOH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CKDBDGAELKE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CKDBDGAELKE.IDHIIDONIOL);

	private readonly RepeatedField<CKDBDGAELKE> LOMMLHFDEBO = new RepeatedField<CKDBDGAELKE>();

	[DebuggerNonUserCode]
	public static MessageParser<KMKNPDGPLOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExclusiveWeaponReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CKDBDGAELKE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMKNPDGPLOH);
	}

	[DebuggerNonUserCode]
	public KMKNPDGPLOH(KMKNPDGPLOH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KMKNPDGPLOH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KMKNPDGPLOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KMKNPDGPLOH Clone()
	{
		return new KMKNPDGPLOH(this);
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

	public override RepeatedField<CKDBDGAELKE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(KMKNPDGPLOH FAGMGGJEEDO)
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
