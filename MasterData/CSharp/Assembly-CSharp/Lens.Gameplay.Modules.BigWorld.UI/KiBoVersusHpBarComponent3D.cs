using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class KiBoVersusHpBarComponent3D : Base3DBarComponent
{
	public Sprite enemyCol;

	public Sprite playerCol;

	public LImage zhuShou;

	public LImage attack;

	public LSlicedImage shortLineImage;

	public LSlicedImage mediumLineImage;

	public RectTransform handleHp;

	public RectTransform handleSp;

	public Animation spAni;

	public string spChargedAniName;

	public GameObject disableSwap;

	public LImage lineCol;

	public LImage lineGlowCol;

	public Sprite enemyLineCol;

	public Sprite playerLineCol;

	public Sprite enemyLineGlowCol;

	public Sprite playerLineGlowCol;

	private const string KIBO_DUEL_HP_DIVIDING_LINE_A = "KIBO_DUEL_HP_DIVIDING_LINE_A";

	private const string KIBO_DUEL_HP_DIVIDING_LINE_B = "KIBO_DUEL_HP_DIVIDING_LINE_B";

	private float m_curMaxHp;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		entity.data.aliveProperty.RegisterSpHpChangeEvent(OnPropertyChange);
		ECampType campType = entity.data.campType;
		Sprite sprite = ((campType == ECampType.Player || campType == KiboDuelDefine.SelfCamp) ? playerCol : enemyCol);
		layer1.sprite = sprite;
		Sprite sprite2 = ((campType == ECampType.Player || campType == KiboDuelDefine.SelfCamp) ? playerLineCol : enemyLineCol);
		lineCol.sprite = sprite2;
		Sprite sprite3 = ((campType == ECampType.Player || campType == KiboDuelDefine.SelfCamp) ? playerLineGlowCol : enemyLineGlowCol);
		lineGlowCol.sprite = sprite3;
		float num = entity.data.aliveProperty.hp / entity.data.aliveProperty.maxHp;
		SetHpHandlePos(num);
		layer1.fillAmount = num;
		layer2.fillAmount = num;
		float num2 = entity.data.aliveProperty.sp / entity.data.aliveProperty.maxSp;
		layer3.fillAmount = num2;
		SetSpHandlePos(num2);
		m_curMaxHp = 0f;
		if (m_aliveEntity.entity is KiBoEntity kiBoEntity)
		{
			zhuShou.enabled = false;
			attack.enabled = false;
			disableSwap.SetActive(!kiBoEntity.data.kiBoCardProperty.canBackCard);
		}
		RefreshHpLine();
		(m_aliveEntity.entity.handler as AliveHandler).skillEventHandler.RegisterSkillStartHandler(OnSkill);
		(m_aliveEntity.entity.handler as AliveHandler).elementEventHandler.RegisterDisableBackToCardEventHandler(OnDisableBackToCard);
	}

	public override void MonoUpdate()
	{
		base.MonoUpdate();
		RefreshHpLine();
	}

	private void RefreshHpLine()
	{
		AliveProperty aliveProperty = (m_aliveEntity.entity.data as AliveData).aliveProperty;
		float maxHp = aliveProperty.maxHp;
		if (!Mathf.Approximately(maxHp, m_curMaxHp))
		{
			m_curMaxHp = maxHp;
			OnValueChange(aliveProperty.hp / aliveProperty.maxHp);
			int num = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_HP_DIVIDING_LINE_A"));
			int num2 = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_HP_DIVIDING_LINE_B"));
			float num3 = num;
			int num4 = 0;
			shortLineImage.gameObject.SetActive(value: true);
			mediumLineImage.gameObject.SetActive(value: true);
			num4 = Mathf.FloorToInt(maxHp / (float)num2);
			int num5 = num2 / num;
			if (num4 >= 2 && num4 <= 9)
			{
				num5 = (10 - num4) / 2 + 1;
			}
			if (num4 > 9)
			{
				shortLineImage.gameObject.SetActive(value: false);
			}
			num3 = (float)num2 / (float)num5;
			float num6 = shortLineImage.rectTransform.rect.width / (maxHp / num3);
			shortLineImage.spacing = num6 - 4f;
			shortLineImage.emptyFrequency = num5;
			mediumLineImage.spacing = num6 * (float)num5 - 4f;
			mediumLineImage.emptyFrequency = 0;
		}
	}

	public override void Release()
	{
		(m_aliveEntity?.entity?.data as AliveData)?.aliveProperty.RemoveSpHpChangeEvent(OnPropertyChange);
		if (m_aliveEntity != null && m_aliveEntity.IsValid() && m_aliveEntity.entity.handler != null)
		{
			(m_aliveEntity.entity.handler as AliveHandler).skillEventHandler.RemoveSkillStartHandle(OnSkill);
			(m_aliveEntity.entity.handler as AliveHandler).elementEventHandler.UnRegisterDisableBackToCardEventHandle(OnDisableBackToCard);
		}
		base.Release();
	}

	private void OnPropertyChange(EAliveSpHpChangeType arg1, int arg2)
	{
		if (gameObject == null)
		{
			MJLog.LogError("hud销毁了但回调没解注册？？", ELogModule.KiboArena);
			return;
		}
		AliveProperty aliveProperty = (m_aliveEntity?.entity?.data as AliveData)?.aliveProperty;
		switch (arg1)
		{
		case EAliveSpHpChangeType.MaxHpChange:
		case EAliveSpHpChangeType.HpChange:
			if (aliveProperty != null)
			{
				float num2 = aliveProperty.hp / aliveProperty.maxHp;
				OnValueChange(num2);
				SetHpHandlePos(num2);
			}
			break;
		case EAliveSpHpChangeType.SpChange:
		case EAliveSpHpChangeType.InitSp:
			if (aliveProperty != null)
			{
				float num = aliveProperty.sp / aliveProperty.maxSp;
				if (layer3 != null)
				{
					layer3.fillAmount = num;
				}
				SetSpHandlePos(num);
			}
			break;
		}
	}

	private void SetHpHandlePos(float per)
	{
		per = Math.Clamp(per, 0f, 1f);
		handleHp.anchorMin = new Vector2(per, 0.5f);
		handleHp.anchorMax = new Vector2(per, 0.5f);
	}

	private void SetSpHandlePos(float per)
	{
		per = Math.Clamp(per, 0f, 1f);
		handleSp.anchorMin = new Vector2(per, 0.5f);
		handleSp.anchorMax = new Vector2(per, 0.5f);
	}

	private void OnSkill(SkillStartInfo info)
	{
		List<int> skillTag = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(info.skillId).skillTag;
		if (skillTag != null && skillTag.Contains(14))
		{
			spAni?.Rewind();
			spAni?.Play(spChargedAniName);
		}
	}

	private void OnDisableBackToCard(bool b)
	{
		disableSwap.SetActive(!b);
	}
}
