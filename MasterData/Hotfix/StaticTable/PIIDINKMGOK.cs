using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PIIDINKMGOK : global::LINLNMOMNGG<DFEGBMGKMLP>, IMessage<PIIDINKMGOK>, IMessage, IEquatable<PIIDINKMGOK>, IDeepCloneable<PIIDINKMGOK>
{
	private static readonly MessageParser<PIIDINKMGOK> MMNJJHHIGGP = new MessageParser<PIIDINKMGOK>(() => new PIIDINKMGOK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DFEGBMGKMLP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DFEGBMGKMLP.IDHIIDONIOL);

	private readonly RepeatedField<DFEGBMGKMLP> LOMMLHFDEBO = new RepeatedField<DFEGBMGKMLP>();

	[DebuggerNonUserCode]
	public static MessageParser<PIIDINKMGOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DFEGBMGKMLP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DFEGBMGKMLP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PIIDINKMGOK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIIDINKMGOK);
	}

	[DebuggerNonUserCode]
	public bool Equals(PIIDINKMGOK FAGMGGJEEDO)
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
	public void MergeFrom(PIIDINKMGOK FAGMGGJEEDO)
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
	public PIIDINKMGOK Clone()
	{
		return new PIIDINKMGOK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public PIIDINKMGOK(PIIDINKMGOK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
