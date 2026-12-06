using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPKHEKKBANF : global::LINLNMOMNGG<KPGODAOFNGN>, IMessage<IPKHEKKBANF>, IMessage, IEquatable<IPKHEKKBANF>, IDeepCloneable<IPKHEKKBANF>
{
	private static readonly MessageParser<IPKHEKKBANF> MMNJJHHIGGP = new MessageParser<IPKHEKKBANF>(() => new IPKHEKKBANF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KPGODAOFNGN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KPGODAOFNGN.IDHIIDONIOL);

	private readonly RepeatedField<KPGODAOFNGN> LOMMLHFDEBO = new RepeatedField<KPGODAOFNGN>();

	[DebuggerNonUserCode]
	public static MessageParser<IPKHEKKBANF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneCarPropertyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KPGODAOFNGN> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IPKHEKKBANF()
	{
	}

	public override RepeatedField<KPGODAOFNGN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public IPKHEKKBANF Clone()
	{
		return new IPKHEKKBANF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPKHEKKBANF FAGMGGJEEDO)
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
	public bool Equals(IPKHEKKBANF FAGMGGJEEDO)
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
	public IPKHEKKBANF(IPKHEKKBANF FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPKHEKKBANF);
	}
}
