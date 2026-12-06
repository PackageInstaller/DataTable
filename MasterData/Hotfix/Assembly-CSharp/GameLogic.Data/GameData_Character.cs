using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_Character : DataBase
{
	public int[] hitAction = new int[9];

	public int ID;

	public int skillGroupId;

	public string _name;

	public string _nameSub;

	public string alias;

	public string desc;

	public string DevelopNotes;

	public int hate;

	public string icon;

	public int model;

	public int type;

	public string story;

	public int noShowHp;

	public int fakeValue;

	public int bossHpBar;

	public int attributeId;

	public int level;

	public int weight;

	public string weakTime;

	public string elementEndure;

	public int toughnessEndure;

	public int toughnessArmorLevel;

	public int toughnessRecover;

	public float toughnessWeakTime;

	public int toughnessAtk;

	public int toughnessDef;

	public string supplyBallTrigger;

	public float AILoopCD;

	public float AIattackCD;

	public float AISupportDodgeCD;

	public string behavior;

	public int attackType;

	public string element_type;

	public int hp;

	public float stamina;

	public int rp;

	public int startRp;

	public int attack;

	public int defence;

	public int critical;

	public int criticalEffect;

	public int shieldPoint;

	public string shieldPointAddAfterBreak;

	public int shieldBreak;

	public int damageResist;

	public int physicResist;

	public int fireResist;

	public int thunderResist;

	public int iceResist;

	public int windResist;

	public int buffFireDamageBonus;

	public int buffThunderDamageBonus;

	public int buffWindDamageBonus;

	public int switchCD;

	public int elementMaster;

	public int elementReactionBonus;

	public int defenceIgnore;

	public int hpBonus;

	public int attackBonus;

	public int defenceBonus;

	public int damageBonus;

	public int normalSkillDamageBonus;

	public int holdSkillDamageBonus;

	public int teamSkillDamageBonus;

	public int ougiSkillDamageBonus;

	public int switchSkillDamageBonus;

	public int physicDamageBonus;

	public int fireDamageBonus;

	public int thunderDamageBonus;

	public int iceDamageBonus;

	public int windDamageBonus;

	public int fireIgnore;

	public int thunderIgnore;

	public int iceIgnore;

	public int windIgnore;

	public int burningResist;

	public int shockingResist;

	public int freezingResist;

	public int blowingResist;

	public int fixingResist;

	public int recoverBonus;

	public int healBonus;

	public int staminaBonus;

	public int rpBonus;

	public int slpBonus;

	public int slpBase;

	public int slpMax;

	public float speedRatio;

	public float collisionRange;

	public float hitRange;

	public float searchRange;

	public int searchAngle;

	public float searchTime;

	public float QTERange;

	public float markPriorRange;

	public int markPriorAngle;

	public float markRange;

	public int markAngle;

	public int replaceAttributeId;

	public string name => Localization.Get(_name) ?? string.Empty;

	public string nameSub => Localization.Get(_nameSub) ?? string.Empty;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		s.Read(array2, 0, 4);
		ID = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		skillGroupId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_name = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_nameSub = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		alias = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		desc = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		DevelopNotes = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 4);
		hate = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		icon = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array2, 0, 4);
		model = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		type = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		story = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 4);
		noShowHp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		fakeValue = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		bossHpBar = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		attributeId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		level = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		weight = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		weakTime = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		elementEndure = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 4);
		toughnessEndure = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		toughnessArmorLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		toughnessRecover = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		toughnessWeakTime = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		toughnessAtk = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		toughnessDef = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num10 = BitConverter.ToInt16(array, 0);
		byte[] array12 = new byte[num10 * 2];
		s.Read(array12, 0, num10 * 2);
		supplyBallTrigger = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array2, 0, 4);
		AILoopCD = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		AIattackCD = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		AISupportDodgeCD = BitConverter.ToSingle(array2, 0);
		s.Read(array, 0, 2);
		short num11 = BitConverter.ToInt16(array, 0);
		byte[] array13 = new byte[num11 * 2];
		s.Read(array13, 0, num11 * 2);
		behavior = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 4);
		attackType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num12 = BitConverter.ToInt16(array, 0);
		byte[] array14 = new byte[num12 * 2];
		s.Read(array14, 0, num12 * 2);
		element_type = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array2, 0, 4);
		hp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		stamina = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		rp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		startRp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		attack = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defence = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		critical = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		criticalEffect = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		shieldPoint = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num13 = BitConverter.ToInt16(array, 0);
		byte[] array15 = new byte[num13 * 2];
		s.Read(array15, 0, num13 * 2);
		shieldPointAddAfterBreak = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array2, 0, 4);
		shieldBreak = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		damageResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		physicResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		fireResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		thunderResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		iceResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		windResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffFireDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffThunderDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffWindDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		switchCD = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		elementMaster = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		elementReactionBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defenceIgnore = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hpBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		attackBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defenceBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		damageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		normalSkillDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		holdSkillDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		teamSkillDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ougiSkillDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		switchSkillDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		physicDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		fireDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		thunderDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		iceDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		windDamageBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		fireIgnore = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		thunderIgnore = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		iceIgnore = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		windIgnore = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		burningResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		shockingResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		freezingResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		blowingResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		fixingResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		recoverBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		healBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		staminaBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		rpBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		slpBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		slpBase = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		slpMax = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		speedRatio = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		collisionRange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		hitRange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		searchRange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		searchAngle = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		searchTime = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		QTERange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[0] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[1] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[2] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[3] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[4] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[5] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[6] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[7] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hitAction[8] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		markPriorRange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		markPriorAngle = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		markRange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		markAngle = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		replaceAttributeId = BitConverter.ToInt32(array2, 0);
	}
}
