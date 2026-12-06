using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJCKIENKGAH : global::LINLNMOMNGG<FGMHIOAJBNO>, IMessage<CJCKIENKGAH>, IMessage, IEquatable<CJCKIENKGAH>, IDeepCloneable<CJCKIENKGAH>
{
	private static readonly MessageParser<CJCKIENKGAH> MMNJJHHIGGP = new MessageParser<CJCKIENKGAH>(() => new CJCKIENKGAH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FGMHIOAJBNO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FGMHIOAJBNO.IDHIIDONIOL);

	private readonly RepeatedField<FGMHIOAJBNO> LOMMLHFDEBO = new RepeatedField<FGMHIOAJBNO>();

	[DebuggerNonUserCode]
	public static MessageParser<CJCKIENKGAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttachmentAttrbuteLibraryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FGMHIOAJBNO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CJCKIENKGAH Clone()
	{
		return new CJCKIENKGAH(this);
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
	public void MergeFrom(CJCKIENKGAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJCKIENKGAH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CJCKIENKGAH FAGMGGJEEDO)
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
	public CJCKIENKGAH(CJCKIENKGAH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<FGMHIOAJBNO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CJCKIENKGAH()
	{
	}
}
