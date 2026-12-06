using LogEngine;
using UnityEngine;

public sealed class JOFMHNMIHKO : PHGABEONBPO
{
	public enum IGJCPHLNCCA
	{
		DzGame,
		SlgGame,
		Count
	}

	private RuntimeAnimatorController[] BKPIMLLCJAF = new RuntimeAnimatorController[2];

	protected override void FHCEJPHMDIK()
	{
	}

	public void BHAJMOPLCHL(IGJCPHLNCCA PAPJDGEPNMB)
	{
		int num = 2;
		if ((int)PAPJDGEPNMB >= num)
		{
			LoggerHelper.Error($"切换Controller失败 input = {PAPJDGEPNMB}");
			return;
		}
		Animator animator = NMMOCLDOLIG.HFDJAMHIMAA<Animator>(GFAMPEJGMOO: true);
		if (null == animator)
		{
			LoggerHelper.Error($"Failed to switch animator controller: Animator is missing, type = {PAPJDGEPNMB}");
			return;
		}
		if (PAPJDGEPNMB == IGJCPHLNCCA.SlgGame)
		{
			animator.runtimeAnimatorController = null;
			return;
		}
		RuntimeAnimatorController runtimeAnimatorController = BKPIMLLCJAF[(int)PAPJDGEPNMB];
		if (null == runtimeAnimatorController)
		{
			LoggerHelper.Error($"Failed to switch animator controller: controller is missing, type = {PAPJDGEPNMB}");
		}
		else
		{
			animator.runtimeAnimatorController = runtimeAnimatorController;
		}
	}

	public void BOKMAPANOCM(IGJCPHLNCCA PAPJDGEPNMB, RuntimeAnimatorController OINGEAGOEFI)
	{
		BKPIMLLCJAF[(int)PAPJDGEPNMB] = OINGEAGOEFI;
	}
}
