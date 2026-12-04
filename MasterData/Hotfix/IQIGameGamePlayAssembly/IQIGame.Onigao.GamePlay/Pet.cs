using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class Pet : IReusableClass
{
	private CfgPet _cfgData;

	private CfgPetLevel _cfgLevel;

	private CfgPetLevel _cfgMaxLevel;

	private SkillBaseData _skillData;

	public long id { get; private set; }

	public int cid { get; private set; }

	public long createTime { get; private set; }

	protected string name { get; private set; }

	public int level { get; private set; }

	public int exp { get; private set; }

	public bool isLock { get; private set; }

	public List<PetAttribute> randomAttr { get; set; }

	public bool isReleaseSelected { get; set; }

	protected int skillId { get; private set; }

	public CfgPet cfgData
	{
		get
		{
			if (_cfgData == null && cid > 0)
			{
				_cfgData = TableCenter.pet.Get(cid);
			}
			return _cfgData;
		}
	}

	public CfgPetLevel cfgLevel
	{
		get
		{
			if (level > 0 && (_cfgLevel == null || _cfgLevel.Id != level))
			{
				_cfgLevel = TableCenter.petLevel.Get(level);
			}
			return _cfgLevel;
		}
	}

	public CfgPetLevel cfgMaxLevel
	{
		get
		{
			if (_cfgMaxLevel == null && cid > 0)
			{
				CfgPet cfgPet = cfgData;
				_cfgMaxLevel = TableCenter.petLevel.Get(cfgPet.LevelLimit);
			}
			return _cfgMaxLevel;
		}
	}

	public SkillBaseData skillData
	{
		get
		{
			if (_skillData == null && cid > 0)
			{
				_ = cfgData;
				_skillData = SkillBaseData.NewInstance().Sync(skillId, 1);
			}
			return _skillData;
		}
	}

	public HeroData currWearer => GameDataCenter.PlayerData.hero.GetPetWearer(id);

	public uint MaxStore => 1u;

	public void UpdataLockState(bool isLock)
	{
		this.isLock = isLock;
	}

	public void UpdateName(string name)
	{
		this.name = name;
	}

	public string GetName()
	{
		string text = name;
		if (string.IsNullOrEmpty(text))
		{
			text = cfgData.Name;
		}
		return text;
	}

	public bool CanMerge()
	{
		if (!isLock)
		{
			return currWearer == null;
		}
		return false;
	}

	public Pet Sync(PetPOD pod)
	{
		id = pod.id;
		cid = pod.cid;
		createTime = pod.createTime;
		name = pod.name;
		level = pod.level;
		exp = pod.exp;
		isLock = pod.isLock;
		skillId = pod.skillId;
		if (randomAttr != null)
		{
			foreach (PetAttribute item in randomAttr)
			{
				ClassPool<PetAttribute>.Put(item);
			}
			ListPool<PetAttribute>.Put(randomAttr);
			randomAttr = null;
		}
		randomAttr = ListPool<PetAttribute>.Get();
		for (int i = 0; i < pod.randomAttr.Count; i++)
		{
			PetAttrPOD petAttrPOD = pod.randomAttr.get_Item(i);
			PetAttribute petAttribute = ClassPool<PetAttribute>.Get();
			petAttribute.Sync(id, petAttrPOD.attrId, petAttrPOD.attrValue, petAttrPOD.randomAttrPoolId);
			randomAttr.Add(petAttribute);
		}
		return this;
	}

	public void UpdateRandAttrData(int index, int attrId, int attrBaseValue, int randomAttrPoolId)
	{
		PetAttribute petAttribute = randomAttr.get_Item(index);
		if (petAttribute == null)
		{
			petAttribute = ClassPool<PetAttribute>.Get();
			randomAttr.set_Item(index, petAttribute);
		}
		petAttribute.Sync(id, attrId, attrBaseValue, randomAttrPoolId);
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		createTime = 0L;
		name = null;
		level = 0;
		exp = 0;
		isLock = false;
		skillId = 0;
		if (randomAttr != null)
		{
			foreach (PetAttribute item in randomAttr)
			{
				ClassPool<PetAttribute>.Put(item);
			}
			ListPool<PetAttribute>.Put(randomAttr);
			randomAttr = null;
		}
		ClearLogicData();
		isReleaseSelected = false;
	}

	private void ClearLogicData()
	{
		_cfgData = null;
		_cfgLevel = null;
		_cfgMaxLevel = null;
		_skillData = null;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool<Pet>.Put(this);
	}

	public static Pet NewFromPool()
	{
		return ClassPool<Pet>.Get();
	}

	public static Pet ConvertBy(PetPOD pod)
	{
		return NewFromPool().Sync(pod);
	}
}
