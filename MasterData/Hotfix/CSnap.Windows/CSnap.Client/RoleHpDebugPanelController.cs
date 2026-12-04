using System.Text;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class RoleHpDebugPanelController : APanelController
{
	private MonoRoleHpDebugPanelController monoData;

	private StringBuilder _sb = new StringBuilder();

	private IMatcher _matcher;

	protected override void OnOpen()
	{
		_matcher = Matcher.AllOfTags(1001);
		AddUpdate(4);
	}

	protected override void OnClose()
	{
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity two = PawnUtil.LocalPlayerEntity(world);
		_sb.Clear();
		_sb.Append("角色血量信息:\n");
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(_matcher);
		foreach (Entity entity in entities)
		{
			bool flag = TeamUtils.IsTeamMate(entity, two);
			string text = string.Empty;
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent>();
			if (component != null && world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.DataMap.TryGetValue((int)component.m_PlayerRoleId, out var value))
			{
				text = value.Codename;
			}
			float originPropertyValue = PropertyUtils.GetOriginPropertyValue(world, entity.ID, EPropertyEnum.MaxHealth);
			float finalPropertyValue = PropertyUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MaxHealth);
			float finalPropertyValue2 = PropertyUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.Health);
			float originPropertyValue2 = PropertyUtils.GetOriginPropertyValue(world, entity.ID, EPropertyEnum.MaxArmor);
			float finalPropertyValue3 = PropertyUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MaxArmor);
			float finalPropertyValue4 = PropertyUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.Armor);
			_sb.Append(string.Format("{0} {1} {2} 基础HpMax:{3:F2} HpMax:{4:F2} Hp:{5:F2} | 基础护甲max:{6:F2} 护甲Max:{7:F2} 护甲:{8:F2}\n", entity.ID, flag ? "队友" : "敌人", text, originPropertyValue, finalPropertyValue, finalPropertyValue2, originPropertyValue2, finalPropertyValue3, finalPropertyValue4));
		}
		monoData.txtHpInfo.SetText(_sb.ToString());
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleHpDebugPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
