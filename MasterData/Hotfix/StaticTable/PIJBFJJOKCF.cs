using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PIJBFJJOKCF : global::LINLNMOMNGG<HGAJIHAHOFM>, IMessage<PIJBFJJOKCF>, IMessage, IEquatable<PIJBFJJOKCF>, IDeepCloneable<PIJBFJJOKCF>
{
	private static readonly MessageParser<PIJBFJJOKCF> MMNJJHHIGGP = new MessageParser<PIJBFJJOKCF>(() => new PIJBFJJOKCF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGAJIHAHOFM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGAJIHAHOFM.IDHIIDONIOL);

	private readonly RepeatedField<HGAJIHAHOFM> LOMMLHFDEBO = new RepeatedField<HGAJIHAHOFM>();

	[DebuggerNonUserCode]
	public static MessageParser<PIJBFJJOKCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivityReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGAJIHAHOFM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PIJBFJJOKCF(PIJBFJJOKCF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PIJBFJJOKCF()
	{
	}

	[DebuggerNonUserCode]
	public PIJBFJJOKCF Clone()
	{
		return new PIJBFJJOKCF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIJBFJJOKCF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PIJBFJJOKCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HGAJIHAHOFM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(PIJBFJJOKCF FAGMGGJEEDO)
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
}
