using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameHealAction : FlopGameAction
{
	protected override void OnStart()
	{
		TearlessGateResultInfo classParam = GetClassParam<TearlessGateResultInfo>("TearlessGateResultInfo");
		int structParam = GetStructParam<int>("ItemId");
		if (!(classParam is TearlessGateHealResultInfo tearlessGateHealResultInfo))
		{
			End();
			return;
		}
		Debug.LogWarning("FlopGameDamageAction start, damage  count " + tearlessGateHealResultInfo.HealViewInfos.Count);
		LockUITask.ShowLockUI(LockUIType.GameLock);
		FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
		if (flopGameUITask != null)
		{
			flopGameUITask.GetCurGridCtrl().SetGridMaskActive(p1: false);
			{
				foreach (TearlessGateHealViewInfo healViewInfo in tearlessGateHealResultInfo.HealViewInfos)
				{
					flopGameUITask.ShowHealInfo(healViewInfo, structParam, ShowDamageEnd);
				}
				return;
			}
		}
		ShowDamageEnd();
	}

	private void ShowDamageEnd()
	{
		End();
		LockUITask.HideLockUI();
	}
}
