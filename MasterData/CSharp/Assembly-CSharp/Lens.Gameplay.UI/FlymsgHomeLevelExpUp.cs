using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI;

public class FlymsgHomeLevelExpUp : FlymsgModule
{
	private struct ShowData
	{
		public uint lastExp;

		public uint exp;

		public uint lastLevel;

		public uint level;

		public uint deltaExp;

		public bool isLastSegment;

		public HomeStoreModule_CultivationLevel.HomeLevelDisplayData sourceData;

		public bool IsLevelChange => lastLevel != level;
	}

	protected const string LEVEL = "level";

	protected const string MODULE_LEVEL_EXP_BAR = "moduleLevelExpBar";

	protected UIBindingBinderWrap<CellHomeLevel> m_level;

	protected UIBindingBinderWrap<ModuleLevelExpBar> m_moduleLevelExpBar;

	private HomeStoreModule_CultivationLevel _moduleCultivation;

	private TimerComponent m_timer;

	private readonly Queue<ShowData> showDataQueue = new Queue<ShowData>();

	private int timerId = -1;

	private bool closeForLevelUp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_level = new UIBindingBinderWrap<CellHomeLevel>("level", bind, this);
		m_moduleLevelExpBar = new UIBindingBinderWrap<ModuleLevelExpBar>("moduleLevelExpBar", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_level.Dispose();
		m_moduleLevelExpBar.Dispose();
	}

	public override void Created()
	{
		_moduleCultivation = StoreManager.GetStore<HomeStore>().LevelModule;
		m_timer = AddComponent<TimerComponent>();
	}

	protected override void SetData(object data)
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		showDataQueue.Clear();
		closeForLevelUp = false;
		_moduleCultivation.HomeLevelExpQueueChanged += OnHomeLevelExpQueueChanged;
		GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Level");
		if (!TryAddNextModuleData())
		{
			CloseFlymsg();
		}
		else
		{
			UpdateLevel();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		_moduleCultivation.HomeLevelExpQueueChanged -= OnHomeLevelExpQueueChanged;
		showDataQueue.Clear();
		m_timer.ClearTimer();
		timerId = -1;
		closeForLevelUp = false;
		_moduleCultivation.OnHomeLevelExpPageClosed();
	}

	public override bool OnPause()
	{
		return false;
	}

	private void OnHomeLevelExpQueueChanged()
	{
		if (!closeForLevelUp && TryAddNextModuleData() && timerId >= 0)
		{
			UpdateLevel();
		}
	}

	private bool TryAddNextModuleData()
	{
		if (showDataQueue.Count > 0)
		{
			return false;
		}
		if (!_moduleCultivation.TryGetNextHomeLevelExpData(out var data))
		{
			return false;
		}
		AddQueue(data);
		return true;
	}

	private void AddQueue(HomeStoreModule_CultivationLevel.HomeLevelDisplayData data)
	{
		if (data.LatestLevel > data.OldLevel)
		{
			ShowData showData = new ShowData
			{
				lastExp = data.OldExp,
				exp = 0u,
				lastLevel = data.OldLevel,
				level = data.LatestLevel,
				deltaExp = data.DeltaExp,
				isLastSegment = true,
				sourceData = data
			};
			showDataQueue.Enqueue(showData);
		}
		else
		{
			ShowData showData2 = new ShowData
			{
				lastExp = data.OldExp,
				exp = data.LatestExp,
				lastLevel = data.OldLevel,
				level = data.LatestLevel,
				deltaExp = data.DeltaExp,
				isLastSegment = true,
				sourceData = data
			};
			showDataQueue.Enqueue(showData2);
		}
	}

	private void OnTickAutoClose(bool isCloseForLevelUp = false)
	{
		closeForLevelUp = isCloseForLevelUp;
		PlayAnimation("anim_homelevel_detail_level_exp_out");
		timerId = m_timer.AddTimerOnce((float _) =>
		{
			CloseFlymsg();
		}, 0.6f);
	}

	private void UpdateLevel()
	{
		m_timer.ClearTimer();
		if (showDataQueue.Count == 0 && !TryAddNextModuleData())
		{
			OnTickAutoClose();
			return;
		}
		if (timerId != -1)
		{
			PlayAnimation("anim_homelevel_detail_level_exp_in");
			timerId = -1;
		}
		ShowData showData = showDataQueue.Dequeue();
		bool needCloseForLevelUp = TryFinishShowData(showData);
		TDHomeLevel oldLevelData = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData((int)showData.lastLevel);
		m_level.Value.SetDataByLevel((int)showData.lastLevel);
		if (showData.IsLevelChange)
		{
			m_moduleLevelExpBar.Value.SetBasicData(oldLevelData.exp, (int)showData.lastExp);
			m_timer.AddTimerOnce("LevelExpAnima", (float _) =>
			{
				m_moduleLevelExpBar.Value.SetData(oldLevelData.exp, oldLevelData.exp, showData.deltaExp, showData.lastExp, () =>
				{
					m_moduleLevelExpBar.Value.PlayAnimation("anim_homelevel_expbar_full");
					m_timer.AddTimerOnce("LevelExpAnima", (float num) =>
					{
						if (needCloseForLevelUp)
						{
							OnTickAutoClose(isCloseForLevelUp: true);
						}
						else
						{
							UpdateLevel();
						}
					}, 0.7f);
				});
			}, 0.6f);
			return;
		}
		m_moduleLevelExpBar.Value.SetData(oldLevelData.exp, (int)showData.exp, showData.deltaExp, showData.lastExp);
		m_timer.AddTimerOnce("LevelExpAnima", (float _) =>
		{
			if (needCloseForLevelUp)
			{
				OnTickAutoClose(isCloseForLevelUp: true);
			}
			else
			{
				UpdateLevel();
			}
		}, 1.5f);
	}

	private bool TryFinishShowData(ShowData showData)
	{
		if (!showData.isLastSegment)
		{
			return false;
		}
		return _moduleCultivation.OnHomeLevelExpShowFinished(showData.sourceData);
	}
}
