using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJCHNNMILHE : global::LINLNMOMNGG<LNAJAEAPPEK>, IMessage<JJCHNNMILHE>, IMessage, IEquatable<JJCHNNMILHE>, IDeepCloneable<JJCHNNMILHE>
{
	private static readonly MessageParser<JJCHNNMILHE> MMNJJHHIGGP = new MessageParser<JJCHNNMILHE>(() => new JJCHNNMILHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNAJAEAPPEK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNAJAEAPPEK.IDHIIDONIOL);

	private readonly RepeatedField<LNAJAEAPPEK> LOMMLHFDEBO = new RepeatedField<LNAJAEAPPEK>();

	[DebuggerNonUserCode]
	public static MessageParser<JJCHNNMILHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpPointsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNAJAEAPPEK> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LNAJAEAPPEK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JJCHNNMILHE(JJCHNNMILHE FAGMGGJEEDO)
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
	public JJCHNNMILHE Clone()
	{
		return new JJCHNNMILHE(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJCHNNMILHE);
	}

	[DebuggerNonUserCode]
	public JJCHNNMILHE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JJCHNNMILHE FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJCHNNMILHE FAGMGGJEEDO)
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
}
