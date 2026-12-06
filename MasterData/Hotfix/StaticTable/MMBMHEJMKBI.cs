using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMBMHEJMKBI : global::LINLNMOMNGG<CBKAPIIHNKG>, IMessage<MMBMHEJMKBI>, IMessage, IEquatable<MMBMHEJMKBI>, IDeepCloneable<MMBMHEJMKBI>
{
	private static readonly MessageParser<MMBMHEJMKBI> MMNJJHHIGGP = new MessageParser<MMBMHEJMKBI>(() => new MMBMHEJMKBI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CBKAPIIHNKG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CBKAPIIHNKG.IDHIIDONIOL);

	private readonly RepeatedField<CBKAPIIHNKG> LOMMLHFDEBO = new RepeatedField<CBKAPIIHNKG>();

	[DebuggerNonUserCode]
	public static MessageParser<MMBMHEJMKBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarPhaseReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CBKAPIIHNKG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(MMBMHEJMKBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MMBMHEJMKBI Clone()
	{
		return new MMBMHEJMKBI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(MMBMHEJMKBI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MMBMHEJMKBI()
	{
	}

	[DebuggerNonUserCode]
	public MMBMHEJMKBI(MMBMHEJMKBI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMBMHEJMKBI);
	}

	public override RepeatedField<CBKAPIIHNKG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
