using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class LPOJMHDEPPB : EFIBDAMDOMA
{
	private bool JBGGKICNLJI;

	[CompilerGenerated]
	private GameObject OCMMOBKEMBB__BackingField;

	private GameObject BNJFNGOEILL
	{
		[CompilerGenerated]
		get
		{
			return OCMMOBKEMBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OCMMOBKEMBB__BackingField = value;
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		IJDGODGNNEO();
	}

	private void IJDGODGNNEO()
	{
		if (BNJFNGOEILL != null)
		{
			if (JBGGKICNLJI)
			{
				Object.Destroy(BNJFNGOEILL);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BNJFNGOEILL);
			}
			BNJFNGOEILL = null;
		}
	}

	public override GameObject EPDPNMADJHD()
	{
		return BNJFNGOEILL;
	}

	public override void DJKFBOHJDBP(GameObject BPNAMLNEDMJ)
	{
		BNJFNGOEILL = BPNAMLNEDMJ;
	}

	public LPOJMHDEPPB(KOALNCOOKKG ELMFNGIGAFA)
		: base(ELMFNGIGAFA)
	{
		JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public override void JFPJEABMNDP()
	{
		JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
		if (DDFOJMHHHLA && JKFOMDOOEEJ.EHBHHAJMBNL)
		{
			if (BNJFNGOEILL == null)
			{
				BNJFNGOEILL = Singleton<JIHMNDGPNMF>.Instance.DEBLBKMAFNE(JKFOMDOOEEJ.OEGPPIBHOMI.BMLFBMPPLNF);
				JBGGKICNLJI = false;
				if (BNJFNGOEILL == null)
				{
					Debug.LogError($"id = {JKFOMDOOEEJ.OEGPPIBHOMI.ONFNKGIOIAH}的家居的遮蔽物未找到，使用默认遮蔽物");
					JBGGKICNLJI = true;
					BNJFNGOEILL = new GameObject("NullOrnament");
				}
				BNJFNGOEILL.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
				BNJFNGOEILL.SetActive(value: true);
			}
			else
			{
				BNJFNGOEILL.SetActive(value: true);
			}
		}
		else
		{
			IJDGODGNNEO();
		}
	}
}
