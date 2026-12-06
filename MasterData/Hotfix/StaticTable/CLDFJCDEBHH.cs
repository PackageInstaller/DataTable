using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLDFJCDEBHH : global::LINLNMOMNGG<NBJLFPDCGEO>, IMessage<CLDFJCDEBHH>, IMessage, IEquatable<CLDFJCDEBHH>, IDeepCloneable<CLDFJCDEBHH>
{
	private static readonly MessageParser<CLDFJCDEBHH> MMNJJHHIGGP = new MessageParser<CLDFJCDEBHH>(() => new CLDFJCDEBHH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NBJLFPDCGEO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NBJLFPDCGEO.IDHIIDONIOL);

	private readonly RepeatedField<NBJLFPDCGEO> LOMMLHFDEBO = new RepeatedField<NBJLFPDCGEO>();

	[DebuggerNonUserCode]
	public static MessageParser<CLDFJCDEBHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoadingPicReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NBJLFPDCGEO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CLDFJCDEBHH Clone()
	{
		return new CLDFJCDEBHH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CLDFJCDEBHH(CLDFJCDEBHH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLDFJCDEBHH FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CLDFJCDEBHH()
	{
	}

	public override RepeatedField<NBJLFPDCGEO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLDFJCDEBHH);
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
	public bool Equals(CLDFJCDEBHH FAGMGGJEEDO)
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
