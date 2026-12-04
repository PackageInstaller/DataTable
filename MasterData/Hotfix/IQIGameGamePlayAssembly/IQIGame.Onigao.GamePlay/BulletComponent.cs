using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BulletComponent : TComponent
{
	private class CatapultBullet
	{
		public int curIndex;

		public CatapultSignalConfig config;

		public CatapultResponse resp;
	}

	public UnitView unit;

	private readonly List<Bullet> _bullets = new List<Bullet>();

	private readonly List<Bullet> _remove = new List<Bullet>();

	private CatapultBullet _catapultBullet;

	private bool _disposed;

	protected override void OnDispose()
	{
		_disposed = true;
		unit = null;
		_remove.Clear();
		for (int i = 0; i < _bullets.Count; i++)
		{
			ClassPool.Put(_bullets.get_Item(i));
		}
		_bullets.Clear();
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
		_disposed = false;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_disposed)
		{
			return;
		}
		int count = _bullets.Count;
		try
		{
			for (int i = 0; i < count; i++)
			{
				if (_disposed)
				{
					break;
				}
				Bullet bullet = _bullets.get_Item(i);
				bullet.curTime += deltaTime;
				if (bullet.duration > 0f)
				{
					float num = bullet.curTime / bullet.duration;
					Vector3 position = bullet.path.GetPosition(num);
					Effect effect = Singleton<BattleEffectManager>.Instance.GetEffect(bullet.effect);
					if (effect != null && position.z < 1f)
					{
						effect.targetPos = Vector3.Scale(new Vector3(1f, 1f, Math.Max(0f, bullet.length)), position) * ((!bullet.flyBack) ? 1 : (-1));
						float num2 = Mathf.Lerp(bullet.startScale, bullet.endScale, num);
						effect.targetScale = new Vector3(num2, num2, num2);
					}
					if (position.z >= 1f)
					{
						OnBulletArrive(bullet);
						if (bullet.hitDelay <= 0f)
						{
							OnBulletHit(bullet);
						}
						else
						{
							bullet.hitDelay -= deltaTime;
						}
					}
				}
				else
				{
					OnBulletArrive(bullet);
					OnBulletHit(bullet);
				}
			}
		}
		finally
		{
			for (int j = 0; j < _remove.Count; j++)
			{
				Bullet bullet2 = _remove.get_Item(j);
				if (_bullets.Remove(bullet2))
				{
					ClassPool.Put(bullet2);
				}
			}
			_remove.Clear();
		}
	}

	public void AddBulletToTarget(string effectName, int startDummy, Vector3 startDeviation, Vector3 endDeviation, UnitView targetUnit, int targetDummy, float speed, Action onHit, float hitDelay)
	{
		if (!string.IsNullOrEmpty(effectName))
		{
			BattleViewBindPointComponent component = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
			EffectComponent component2 = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
			Transform bindPoint = component.GetBindPoint(startDummy);
			Bullet item = CreateBulletWithTargetDummy(component2.GetRoleEffectPath(effectName), bindPoint, startDeviation, endDeviation, targetUnit, targetDummy, speed, onHit, hitDelay);
			_bullets.Add(item);
		}
		else
		{
			onHit?.Invoke();
		}
	}

	public void AddBulletToTarget(string effectPath, Transform startTrans, Vector3 startDeviation, Vector3 endDeviation, UnitView targetUnit, int targetDummy, float speed, Action onHit, float hitDelay)
	{
		if (!string.IsNullOrEmpty(effectPath))
		{
			Bullet item = CreateBulletWithTargetDummy(effectPath, startTrans, startDeviation, endDeviation, targetUnit, targetDummy, speed, onHit, hitDelay);
			_bullets.Add(item);
		}
		else
		{
			onHit?.Invoke();
		}
	}

	public void AddBulletToPos(string effectName, int startDummy, Vector3 startDeviation, Vector3 endDeviation, Vector3 targetPos, float speed, Action onHit, float hitDelay)
	{
		if (!string.IsNullOrEmpty(effectName))
		{
			Bullet item = CreateBulletWithTargetPos(effectName, startDummy, startDeviation, endDeviation, targetPos, speed, onHit, hitDelay);
			_bullets.Add(item);
		}
		else
		{
			onHit?.Invoke();
		}
	}

	public void AddCatapultBullet(CatapultResponse resp, CatapultSignalConfig config, int index)
	{
		if (index < 0 || index >= resp.count)
		{
			return;
		}
		CatapultResponse rResp = resp;
		CatapultSignalConfig rParam = config;
		int nIndex = index;
		BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
		BulletSignalConfig bulletSignalConfig;
		if (nIndex < config.bullets.Count)
		{
			bulletSignalConfig = config.bullets.get_Item(nIndex);
		}
		else
		{
			List<BulletSignalConfig> bullets = config.bullets;
			int index2 = bullets.Count - 1;
			bulletSignalConfig = bullets.get_Item(index2);
		}
		int item = resp.Get(nIndex).Item1;
		UnitView targetUnit = data.GetUnit(item);
		string rEffectName = bulletSignalConfig.effect.get_Item(0);
		int count = bulletSignalConfig.effect.Count;
		if (count > 1)
		{
			int index3 = data.random.Range(0, count);
			rEffectName = bulletSignalConfig.effect.get_Item(index3);
		}
		string roleEffectPath = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent).GetRoleEffectPath(rEffectName);
		Transform transform = null;
		if (nIndex > 0)
		{
			int item2 = resp.Get(nIndex - 1).Item1;
			UnitView unitView = data.GetUnit(item2);
			if (unitView != null)
			{
				BattleViewBindPointComponent component = unitView.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
				if (component != null)
				{
					transform = component.GetBindPoint(bulletSignalConfig.startDummy);
				}
			}
		}
		if (!transform)
		{
			transform = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent).GetBindPoint(bulletSignalConfig.startDummy);
		}
		AddBulletToTarget(roleEffectPath, transform, bulletSignalConfig.startShifting, bulletSignalConfig.endShifting, targetUnit, bulletSignalConfig.endDummy, (float)bulletSignalConfig.speed / 1000f, () =>
		{
			AddCatapultBullet(rResp, rParam, nIndex + 1);
			int respGuid = CatapultResponse.GetRespGuid(rResp.respGuid, nIndex);
			Singleton<BattleManager>.Instance.ctrl.queueCtrl.OnWaitComplete(respGuid);
		}, (float)bulletSignalConfig.hitDelay / 1000f);
	}

	private void OnBulletArrive(Bullet bullet)
	{
		if (!bullet.arrived)
		{
			bullet.arrived = true;
			uint effect = bullet.effect;
			bullet.effect = 0u;
			EffectComponent effectComponent = unit?.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
			if (effectComponent != null)
			{
				effectComponent.RemoveEffect(effect);
			}
			else
			{
				Singleton<BattleEffectManager>.Instance.EnterEndStage(effect);
			}
		}
	}

	private void OnBulletHit(Bullet bullet)
	{
		Action onHit = bullet.onHit;
		bullet.onHit = null;
		RemoveBullet(bullet);
		onHit?.Invoke();
	}

	private void RemoveBullet(Bullet bullet)
	{
		_remove.Add(bullet);
	}

	private Bullet CreateBulletWithTargetDummy(string effectPath, Transform startTrans, Vector3 startShifting, Vector3 endShifting, UnitView rTarget, int nTargetDummy, float fSpeed, Action rOnHit, float hitDelay)
	{
		Bullet bullet = ClassPool.Get<Bullet>();
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		EffectComponent component2 = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
		BattleViewBindPointComponent component3 = rTarget.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		Transform bindPoint = component3.GetBindPoint(nTargetDummy);
		Vector3 vector = Vector3.zero;
		if (startShifting != Vector3.zero)
		{
			Quaternion rotation = component.transform.rotation;
			float magnitude = startShifting.magnitude;
			Quaternion quaternion = Quaternion.LookRotation(startShifting.normalized);
			vector = rotation * quaternion * Vector3.forward * magnitude;
		}
		bullet.startPos = startTrans.position + vector;
		bullet.curPos = bullet.startPos;
		bullet.targetPos = bindPoint.position;
		bullet.targetTrans = bindPoint;
		Vector3 vector2 = bullet.targetPos - bullet.startPos;
		if (endShifting != Vector3.zero)
		{
			vector2.y = 0f;
			float magnitude2 = endShifting.magnitude;
			Vector3 vector3 = vector2.normalized * magnitude2;
			bullet.targetPos -= vector3;
			vector2 = bullet.targetPos - bullet.startPos;
		}
		bullet.length = vector2.magnitude;
		bullet.onHit = rOnHit;
		if (vector2 == Vector3.zero)
		{
			vector2 = component.forward;
		}
		bullet.path = new BulletPath_Curve();
		float length = bullet.length;
		bullet.duration = length / fSpeed;
		bullet.hitDelay = hitDelay;
		if (ShouldFlyBack(component.transform.position, bullet.startPos, bullet.targetPos))
		{
			bullet.flyBack = true;
			vector2 = -vector2;
		}
		bullet.effect = component2.AddBulletEffect(effectPath, bullet.startPos, Quaternion.LookRotation(vector2, Vector3.up), component3);
		return bullet;
	}

	private Bullet CreateBulletWithTargetPos(string rEffectName, int nStartDummy, Vector3 startShifting, Vector3 endShifting, Vector3 targetPos, float fSpeed, Action rOnHit, float hitDelay)
	{
		Bullet bullet = ClassPool.Get<Bullet>();
		UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		BattleViewBindPointComponent component2 = unit.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
		EffectComponent component3 = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
		Transform bindPoint = component2.GetBindPoint(nStartDummy);
		Vector3 vector = Vector3.zero;
		if (startShifting != Vector3.zero)
		{
			Quaternion rotation = component.transform.rotation;
			float magnitude = startShifting.magnitude;
			Quaternion quaternion = Quaternion.LookRotation(startShifting.normalized);
			vector = rotation * quaternion * Vector3.forward * magnitude;
		}
		bullet.startPos = bindPoint.position + vector;
		bullet.curPos = bullet.startPos;
		bullet.targetPos = targetPos;
		Vector3 vector2 = bullet.targetPos - bullet.startPos;
		if (endShifting != Vector3.zero)
		{
			vector2.y = 0f;
			float magnitude2 = endShifting.magnitude;
			Vector3 vector3 = vector2.normalized * magnitude2;
			bullet.targetPos -= vector3;
			vector2 = bullet.targetPos - bullet.startPos;
		}
		bullet.length = vector2.magnitude;
		bullet.onHit = rOnHit;
		if (vector2 == Vector3.zero)
		{
			vector2 = component.forward;
		}
		bullet.path = new BulletPath_Curve();
		float length = bullet.length;
		bullet.duration = length / fSpeed;
		bullet.hitDelay = hitDelay;
		if (ShouldFlyBack(component.transform.position, bullet.startPos, bullet.targetPos))
		{
			bullet.flyBack = true;
			vector2 = -vector2;
		}
		bullet.effect = component3.AddBulletEffect(component3.GetRoleEffectPath(rEffectName), bullet.startPos, Quaternion.LookRotation(vector2, Vector3.up));
		return bullet;
	}

	private bool ShouldFlyBack(Vector3 unitPos, Vector3 startPos, Vector3 targetPos)
	{
		Vector3 rhs = targetPos - unitPos;
		Vector3 lhs = targetPos - startPos;
		rhs.y = 0f;
		lhs.y = 0f;
		if (rhs.sqrMagnitude > 0.0001f && lhs.sqrMagnitude > 0.0001f)
		{
			return Vector3.Dot(lhs, rhs) < 0f;
		}
		return false;
	}
}
