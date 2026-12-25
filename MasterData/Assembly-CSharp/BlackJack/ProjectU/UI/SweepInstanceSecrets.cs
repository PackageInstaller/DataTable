using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceSecrets : SweepInstanceBase
{
	private readonly SecretsCopyType m_secretsType;

	private readonly int m_sectionId;

	public SweepInstanceSecrets(SecretsCopyType p1, int p2, ItemGetApproachData p3)
		: base(p3)
	{
		m_secretsType = p1;
		m_sectionId = p2;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		if (!UnchartedUIUtility.CanSweepSecretsDailyCopy(m_secretsType, m_sectionId, out var p3, out var p4))
		{
			if (p2 != null)
			{
				p2(p4);
			}
			return;
		}
		SweepSecretsDailyCopyNetTask sweepSecretsDailyCopyNetTask = new SweepSecretsDailyCopyNetTask(m_secretsType, m_sectionId, p3);
		sweepSecretsDailyCopyNetTask.EventOnStop += (Task task) =>
		{
			SweepSecretsDailyCopyNetTask sweepSecretsDailyCopyNetTask2 = task as SweepSecretsDailyCopyNetTask;
			if (sweepSecretsDailyCopyNetTask2.Result == 0 && p1 != null)
			{
				p1.CollectFromTaskAfterReceive(sweepSecretsDailyCopyNetTask2);
				p1.AddGoldItem();
			}
			if (p2 != null)
			{
				p2(sweepSecretsDailyCopyNetTask2.Result);
			}
		};
		sweepSecretsDailyCopyNetTask.Start();
	}

	public override bool ShowBatchSweep()
	{
		return m_secretsType != SecretsCopyType.SecretsCopyType_ArrestWarrant;
	}

	protected override int GetSweepDailyLimitLeft()
	{
		int supplementCount = GetSupplementCount();
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(m_secretsType);
		if (secretsDailyInfo.DailyLimit > 0)
		{
			int val = Math.Max(0, secretsDailyInfo.DailyLimit - GameStaticVar.gamePlayer._0024dzD(m_secretsType));
			int num = GameStaticVar.gamePlayer._0024CzD();
			return Math.Min(val, num + supplementCount);
		}
		return GameStaticVar.gamePlayer._0024CzD() + supplementCount;
	}

	protected override bool CanSweepSpecifiedTimes(int p1, out int p2, out string p3)
	{
		p2 = 0;
		p3 = string.Empty;
		if (p1 > GetSweepDailyLimitLeft())
		{
			p3 = StringTableId.StringTableId_ContinuousSweepInstanceCountNotEnough.GetString();
			return false;
		}
		if (m_secretsType == SecretsCopyType.SecretsCopyType_CreateLife && IsBagSoulFull())
		{
			p3 = ConfigDataUtils._0024Thb(3015);
			return false;
		}
		if (p1 <= GameStaticVar.gamePlayer._0024CzD())
		{
			return true;
		}
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(m_secretsType);
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = GameStaticVar.gamePlayer._0024fzD(m_secretsType, m_sectionId);
		if (secretsDailyInfo.TicketItemId > 0 && secretsDailyCopyCalcConfigInfo.m_tickCost > 0)
		{
			p2 = (p1 - GameStaticVar.gamePlayer._0024CzD()) * secretsDailyCopyCalcConfigInfo.m_tickCost;
			if (GameStaticVar.gamePlayer._0024DzD(m_secretsType) >= p2)
			{
				return true;
			}
		}
		return base.CanSweepSpecifiedTimes(p1, out p2, out p3);
	}

	protected override string GetSweepSupplementItemName()
	{
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(m_secretsType);
		if (secretsDailyInfo != null && secretsDailyInfo.TicketItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(secretsDailyInfo.SweepItemId);
			if (configDataItemInfo != null)
			{
				return ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
			}
		}
		return base.GetSweepSupplementItemName();
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		return GameStaticVar.gamePlayer._0024fzD(m_secretsType, m_sectionId).m_energySuccess * p1;
	}

	private int GetSupplementCount()
	{
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(m_secretsType);
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = GameStaticVar.gamePlayer._0024fzD(m_secretsType, m_sectionId);
		if (secretsDailyInfo.TicketItemId > 0 && secretsDailyCopyCalcConfigInfo.m_tickCost > 0)
		{
			return GameStaticVar.gamePlayer._0024DzD(m_secretsType) / secretsDailyCopyCalcConfigInfo.m_tickCost;
		}
		return 0;
	}

	public bool IsBagSoulFull()
	{
		return GameStaticVar.gamePlayer._0024aUd(BagType.BagType_Soul) <= GameStaticVar.gamePlayer._0024qud<BagItem>(BagType.BagType_Soul).Count();
	}
}
