using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameDamageAction : FlopGameCommonAction
{
	private const float MQualityConstTime = 2f;

	private float m_time = 2f;

	private FlopDamageClientInfo m_clientInfo = new FlopDamageClientInfo();

	protected override void OnStart()
	{
		TearlessGateResultInfo classParam = GetClassParam<TearlessGateResultInfo>("TearlessGateResultInfo");
		int structParam = GetStructParam<int>("ItemId");
		ConfigDataTearlessGateFaBaoFacultyInfo classParam2 = GetClassParam<ConfigDataTearlessGateFaBaoFacultyInfo>("ConfigDataTearlessGateFaBaoFacultyInfo");
		if (!(classParam is TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo) || tearlessGateDamageUnitResultInfo.DamageViewInfos.Count == 0)
		{
			End();
			return;
		}
		Debug.LogWarning("FlopGameDamageAction start, damage  count " + tearlessGateDamageUnitResultInfo.DamageViewInfos.Count);
		LockUITask.ShowLockUI(LockUIType.GameLock);
		FlopGameUITask flopGameUITask = UIUtility.FindUITaskWithType<FlopGameUITask>();
		if (flopGameUITask == null)
		{
			Debug.LogWarning("FlopGameUITask not find ~~~ ");
			ShowDamageEnd();
			return;
		}
		flopGameUITask.GetCurGridCtrl().SetGridMaskActive(_1: false);
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = null;
		if (classParam2 != null)
		{
			int num = GameStaticVar.gamePlayer._0024SWD(classParam2.ID);
			configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(num);
		}
		else if (structParam != 0)
		{
			configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(structParam);
		}
		if (configDataTearlessGateItemInfo == null)
		{
			ShowDamageEnd();
			return;
		}
		if (!string.IsNullOrEmpty(configDataTearlessGateItemInfo.Sound))
		{
			AudioPlayUtility.PlaySoundIndependently(configDataTearlessGateItemInfo.Sound);
		}
		m_clientInfo.Sign = configDataTearlessGateItemInfo.Sign;
		m_clientInfo.Efxld = configDataTearlessGateItemInfo.Efxld;
		m_clientInfo.IsMultiple = configDataTearlessGateItemInfo.IsMultiple;
		ConfigDataTearlessGateDamageInfo damageConf = FlopGameUtils.GetDamageConf(configDataTearlessGateItemInfo.ID);
		m_clientInfo.DamageType = damageConf.DamageFormType;
		int num2 = 0;
		foreach (TearlessGateDamageViewInfo damageViewInfo in tearlessGateDamageUnitResultInfo.DamageViewInfos)
		{
			if (num2 == 0)
			{
				flopGameUITask.ShowDamageInfo(damageViewInfo, tearlessGateDamageUnitResultInfo.DamageId, m_clientInfo, ShowDamageEnd);
			}
			else
			{
				flopGameUITask.ShowDamageInfo(damageViewInfo, tearlessGateDamageUnitResultInfo.DamageId, m_clientInfo, null);
			}
			num2++;
		}
		ShowEffect(tearlessGateDamageUnitResultInfo, damageConf);
		m_time = 2f;
	}

	private void ShowEffect(TearlessGateDamageUnitResultInfo _1, ConfigDataTearlessGateDamageInfo _1)
	{
		if (m_clientInfo.DamageType == SkillFormType.SkillFormType_Square1 || m_clientInfo.DamageType == SkillFormType.SkillFormType_Rhombus1)
		{
			FlopGameGridItemUIBaseController itemCtrlByGrid = GameTask.GetCurGridCtrl().GetItemCtrlByGrid(_1.Pos);
			if (itemCtrlByGrid != null && m_clientInfo.Efxld != 0)
			{
				itemCtrlByGrid.OnPlayEfx(m_clientInfo.Efxld);
			}
		}
		else
		{
			if (m_clientInfo.DamageType != SkillFormType.SkillFormType_CrossMax)
			{
				return;
			}
			foreach (Grid2D item in GameStaticVar.gamePlayer._0024Vyd(_1.DamageFormType, _1.Pos))
			{
				FlopGameGridItemUIBaseController itemCtrlByGrid2 = GameTask.GetCurGridCtrl().GetItemCtrlByGrid(item);
				if (itemCtrlByGrid2 != null && m_clientInfo.Efxld != 0)
				{
					itemCtrlByGrid2.OnPlayEfx(m_clientInfo.Efxld);
				}
			}
		}
	}

	private void ShowDamageEnd()
	{
		Debug.LogWarning("FlopGameDamageAction Action End~~~");
		End();
		LockUITask.HideLockUI();
	}

	protected override void OnTick(float _1)
	{
		m_time -= _1;
		if (m_time <= 0f)
		{
			End();
			m_time = float.MaxValue;
		}
	}
}
