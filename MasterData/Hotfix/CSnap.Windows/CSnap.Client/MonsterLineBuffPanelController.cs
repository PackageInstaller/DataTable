#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class MonsterLineBuffPanelController : APanelController
{
	private MonoMonsterLineBuffPanelController monoData;

	private World mWorld;

	private ETeam mLocalTeam;

	private HudState _hudState = HudState.ShowMiniMap | HudState.FullScreenHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (mWorld == null)
		{
			Log.Error("MonsterLineBuffPanelController OnOpen World Is Null, Close Self!!!");
			CloseSelf();
		}
		else
		{
			InitLocalTeam();
			Signals.Get<MonsterLineEnhanceBuffRefreshSignal>().AddListener(OnRefresh);
			MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		}
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		Signals.Get<MonsterLineEnhanceBuffRefreshSignal>().RemoveListener(OnRefresh);
		UIUtils.SetActive(monoData.transSelfRoot.gameObject, flag: false);
		UIUtils.SetActive(monoData.transEnemyRoot.gameObject, flag: false);
		base.OnClose();
	}

	private void InitLocalTeam()
	{
		if (mWorld.IsOBMode)
		{
			mLocalTeam = ETeam.NoTeam;
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity == null)
		{
			Log.Error("MonsterLineBuffPanelController InitLocalTeam Fail, Local Role Is Null!!! Close Self!!!");
			CloseSelf();
		}
		else
		{
			mLocalTeam = (ETeam)TeamUtils.GetTeamGroupId(mWorld, entity);
		}
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("MonsterLineBuffPanelController");
	}

	private void OnRefresh()
	{
		MonsterLineEnhanceComponent singletonComponent = mWorld.GetSingletonComponent<MonsterLineEnhanceComponent>(createNew: false);
		if (singletonComponent == null)
		{
			Log.Error("MonsterLineBuffPanelController OnRefresh MonsterLineEnhanceComponent Is Null, Close Self!!!");
			CloseSelf();
			return;
		}
		UIUtils.SetActive(monoData.transSelfRoot.gameObject, flag: false);
		UIUtils.SetActive(monoData.transEnemyRoot.gameObject, flag: false);
		bool flag = false;
		foreach (KeyValuePair<ETeam, Dictionary<int, MonsterLineEnhanceBuffData>> sortedDatum in singletonComponent.SortedData)
		{
			ETeam key = sortedDatum.Key;
			foreach (KeyValuePair<int, MonsterLineEnhanceBuffData> item in sortedDatum.Value)
			{
				if (item.Key == 4)
				{
					flag |= TryShowWaveCount(key, item.Value);
				}
			}
		}
	}

	private bool TryShowWaveCount(ETeam _eTeam, MonsterLineEnhanceBuffData _buffData)
	{
		if (_buffData.count < 0)
		{
			return false;
		}
		string text = IntToStringCache.ToStringCached(_buffData.maxCount - _buffData.count);
		string text2 = IntToStringCache.ToStringCached(_buffData.maxCount);
		if (_eTeam == mLocalTeam)
		{
			UIUtils.SetActive(monoData.transSelfRoot.gameObject, flag: true);
			monoData.txtCurNumSelf.SetText(text);
			monoData.txtTotalNumSelf.SetText(text2);
		}
		else
		{
			UIUtils.SetActive(monoData.transEnemyRoot.gameObject, flag: true);
			monoData.txtCurNumEnemy.SetText(text);
			monoData.txtTotalNumEnemy.SetText(text2);
		}
		return true;
	}

	public override void OnMonitoredHudStateChange()
	{
		base.OnMonitoredHudStateChange();
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMonsterLineBuffPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
