using System.Runtime.CompilerServices;

public class PBDACMJBHDP
{
	[CompilerGenerated]
	private readonly uint MJJGLICACOB__BackingField;

	[CompilerGenerated]
	private readonly uint DMHAMGDNCPF__BackingField;

	[CompilerGenerated]
	private readonly KBAKBGAAHML JGAPOKIKAOD__BackingField;

	[CompilerGenerated]
	private readonly uint IMFPFNLEADM__BackingField;

	[CompilerGenerated]
	private readonly bool LOEDAAIFOJL__BackingField = true;

	[CompilerGenerated]
	private readonly bool JJNNPDDGFME__BackingField;

	public uint PMOOCKOEDPL
	{
		[CompilerGenerated]
		get
		{
			return MJJGLICACOB__BackingField;
		}
	}

	public uint KMNKMNIONNC
	{
		[CompilerGenerated]
		get
		{
			return DMHAMGDNCPF__BackingField;
		}
	}

	public KBAKBGAAHML AKDAELLJHIL
	{
		[CompilerGenerated]
		get
		{
			return JGAPOKIKAOD__BackingField;
		}
	}

	public uint BMIIGAFHLBN
	{
		[CompilerGenerated]
		get
		{
			return IMFPFNLEADM__BackingField;
		}
	}

	public bool HMJFAPAGIOA
	{
		[CompilerGenerated]
		get
		{
			return LOEDAAIFOJL__BackingField;
		}
	}

	public bool KMIPLJPCDHE
	{
		[CompilerGenerated]
		get
		{
			return JJNNPDDGFME__BackingField;
		}
	}

	public PBDACMJBHDP(string BPLFOBPCFBO)
	{
		string[] array = BPLFOBPCFBO.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length < 4)
		{
			return;
		}
		MJJGLICACOB__BackingField = uint.Parse(array[0]);
		DMHAMGDNCPF__BackingField = uint.Parse(array[1]);
		int num = int.Parse(array[2]);
		JGAPOKIKAOD__BackingField = (KBAKBGAAHML)num;
		IMFPFNLEADM__BackingField = uint.Parse(array[3]);
		if (array.Length >= 5)
		{
			int.TryParse(array[4], out var result);
			if (result == 1)
			{
				LOEDAAIFOJL__BackingField = true;
			}
			else
			{
				LOEDAAIFOJL__BackingField = false;
			}
		}
		else
		{
			LOEDAAIFOJL__BackingField = true;
		}
		if (array.Length >= 6 && int.TryParse(array[5], out var result2) && result2 > 0)
		{
			JJNNPDDGFME__BackingField = true;
		}
		else
		{
			JJNNPDDGFME__BackingField = false;
		}
	}
}
