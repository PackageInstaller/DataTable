using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGCPGDOIHMH : global::LINLNMOMNGG<LIPMGECAFGP>, IMessage<AGCPGDOIHMH>, IMessage, IEquatable<AGCPGDOIHMH>, IDeepCloneable<AGCPGDOIHMH>
{
	private static readonly MessageParser<AGCPGDOIHMH> MMNJJHHIGGP = new MessageParser<AGCPGDOIHMH>(() => new AGCPGDOIHMH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LIPMGECAFGP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LIPMGECAFGP.IDHIIDONIOL);

	private readonly RepeatedField<LIPMGECAFGP> LOMMLHFDEBO = new RepeatedField<LIPMGECAFGP>();

	[DebuggerNonUserCode]
	public static MessageParser<AGCPGDOIHMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponPartCalibrationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LIPMGECAFGP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AGCPGDOIHMH Clone()
	{
		return new AGCPGDOIHMH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AGCPGDOIHMH(AGCPGDOIHMH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGCPGDOIHMH);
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
	public bool Equals(AGCPGDOIHMH FAGMGGJEEDO)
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

	public override RepeatedField<LIPMGECAFGP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AGCPGDOIHMH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AGCPGDOIHMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
