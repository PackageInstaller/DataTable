using System;
using System.IO;
using System.Runtime.CompilerServices;

public class FBNAEKLJNDN : LDMMIEKMDGK
{
	public const int EOMHKGOGDPL = 5;

	private byte[] NOEFAMMNMFD = new byte[5];

	[CompilerGenerated]
	private readonly int HNLNPPCKAAF__BackingField;

	[CompilerGenerated]
	private ushort DNHMKOPIBDC__BackingField;

	[CompilerGenerated]
	private bool NLAPODMLHBC__BackingField;

	public int HLIFPALGFEL
	{
		[CompilerGenerated]
		get
		{
			return HNLNPPCKAAF__BackingField;
		}
	}

	public ushort JDIBHADACCL
	{
		[CompilerGenerated]
		get
		{
			return DNHMKOPIBDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNHMKOPIBDC__BackingField = value;
		}
	}

	public bool CIDBCIBOODL
	{
		[CompilerGenerated]
		get
		{
			return NLAPODMLHBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLAPODMLHBC__BackingField = value;
		}
	}

	public FBNAEKLJNDN(Stream IMJEPJKHLDA)
	{
		int num = IMJEPJKHLDA.Read(NOEFAMMNMFD, 0, 5);
		if (num != 5)
		{
			throw new Exception(string.Format("Read PacketHeader Length less than {0}, desired {1} byte ,but read {2} byte", "c_PacketHeaderLength", 5, num));
		}
		JDIBHADACCL = BitConverter.ToUInt16(NOEFAMMNMFD, 0);
		CIDBCIBOODL = BitConverter.ToBoolean(NOEFAMMNMFD, 2);
		HNLNPPCKAAF__BackingField = BitConverter.ToUInt16(NOEFAMMNMFD, 3);
	}
}
