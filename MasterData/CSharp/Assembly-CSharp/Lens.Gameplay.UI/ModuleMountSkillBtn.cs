using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMountSkillBtn : UIModule
{
	protected class Const
	{
		public static string txt_skillCd = "txt_skillCd";

		public static string fill_maskSkill = "fill_maskSkill";

		public static string img_skill = "img_skill";
	}

	private const string TXT_SKILL_CD = "txt_skillCd";

	private const string FILL_MASK_SKILL = "fill_maskSkill";

	private const string GO_SKILL_CD = "go_skillCd";

	private const string GO_SKILL_READY = "go_skillReady";

	private const string IMG_SKILL = "img_skill";

	private TimerComponent _timer;

	private int _skillType = -1;

	private GameObject _goCD;

	private GameObject _goReady;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_goCD = bind.Get<GameObject>("go_skillCd");
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			_goReady = bind.Get<GameObject>("go_skillReady");
		}
	}

	public override void OnOpen()
	{
		RefreshMountSkillIcon();
		_timer.AddTimer("ModuleMountSkillBtn", SetTime);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
	}

	public override void OnShow()
	{
		RefreshMountSkillIcon();
		base.OnShow();
	}

	public void InitSkillType(int skillType)
	{
		_skillType = skillType;
	}

	private void RefreshMountSkillIcon()
	{
		if (_skillType <= 0)
		{
			return;
		}
		EntityHandle entityHandle = AzurWorld.playerMgr.myPlayerData.GetHeroEntity()?.GetEntity<HeroEntity>()?.data.mountPetEntity;
		if (entityHandle != null && entityHandle.IsValid())
		{
			SkillProperty.Skill skill = entityHandle.GetEntity<MountEntity>()?.data?.skillProperty?.GetSkillBySlot(_skillType);
			if (skill != null)
			{
				TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skill.id);
				bind.SetString(Const.img_skill, data.battleSkillIcon[0]);
			}
		}
	}

	private void ToggleShowSkillIcon(bool flag)
	{
		gameObject.SetActive(flag);
	}

	private void SetTime(float deltaTime)
	{
		if (_skillType <= 0)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = (controllingEntity.entity as AliveEntity).data.skillProperty.GetSkillBySlot(_skillType);
		if (skillBySlot == null)
		{
			return;
		}
		if (!skillBySlot.coolDown.Ready())
		{
			if (_goReady != null)
			{
				_goReady.SetActive(value: false);
			}
			_goCD.ActiveTrans(isActive: true);
			float num = MyFloatUtility.GetFloat(skillBySlot.coolDown.coolTime);
			float num2 = MyFloatUtility.GetFloat(skillBySlot.coolDown.coolDown);
			bind.SetString(Const.txt_skillCd, math.round(num).ToString());
			bind.SetFloat(Const.fill_maskSkill, num / num2);
		}
		else
		{
			if (_goReady != null)
			{
				_goReady.SetActive(value: true);
			}
			_goCD.ActiveTrans(isActive: false);
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshMountSkillIcon();
	}

	private void OnMountStateChange(BaseEventArgs arg)
	{
		RefreshMountSkillIcon();
	}

	public override void OnClose()
	{
		_timer.RemoveTimer("ModuleMountSkillBtn");
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
	}
}
