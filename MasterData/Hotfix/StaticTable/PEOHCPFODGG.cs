using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEOHCPFODGG : global::LINLNMOMNGG<PPFOGGEBJNC>, IMessage<PEOHCPFODGG>, IMessage, IEquatable<PEOHCPFODGG>, IDeepCloneable<PEOHCPFODGG>
{
	private static readonly MessageParser<PEOHCPFODGG> MMNJJHHIGGP = new MessageParser<PEOHCPFODGG>(() => new PEOHCPFODGG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPFOGGEBJNC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPFOGGEBJNC.IDHIIDONIOL);

	private readonly RepeatedField<PPFOGGEBJNC> LOMMLHFDEBO = new RepeatedField<PPFOGGEBJNC>();

	[DebuggerNonUserCode]
	public static MessageParser<PEOHCPFODGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPFOGGEBJNC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PEOHCPFODGG Clone()
	{
		return new PEOHCPFODGG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PEOHCPFODGG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEOHCPFODGG);
	}

	[DebuggerNonUserCode]
	public PEOHCPFODGG(PEOHCPFODGG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PEOHCPFODGG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEOHCPFODGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<PPFOGGEBJNC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
