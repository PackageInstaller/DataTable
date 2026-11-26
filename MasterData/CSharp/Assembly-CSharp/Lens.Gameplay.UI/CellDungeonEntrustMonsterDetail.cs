using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustMonsterDetail : UIModule
{
	public class CellDungeonEntrustMonsterDetailConfig
	{
		public TDDungeonEntrust mainStoryEntrustCfg;

		public TDDungeonMaterial materialEntrustCfg;

		public TDDungeonWeekly weeklyEntrustCfg;

		public TDDungeonCrisiscrusade crisiscrusadeCfg;

		public int DungeonId
		{
			get
			{
				if (mainStoryEntrustCfg != null)
				{
					return mainStoryEntrustCfg.dungeonId;
				}
				if (materialEntrustCfg != null)
				{
					return materialEntrustCfg.dungeonId;
				}
				if (weeklyEntrustCfg != null)
				{
					return weeklyEntrustCfg.dungeonId;
				}
				if (crisiscrusadeCfg != null)
				{
					return crisiscrusadeCfg.dungeonId;
				}
				return 0;
			}
		}
	}

	private const string IMG_MONSTER_ICON = "img_monsterIcon";

	private const string BTN_MONSTER_DETAIL = "btn_monsterDetail";

	private LImage m_imgIcon;

	private LButton m_btnDetail;

	private CellDungeonEntrustMonsterDetailConfig m_cfg;

	public override void Created()
	{
		m_imgIcon = bind.GetComponent<LImage>("img_monsterIcon");
		m_btnDetail = bind.GetComponent<LButton>("btn_monsterDetail");
		m_btnDetail.onClick.AddListener(OnMonsterDetailBtnClick);
	}

	public override void OnClose()
	{
		m_btnDetail.onClick.RemoveListener(OnMonsterDetailBtnClick);
		m_cfg = null;
		base.OnClose();
	}

	private void OnMonsterDetailBtnClick()
	{
		if (m_cfg != null)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("dungeonId", m_cfg.DungeonId);
			luaOptions.table.Set("entrustType", 1);
			UIManager.Open("pageEntrustEnemyDetail", luaOptions);
		}
	}

	public void SetData(DungeonEntrustConfig cfg)
	{
		if (cfg != null)
		{
			switch (cfg.configType)
			{
			case DungeonEntrustConfig.EConfigType.CriseConfrontation:
				SetData(cfg.crisiscrusadeCfg);
				break;
			case DungeonEntrustConfig.EConfigType.MaterialEntrust:
				SetData(cfg.materialEntrustCfg);
				break;
			case DungeonEntrustConfig.EConfigType.WeeklyBoss:
				SetData(cfg.weeklyBossCfg);
				break;
			case DungeonEntrustConfig.EConfigType.MainEntrust:
				SetData(cfg.mainEntrustCfg);
				break;
			}
		}
	}

	public void SetData(TDDungeonEntrust cfg)
	{
		m_cfg = new CellDungeonEntrustMonsterDetailConfig
		{
			mainStoryEntrustCfg = cfg
		};
		_RefreshModule();
	}

	public void SetData(TDDungeonMaterial cfg)
	{
		m_cfg = new CellDungeonEntrustMonsterDetailConfig
		{
			materialEntrustCfg = cfg
		};
		_RefreshModule();
	}

	public void SetData(TDDungeonWeekly cfg)
	{
		m_cfg = new CellDungeonEntrustMonsterDetailConfig
		{
			weeklyEntrustCfg = cfg
		};
		_RefreshModule();
	}

	public void SetData(TDDungeonCrisiscrusade cfg)
	{
		m_cfg = new CellDungeonEntrustMonsterDetailConfig
		{
			crisiscrusadeCfg = cfg
		};
		_RefreshModule();
	}

	private void _RefreshModule()
	{
		if (m_cfg != null)
		{
			TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(GetDungeonEnemyBoss());
			if (data != null && data.avatarTexture.Length != 0)
			{
				m_imgIcon.LoadSprite(data.avatarTexture[0]);
			}
		}
	}

	private int GetDungeonEnemyBoss()
	{
		int result = 0;
		if (m_cfg != null)
		{
			result = TDDungeonTable.GetDungeonEnemyBoss(m_cfg.DungeonId);
		}
		return result;
	}
}
