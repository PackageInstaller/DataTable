using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNOOKIBPCIF : global::LINLNMOMNGG<GBEINAFAJOJ>, IMessage<CNOOKIBPCIF>, IMessage, IEquatable<CNOOKIBPCIF>, IDeepCloneable<CNOOKIBPCIF>
{
	private static readonly MessageParser<CNOOKIBPCIF> MMNJJHHIGGP = new MessageParser<CNOOKIBPCIF>(() => new CNOOKIBPCIF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GBEINAFAJOJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GBEINAFAJOJ.IDHIIDONIOL);

	private readonly RepeatedField<GBEINAFAJOJ> LOMMLHFDEBO = new RepeatedField<GBEINAFAJOJ>();

	[DebuggerNonUserCode]
	public static MessageParser<CNOOKIBPCIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleBulletReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GBEINAFAJOJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<GBEINAFAJOJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public CNOOKIBPCIF(CNOOKIBPCIF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CNOOKIBPCIF FAGMGGJEEDO)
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
	public CNOOKIBPCIF Clone()
	{
		return new CNOOKIBPCIF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNOOKIBPCIF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNOOKIBPCIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CNOOKIBPCIF()
	{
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
