using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSkill
{
	private string _Icon_fullPath;

	private string _CommonHitEffect_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string EffectText { get; private set; }

	public int UnlockHeroLevel { get; private set; }

	public string Icon { get; private set; }

	public IReadOnlyList<int> SkillTag { get; private set; }

	public int SkillType { get; private set; }

	public int SkillSlot { get; private set; }

	public int SkillSlotPriiority { get; private set; }

	public string ResName { get; private set; }

	public string HitEffect { get; private set; }

	public string CommonHitEffect { get; private set; }

	public int HitAudio { get; private set; }

	public int AISelectGroup { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> AISelectByGroup { get; private set; }

	public string Indicator { get; private set; }

	public bool IsLockTarget { get; private set; }

	public bool Passive { get; private set; }

	public int InitialCoolDown { get; private set; }

	public IReadOnlyList<int> CoolDown { get; private set; }

	public int ForceTrigger { get; private set; }

	public int MaxRoundCount { get; private set; }

	public int BattleSkillCount { get; private set; }

	public int MaxTurnCount { get; private set; }

	public int MaxSkillCount { get; private set; }

	public int ElementType { get; private set; }

	public int WeaknessHit { get; private set; }

	public int SPCost { get; private set; }

	public int CostLimit { get; private set; }

	public int CameraType { get; private set; }

	public int VibrationType { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_Skill/" + Icon);

	public string CommonHitEffect_fullPath => _CommonHitEffect_fullPath ?? (_CommonHitEffect_fullPath = "Res/03_Prefabs/Effect/BattleCommon_Effect/" + CommonHitEffect + ".prefab");

	private CfgSkill(ByteBuf _buf, _TbCommonSkill _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		EffectText = TableCenter.GetI18NText(_buf.ReadInt());
		UnlockHeroLevel = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		SkillTag = _commonData._field1.get_Item(index2);
		SkillType = _buf.ReadInt();
		SkillSlot = _buf.ReadInt();
		SkillSlotPriiority = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		ResName = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		HitEffect = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		CommonHitEffect = _commonData._field4.get_Item(index5);
		HitAudio = _buf.ReadInt();
		AISelectGroup = _buf.ReadInt();
		int index6 = _buf.ReadInt() - 1;
		AISelectByGroup = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		Indicator = _commonData._field6.get_Item(index7);
		IsLockTarget = _buf.ReadBool();
		Passive = _buf.ReadBool();
		InitialCoolDown = _buf.ReadInt();
		int index8 = _buf.ReadInt() - 1;
		CoolDown = _commonData._field7.get_Item(index8);
		ForceTrigger = _buf.ReadInt();
		MaxRoundCount = _buf.ReadInt();
		BattleSkillCount = _buf.ReadInt();
		MaxTurnCount = _buf.ReadInt();
		MaxSkillCount = _buf.ReadInt();
		ElementType = _buf.ReadInt();
		WeaknessHit = _buf.ReadInt();
		SPCost = _buf.ReadInt();
		CostLimit = _buf.ReadInt();
		CameraType = _buf.ReadInt();
		VibrationType = _buf.ReadInt();
	}

	internal static CfgSkill DeserializeCfgSkill(ByteBuf _buf, _TbCommonSkill _commonData)
	{
		return new CfgSkill(_buf, _commonData);
	}
}
