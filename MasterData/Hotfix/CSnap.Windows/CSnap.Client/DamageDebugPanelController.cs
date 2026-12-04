using System.Text;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Model;

namespace CSnap.Client;

public class DamageDebugPanelController : APanelController
{
	private MonoDamageDebugPanelController monoData;

	private ModelGMBattle _modelGmBattle;

	private StringBuilder sb = new StringBuilder();

	protected override void OnOpen()
	{
		base.OnOpen();
		_modelGmBattle = ModelFacade4Battle.GetModel<ModelGMBattle>();
		Refresh();
		AddUpdate(4);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_modelGmBattle.BeHurtList.Clear();
		_modelGmBattle.HurtList.Clear();
		_modelGmBattle = null;
		RemoveUpdate();
	}

	protected override void OnShow()
	{
		Refresh();
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		Refresh();
	}

	private void Refresh()
	{
		sb.Clear();
		sb.Append("造成伤害:\n");
		foreach (DamageGMRecord item in _modelGmBattle.HurtList.GetReverseEnumerator())
		{
			StringBuilder stringBuilder = sb;
			float damage = item.damage;
			stringBuilder.Append(damage.ToString("F3")).Append(" ").Append(item.toEntityID)
				.Append((item.toType == EDamageDebugEntityType.Role) ? "角色" : "怪物")
				.Append("\n");
		}
		monoData.txtTo.SetText(sb.ToString());
		sb.Clear();
		sb.Append("收到伤害:\n");
		foreach (DamageGMRecord item2 in _modelGmBattle.BeHurtList.GetReverseEnumerator())
		{
			StringBuilder stringBuilder2 = sb;
			float damage = item2.damage;
			stringBuilder2.Append(damage.ToString("F3")).Append(" ").Append(item2.fromEntityID)
				.Append((item2.fromType == EDamageDebugEntityType.Role) ? "角色" : "怪物")
				.Append("\n");
		}
		monoData.txtFrom.SetText(sb.ToString());
	}

	private void OnDamageInfo(uint from, uint to, float damage)
	{
		if (_modelGmBattle != null)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
			if (from == localRoleEntityId)
			{
				DamageGMRecord damageRecord = GetDamageRecord(world, from, to, damage, localRoleEntityId);
				_modelGmBattle.HurtList.Add(damageRecord);
			}
			if (to == localRoleEntityId)
			{
				DamageGMRecord damageRecord2 = GetDamageRecord(world, from, to, damage, localRoleEntityId);
				_modelGmBattle.BeHurtList.Add(damageRecord2);
			}
		}
	}

	private DamageGMRecord GetDamageRecord(World world, uint from, uint to, float damage, uint localRoleEntityId)
	{
		DamageGMRecord result = new DamageGMRecord
		{
			fromEntityID = from,
			toEntityID = to,
			damage = damage
		};
		Entity entity = world.GetEntity(result.toEntityID);
		if (entity != null && entity.HasTag(1003))
		{
			result.toType = EDamageDebugEntityType.Monster;
			result.toMonsterInstanceId = entity.GetComponent<MonsterInfoComponent, Game>()?.InstanceInfo.Id ?? 0;
		}
		result.IsToHostile = TeamUtils.IsHostile(world, result.toEntityID, localRoleEntityId);
		Entity entity2 = world.GetEntity(result.fromEntityID);
		if (entity2 != null && entity2.HasTag(1003))
		{
			result.fromType = EDamageDebugEntityType.Monster;
			result.fromMonsterInstanceId = entity2.GetComponent<MonsterInfoComponent, Game>()?.InstanceInfo.Id ?? 0;
		}
		result.IsFromHostile = TeamUtils.IsHostile(world, result.fromEntityID, localRoleEntityId);
		return result;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDamageDebugPanelController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<GMDamageDebugSignal>().AddListener(OnDamageInfo);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<GMDamageDebugSignal>().RemoveListener(OnDamageInfo);
	}
}
