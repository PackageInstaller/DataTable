using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKIMCEAPBIF : global::LINLNMOMNGG<PMADMDIHMJJ>, IMessage<AKIMCEAPBIF>, IMessage, IEquatable<AKIMCEAPBIF>, IDeepCloneable<AKIMCEAPBIF>
{
	private static readonly MessageParser<AKIMCEAPBIF> MMNJJHHIGGP = new MessageParser<AKIMCEAPBIF>(() => new AKIMCEAPBIF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PMADMDIHMJJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PMADMDIHMJJ.IDHIIDONIOL);

	private readonly RepeatedField<PMADMDIHMJJ> LOMMLHFDEBO = new RepeatedField<PMADMDIHMJJ>();

	[DebuggerNonUserCode]
	public static MessageParser<AKIMCEAPBIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PMADMDIHMJJ> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public void MergeFrom(AKIMCEAPBIF FAGMGGJEEDO)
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
	public AKIMCEAPBIF Clone()
	{
		return new AKIMCEAPBIF(this);
	}

	public override RepeatedField<PMADMDIHMJJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AKIMCEAPBIF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AKIMCEAPBIF FAGMGGJEEDO)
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
	public AKIMCEAPBIF(AKIMCEAPBIF FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKIMCEAPBIF);
	}
}
