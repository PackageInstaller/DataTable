using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class PetCatchHudBase : MonoBehaviour
{
	public LTextMeshProUGUI success;

	public Color greenColor;

	public Color yellowColor;

	public Color redColor;

	public LButton switchBtn;

	private List<int> m_fortuneElementIds;

	protected EntityHandle m_monsterEntity;

	protected void SetInfoAndShowSuccess(EntityHandle monsterEntity)
	{
		m_monsterEntity = monsterEntity;
		ShowSuccess();
	}

	protected void ShowSuccess()
	{
		if (m_monsterEntity == null || !m_monsterEntity.IsValid())
		{
			return;
		}
		if (AzurWorld.PetCatchManagerMgr.GetCatchBallType() == 0)
		{
			if (success != null)
			{
				success.text = "0%";
			}
			return;
		}
		MonsterEntity entity = m_monsterEntity.GetEntity<MonsterEntity>();
		if (!entity.data.catchProperty.CheckLevelCanCatch(entity.data.level))
		{
			return;
		}
		int foodItemBuffFortuneVal = GetFoodItemBuffFortuneVal();
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(AzurWorld.PetCatchManagerMgr.GetCatchBallType());
		float catchSucessPer = entity.data.catchProperty.GetCatchSucessPer(petCatchitem, entity.data, foodItemBuffFortuneVal);
		AzurWorld.PetCatchManagerMgr.CacheMonsterSuccessRate(entity.data.entityId, catchSucessPer);
		if (success != null)
		{
			if (catchSucessPer == 100f)
			{
				success.text = $"{catchSucessPer}%";
			}
			else if (catchSucessPer >= 1f)
			{
				success.text = $"{catchSucessPer:F1}%";
			}
			else
			{
				success.text = $"{catchSucessPer:F2}%";
			}
			BattleConfigData data = BattleConfigManager.Data;
			if (catchSucessPer < (float)data.catchYellowColor)
			{
				success.color = redColor;
			}
			else if (catchSucessPer >= (float)data.catchYellowColor && catchSucessPer < (float)data.catchGreenColor)
			{
				success.color = yellowColor;
			}
			else if (catchSucessPer >= (float)data.catchGreenColor)
			{
				success.color = greenColor;
			}
		}
		OnShowSuccess(catchSucessPer);
	}

	private int GetFoodItemBuffFortuneVal()
	{
		return StarLinkMealUtility.GetFoodItemBuffFortuneVal("STAR_LINK_UI_QUICK_USE_MEAL_LUCKY");
	}

	public List<int> GetFortuneElementIds()
	{
		if (m_fortuneElementIds == null)
		{
			m_fortuneElementIds = StarLinkMealUtility.GetMealBuffElementIds("STAR_LINK_UI_QUICK_USE_MEAL_LUCKY");
		}
		return m_fortuneElementIds;
	}

	protected virtual void OnShowSuccess(float value)
	{
	}

	protected virtual void OnEnable()
	{
		switchBtn.onClick.AddListener(OnSelctMonster);
	}

	protected virtual void OnSelctMonster()
	{
	}

	protected virtual void OnDisable()
	{
		switchBtn.onClick.RemoveListener(OnSelctMonster);
	}
}
