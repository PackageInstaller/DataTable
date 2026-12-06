using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class Character : MonoBehaviour
{
	private GameData_Character _data;

	private string _name;

	private CharacterTag _tag = new CharacterTag();

	private CharacterAttribute _attributes = new CharacterAttribute();

	private CharacterAttribute _extraAttributes;

	private SkillSystem _skillSystem = new SkillSystem();

	private ModelAvatar[] _modelAvatars = new ModelAvatar[2];

	private int _activeAvatarIndex = -1;

	private int _nextAvatarIndex = -1;

	private Buddy _buddy;

	private uint _token;

	private bool _modelCreated;

	private Vector3 _lastPos = Vector3.zero;

	private Quaternion _lastRot = Quaternion.identity;

	public DdgnExtraInfo DdgnExtrInfo;

	private int _level;

	private bool _isHoldUpCharacter;

	public CharacterAttribute Attributes => _attributes;

	public CharacterAttribute ExtraAttributes => _extraAttributes;

	public ModelAvatar[] ModelAvatars => _modelAvatars;

	public int ActiveAvatarIndex => _activeAvatarIndex;

	public string Name
	{
		get
		{
			return _name ?? _data.name;
		}
		set
		{
			_name = value;
		}
	}

	public Buddy OwnerBuddy => _buddy;

	public CharacterTag Trait => _tag;

	public uint Token => _token;

	public uint RemoteSerial { get; set; }

	public string GroupCode { get; set; }

	public GameData_Character Data => _data;

	public GameData_MonsterAttribute MonAttrData => GLMisc.GetMonsterAttribute(_data);

	public int MaxTough
	{
		get
		{
			if (MonAttrData != null)
			{
				return MonAttrData.toughnessEndure;
			}
			return Data.toughnessEndure;
		}
	}

	public int ToughRecover
	{
		get
		{
			if (MonAttrData != null)
			{
				return MonAttrData.toughnessRecover;
			}
			return Data.toughnessRecover;
		}
	}

	public float ToughWeakTime
	{
		get
		{
			if (MonAttrData != null)
			{
				return MonAttrData.toughnessWeakTime;
			}
			return Data.toughnessWeakTime;
		}
	}

	public int ToughDefence
	{
		get
		{
			if (MonAttrData != null)
			{
				return MonAttrData.toughnessDef;
			}
			return Data.toughnessDef;
		}
	}

	public int ToughArmorLevel
	{
		get
		{
			if (MonAttrData != null)
			{
				return MonAttrData.toughnessArmorLevel;
			}
			return Data.toughnessArmorLevel;
		}
	}

	public int Level
	{
		get
		{
			if (_level <= 0)
			{
				return _buddy?.Level ?? _data.level;
			}
			return _level;
		}
	}

	public ModelAvatar Avatar => _modelAvatars[1];

	public CommonModel ActiveModel => GetModel(_activeAvatarIndex);

	public GameData_Model ActiveModelData => GetModelData(_activeAvatarIndex);

	public SkillSystem SkillSystem => _skillSystem;

	public Vector3 Position => ActiveModel?.CachedTrans.position ?? _lastPos;

	public Quaternion Rotation => ActiveModel?.CachedTrans.rotation ?? _lastRot;

	public bool Active
	{
		get
		{
			if (!(gameObject == null))
			{
				return gameObject.activeSelf;
			}
			return false;
		}
	}

	public bool IsHoldUpCharacter => _isHoldUpCharacter;

	public void SetLevel(int level)
	{
		_level = level;
	}

	public CharacterAttribute GetBaseAttribute(int level = -1, int awaken = -1, int levelBreak = -1)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Refresh(_attributes);
		if (_extraAttributes != null)
		{
			characterAttribute.Sum(_extraAttributes);
		}
		if (_buddy != null)
		{
			if (level == -1)
			{
				level = _buddy.Level;
			}
			if (awaken == -1)
			{
				awaken = _buddy.Awaken;
			}
			if (levelBreak == -1)
			{
				levelBreak = _buddy.LevelBreak;
			}
			CharacterAttribute charLevelAttributes = Singleton<CharacterManager>.Get().GetCharLevelAttributes(_data.ID, level);
			CharacterAttribute buddyLevelBreakAttributes = Singleton<CharacterManager>.Get().GetBuddyLevelBreakAttributes(_buddy.ID, levelBreak);
			CharacterAttribute coreAttributes = _buddy.EquipWear.GetCoreAttributes();
			characterAttribute.Sum(charLevelAttributes).Sum(buddyLevelBreakAttributes).Sum(coreAttributes);
			if (_buddy.OwnerPlayer != null)
			{
				CharacterAttribute attrBonus = _buddy.OwnerPlayer.FateSystem.AttrBonus;
				if (attrBonus != null)
				{
					characterAttribute.Sum(attrBonus);
				}
			}
		}
		return characterAttribute;
	}

	public CharacterAttribute GetBonusAttributes(int level = -1, int awaken = -1, int levelBreak = -1)
	{
		CharacterAttribute baseAttribute = GetBaseAttribute(level, awaken, levelBreak);
		return CharacterAttribute.Minus(GetAttributes(level, awaken, levelBreak), baseAttribute);
	}

	public CharacterAttribute GetAttributes(int level = -1, int awaken = -1, int levelBreak = -1)
	{
		CharacterAttribute baseAttribute = GetBaseAttribute(level, awaken, levelBreak);
		CharacterAttribute characterAttribute = baseAttribute.Clone();
		if (_buddy != null)
		{
			CharacterAttribute suitsAttributes = _buddy.EquipWear.GetSuitsAttributes();
			CharacterAttribute talentAttrs = _buddy.Talent.GetTalentAttrs();
			CharacterAttribute attributes = _buddy.Archive.GetAttributes();
			characterAttribute.Sum(suitsAttributes).Sum(talentAttrs).Sum(attributes);
			int x = baseAttribute.Get(CharacterAttribKey.HP);
			characterAttribute.Set(CharacterAttribKey.HP, characterAttribute.Get(CharacterAttribKey.HP) + x.Multi(characterAttribute.Get(CharacterAttribKey.HpBonus).ToFloat10000()));
			x = baseAttribute.Get(CharacterAttribKey.Attack);
			characterAttribute.Set(CharacterAttribKey.Attack, characterAttribute.Get(CharacterAttribKey.Attack) + x.Multi(characterAttribute.Get(CharacterAttribKey.AttackBonus).ToFloat10000()));
			x = baseAttribute.Get(CharacterAttribKey.Defence);
			characterAttribute.Set(CharacterAttribKey.Defence, characterAttribute.Get(CharacterAttribKey.Defence) + x.Multi(characterAttribute.Get(CharacterAttribKey.DefenceBonus).ToFloat10000()));
		}
		return characterAttribute;
	}

	public CharacterAttribute GetSuitBonusAttribute()
	{
		if (_buddy != null)
		{
			CharacterAttribute baseAttribute = GetBaseAttribute();
			CharacterAttribute suitsAttributes = _buddy.EquipWear.GetSuitsAttributes();
			int x = baseAttribute.Get(CharacterAttribKey.HP);
			suitsAttributes.Set(CharacterAttribKey.HP, suitsAttributes.Get(CharacterAttribKey.HP) + x.Multi(suitsAttributes.Get(CharacterAttribKey.HpBonus).ToFloat10000()));
			x = baseAttribute.Get(CharacterAttribKey.Attack);
			suitsAttributes.Set(CharacterAttribKey.Attack, suitsAttributes.Get(CharacterAttribKey.Attack) + x.Multi(suitsAttributes.Get(CharacterAttribKey.AttackBonus).ToFloat10000()));
			x = baseAttribute.Get(CharacterAttribKey.Defence);
			suitsAttributes.Set(CharacterAttribKey.Defence, suitsAttributes.Get(CharacterAttribKey.Defence) + x.Multi(suitsAttributes.Get(CharacterAttribKey.DefenceBonus).ToFloat10000()));
			return suitsAttributes;
		}
		return new CharacterAttribute();
	}

	public int GetAttributeValue(CharacterAttribKey key)
	{
		return GetAttributes()?.GetValue(key) ?? 0;
	}

	public void Init(int id, Buddy buddy, uint token, CharacterTag extraTrait, CharacterAttribute ca, string groupCode, string ddgnExtrInfoStr)
	{
		RemoteSerial = (uint)GetInstanceID();
		_data = Singleton<DataHub>.Get().GetData<GameData_Character>(id);
		if (_data == null)
		{
			Debug.LogError($"Error Char Id: {id}");
			return;
		}
		_buddy = buddy;
		_token = token;
		_tag.Add((TagEnum)_data.type);
		_tag.Add(extraTrait);
		_extraAttributes = ca;
		_attributes.Refresh(_data);
		holdUpMonsterCheck();
		holdUpAttributeCheck();
		rotateActivityAttributeCheck();
		_skillSystem.Init(this);
		_modelAvatars[0] = _buddy?.Avatar;
		_modelAvatars[1] = new ModelAvatar(this);
		GroupCode = groupCode;
		if (!ddgnExtrInfoStr.IsNullOrEmpty())
		{
			DdgnExtrInfo = JsonUtility.FromJson<DdgnExtraInfo>(ddgnExtrInfoStr);
		}
		Singleton<SignalManager>.Get().Find<Signal_Character__Create>()?.Invoke(this);
	}

	public void Term()
	{
		Singleton<SignalManager>.Get().Find<Signal_Character__Destroy>()?.Invoke(this);
		if (ActiveModel != null)
		{
			ActiveModel.ClearMatModifier();
		}
		DestroyAvatarModels();
		Object.Destroy(gameObject);
		_modelAvatars[0] = null;
		_modelAvatars[1] = null;
	}

	public void SetLocation(Vector3 pos, Quaternion rot)
	{
		if (_modelCreated)
		{
			for (int i = 0; i < _modelAvatars.Length; i++)
			{
				CommonModel commonModel = _modelAvatars[i]?.Model;
				if (commonModel != null)
				{
					commonModel.CachedTrans.position = pos;
					commonModel.CachedTrans.rotation = rot;
				}
			}
		}
		else
		{
			_lastPos = pos;
			_lastRot = rot;
		}
	}

	public void SetAvatar(int id)
	{
		_modelAvatars[1].SetAvatarID(id);
	}

	public void SetCharacterData(int in_skinId)
	{
		SetAvatar(in_skinId);
	}

	public void CreateAvatarModels(ModelType type, bool useGoodShow = true)
	{
		if (!_modelCreated)
		{
			_modelCreated = true;
			for (int i = 0; i < _modelAvatars.Length; i++)
			{
				_modelAvatars[i]?.Init(transform, type);
			}
			ActivateAvatar(useGoodShow);
		}
	}

	public void BindEquipModels()
	{
		if (_buddy == null || _buddy.OwnerPlayer == null)
		{
			return;
		}
		long in_itemId = _buddy.EquipWear[EnumEquipSlot.Weapon];
		ProtoData_Item item = _buddy.OwnerPlayer.PackageSubSystem.GetItem(in_itemId);
		if (item != null)
		{
			int equipModel = GLMisc.GetEquipModel(item.cItemId, item.level, item.awake);
			GameData_Model data = Singleton<DataHub>.Get().GetData<GameData_Model>(equipModel);
			if (data != null && ActiveModel != null)
			{
				ActiveModel.BindWeapon(data.resPath);
			}
		}
	}

	public void DestroyAvatarModels()
	{
		if (_modelCreated)
		{
			CommonModel activeModel = ActiveModel;
			if (activeModel != null)
			{
				_lastPos = activeModel.CachedTrans.position;
				_lastRot = activeModel.CachedTrans.rotation;
			}
			for (int i = 0; i < _modelAvatars.Length; i++)
			{
				_modelAvatars[i]?.DestroyModel();
			}
			_activeAvatarIndex = -1;
			_modelCreated = false;
		}
	}

	public void ShowModels(bool show)
	{
		for (int i = 0; i < _modelAvatars.Length; i++)
		{
			_modelAvatars[i]?.Model?.Show(show);
		}
	}

	public void ShowVictoryAnim(Transform marker)
	{
		if (ActiveModel != null)
		{
			Misc.SetLayer(ActiveModel.ListNodeNeedChangelayer, 28);
			string winAnim = ActiveModelData.winAnim;
			Transform parent = marker;
			Character target = Singleton<CharacterManager>.Get().Target;
			if (target != null && target.ActiveModel != null && target.ActiveModel[EnumEffectBindPoint.v_root.ToString()] != null)
			{
				parent = target.ActiveModel[EnumEffectBindPoint.v_root.ToString()];
			}
			MonoSingleton<EffectMgr>.Get().PlayEffect(winAnim, parent);
		}
	}

	public void Activate(bool needCreateAvatarModels, ModelType type, bool alreadyOnFieldUsingSwitchSkill = false)
	{
		gameObject.SetActive(value: true);
		if (!_modelCreated & needCreateAvatarModels)
		{
			CreateAvatarModels(type);
		}
		if (!alreadyOnFieldUsingSwitchSkill)
		{
			CommonModel activeModel = ActiveModel;
			if (activeModel != null)
			{
				activeModel.PlayDefault(queued: false, 0f);
			}
		}
	}

	public void Deactivate(bool dontDestroyAvatarModels)
	{
		CommonModel activeModel = ActiveModel;
		if (activeModel != null)
		{
			activeModel.StopMove();
		}
		if (!dontDestroyAvatarModels && _modelCreated)
		{
			DestroyAvatarModels();
		}
		gameObject.SetActive(value: false);
	}

	public void SetActiveModel(int index)
	{
		_nextAvatarIndex = index;
		if (_modelCreated)
		{
			ActivateAvatar();
		}
	}

	public bool IsBornDelayPass()
	{
		if (ActiveModel != null && ActiveModelData != null)
		{
			return GLMisc.GetFrameTime() - ActiveModel.BornTime > ActiveModelData.stageDelay.ToFloat10000();
		}
		return false;
	}

	public CommonModel GetModel(int index)
	{
		if (index >= 0)
		{
			return _modelAvatars[index]?.Model;
		}
		return null;
	}

	public GameData_Model GetModelData(int index)
	{
		if (index >= 0)
		{
			return _modelAvatars[index]?.ModelData;
		}
		return null;
	}

	public void Stop()
	{
		ActiveModel?.StopMove();
	}

	public void Turn(Vector3 dir, SmoothType smooth, bool doNow = false)
	{
		Turn(dir, (int)smooth, doNow);
	}

	public void Turn(Vector3 dir, int smooth, bool doNow = false)
	{
		Quaternion rot = Quaternion.LookRotation(dir);
		ActiveModel?.Spin(rot, smooth);
		if (doNow)
		{
			ActiveModel?.ForceRotateExec(rot);
		}
	}

	public void Face(Vector3 position, SmoothType smooth)
	{
		Vector3 forward = position - Position;
		forward.y = 0f;
		ActiveModel?.Spin(Quaternion.LookRotation(forward), (int)smooth);
	}

	public void Rotate(Vector3 euler, SmoothType smooth)
	{
		Quaternion rot = Quaternion.Euler(euler);
		ActiveModel?.Spin(rot, (int)smooth);
	}

	public void WalkTo(Vector3 dir, SmoothType smooth)
	{
		WalkTo(dir, (int)smooth);
	}

	public void WalkTo(Vector3 dest, int rotSmooth)
	{
		ActiveModel?.Move(dest, ActiveModel.WalkSpeed, MotionBody.MoveAction.Walk, rotSmooth);
	}

	public void Walk(Vector3 dir, SmoothType smooth)
	{
		Walk(dir, (int)smooth);
	}

	public void Walk(Vector3 dir, int rotSmooth)
	{
		float walkSpeed = ActiveModel.WalkSpeed;
		Vector3 dest = Position + dir * walkSpeed * 100f;
		ActiveModel?.Move(dest, walkSpeed, MotionBody.MoveAction.Walk, rotSmooth);
	}

	public void RunTo(Vector3 dir, SmoothType smooth)
	{
		RunTo(dir, (int)smooth);
	}

	public void RunTo(Vector3 dest, int rotSmooth)
	{
		ActiveModel?.Move(dest, ActiveModel.RunSpeed, MotionBody.MoveAction.Run, rotSmooth);
	}

	public void Run(Vector3 dir, SmoothType smooth)
	{
		RunTo(dir, (int)smooth);
	}

	public void Run(Vector3 dir, int rotSmooth)
	{
		float runSpeed = ActiveModel.RunSpeed;
		Vector3 dest = Position + dir * runSpeed * 100f;
		ActiveModel?.Move(dest, runSpeed, MotionBody.MoveAction.Run, rotSmooth);
	}

	public CommonEffect PlaySfxVoice(string effName)
	{
		string value = ActiveModelData?.sfxVoiceGroup;
		if (!string.IsNullOrEmpty(value))
		{
			CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(effName, null);
			if (commonEffect != null)
			{
				commonEffect.CanRecycle = true;
				commonEffect.SendMessage("Message_SetSwitch", value, SendMessageOptions.DontRequireReceiver);
			}
			return commonEffect;
		}
		return null;
	}

	public ModelAvatar GetActiveAvatar()
	{
		if (_activeAvatarIndex >= 0)
		{
			return _modelAvatars[_activeAvatarIndex];
		}
		return null;
	}

	public int GetCombatPower()
	{
		if (_data != null && _data.fakeValue > 0)
		{
			return _data.fakeValue;
		}
		CharacterAttribute attr = GetAttributes();
		float num = CalcByKey(CharacterAttribKey.Attack, 1f, isPercent: false) + CalcByKey(CharacterAttribKey.Defence, 1f, isPercent: false) + CalcByKey(CharacterAttribKey.HP, 0.1f, isPercent: false) + CalcByKey(CharacterAttribKey.Critical, 15f, isPercent: true) + CalcByKey(CharacterAttribKey.CriticalEffect, 8f, isPercent: true) + CalcByKey(CharacterAttribKey.DamageBonus, 20f, isPercent: true) + CalcByKey(CharacterAttribKey.NormalSkillDamageBonus, 5f, isPercent: true) + CalcByKey(CharacterAttribKey.HoldSkillDamageBonus, 5f, isPercent: true) + CalcByKey(CharacterAttribKey.TeamSkillDamageBonus, 5f, isPercent: true) + CalcByKey(CharacterAttribKey.OugiSkillDamageBonus, 5f, isPercent: true) + CalcByKey(CharacterAttribKey.SwitchSkillDamageBonus, 5f, isPercent: true) + CalcByKey(CharacterAttribKey.PhysicDamageBonus, 6f, isPercent: true) + CalcByKey(CharacterAttribKey.FireDamageBonus, 6f, isPercent: true) + CalcByKey(CharacterAttribKey.ThunderDamageBonus, 6f, isPercent: true) + CalcByKey(CharacterAttribKey.IceDamageBonus, 6f, isPercent: true) + CalcByKey(CharacterAttribKey.WindDamageBonus, 6f, isPercent: true) + CalcByKey(CharacterAttribKey.ElementMaster, 15f, isPercent: true);
		float num2 = 1f;
		SkillType[] array = new SkillType[5]
		{
			SkillType.NormalAttack,
			SkillType.LongPress,
			SkillType.ClassSkill,
			SkillType.Ougi,
			SkillType.SwitchSkill
		};
		foreach (SkillType type in array)
		{
			Skill skill = SkillSystem?.GetSkillByType(type);
			if (skill != null)
			{
				num2 += 0.002f * (float)skill.RawLevelWithAwake;
			}
		}
		if (_buddy != null)
		{
			Talent talent = _buddy.Talent;
			if (talent != null)
			{
				int activeCount = talent.GetActiveCount();
				num2 += 0.015f * (float)activeCount;
			}
			int num3 = 1;
			int num4 = 1;
			for (int j = 1; j <= _buddy.Awaken; j++)
			{
				if (num3 > num4)
				{
					num2 += 0.01f;
					num3 = 0;
					num4++;
				}
				num2 += 0.01f;
				num3++;
			}
			GameData_Item gameData_Item = _buddy?.EquipWear?.GetCoreData();
			if (gameData_Item != null && gameData_Item.rare >= 3)
			{
				num2 += 0.01f * ((num2 - 3f) * 2f + 1f);
			}
			List<Skill> list = _buddy?.EquipWear?.CoreSkill;
			if (list != null)
			{
				foreach (Skill item in list)
				{
					num2 += 0.01f * (float)item.RawLevelWithAwake;
				}
			}
			float[] array2 = new float[4] { 0.003f, 0.006f, 0.01f, 0.015f };
			List<ProtoData_Item> list2 = _buddy?.EquipWear?.GetActiveEffectSuits();
			if (list2 != null)
			{
				foreach (ProtoData_Item item2 in list2)
				{
					if (item2 != null && item2.Csv != null)
					{
						int num5 = item2.Csv.rare - 2;
						if (num5 >= 0 && num5 < array2.Length)
						{
							num2 += array2[num5];
						}
					}
				}
			}
		}
		num *= num2;
		return (int)num;
		float CalcByKey(CharacterAttribKey key, float multi, bool isPercent)
		{
			float num6 = attr.Get(key);
			if (isPercent)
			{
				num6 *= 0.01f;
			}
			return num6 * multi;
		}
	}

	private void holdUpMonsterCheck()
	{
		if (Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp() && _data != null && Singleton<HoldUpManager>.Get().IsNowCharacterIsHoldUp(_data.ID))
		{
			_isHoldUpCharacter = true;
		}
	}

	private void holdUpAttributeCheck()
	{
		if (Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp() && _data != null)
		{
			GameData_HoldUpReplaceAttribute holdUpReplaceAttribute = DataMisc.GetHoldUpReplaceAttribute(_data.replaceAttributeId);
			if (holdUpReplaceAttribute != null)
			{
				_attributes.Set(CharacterAttribKey.Attack, holdUpReplaceAttribute.attack);
				_attributes.Set(CharacterAttribKey.Defence, holdUpReplaceAttribute.defence);
				_attributes.Set(CharacterAttribKey.HP, holdUpReplaceAttribute.hp);
			}
		}
	}

	private void rotateActivityAttributeCheck()
	{
		if (Singleton<RotateActivityManager>.Get().IsNowDungeonIsRotate() && _data != null)
		{
			GameData_RotationEnemy data = Singleton<DataHub>.Get().GetData<GameData_RotationEnemy>(_data.ID);
			if (data != null)
			{
				_attributes.Set(CharacterAttribKey.Attack, data.Attack);
				_attributes.Set(CharacterAttribKey.Defence, data.Defend);
				_attributes.Set(CharacterAttribKey.HP, data.Hp);
			}
		}
	}

	private void ActivateAvatar(bool useGoodShow = true)
	{
		if (_nextAvatarIndex == _activeAvatarIndex)
		{
			return;
		}
		int layer = 11;
		bool show = true;
		ModelAvatar activeAvatar = GetActiveAvatar();
		if (activeAvatar != null && activeAvatar.Model != null)
		{
			layer = activeAvatar.Model.gameObject.layer;
			show = activeAvatar.Model.InShow;
			_lastPos = activeAvatar.Model.CachedTrans.position;
			_lastRot = activeAvatar.Model.CachedTrans.rotation;
			activeAvatar.DestroyModel();
		}
		_activeAvatarIndex = _nextAvatarIndex;
		ModelAvatar activeAvatar2 = GetActiveAvatar();
		if (activeAvatar2 == null)
		{
			return;
		}
		activeAvatar2.CreateModel();
		if (activeAvatar2.Model == null)
		{
			Debug.LogError("create model fail: " + activeAvatar2.ModelData?.resPath);
			return;
		}
		if (!useGoodShow)
		{
			activeAvatar2.Model.SetGoodVisualShow(in_good: false);
		}
		activeAvatar2.Model.SetLayer(layer);
		activeAvatar2.Model.Show(show);
		SetLocation(_lastPos, _lastRot);
		activeAvatar2.Model.PlayStageAction(activeAvatar2.ModelData.stageAction);
		foreach (List<string> item in activeAvatar2.ModelData.stageMatMod.ParseCommonMultiStrFromStr_cache())
		{
			float result = -1f;
			if (item.Count > 1)
			{
				float.TryParse(item.get_Item(1), out result);
			}
			if (item.Count > 0)
			{
				activeAvatar2.Model.AddMatModifier(ModelMatModifier.Get(item.get_Item(0)), result);
			}
		}
	}
}
