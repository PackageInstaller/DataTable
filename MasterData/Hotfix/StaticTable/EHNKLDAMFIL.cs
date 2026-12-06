using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EHNKLDAMFIL : global::LINLNMOMNGG<HMPDOOPFHJN>, IMessage<EHNKLDAMFIL>, IMessage, IEquatable<EHNKLDAMFIL>, IDeepCloneable<EHNKLDAMFIL>
{
	private static readonly MessageParser<EHNKLDAMFIL> MMNJJHHIGGP = new MessageParser<EHNKLDAMFIL>(() => new EHNKLDAMFIL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMPDOOPFHJN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMPDOOPFHJN.IDHIIDONIOL);

	private readonly RepeatedField<HMPDOOPFHJN> LOMMLHFDEBO = new RepeatedField<HMPDOOPFHJN>();

	[DebuggerNonUserCode]
	public static MessageParser<EHNKLDAMFIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEffectConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMPDOOPFHJN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHNKLDAMFIL);
	}

	[DebuggerNonUserCode]
	public EHNKLDAMFIL()
	{
	}

	[DebuggerNonUserCode]
	public EHNKLDAMFIL Clone()
	{
		return new EHNKLDAMFIL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(EHNKLDAMFIL FAGMGGJEEDO)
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
	public EHNKLDAMFIL(EHNKLDAMFIL FAGMGGJEEDO)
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
	public void MergeFrom(EHNKLDAMFIL FAGMGGJEEDO)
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

	public override RepeatedField<HMPDOOPFHJN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
