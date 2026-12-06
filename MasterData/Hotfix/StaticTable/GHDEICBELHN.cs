using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHDEICBELHN : global::LINLNMOMNGG<OOJCCPCNFMO>, IMessage<GHDEICBELHN>, IMessage, IEquatable<GHDEICBELHN>, IDeepCloneable<GHDEICBELHN>
{
	private static readonly MessageParser<GHDEICBELHN> MMNJJHHIGGP = new MessageParser<GHDEICBELHN>(() => new GHDEICBELHN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OOJCCPCNFMO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OOJCCPCNFMO.IDHIIDONIOL);

	private readonly RepeatedField<OOJCCPCNFMO> LOMMLHFDEBO = new RepeatedField<OOJCCPCNFMO>();

	[DebuggerNonUserCode]
	public static MessageParser<GHDEICBELHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninAnniversaryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OOJCCPCNFMO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GHDEICBELHN Clone()
	{
		return new GHDEICBELHN(this);
	}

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
	public bool Equals(GHDEICBELHN FAGMGGJEEDO)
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
	public GHDEICBELHN(GHDEICBELHN FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GHDEICBELHN()
	{
	}

	public override RepeatedField<OOJCCPCNFMO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHDEICBELHN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHDEICBELHN FAGMGGJEEDO)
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
}
