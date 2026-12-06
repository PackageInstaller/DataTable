using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGFBBMDAMKA : global::LINLNMOMNGG<JPPMBNOKHNM>, IMessage<AGFBBMDAMKA>, IMessage, IEquatable<AGFBBMDAMKA>, IDeepCloneable<AGFBBMDAMKA>
{
	private static readonly MessageParser<AGFBBMDAMKA> MMNJJHHIGGP = new MessageParser<AGFBBMDAMKA>(() => new AGFBBMDAMKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JPPMBNOKHNM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JPPMBNOKHNM.IDHIIDONIOL);

	private readonly RepeatedField<JPPMBNOKHNM> LOMMLHFDEBO = new RepeatedField<JPPMBNOKHNM>();

	[DebuggerNonUserCode]
	public static MessageParser<AGFBBMDAMKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSpecialCameraReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JPPMBNOKHNM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AGFBBMDAMKA Clone()
	{
		return new AGFBBMDAMKA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(AGFBBMDAMKA FAGMGGJEEDO)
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
	public AGFBBMDAMKA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AGFBBMDAMKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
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

	public override RepeatedField<JPPMBNOKHNM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AGFBBMDAMKA(AGFBBMDAMKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
		return Equals(FAGMGGJEEDO as AGFBBMDAMKA);
	}
}
