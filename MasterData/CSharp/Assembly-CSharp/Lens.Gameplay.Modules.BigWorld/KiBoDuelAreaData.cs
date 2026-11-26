using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Pathfinding;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoDuelAreaData
{
	private Vector3 m_defaultPos;

	private float m_defaultLenght = 20f;

	public Vector3 centerPos;

	public Vector3 scale = Vector3.one;

	public Vector3[] vertices;

	public ECampType ownerCamp;

	public ECampType occupyingCamp;

	public bool isOccupied;

	public float percent;

	public EffectPool.EffectHandleRef areaEffect;

	private int progressBarHudUuid;

	private Vector3 m_Dir;

	private Vector3 m_Scale;

	private static readonly Dictionary<ECampType, string> m_areaEffectMediaPackDict = new Dictionary<ECampType, string>
	{
		{
			ECampType.Neutrality,
			"pre_level_qibobattle_range_1"
		},
		{
			ECampType.Blue,
			"pre_level_qibobattle_range_2"
		},
		{
			ECampType.Red,
			"pre_level_qibobattle_range_3"
		}
	};

	public KiBoDuelAreaData(Vector3 pos, Vector3 dir, float scaleZ, List<Vector3> vList, float neuAreaLen)
	{
		m_areaEffectMediaPackDict.set_Item(ECampType.Neutrality, "pre_level_qibobattle_range_1");
		m_areaEffectMediaPackDict.set_Item(KiboDuelDefine.SelfCamp, "pre_level_qibobattle_range_2");
		m_areaEffectMediaPackDict.set_Item(KiboDuelDefine.EnemyCamp, "pre_level_qibobattle_range_3");
		m_defaultPos = pos;
		m_Dir = dir;
		centerPos = pos;
		m_Scale = new Vector3(neuAreaLen, 1f, scaleZ);
		vertices = vList.ToArray();
		Reset();
	}

	private void Reset()
	{
		ownerCamp = ECampType.Neutrality;
		occupyingCamp = ECampType.Neutrality;
		percent = 0.5f;
		isOccupied = false;
	}

	public void InitEffect()
	{
		CreateUI();
		PlayEffect();
	}

	private void PlayEffect()
	{
		if (areaEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(areaEffect);
			areaEffect = default;
		}
		if (m_areaEffectMediaPackDict.TryGetValue(ownerCamp, out var value) && TDMediaPackTable.TryGetVfxPrefab(value, out var vfxPrefab))
		{
			areaEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				e.transform.position = centerPos;
				e.transform.rotation = Quaternion.AngleAxis(90f, Vector3.up) * Quaternion.LookRotation(m_Dir);
				KiboDuelGrid component = e.gameObject.GetComponent<KiboDuelGrid>();
				component.InitParts();
				component.SetOpenDirection(KiboDuelGrid.OpenDirection.None);
				component.SetSize(m_Scale.x, m_Scale.z);
			});
		}
	}

	public void ClearEffect()
	{
		DestroyUI();
		if (areaEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(areaEffect);
			areaEffect = default;
		}
		Reset();
	}

	public void AddPercent(float delta)
	{
		if (occupyingCamp != ECampType.Neutrality)
		{
			AddPercent(occupyingCamp, delta);
		}
	}

	public void AddPercent(ECampType campType, float delta)
	{
		if (campType != ownerCamp || !isOccupied)
		{
			if (campType == KiboDuelDefine.SelfCamp)
			{
				percent += delta;
			}
			else
			{
				percent -= delta;
			}
			SetPercent(campType, percent);
		}
	}

	public void SetPercent(ECampType campType, float per)
	{
		occupyingCamp = campType;
		percent = per;
		if (percent >= 1f || percent <= 0f)
		{
			percent = Mathf.Clamp(percent, 0f, 1f);
			int value = (int)ownerCamp;
			ownerCamp = campType;
			isOccupied = true;
			PlayEffect();
			if (campType == KiboDuelDefine.SelfCamp)
			{
				MediaPackUtility.CustomMediaPackPlay(EntityManager.ControllingEntity, EMediaPackBattleEvent.KiboDuelAreaOccupy);
			}
			else if (campType == KiboDuelDefine.EnemyCamp)
			{
				MediaPackUtility.CustomMediaPackPlay(EntityManager.ControllingEntity, EMediaPackBattleEvent.KiboDuelAreaLose);
			}
			VarList varList = VarList.Get() < (int)campType;
			varList.AddInt(value);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoDuelAreaOccupied, varList);
		}
		else
		{
			isOccupied = false;
		}
		AzurWorld.HUDMgr.RefreshHUD(progressBarHudUuid);
	}

	public bool IsInArea(Vector3 tarPos)
	{
		return Polygon.ContainsPointXZ(vertices, tarPos);
	}

	public void ChangeAreaBounds(List<Vector3> Localbounds = null)
	{
		if (Localbounds != null)
		{
			float num = float.MaxValue;
			float num2 = float.MinValue;
			centerPos = Vector3.zero;
			foreach (Vector3 Localbound in Localbounds)
			{
				centerPos += Localbound;
				if (Localbound.x < num)
				{
					num = Localbound.x;
				}
				if (Localbound.x > num2)
				{
					num2 = Localbound.x;
				}
			}
			centerPos /= (float)Localbounds.Count;
			float x = (num2 - num) / m_defaultLenght;
			scale.x = x;
		}
		else
		{
			centerPos = m_defaultPos;
			scale.x = 1f;
		}
		PlayEffect();
	}

	private void CreateUI()
	{
		KiboDuelAreaToken userToken = new KiboDuelAreaToken
		{
			area = this
		};
		progressBarHudUuid = AzurWorld.HUDMgr.RegisterHud(WorldHudDefine.EWorldHudType.NetuarlAreaBar, centerPos + new Vector3(0f, 2f, 0f), Quaternion.identity, userToken);
	}

	private void DestroyUI()
	{
		AzurWorld.HUDMgr.UnregisterHud(progressBarHudUuid, usePool: false);
		progressBarHudUuid = -1;
	}

	public int GetProgressBarHudUuid()
	{
		return progressBarHudUuid;
	}
}
