using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class InjectData
{
	[Serializable]
	public class EnemyFormationData
	{
		public int formationId;

		public int overrideTag;

		public int level;
	}

	[Serializable]
	public class SkillInfo
	{
		public int skillId;

		public int level;

		public int skillSlot;

		public int type;

		public SkillInfo Clone()
		{
			return new SkillInfo
			{
				skillId = skillId,
				level = level,
				skillSlot = skillSlot,
				type = type
			};
		}
	}

	[Serializable]
	public class SoldierFormationData
	{
		public int id;

		public int pos;

		public int count;

		public int lv;

		public List<FightAttr> attrs;
	}

	[Serializable]
	public class FightAttr
	{
		public int id;

		public int value;
	}

	[Serializable]
	public class WeaponData
	{
		public int weaponId;

		public List<FightAttr> attrs = new List<FightAttr>();

		public Dictionary<int, int> weaponSkills = new Dictionary<int, int>();

		public int pos;

		public int wguid;

		public int lv;

		public int advance;
	}

	[Serializable]
	public class OrnamentInfo
	{
		public int id;

		public List<FightAttr> attrs = new List<FightAttr>();
	}

	[Serializable]
	public class PetData
	{
		public string name;

		public int petId;

		public int level;

		public int rank;

		public Dictionary<int, int> skillIdDict = new Dictionary<int, int>();

		public List<AttrInfo> attrs = new List<AttrInfo>();

		public List<SkillInfo> inherentSkills = new List<SkillInfo>();

		public List<SkillInfo> geneSkills = new List<SkillInfo>();

		public List<SkillInfo> mountSkills = new List<SkillInfo>();

		public int specialParam;

		public int colorParam;

		public bool flashParam;

		public int starColorId;

		public int wearSkinId;

		public int enemyType = 3;
	}

	[Serializable]
	public class VehicleData
	{
		public List<AttrInfo> attrs = new List<AttrInfo>();
	}

	[Serializable]
	public class ChampionFormationData
	{
		public int guid;

		public int championId;

		public int championInnerPos;

		public int championPos;

		public int championLv;

		public int championStar;

		public int championRarity;

		public int championRank;

		[NonSerialized]
		public AnimatorConfig championAnimatorConfig;

		public int hp;

		public int sp;

		public WeaponData weaponData;

		public List<OrnamentInfo> ornaments = new List<OrnamentInfo>();

		public List<AttrInfo> attrs = new List<AttrInfo>();

		public List<SkillInfo> skillLevel = new List<SkillInfo>();

		public List<SkillInfo> kiBoSkillLevel = new List<SkillInfo>();

		public List<SkillInfo> popperPartySkillLevel = new List<SkillInfo>();

		public int aiId;

		public List<int> ornamentSkills = new List<int>();

		public PetData petData;

		public ulong serviceID;

		public uint PlayerID;

		public EPlayerNetworkState playerNetworkState;

		public SceneMode onlineMode;

		public bool isAiControl;

		public int customPreloadStateId;

		public StateModeTypeMask stateModeTypeMask;

		public bool isPhantomHero;

		public ECreateModule createModule;
	}

	[Serializable]
	public class PlayerFormationData
	{
		public int control;

		public int playerIndex;

		public int index;

		public bool isMaster;

		public MyDictionary<int, ChampionFormationData> championFormationDatas = new MyDictionary<int, ChampionFormationData>();

		public List<SoldierFormationData> soldierFormationDataList = new List<SoldierFormationData>();
	}

	[Serializable]
	public class CustomFormationData
	{
		public int entityType;

		public int configID;

		public MyVector3 position;

		public List<MyVector3> soldiersPosition = new List<MyVector3>();
	}

	public MyDictionary<int, PlayerFormationData> playerDataMap = new MyDictionary<int, PlayerFormationData>();

	public List<EnemyFormationData> enemyFormationData = new List<EnemyFormationData>();

	public List<CustomFormationData> extraFormationData = new List<CustomFormationData>();

	public int mainPlayerGUID;

	public int battleId;

	public int win;

	public bool isTeamBattle;

	public bool isNeedManualLoadScene;

	public string softCameraSetParam;
}
