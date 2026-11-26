using System;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattleBossHp_CatchPoint : UIModule
{
	protected const string CONCLUDE_STAR_RECT = "concludeStarRect";

	protected const string ICON_RECT = "iconRect";

	protected RectTransform m_concludeStarRect;

	protected RectTransform m_iconRect;

	private Animation m_Ani;

	private const string AnimaitonIn = "anim_battlestarlink_capturepet_hp_tips_in";

	private const string AnimaitonIdle = "anim_battlestarlink_capturepet_hp_tips_idle";

	private const string AnimaitonCatch = "anim_battlestarlink_capturepet_hp_tips_catch";

	private int m_PlayedAni;

	private bool m_isCatchTriggered;

	public override void BindComponent()
	{
		base.BindComponent();
		m_concludeStarRect = bind.GetComponent<RectTransform>("concludeStarRect");
		m_iconRect = bind.GetComponent<RectTransform>("iconRect");
	}

	public override void Created()
	{
		m_Ani = gameObject.GetComponent<Animation>();
	}

	public async void LocateStarPosition(float aniLength, EntityHandle entityHandle)
	{
		try
		{
			gameObject.SetActive(value: false);
			await UniTask.Delay((int)aniLength * 1000);
			LocateStarPosition(entityHandle);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void LocateStarPosition(EntityHandle entityHandle)
	{
		if (!PetCatchManager.IsCurrentScenePetCatchAllowed())
		{
			gameObject.SetActive(value: false);
			return;
		}
		MonsterData monsterData = entityHandle?.GetEntity<MonsterEntity>()?.data;
		if (monsterData != null && monsterData.NotCanBePetcatchType())
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			if (!(gameObject != null) || !(m_concludeStarRect != null))
			{
				return;
			}
			if (monsterData != null && monsterData.config.catchHp > 0)
			{
				float value = (float)monsterData.config.catchHp / 10000f;
				value = Math.Clamp(value, 0f, 1f);
				AliveProperty aliveProperty = monsterData.aliveProperty;
				float num = monsterData.GetTotalMaxHp() * value;
				float remainingPhaseTotalHp = monsterData.GetRemainingPhaseTotalHp(aliveProperty.hpIndex);
				float num2 = aliveProperty.maxHp;
				if (num > remainingPhaseTotalHp && num <= remainingPhaseTotalHp + num2)
				{
					float num3 = num - remainingPhaseTotalHp;
					float num4 = ((num2 > 0f) ? (num3 / num2) : 1f);
					gameObject.SetActive(value: true);
					BattleGuideManager.AddGuide(2019, "1");
					float x = ((RectTransform)gameObject.transform).rect.width * (num4 - 0.5f);
					m_concludeStarRect.localPosition = new Vector3(x, m_concludeStarRect.localPosition.y, 0f);
					m_iconRect.localPosition = new Vector3(x, m_iconRect.localPosition.y, 0f);
					PlayAniIn2Idle().Forget();
					return;
				}
			}
			gameObject.SetActive(value: false);
		}
	}

	private async UniTaskVoid PlayAniIn2Idle()
	{
		m_PlayedAni = 0;
		m_isCatchTriggered = false;
		if (gameObject != null && gameObject.activeInHierarchy)
		{
			float length = m_Ani.GetClip("anim_battlestarlink_capturepet_hp_tips_in").length;
			PlayAni("anim_battlestarlink_capturepet_hp_tips_in");
			await UniTask.Delay((int)(length * 1000f));
			PlayAni("anim_battlestarlink_capturepet_hp_tips_idle");
		}
	}

	private void PlayAni(string aniName)
	{
		if (gameObject != null && gameObject.activeInHierarchy)
		{
			m_PlayedAni++;
			m_Ani.Play(aniName);
		}
	}

	public void CheckCatch(EntityHandle entityHandle)
	{
		if (m_PlayedAni < 2 || !(gameObject != null) || !gameObject.activeInHierarchy)
		{
			return;
		}
		MonsterData monsterData = entityHandle?.GetEntity<MonsterEntity>()?.data;
		if (monsterData == null)
		{
			return;
		}
		float num = (float)monsterData.config.catchHp / 10000f;
		if (!(num > 0f))
		{
			return;
		}
		float totalHp = monsterData.GetTotalHp();
		float totalMaxHp = monsterData.GetTotalMaxHp();
		if (totalHp == 0f || totalMaxHp == 0f)
		{
			return;
		}
		if (totalHp / totalMaxHp <= num)
		{
			if (!m_isCatchTriggered)
			{
				m_isCatchTriggered = true;
				PlayAni("anim_battlestarlink_capturepet_hp_tips_catch");
			}
		}
		else if (m_isCatchTriggered)
		{
			PlayAniIn2Idle().Forget();
		}
	}
}
