using System.Runtime.CompilerServices;

public class SkillCutinCtrl
{
	private SkillCutinType1 _type1;

	private SkillCutinType2 _type2;

	public static SkillCutinCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return BattleUI.inst.skillCutinCtrl;
		}
	}

	public SkillCutinCtrl()
	{
		Init();
	}

	private void Init()
	{
		_type1 = SkillCutinType1.Create(BattleUI.inst.transform);
		_type2 = SkillCutinType2.Create(BattleUI.inst.transform);
	}

	public void Show(SkillBase skillBase, BaseUnitCtrl caster)
	{
		if (MapCtrl.inst.mapData != null && MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars)
		{
			_type2.Play(skillBase, caster);
		}
		else if (skillBase.SkillCutinType == SkillCutinType.Type1)
		{
			_type1.Play(skillBase, caster);
		}
		else if (skillBase.SkillCutinType == SkillCutinType.Type2)
		{
			_type2.Play(skillBase, caster);
		}
	}
}
