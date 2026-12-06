using CommonFrameWork;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class StructureBase : MonoBehaviour
{
	protected enum HKJAONABHHM
	{
		COMPLETE,
		BROKEN,
		DISAPPEAR
	}

	public GameObject Complete;

	public GameObject Broken;

	public GameObject CompleteToBroken;

	public GameObject BrokenToDisappear;

	public GameObject CompleteToDisappear;

	public GameObject ShieldEffect;

	public GameObject ShieldSEffect;

	private bool OBCNMFIADOA;

	private bool KABOLDFFOBB;

	private bool IMINKHKDPHC;

	private bool ONJMNJHEKAN;

	protected HKJAONABHHM BHNDPDHFOFL;

	public int hp;

	public int brokenHp;

	public int shield;

	public StructureBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void PEOCDCELPHN()
	{
		gameObject.SetActive(value: true);
		Complete.KJKHOEOBEPE(JLDANEKNAAH: false);
		Complete.KJKHOEOBEPE(JLDANEKNAAH: true);
		GameObject broken = Broken;
		if ((object)broken != null)
		{
			broken.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GameObject completeToBroken = CompleteToBroken;
		if ((object)completeToBroken != null)
		{
			completeToBroken.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GameObject brokenToDisappear = BrokenToDisappear;
		if ((object)brokenToDisappear != null)
		{
			brokenToDisappear.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GameObject completeToDisappear = CompleteToDisappear;
		if ((object)completeToDisappear != null)
		{
			completeToDisappear.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public virtual void LPGHBBNLIFA()
	{
		KBEBLHEANKM.CKHENGIOEJI(transform, DHEOCPONLHG.PPOMFPJJPFJ("DynamicEnvironment"));
		Complete.KJKHOEOBEPE(JLDANEKNAAH: true);
		GameObject broken = Broken;
		if ((object)broken != null)
		{
			broken.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GameObject completeToBroken = CompleteToBroken;
		if ((object)completeToBroken != null)
		{
			completeToBroken.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GameObject brokenToDisappear = BrokenToDisappear;
		if ((object)brokenToDisappear != null)
		{
			brokenToDisappear.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GameObject completeToDisappear = CompleteToDisappear;
		if ((object)completeToDisappear != null)
		{
			completeToDisappear.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		BHNDPDHFOFL = HKJAONABHHM.COMPLETE;
	}

	public virtual void PFNMINLLJFD(int LOKMLJIFKIO, Character NDAJIJLLPDN)
	{
		if (ONJMNJHEKAN)
		{
			return;
		}
		if (shield > 0)
		{
			float num = 1f - (float)LKPKEOCIFAI.ANBAOBPFKMD.ANHFMEKGDHK / 100f;
			LOKMLJIFKIO = CGEMHMDNGBH.BGIOJLCMCEN((float)LOKMLJIFKIO * num);
			if ((float)shield <= (float)LOKMLJIFKIO * num)
			{
				LOKMLJIFKIO -= shield;
				shield = 0;
			}
			else
			{
				shield -= LOKMLJIFKIO;
				LOKMLJIFKIO = 0;
			}
		}
		hp -= LOKMLJIFKIO;
		if (hp <= brokenHp && hp > 0)
		{
			if (BHNDPDHFOFL != HKJAONABHHM.BROKEN)
			{
				Complete.KJKHOEOBEPE(JLDANEKNAAH: false);
				Broken.KJKHOEOBEPE(JLDANEKNAAH: true);
				CompleteToBroken.KJKHOEOBEPE(JLDANEKNAAH: false);
				CompleteToBroken.KJKHOEOBEPE(JLDANEKNAAH: true);
				OBCNMFIADOA = true;
			}
			BHNDPDHFOFL = HKJAONABHHM.BROKEN;
		}
		else if (hp <= 0)
		{
			hp = 0;
			if (BHNDPDHFOFL != HKJAONABHHM.DISAPPEAR)
			{
				Complete.KJKHOEOBEPE(JLDANEKNAAH: false);
				Broken.KJKHOEOBEPE(JLDANEKNAAH: false);
				BrokenToDisappear.KJKHOEOBEPE(JLDANEKNAAH: false);
				BrokenToDisappear.KJKHOEOBEPE(JLDANEKNAAH: true);
				KABOLDFFOBB = true;
			}
			BHNDPDHFOFL = HKJAONABHHM.DISAPPEAR;
		}
	}

	public bool FAFFDICNFOP()
	{
		return ONJMNJHEKAN;
	}

	public void OOBEJBAFLNB(bool KNFGFGHHGKJ)
	{
		ONJMNJHEKAN = KNFGFGHHGKJ;
		Complete.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void Update()
	{
		ShieldEffect.KJKHOEOBEPE(hp > 0 && shield > 0 && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.AICJAMPBKNG(FJFPLIBNPEL.NutShieldDamage) == null);
		ShieldSEffect.KJKHOEOBEPE(hp > 0 && shield > 0 && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.AICJAMPBKNG(FJFPLIBNPEL.NutShieldDamage) != null);
	}
}
