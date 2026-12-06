using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJILNMPNEKH : global::LINLNMOMNGG<IJKIFIHACCL>, IMessage<AJILNMPNEKH>, IMessage, IEquatable<AJILNMPNEKH>, IDeepCloneable<AJILNMPNEKH>
{
	private static readonly MessageParser<AJILNMPNEKH> MMNJJHHIGGP = new MessageParser<AJILNMPNEKH>(() => new AJILNMPNEKH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IJKIFIHACCL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IJKIFIHACCL.IDHIIDONIOL);

	private readonly RepeatedField<IJKIFIHACCL> LOMMLHFDEBO = new RepeatedField<IJKIFIHACCL>();

	[DebuggerNonUserCode]
	public static MessageParser<AJILNMPNEKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IJKIFIHACCL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IJKIFIHACCL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AJILNMPNEKH(AJILNMPNEKH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJILNMPNEKH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJILNMPNEKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AJILNMPNEKH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AJILNMPNEKH FAGMGGJEEDO)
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
	public AJILNMPNEKH Clone()
	{
		return new AJILNMPNEKH(this);
	}
}
