using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFAALGNLEFF : global::LINLNMOMNGG<GNIGFKDKPDI>, IMessage<KFAALGNLEFF>, IMessage, IEquatable<KFAALGNLEFF>, IDeepCloneable<KFAALGNLEFF>
{
	private static readonly MessageParser<KFAALGNLEFF> MMNJJHHIGGP = new MessageParser<KFAALGNLEFF>(() => new KFAALGNLEFF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GNIGFKDKPDI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GNIGFKDKPDI.IDHIIDONIOL);

	private readonly RepeatedField<GNIGFKDKPDI> LOMMLHFDEBO = new RepeatedField<GNIGFKDKPDI>();

	[DebuggerNonUserCode]
	public static MessageParser<KFAALGNLEFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleMissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GNIGFKDKPDI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KFAALGNLEFF(KFAALGNLEFF FAGMGGJEEDO)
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
	public KFAALGNLEFF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KFAALGNLEFF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFAALGNLEFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KFAALGNLEFF Clone()
	{
		return new KFAALGNLEFF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFAALGNLEFF);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GNIGFKDKPDI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
