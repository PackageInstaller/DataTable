using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_EquipLevelBreak : DataBase
{
	public int ID;

	public int itemId;

	public int levelBreak;

	public int levelLimit;

	public int playerLevel;

	public string useItem;

	public int attack;

	public int hp;

	public int hpBonus;

	public int attackBonus;

	public int defenceBonus;

	public int damageResist;

	public int shieldBreak;

	public int recoverBonus;

	public int healBonus;

	public int defenceIgnore;

	public int defence;

	public int critical;

	public int criticalEffect;

	public int damageBonus;

	public int normalSkillDamageBonus;

	public int holdSkillDamageBonus;

	public int teamSkillDamageBonus;

	public int ougiSkillDamageBonus;

	public int switchSkillDamageBonus;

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
		itemId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		levelBreak = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		levelLimit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		playerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		useItem = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		attack = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hpBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		attackBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defenceBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		damageResist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		shieldBreak = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		recoverBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		healBonus = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defenceIgnore = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defence = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		critical = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		criticalEffect = BitConverter.ToInt32(array2, 0);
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
	}
}
