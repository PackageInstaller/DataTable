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

	public SweepInstanceSecrets(SecretsCopyType _1, int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_secretsType = _1;
		m_sectionId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		if (!UnchartedUIUtility.CanSweepSecretsDailyCopy(m_secretsType, m_sectionId, out var _2, out var _3))
		{
			if (_1 != null)
			{
				_1(_3);
			}
			return;
		}
		SweepSecretsDailyCopyNetTask sweepSecretsDailyCopyNetTask = new SweepSecretsDailyCopyNetTask(m_secretsType, m_sectionId, _2);
		sweepSecretsDailyCopyNetTask.EventOnStop += (Task task) =>
		{
			SweepSecretsDailyCopyNetTask sweepSecretsDailyCopyNetTask2 = task as SweepSecretsDailyCopyNetTask;
			if (sweepSecretsDailyCopyNetTask2.Result == 0 && _1 != null)
			{
				_1.CollectFromTaskAfterReceive(sweepSecretsDailyCopyNetTask2);
				_1.AddGoldItem();
			}
			if (_1 != null)
			{
				_1(sweepSecretsDailyCopyNetTask2.Result);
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
			int val = Math.Max(0, secretsDailyInfo.DailyLimit - GameStaticVar.gamePlayer._0024JSD(m_secretsType));
			int num = GameStaticVar.gamePlayer._0024jSD();
			return Math.Min(val, num + supplementCount);
		}
		return GameStaticVar.gamePlayer._0024jSD() + supplementCount;
	}

	protected override bool CanSweepSpecifiedTimes(int _1, out int _1, out string _1)
	{
		_1 = 0;
		_1 = string.Empty;
		if (_1 > GetSweepDailyLimitLeft())
		{
			_1 = StringTableId.StringTableId_ContinuousSweepInstanceCountNotEnough.GetString();
			return false;
		}
		if (m_secretsType == SecretsCopyType.SecretsCopyType_CreateLife && IsBagSoulFull())
		{
			_1 = ConfigDataUtils._0024lGb(3015);
			return false;
		}
		if (_1 <= GameStaticVar.gamePlayer._0024jSD())
		{
			return true;
		}
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(m_secretsType);
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = GameStaticVar.gamePlayer._0024LSD(m_secretsType, m_sectionId);
		if (secretsDailyInfo.TicketItemId > 0 && secretsDailyCopyCalcConfigInfo.m_tickCost > 0)
		{
			_1 = (_1 - GameStaticVar.gamePlayer._0024jSD()) * secretsDailyCopyCalcConfigInfo.m_tickCost;
			if (GameStaticVar.gamePlayer._0024kSD(m_secretsType) >= _1)
			{
				return true;
			}
		}
		return base.CanSweepSpecifiedTimes(_1, out _1, out _1);
	}

	protected override string GetSweepSupplementItemName()
	{
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(m_secretsType);
		if (secretsDailyInfo != null && secretsDailyInfo.TicketItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(secretsDailyInfo.SweepItemId);
			if (configDataItemInfo != null)
			{
				return ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
			}
		}
		return base.GetSweepSupplementItemName();
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		return GameStaticVar.gamePlayer._0024LSD(m_secretsType, m_sectionId).m_energySuccess * _1;
	}

	private int GetSupplementCount()
	{
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(m_secretsType);
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = GameStaticVar.gamePlayer._0024LSD(m_secretsType, m_sectionId);
		if (secretsDailyInfo.TicketItemId > 0 && secretsDailyCopyCalcConfigInfo.m_tickCost > 0)
		{
			return GameStaticVar.gamePlayer._0024kSD(m_secretsType) / secretsDailyCopyCalcConfigInfo.m_tickCost;
		}
		return 0;
	}

	public bool IsBagSoulFull()
	{
		return GameStaticVar.gamePlayer._0024uOd(BagType.BagType_Soul) <= GameStaticVar.gamePlayer._0024kOd<BagItem>(BagType.BagType_Soul).Count();
	}
}
