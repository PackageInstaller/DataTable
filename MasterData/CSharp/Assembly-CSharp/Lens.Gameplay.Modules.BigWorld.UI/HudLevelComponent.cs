using System;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudLevelComponent : HudSubBaseComponent
{
	public TextMeshProUGUI levelText;

	public LImage levelBgImage;

	public LImage levelBossImage;

	public LImage levelRedImage;

	[Header("星结进度相关")]
	public GameObject circleProgressRoot;

	public Image circleProgressFill;

	private const string HUD_LEVEL_PREFIX_CONFIG_KEY = "ui_hudcomponent_show_lv";

	private const float CIRCLE_PROGRESS_REFRESH_INTERVAL = 0.5f;

	private int m_LastLevel = int.MinValue;

	private int m_LastMonsterType = int.MinValue;

	private bool m_LastIsEnemy;

	private int m_LastBasePetId = int.MinValue;

	private string m_LastCol;

	private bool m_LastRedImg;

	private float m_CircleProgressRefreshTimer;

	public override void Reset2Cache()
	{
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		m_LastLevel = int.MinValue;
		m_LastMonsterType = int.MinValue;
		m_LastIsEnemy = false;
		m_LastBasePetId = int.MinValue;
		m_LastCol = null;
		m_LastRedImg = false;
		m_CircleProgressRefreshTimer = 0f;
		base.Reset2Cache();
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
	}

	public override void Refresh()
	{
		base.Refresh();
		if (!gameObject.activeSelf || !(((IHudSysViewToken)m_UserToken)?.owner.entity is MonsterEntity monsterEntity))
		{
			return;
		}
		EntityAndStrToken entityAndStrToken = m_UserToken as EntityAndStrToken;
		RefreshMonsterLevelColorIfNeeded(monsterEntity, entityAndStrToken);
		int level = monsterEntity.data.level;
		int monsterType = (int)monsterEntity.data.monsterType;
		bool flag = IsEnemyMonster(monsterEntity);
		string text = entityAndStrToken?.col;
		bool flag2 = entityAndStrToken?.needLvRedImg ?? false;
		if ((m_LastLevel != level || m_LastMonsterType != monsterType || !string.Equals(m_LastCol, text) || m_LastRedImg != flag2 || m_LastIsEnemy != flag) && ShowLevel(level, monsterType, monsterEntity.data.monsterType == EMonsterType.BOSS))
		{
			m_LastLevel = level;
			m_LastMonsterType = monsterType;
			m_LastIsEnemy = flag;
			m_LastCol = text;
			m_LastRedImg = flag2;
		}
		int basePetId = monsterEntity.data.config.GetBasePetId();
		if (m_LastBasePetId != basePetId)
		{
			RefreshCircleProgress(basePetId);
			m_LastBasePetId = basePetId;
			m_CircleProgressRefreshTimer = 0.5f;
			return;
		}
		m_CircleProgressRefreshTimer -= Time.deltaTime;
		if (m_CircleProgressRefreshTimer <= 0f)
		{
			RefreshCircleProgress(basePetId);
			m_CircleProgressRefreshTimer = 0.5f;
		}
	}

	private void RefreshMonsterLevelColorIfNeeded(MonsterEntity monster, EntityAndStrToken token)
	{
		if (token != null)
		{
			bool monsterHubCol = AzurWorld.HUDMgr.GetMonsterHubCol(monster.data.level, out var _, out var lvCol, out var isRedLv);
			token.col = (monsterHubCol ? lvCol : null);
			token.needLvRedImg = monsterHubCol & isRedLv;
		}
	}

	private bool IsEnemyMonster(MonsterEntity monster)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			return LockUtility.IsEnemy(aliveEntity.data.campType, monster.data.campType);
		}
		return false;
	}

	private void RefreshCircleProgress(int basePetId)
	{
		bool flag = false;
		float fillAmount = 0f;
		LuaTable l_CatalogStore = LuaShitManager.L_CatalogStore;
		flag = l_CatalogStore != null && l_CatalogStore.DoFunc<int, bool>("isGetPet", basePetId);
		if (flag)
		{
			PetStore store = StoreManager.GetStore<PetStore>();
			if (store != null)
			{
				(int, int) petCatalogInfo = store.GetPetCatalogInfo(basePetId);
				int item = petCatalogInfo.Item1;
				int item2 = petCatalogInfo.Item2;
				fillAmount = ((item2 > 0) ? ((float)item / (float)item2) : 0f);
			}
		}
		if (circleProgressRoot != null && circleProgressRoot.activeSelf != flag)
		{
			circleProgressRoot.SetActive(flag);
		}
		if (circleProgressFill != null)
		{
			circleProgressFill.fillAmount = fillAmount;
		}
	}

	private void OnLanguageChanged(EI18NEvent evt, object param)
	{
		m_LastLevel = int.MinValue;
		m_LastMonsterType = int.MinValue;
		m_LastIsEnemy = false;
		Refresh();
	}

	public bool ShowLevel(int level, int npcType, bool isBoss = false)
	{
		string text = TDWordsTable.GetValue("ui_hudcomponent_show_lv") + level;
		bool active = false;
		if (!(((IHudSysViewToken)m_UserToken)?.owner.entity is MonsterEntity monsterEntity))
		{
			return false;
		}
		if (IsEnemyMonster(monsterEntity))
		{
			if (m_UserToken is EntityAndStrToken entityAndStrToken)
			{
				if (entityAndStrToken.col != null)
				{
					text = ColorUtils.GetColorStr(text, entityAndStrToken.col);
				}
				active = entityAndStrToken.needLvRedImg;
			}
		}
		else
		{
			text = ColorUtils.GetColorStr(text, "FFFFFF");
			isBoss = false;
			active = false;
		}
		if (levelText != null && !string.Equals(levelText.text, text, StringComparison.Ordinal))
		{
			levelText.text = text;
		}
		if (levelBossImage != null)
		{
			levelBossImage.gameObject.SetActive(isBoss);
		}
		if (levelRedImage != null)
		{
			levelRedImage.gameObject.SetActive(active);
		}
		if (levelBgImage != null)
		{
			levelBgImage.LoadSprite($"Assets/Arts/UI/Icon/BSHud/tex_world_bg_lvguai0{npcType}_s.png");
		}
		int basePetId = monsterEntity.data.config.GetBasePetId();
		RefreshCircleProgress(basePetId);
		m_LastBasePetId = basePetId;
		m_CircleProgressRefreshTimer = 0.5f;
		return true;
	}
}
