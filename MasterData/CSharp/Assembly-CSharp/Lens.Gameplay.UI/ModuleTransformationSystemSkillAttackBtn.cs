using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using Unity.Mathematics;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleTransformationSystemSkillAttackBtn : UIModule
{
	protected class Const
	{
		public static string txt_skillCd = "txt_skillCd";

		public static string fill_maskSkill = "fill_maskSkill";

		public static string go_skillCd = "go_skillCd";
	}

	private TimerComponent _timer;

	private int _skillType = -1;

	private bool _bShowSkillCd;

	private LImage _imgSkillIcon;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		bind.SetBool(Const.go_skillCd, val: false);
		_bShowSkillCd = false;
		_imgSkillIcon = bind.GetComponent<LImage>("img_skillIcon");
	}

	public override void OnOpen()
	{
		SetMainControl();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		LuaShitManager.GetTable("L_ShortCutManager").DoAction("addShortKeyFlag", this, LuaShitManager.LuaConst.Get<LuaTable>("settingType").Get<int>("attack"), LuaShitManager.LuaConst.Get<LuaTable>("AnchorType").Get<int>("Bottom"), gameObject.transform);
	}

	public void SetShow(bool isShow)
	{
		if (isShow)
		{
			_timer.AddTimer("ModuleTransformationSystemSkillAttackBtn", SetTime);
		}
		else if (_timer.FindTimer("ModuleTransformationSystemSkillAttackBtn"))
		{
			_timer.RemoveTimer("ModuleTransformationSystemSkillAttackBtn");
		}
	}

	public void InitSkillType(int skillType)
	{
		_skillType = skillType;
	}

	private void SetTime(float deltaTime)
	{
		if (_skillType <= 0)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || controllingEntity.entity.data.entityType != EEntityType.ControllableEntity)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = (controllingEntity.entity as AliveEntity).data.skillProperty.GetSkillBySlot(_skillType);
		if (skillBySlot == null)
		{
			return;
		}
		if (_bShowSkillCd)
		{
			_bShowSkillCd = false;
			bind.SetBool(Const.go_skillCd, val: false);
		}
		if (!skillBySlot.coolDown.Ready())
		{
			if (!_bShowSkillCd)
			{
				_bShowSkillCd = true;
				bind.SetBool(Const.go_skillCd, val: true);
			}
			float num = MyFloatUtility.GetFloat(skillBySlot.coolDown.coolTime);
			float num2 = MyFloatUtility.GetFloat(skillBySlot.coolDown.coolDown);
			bind.SetString(Const.txt_skillCd, math.round(num).ToString());
			bind.SetFloat(Const.fill_maskSkill, num / num2);
		}
	}

	private void OnSetMainControl(EPlayerEvent id, VarList args)
	{
		SetMainControl();
	}

	private void SetMainControl()
	{
		if (_skillType <= 0)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return;
		}
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.data.entityType != EEntityType.ControllableEntity)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(_skillType);
		if (skillBySlot != null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.id);
			if (data != null && data.icon != null && data.icon.Length != 0)
			{
				string path = data.icon[0];
				_imgSkillIcon.LoadSprite(path);
			}
		}
	}

	public override void OnClose()
	{
		if (_timer.FindTimer("ModuleTransformationSystemSkillAttackBtn"))
		{
			_timer.RemoveTimer("ModuleTransformationSystemSkillAttackBtn");
		}
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		LuaShitManager.GetTable("L_ShortCutManager").DoAction("clearShortKeyFlag", this);
	}
}
