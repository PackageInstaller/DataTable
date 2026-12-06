using System;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering;

public class FLEAIGOPGBI
{
	protected const int ANFCLKCHDMF = 2;

	[CompilerGenerated]
	private readonly bool PFGJFAMGNLL__BackingField;

	[CompilerGenerated]
	private readonly Type CPJDNANJABC__BackingField;

	private bool JHPBPHNNDNB
	{
		[CompilerGenerated]
		get
		{
			return PFGJFAMGNLL__BackingField;
		}
	}

	public Type JCODINGFFBO
	{
		[CompilerGenerated]
		get
		{
			return CPJDNANJABC__BackingField;
		}
	}

	protected FLEAIGOPGBI(Type MIPNFGDAIPJ, bool NMBFAHLNFFF)
	{
		PFGJFAMGNLL__BackingField = NMBFAHLNFFF;
		CPJDNANJABC__BackingField = MIPNFGDAIPJ;
	}

	public virtual void DGFCIHCNDKP(VolumeComponent EBABEJOFHHJ)
	{
		EBABEJOFHHJ.active = JHPBPHNNDNB;
	}

	public void DGFCIHCNDKP(Volume NGIIIJKBPKB)
	{
		VolumeComponent eBABEJOFHHJ = NGIIIJKBPKB.profile.Add(JCODINGFFBO);
		DGFCIHCNDKP(eBABEJOFHHJ);
	}

	public static FLEAIGOPGBI AKOLDMBFCNJ(ANCGKCNJPBJ PAPJDGEPNMB, int GMIPMGAEFIL)
	{
		return PAPJDGEPNMB switch
		{
			ANCGKCNJPBJ.Bloom => (FLEAIGOPGBI)new JDIABGJIAJB(GMIPMGAEFIL), 
			ANCGKCNJPBJ.Vignette => new KHCCCIPHKGM(GMIPMGAEFIL), 
			_ => throw new NotSupportedException("尝试创建不存在的Volume"), 
		};
	}
}
