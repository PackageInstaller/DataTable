using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Framework.Data;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_Dungeon : DataBase
{
	public const int EclipseDungeonIdStart = 8100000;

	private List<int> _dungeonWeak;

	public int ID;

	public string _name;

	public string _desc;

	public int typeTitle;

	public string mainLineIcon;

	public int subType;

	public int group;

	public string _env;

	public int timeStandard;

	public string dungeonDamageResist;

	public int worldId;

	public int skipSuccessPose;

	public string showStartDrama;

	public string showPlayerRoleStageAnim;

	public float showSuccessInterval;

	public float showFailInterval;

	public string showEndDrama;

	public int canRespawn;

	public int canAssist;

	public int canNext;

	public int autoNext;

	public int canQuit;

	public int respawnNum;

	public int respawnId;

	public string endCondition;

	public string winCondition;

	public string loseCondition;

	public string DungeonControlBehavior;

	public int CanAttMonNum;

	public float CanAttGroupInterval;

	public float CanAttMonInterval;

	public float CanInvokeCounterAttackCD;

	public int lockNumber;

	public string lockUserCharId;

	public string lockVirtualCharId;

	public string forbidCharId;

	public string optionalVirtualCharId;

	public string endNotifySec;

	public string failGoto;

	public int recommendAttributePlayerLevelDecresse;

	public string recommendAttribute;

	public int forcemonsterlevel;

	public int recommendAttributeBuffGroup;

	public int recommendPlayerLevel;

	public string recommendIntensity;

	public string monstGroup;

	public string _winConditionDesc;

	public string startBuffGroupPlayer;

	public string startBuffGroupMonster;

	public int randomNpcId;

	public int randomNpcChance;

	public string _passTips;

	public bool IsEclipseDungeon
	{
		get
		{
			if (subType != 22)
			{
				return ID > 8100000;
			}
			return true;
		}
	}

	public List<int> DungeonWeak
	{
		get
		{
			if (_dungeonWeak == null)
			{
				_dungeonWeak = dungeonDamageResist.ParseIntFromStr_noCache();
			}
			return _dungeonWeak;
		}
	}

	public List<int> DungeonWeak_clone => dungeonDamageResist.ParseIntFromStr_noCache();

	public string GetRecommendIntensity
	{
		get
		{
			if (Singleton<HoldUpManager>.Get().IsDungeonIsHoldUp(ID) && Singleton<PlayerManager>.Get().Master != null)
			{
				int level = Singleton<PlayerManager>.Get().Master.Level;
				GameData_HoldUpRecommend data = Singleton<DataHub>.Get().GetData<GameData_HoldUpRecommend>(level);
				if (data != null)
				{
					return data.recommendIntensity;
				}
			}
			return recommendIntensity;
		}
	}

	public int GetRecommendPlayerLevel
	{
		get
		{
			if (Singleton<HoldUpManager>.Get().IsDungeonIsHoldUp(ID) && Singleton<PlayerManager>.Get().Master != null)
			{
				int level = Singleton<PlayerManager>.Get().Master.Level;
				GameData_HoldUpRecommend data = Singleton<DataHub>.Get().GetData<GameData_HoldUpRecommend>(level);
				if (data != null)
				{
					return data.recommendPlayerLevel;
				}
			}
			return recommendPlayerLevel;
		}
	}

	public string name => Localization.Get(_name) ?? string.Empty;

	public string desc => Localization.Get(_desc) ?? string.Empty;

	public string env => Localization.Get(_env) ?? string.Empty;

	public string winConditionDesc => Localization.Get(_winConditionDesc) ?? string.Empty;

	public string passTips => Localization.Get(_passTips) ?? string.Empty;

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
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_name = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_desc = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		typeTitle = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		mainLineIcon = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		subType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		group = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		_env = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		timeStandard = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		dungeonDamageResist = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 4);
		worldId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		skipSuccessPose = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		showStartDrama = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		showPlayerRoleStageAnim = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 4);
		showSuccessInterval = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		showFailInterval = BitConverter.ToSingle(array2, 0);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		showEndDrama = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array2, 0, 4);
		canRespawn = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		canAssist = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		canNext = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		autoNext = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		canQuit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		respawnNum = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		respawnId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		endCondition = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array, 0, 2);
		short num10 = BitConverter.ToInt16(array, 0);
		byte[] array12 = new byte[num10 * 2];
		s.Read(array12, 0, num10 * 2);
		winCondition = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array, 0, 2);
		short num11 = BitConverter.ToInt16(array, 0);
		byte[] array13 = new byte[num11 * 2];
		s.Read(array13, 0, num11 * 2);
		loseCondition = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array, 0, 2);
		short num12 = BitConverter.ToInt16(array, 0);
		byte[] array14 = new byte[num12 * 2];
		s.Read(array14, 0, num12 * 2);
		DungeonControlBehavior = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array2, 0, 4);
		CanAttMonNum = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		CanAttGroupInterval = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		CanAttMonInterval = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		CanInvokeCounterAttackCD = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		lockNumber = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num13 = BitConverter.ToInt16(array, 0);
		byte[] array15 = new byte[num13 * 2];
		s.Read(array15, 0, num13 * 2);
		lockUserCharId = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array, 0, 2);
		short num14 = BitConverter.ToInt16(array, 0);
		byte[] array16 = new byte[num14 * 2];
		s.Read(array16, 0, num14 * 2);
		lockVirtualCharId = Encoding.GetEncoding("unicode").GetString(array16, 0, array16.Length);
		s.Read(array, 0, 2);
		short num15 = BitConverter.ToInt16(array, 0);
		byte[] array17 = new byte[num15 * 2];
		s.Read(array17, 0, num15 * 2);
		forbidCharId = Encoding.GetEncoding("unicode").GetString(array17, 0, array17.Length);
		s.Read(array, 0, 2);
		short num16 = BitConverter.ToInt16(array, 0);
		byte[] array18 = new byte[num16 * 2];
		s.Read(array18, 0, num16 * 2);
		optionalVirtualCharId = Encoding.GetEncoding("unicode").GetString(array18, 0, array18.Length);
		s.Read(array, 0, 2);
		short num17 = BitConverter.ToInt16(array, 0);
		byte[] array19 = new byte[num17 * 2];
		s.Read(array19, 0, num17 * 2);
		endNotifySec = Encoding.GetEncoding("unicode").GetString(array19, 0, array19.Length);
		s.Read(array, 0, 2);
		short num18 = BitConverter.ToInt16(array, 0);
		byte[] array20 = new byte[num18 * 2];
		s.Read(array20, 0, num18 * 2);
		failGoto = Encoding.GetEncoding("unicode").GetString(array20, 0, array20.Length);
		s.Read(array2, 0, 4);
		recommendAttributePlayerLevelDecresse = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num19 = BitConverter.ToInt16(array, 0);
		byte[] array21 = new byte[num19 * 2];
		s.Read(array21, 0, num19 * 2);
		recommendAttribute = Encoding.GetEncoding("unicode").GetString(array21, 0, array21.Length);
		s.Read(array2, 0, 4);
		forcemonsterlevel = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		recommendAttributeBuffGroup = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		recommendPlayerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num20 = BitConverter.ToInt16(array, 0);
		byte[] array22 = new byte[num20 * 2];
		s.Read(array22, 0, num20 * 2);
		recommendIntensity = Encoding.GetEncoding("unicode").GetString(array22, 0, array22.Length);
		s.Read(array, 0, 2);
		short num21 = BitConverter.ToInt16(array, 0);
		byte[] array23 = new byte[num21 * 2];
		s.Read(array23, 0, num21 * 2);
		monstGroup = Encoding.GetEncoding("unicode").GetString(array23, 0, array23.Length);
		s.Read(array, 0, 2);
		short num22 = BitConverter.ToInt16(array, 0);
		byte[] array24 = new byte[num22 * 2];
		s.Read(array24, 0, num22 * 2);
		_winConditionDesc = Encoding.GetEncoding("unicode").GetString(array24, 0, array24.Length);
		s.Read(array, 0, 2);
		short num23 = BitConverter.ToInt16(array, 0);
		byte[] array25 = new byte[num23 * 2];
		s.Read(array25, 0, num23 * 2);
		startBuffGroupPlayer = Encoding.GetEncoding("unicode").GetString(array25, 0, array25.Length);
		s.Read(array, 0, 2);
		short num24 = BitConverter.ToInt16(array, 0);
		byte[] array26 = new byte[num24 * 2];
		s.Read(array26, 0, num24 * 2);
		startBuffGroupMonster = Encoding.GetEncoding("unicode").GetString(array26, 0, array26.Length);
		s.Read(array2, 0, 4);
		randomNpcId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		randomNpcChance = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num25 = BitConverter.ToInt16(array, 0);
		byte[] array27 = new byte[num25 * 2];
		s.Read(array27, 0, num25 * 2);
		_passTips = Encoding.GetEncoding("unicode").GetString(array27, 0, array27.Length);
	}
}
