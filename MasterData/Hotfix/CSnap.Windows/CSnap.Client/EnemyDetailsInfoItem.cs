using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.AI;

namespace CSnap.Client;

public class EnemyDetailsInfoItem : AUIItemView
{
	private MonoEnemyDetailsInfoItem monoData;

	private RectTransform rectTransform;

	private int _screenEdgeMargin = 50;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoEnemyDetailsInfoItem>();
		}
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
	}

	protected override void OnClear()
	{
	}

	public void Refresh(RectTransform sourceTrans, int enemyId)
	{
		AdjustPositionToFitScreen(sourceTrans);
		RefreshEnemyTip(enemyId);
	}

	private void RefreshEnemyTip(int enemyId)
	{
		EnemyData enemyData = default;
		enemyData.id = enemyId;
		enemyData.monsterInsCfg = PbConfigManager.GetTables().TbMonsterInstance.Get(enemyData.id);
		if (enemyData.monsterInsCfg == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in enemyData.monsterInsCfg.MonsterIcon.get_Item(0))
		{
			enemyData.iconCfg = PbConfigManager.GetTables().TBIcon.Get(item.Key);
			if (enemyData.iconCfg == null)
			{
				return;
			}
			enemyData.isSmall = item.Value == 1;
		}
		monoData.txtEnemyName.SetText((uint)enemyData.monsterInsCfg.DetailTitleA);
		UIUtils.SetImageAsync(enemyData.iconCfg.Id, monoData.imgHead);
		ulong num = 0uL;
		if (enemyData.monsterInsCfg.LevelType == LevelType.Boss)
		{
			num = 43009uL;
		}
		else if (enemyData.monsterInsCfg.LevelType == LevelType.Elite)
		{
			num = 43008uL;
		}
		bool flag = num != 0;
		UIUtils.SetActive(monoData.imgEnemyIcon.gameObject, flag);
		UIUtils.SetActive(monoData.txtTag.gameObject, flag);
		if (flag)
		{
			monoData.txtTag.SetText(num);
		}
		monoData.txtSkillTips.SetText((ulong)enemyData.monsterInsCfg.DetailContentA);
		monoData.txtSkillDetailTips.SetText((ulong)enemyData.monsterInsCfg.DetailContentB);
	}

	private void AdjustPositionToFitScreen(RectTransform sourceTrans)
	{
		Camera uICamera = MonoSingleton<UIViewManager>.Instance.GetUICamera();
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(uICamera, sourceTrans.position);
		float x = vector.x + sourceTrans.rect.width / 2f + rectTransform.rect.width / 2f;
		float y = vector.y + sourceTrans.rect.height / 2f - rectTransform.rect.height / 2f;
		Vector2 vector2 = new Vector3(x, y, 0f);
		_ = Screen.width;
		_ = Screen.height;
		Vector2 vector3 = new Vector2(Screen.width, Screen.height);
		float x2 = Mathf.Clamp(min: rectTransform.rect.width / 2f + (float)_screenEdgeMargin, max: vector3.x - rectTransform.rect.width / 2f - (float)_screenEdgeMargin, value: vector2.x);
		float min = rectTransform.rect.height / 2f + (float)_screenEdgeMargin;
		float max = vector3.y - rectTransform.rect.height / 2f - (float)_screenEdgeMargin;
		float y2 = Mathf.Clamp(vector2.y, min, max);
		RectTransformUtility.ScreenPointToWorldPointInRectangle(transform.parent.GetComponent<RectTransform>(), new Vector2(x2, y2), uICamera, out var worldPoint);
		rectTransform.position = worldPoint;
	}
}
