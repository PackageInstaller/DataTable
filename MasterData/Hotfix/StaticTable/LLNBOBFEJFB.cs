using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLNBOBFEJFB : global::LINLNMOMNGG<BBEFIEJMJAM>, IMessage<LLNBOBFEJFB>, IMessage, IEquatable<LLNBOBFEJFB>, IDeepCloneable<LLNBOBFEJFB>
{
	private static readonly MessageParser<LLNBOBFEJFB> MMNJJHHIGGP = new MessageParser<LLNBOBFEJFB>(() => new LLNBOBFEJFB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BBEFIEJMJAM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BBEFIEJMJAM.IDHIIDONIOL);

	private readonly RepeatedField<BBEFIEJMJAM> LOMMLHFDEBO = new RepeatedField<BBEFIEJMJAM>();

	[DebuggerNonUserCode]
	public static MessageParser<LLNBOBFEJFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRoadTutorialReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BBEFIEJMJAM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LLNBOBFEJFB Clone()
	{
		return new LLNBOBFEJFB(this);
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
	public LLNBOBFEJFB(LLNBOBFEJFB FAGMGGJEEDO)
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
	public void MergeFrom(LLNBOBFEJFB FAGMGGJEEDO)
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
	public bool Equals(LLNBOBFEJFB FAGMGGJEEDO)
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

	public override RepeatedField<BBEFIEJMJAM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLNBOBFEJFB);
	}

	[DebuggerNonUserCode]
	public LLNBOBFEJFB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
