using CommonFrameWork;
using Hocold;
using TarodevController;
using UnityEngine;

public class Env_Boss : HocoldSceneObjBase
{
	private HocoldPlayerController ADJLDNENEON;

	[SerializeField]
	private bool LeftUp_in;

	[SerializeField]
	private bool LeftDown_in;

	[SerializeField]
	private bool RightUp_in;

	[SerializeField]
	private bool RightDown_in;

	public GameObject Boss;

	private bool JNFINIOCLBP;

	private bool LDIKKALICGJ = true;

	private BoxCollider2D PEOMDIHIEGP;

	private Bounds DFADCJIPDON;

	protected override void MHOBNMPGEOE()
	{
		base.MHOBNMPGEOE();
		if (JNFINIOCLBP)
		{
			JNFINIOCLBP = false;
		}
	}

	private void AEFBLOOHDLJ()
	{
		if ((RightDown_in || LeftDown_in || RightUp_in || LeftUp_in) && !JNFINIOCLBP)
		{
			Boss.SetActive(value: true);
			ADJLDNENEON.Boss = Boss;
			ADJLDNENEON.IJOMGJCNKMK(LDIKKALICGJ);
			JNFINIOCLBP = true;
			LDIKKALICGJ = false;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}

	private void FAKKDEIPMGI()
	{
		DFADCJIPDON = PEOMDIHIEGP.bounds;
		RightDown_in = DFADCJIPDON.Contains(ADJLDNENEON.IACCDMHFGNC);
		LeftUp_in = DFADCJIPDON.Contains(ADJLDNENEON.HFOPFBKKOFI);
		RightUp_in = DFADCJIPDON.Contains(ADJLDNENEON.INEFCDHNNDM);
		LeftDown_in = DFADCJIPDON.Contains(ADJLDNENEON.ENDCAJMJALL);
	}

	public override void HCMCIOCOFJI()
	{
		base.HCMCIOCOFJI();
		JNFINIOCLBP = false;
		LDIKKALICGJ = true;
	}

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		PEOMDIHIEGP = GetComponent<BoxCollider2D>();
		DFADCJIPDON = PEOMDIHIEGP.bounds;
		PEOMDIHIEGP.isTrigger = true;
		ADJLDNENEON = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
	}
}
