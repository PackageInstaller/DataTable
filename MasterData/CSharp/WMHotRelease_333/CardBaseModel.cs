using System.Collections.Generic;
using UnityEngine;

public class CardBaseModel
{
	private Dictionary<string, object> _netData;

	public string Pcid { get; protected set; }

	public int CardId { get; protected set; }

	public int GetTime { get; protected set; }

	public int Elite { get; protected set; }

	public int Level { get; protected set; }

	public int Exp { get; protected set; }

	public int Potential { get; protected set; }

	public int ExtraGetCount { get; protected set; }

	public int SkinId { get; protected set; } = -1;

	public Dictionary<string, int> SkillActiveLvDic { get; protected set; }

	public int SkillCommandLv { get; protected set; }

	public List<string> TacticsSkillId { get; set; } = new List<string>();

	public List<string> PlatformSkillId { get; set; } = new List<string>();

	public List<int> TacticsSkillLv { get; set; } = new List<int>();

	public Dictionary<int, bool> HaveSkinIds { get; protected set; }

	public Dictionary<string, int> KitPos { get; protected set; }

	public int FieldOfView { get; protected set; }

	public int Stars { get; protected set; }

	public string NumberNormal { get; protected set; }

	public CardTeam CardTeam { get; protected set; }

	public string CardTeamPath { get; protected set; }

	public List<ArmyType> ArmyTypes { get; protected set; } = new List<ArmyType>();

	public List<ArmyFamily> ArmyFamilys { get; protected set; } = new List<ArmyFamily>();

	public ArmySpecify ArmySpecify { get; protected set; }

	public ArmySoldier ArmySoldier { get; protected set; }

	public SpecialArmy SpecialArmy { get; protected set; }

	public bool IsSummoned { get; protected set; }

	public DefenceArea DefenceArea { get; protected set; }

	public BattleGroup BattleGroup { get; protected set; }

	public AIType AIType { get; protected set; } = AIType.None;

	public int AttackStrength { get; protected set; }

	public bool CanTurn { get; protected set; }

	public bool CanMove { get; protected set; }

	public int Country { get; protected set; }

	public string CargoTalent { get; protected set; }

	public int PlatFormStrength { get; protected set; }

	public string Greet { get; protected set; }

	public FitInfo FitInfo { get; protected set; }

	public SkinInfo SkinInfo { get; protected set; }

	public int MaxExp { get; protected set; }

	public Dictionary<int, SkinPositionScaleInfo> SkinPositionScaleInfoDic { get; protected set; }

	public int Hp { get; protected set; }

	public string mainWeaponAttackPosConfigStr { get; protected set; }

	public string secondWeaponAttackPosConfigStr { get; protected set; }

	public List<GridVector> mainAttackOffsets { get; protected set; }

	public List<GridVector> secondAttackOffsets { get; protected set; }

	public int WeaponForce { get; protected set; }

	public int SecondWeaponForce { get; protected set; }

	public int CausalAmend { get; protected set; }

	public int FireCtrl { get; protected set; }

	public int SecondFireCtrl { get; protected set; }

	public int Destroy { get; protected set; }

	public int SecondDestroy { get; protected set; }

	public int Armor { get; protected set; }

	public int Defense { get; protected set; }

	public int MotorValue { get; protected set; }

	public CardEliteStaticInfo EliteStaticInfo { get; protected set; }

	public List<int> ActiveSkillList { get; protected set; } = new List<int>();

	public int CommandSkillId { get; set; } = -1;

	public int PassiveSkillId { get; protected set; } = -1;

	public bool IsSupportCard { get; protected set; }

	public bool IsSelfCard()
	{
		return Pcid != null;
	}

	public string Serialize()
	{
		return WMJson.Serialize(_netData);
	}

	public CardBaseModel InitRoleModel(Dictionary<string, object> netData, bool isSupportCard = false, int elite = 0, int level = 0)
	{
		_netData = netData;
		int cardId = int.Parse(netData.get_Item("card_id").ToString());
		IsSupportCard = isSupportCard;
		InitStaticValue(cardId, (!isSupportCard) ? int.Parse(netData.get_Item("elite").ToString()) : elite, (!isSupportCard) ? int.Parse(netData.get_Item("lv").ToString()) : level, -1);
		Pcid = netData.get_Item("_id").ToString();
		CardId = int.Parse(netData.get_Item("card_id").ToString());
		GetTime = int.Parse(netData.get_Item("time").ToString());
		Exp = int.Parse(netData.get_Item("exp").ToString());
		Potential = int.Parse(netData.get_Item("poten").ToString());
		ExtraGetCount = int.Parse(netData.get_Item("ex_count").ToString());
		InitFitInfo(netData.get_Item("fit"));
		int num = int.Parse(netData.get_Item("skinUse").ToString());
		if (num != SkinId)
		{
			SkinId = num;
			SkinInfo = SkinInfoCache.inst.Get(CardId.ToString(), SkinId.ToString());
		}
		Dictionary<string, object> dictionary = netData.get_Item("skin_ids") as Dictionary<string, object>;
		HaveSkinIds = new Dictionary<int, bool>();
		GetSkinPositionScaleInfo(netData.get_Item("skins_data"));
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			HaveSkinIds.Add(int.Parse(item.Key), bool.Parse(item.Value.ToString()));
		}
		KitPos = new Dictionary<string, int>();
		if (netData.ContainsKey("kit_pos"))
		{
			Dictionary<string, object> dictionary2 = netData.get_Item("kit_pos") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item2 in dictionary2)
			{
				KitPos.Add(item2.Key, int.Parse(item2.Value.ToString()));
			}
		}
		ActiveSkillList.Clear();
		Dictionary<string, object> server = netData.get_Item("sk_lv") as Dictionary<string, object>;
		SkillActiveLvDic = GetDicIntFromServer(server, SkillActiveLvDic, isSupportCard);
		if (SkillActiveLvDic.Count == 0)
		{
			SkillActiveLvDic.Add("-1", 0);
			ActiveSkillList.Add(-1);
		}
		else
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkillConfig.get_Item(CardId.ToString());
			string text = readOnlyDictionary.get_Item("active_skill");
			if (SkillConfigValid(text))
			{
				string[] array = text.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					ActiveSkillList.Add(int.Parse(array[i]));
				}
			}
			else
			{
				ActiveSkillList.Add(-1);
			}
		}
		CheckSkills();
		GetCardStaticSkillId(netData.get_Item("spe_sk_lv"), isSupportCard);
		GetPlatformSkill();
		CardBonusManager.Inst.CheckCardBonusValueDic(CardId);
		CardBonusManager.Inst.SetCardKitBonus(CardId, KitPos);
		CardBonusManager.Inst.SetEliteUpBonus(CardId, Elite);
		CardBonusManager.Inst.SetFitBonus(CardId, FitInfo, ArmySoldier);
		CardBonusManager.Inst.SetPotenBonus(CardId, Potential);
		calcWithBonus();
		return this;
	}

	public void InitSupportData(KeyValuePair<string, object> rstKV)
	{
		Dictionary<string, object> dictionary = rstKV.Value as Dictionary<string, object>;
		CardId = int.Parse(dictionary.get_Item("cardId").ToString());
		SkinId = int.Parse(dictionary.get_Item("skin_id").ToString());
		Level = int.Parse(dictionary.get_Item("lv").ToString());
		Elite = int.Parse(dictionary.get_Item("elite").ToString());
		Stars = int.Parse(LogicCache.DicCardConfig.get_Item(CardId).get_Item("stars"));
		ArmySpecify = (ArmySpecify)int.Parse(LogicCache.DicCardConfig.get_Item(CardId).get_Item("army_specify"));
		InitStaticValue(CardId, Elite, Level, SkinId);
	}

	public void InitSupportData(Dictionary<string, object> cardDataDic, int elite, int level)
	{
		CardId = int.Parse(cardDataDic.get_Item("cardId").ToString());
		SkinId = int.Parse(cardDataDic.get_Item("skin_id").ToString());
		Level = level;
		Elite = elite;
		Stars = int.Parse(LogicCache.DicCardConfig.get_Item(CardId).get_Item("stars"));
		ArmySpecify = (ArmySpecify)int.Parse(LogicCache.DicCardConfig.get_Item(CardId).get_Item("army_specify"));
		IsSupportCard = true;
		InitStaticValue(CardId, Elite, Level, SkinId);
	}

	public static SkinInfo ChangeSkinInfo(string CardId, string SkinId)
	{
		return SkinInfoCache.inst.Get(CardId.ToString(), SkinId.ToString());
	}

	public void ChangeSkin(int skinId)
	{
		SkinId = skinId;
		SkinInfo = SkinInfoCache.inst.Get(CardId.ToString(), skinId.ToString());
	}

	public void GetSkinPositionScaleInfo(object netSkinPositionScaleData)
	{
		SkinPositionScaleInfoDic = new Dictionary<int, SkinPositionScaleInfo>();
		Dictionary<string, object> dictionary = netSkinPositionScaleData as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			Dictionary<string, object> obj = item.Value as Dictionary<string, object>;
			SkinPositionScaleInfo value = new SkinPositionScaleInfo(obj);
			SkinPositionScaleInfoDic.Add(int.Parse(item.Key), value);
		}
	}

	public void GetSkinId(int SkinId)
	{
		if (!HaveSkinIds.ContainsKey(SkinId))
		{
			HaveSkinIds.Add(SkinId, value: true);
		}
	}

	public void InitFitInfo(object netCardFitData, bool needRecalcBonus = false)
	{
		FitInfo = new FitInfo(netCardFitData);
		if (needRecalcBonus)
		{
			CardBonusManager.Inst.SetFitBonus(CardId, FitInfo, ArmySoldier);
			calcWithBonus();
		}
	}

	private List<int> GetListIntFromSever(List<object> sever, List<int> client)
	{
		client = new List<int>();
		for (int i = 0; i < sever.Count; i++)
		{
			client.Add(int.Parse(sever.get_Item(i).ToString()));
		}
		return client;
	}

	private Dictionary<string, int> GetDicIntFromServer(Dictionary<string, object> server, Dictionary<string, int> client, bool needSetActiveSkillLvMax = false)
	{
		client = new Dictionary<string, int>();
		if (!needSetActiveSkillLvMax)
		{
			foreach (KeyValuePair<string, object> item in server)
			{
				client.Add(item.Key, int.Parse(item.Value.ToString()));
			}
		}
		else
		{
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Stars + "_" + Elite, LogicCache.DicSkillLockConfig);
			int value = int.Parse(dicByKey.get_Item("level")) - 1;
			foreach (KeyValuePair<string, object> item2 in server)
			{
				client.Add(item2.Key, value);
			}
		}
		return client;
	}

	private void CheckSkills()
	{
		if (ActiveSkillList.get_Item(0) != -1)
		{
			return;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Stars + "_" + Elite, LogicCache.DicSkillLockConfig);
		for (int i = 0; i < ActiveSkillList.Count; i++)
		{
			if (ActiveSkillList.get_Item(i) == -1 && int.Parse(dicByKey.get_Item("active")) > 0)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkillConfig.get_Item(CardId.ToString());
				if (readOnlyDictionary == null || string.IsNullOrEmpty(readOnlyDictionary.get_Item("active_skill")))
				{
					Debug.LogWarning("t_card_skill未配置, 卡牌id: " + CardId);
				}
				else
				{
					ActiveSkillList.set_Item(i, ActiveSkillList.get_Item(i));
				}
			}
		}
	}

	public CardBaseModel InitStaticModel(int cardId, int elite, int lv, int skinId = -1, int activeLv = 0, int activeLv2 = 0, int appendLv = 0, int speciality = 0)
	{
		InitStaticValue(cardId, elite, lv, skinId);
		calcNoBonus();
		InitSkillFromConfig(activeLv, activeLv2, appendLv, speciality);
		return this;
	}

	public CardBaseModel CopyStaticModel(int cardId, int elite, int lv, int skinId, CardBaseModel cardModel)
	{
		InitStaticValue(cardId, elite, lv, skinId);
		calcNoBonus();
		InitCopySkill(cardModel);
		return this;
	}

	public void InitSkillFromConfig(int activeLv = 0, int activeLv2 = 0, int appendLv = 0, int speciality = 0)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = null;
		try
		{
			readOnlyDictionary = LogicCache.DicCardSkillConfig.get_Item(CardId.ToString());
		}
		catch
		{
			return;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Stars + "_" + Elite, LogicCache.DicSkillLockConfig);
		int num = int.Parse(dicByKey.get_Item("active"));
		SkillActiveLvDic.Clear();
		ActiveSkillList.Clear();
		string text = readOnlyDictionary.get_Item("active_skill");
		if (SkillConfigValid(text))
		{
			string[] array = text.Split(';');
			if (array.Length > 0 && num > 0)
			{
				SkillActiveLvDic.Add(array[0].ToString(), activeLv);
				ActiveSkillList.Add(int.Parse(array[0]));
			}
			if (array.Length > 1 && num >= 1)
			{
				SkillActiveLvDic.Add(array[1].ToString(), activeLv2);
				ActiveSkillList.Add(int.Parse(array[1]));
			}
		}
		string text2 = readOnlyDictionary.get_Item("append_skill");
		if (SkillConfigValid(text2))
		{
			CommandSkillId = int.Parse(text2);
			SkillCommandLv = appendLv;
		}
		string text3 = readOnlyDictionary.get_Item("passive_skill");
		if (SkillConfigValid(text3))
		{
			PassiveSkillId = int.Parse(text3);
		}
		int num2 = int.Parse(dicByKey.get_Item("speciality"));
		string text4 = readOnlyDictionary.get_Item("speciality_skill");
		string[] array2 = text4.Split(';');
		for (int i = 0; i < array2.Length; i++)
		{
			if (!string.IsNullOrEmpty(array2[i]) && i < num2)
			{
				TacticsSkillId.Add(array2[i]);
				TacticsSkillLv.Add(speciality);
			}
		}
	}

	private bool SkillConfigValid(string configStr)
	{
		return !string.IsNullOrEmpty(configStr) && configStr != "-1";
	}

	public void InitCopySkill(CardBaseModel cardModel)
	{
		if (CardId != cardModel.CardId)
		{
			InitSkillFromConfig();
			return;
		}
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Stars + "_" + Elite, LogicCache.DicSkillLockConfig);
		SkillActiveLvDic.Clear();
		ActiveSkillList.Clear();
		int a = int.Parse(dicByKey.get_Item("level"));
		foreach (int activeSkill in cardModel.ActiveSkillList)
		{
			string key = activeSkill.ToString();
			int value = Mathf.Min(a, cardModel.SkillActiveLvDic.get_Item(key));
			SkillActiveLvDic.Add(key, value);
			ActiveSkillList.Add(activeSkill);
		}
		CommandSkillId = cardModel.CommandSkillId;
		SkillCommandLv = cardModel.SkillCommandLv;
		PassiveSkillId = cardModel.PassiveSkillId;
		int num = int.Parse(dicByKey.get_Item("speciality"));
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkillConfig.get_Item(CardId.ToString());
		string text = readOnlyDictionary.get_Item("speciality_skill");
		string[] array = text.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]) && i < num)
			{
				TacticsSkillId.Add(array[i]);
				if (TacticsSkillLv.Count < cardModel.TacticsSkillLv.Count)
				{
					TacticsSkillLv.Add(cardModel.TacticsSkillLv.get_Item(TacticsSkillLv.Count));
				}
				else
				{
					TacticsSkillLv.Add(0);
				}
			}
		}
	}

	private void InitStaticValue(int cardId, int elite, int lv, int skinId)
	{
		if (!LogicCache.DicCardConfig.ContainsKey(cardId))
		{
			Debug.LogError("无此卡牌ID：" + cardId);
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(cardId);
		if (!LogicCache.DicCardEliteConfig.ContainsKey(cardId))
		{
			Debug.LogError("无此卡的精锐数据,id:" + cardId);
			return;
		}
		Elite = elite;
		EliteStaticInfo = CardEliteStaticInfoCache.inst.Get(cardId.ToString(), elite.ToString());
		if (skinId == -1)
		{
			SkinId = int.Parse(EliteStaticInfo.staticEliteDic.get_Item("skin"));
		}
		else
		{
			SkinId = skinId;
		}
		SkinInfo = SkinInfoCache.inst.Get(cardId.ToString(), SkinId.ToString());
		HaveSkinIds = new Dictionary<int, bool>();
		HaveSkinIds.Add(SkinId, value: true);
		CardId = int.Parse(readOnlyDictionary.get_Item("id"));
		Level = lv;
		Exp = 0;
		Potential = 1;
		SkillActiveLvDic = new Dictionary<string, int>();
		Stars = int.Parse(readOnlyDictionary.get_Item("stars"));
		NumberNormal = readOnlyDictionary.get_Item("number_normal");
		CardTeam = (CardTeam)int.Parse(readOnlyDictionary.get_Item("team"));
		CardTeamPath = readOnlyDictionary.get_Item("team_logo");
		string[] array = readOnlyDictionary.get_Item("army_type").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ArmyTypes.Add((ArmyType)int.Parse(array[i]));
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("family")))
		{
			string[] array2 = readOnlyDictionary.get_Item("family").Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				ArmyFamilys.Add((ArmyFamily)int.Parse(array2[j]));
			}
		}
		ArmySpecify = (ArmySpecify)int.Parse(readOnlyDictionary.get_Item("army_specify"));
		ArmySoldier = (ArmySoldier)int.Parse(readOnlyDictionary.get_Item("army_soldier"));
		SpecialArmy = (SpecialArmy)int.Parse(readOnlyDictionary.get_Item("special_soldier"));
		DefenceArea = (DefenceArea)int.Parse(readOnlyDictionary.get_Item("defence_area"));
		BattleGroup = (BattleGroup)int.Parse(readOnlyDictionary.get_Item("battle_group"));
		IsSummoned = int.Parse(readOnlyDictionary.get_Item("is_summoned")) == 1;
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("ai")))
		{
			AIType = (AIType)int.Parse(readOnlyDictionary.get_Item("ai"));
		}
		AttackStrength = int.Parse(readOnlyDictionary.get_Item("attack_strength"));
		CanTurn = int.Parse(readOnlyDictionary.get_Item("can_turn")) == 1;
		CanMove = !readOnlyDictionary.ContainsKey("can_move") || int.Parse(readOnlyDictionary.get_Item("can_move")) == 1;
		Country = int.Parse(readOnlyDictionary.get_Item("country"));
		PlatFormStrength = int.Parse(readOnlyDictionary.get_Item("platform_energy"));
		Greet = readOnlyDictionary.get_Item("greet");
		mainWeaponAttackPosConfigStr = readOnlyDictionary.get_Item("main_attack_range").ToString();
		secondWeaponAttackPosConfigStr = readOnlyDictionary.get_Item("second_attack_range").ToString();
		mainAttackOffsets = MapGridRange.CalcRange(mainWeaponAttackPosConfigStr);
		secondAttackOffsets = MapGridRange.CalcRange(secondWeaponAttackPosConfigStr);
		KitPos = new Dictionary<string, int>();
	}

	private void GetCardStaticSkillId(object specialityLvInfo, bool needAddTacticsSkillLv)
	{
		string text = Stars + "_" + Elite;
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(Stars + "_" + Elite, LogicCache.DicSkillLockConfig);
		int num = int.Parse(dicByKey.get_Item("speciality"));
		IReadOnlyDictionary<string, string> dicByKey2 = LogicCache.GetDicByKey(CardId.ToString(), LogicCache.DicCardSkillConfig);
		string text2 = dicByKey2.get_Item("speciality_skill");
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array = text2.Split(';');
			TacticsSkillId.Clear();
			if (num >= array.Length)
			{
				TacticsSkillId.AddRange(array);
			}
			else
			{
				for (int i = 0; i < num; i++)
				{
					TacticsSkillId.Add(array[i]);
				}
			}
		}
		GetSpecialitySkillLv(specialityLvInfo, needAddTacticsSkillLv);
		PassiveSkillId = int.Parse(dicByKey2.get_Item("passive_skill"));
		CommandSkillId = int.Parse(dicByKey2.get_Item("append_skill"));
	}

	private void GetPlatformSkill()
	{
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(CardId.ToString(), LogicCache.DicCardSkillConfig);
		string text = dicByKey.get_Item("platform_skill");
		if (!string.IsNullOrEmpty(text))
		{
			string[] collection = text.Split(';');
			PlatformSkillId.Clear();
			PlatformSkillId.AddRange(collection);
		}
	}

	public void GetSpecialitySkillLv(object data, bool needAddTacticsSkillLv = false)
	{
		List<object> list = data as List<object>;
		TacticsSkillLv.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			TacticsSkillLv.Add(int.Parse(list.get_Item(i).ToString()));
		}
		if (needAddTacticsSkillLv && TacticsSkillId.Count > TacticsSkillLv.Count)
		{
			string[] array = LogicCache.DicSpecialitySkillLvUpConfig.get_Item(Potential).get_Item("now_tactics_lv").Split(';');
			for (int j = TacticsSkillLv.Count; j < TacticsSkillId.Count; j++)
			{
				TacticsSkillLv.Add(int.Parse(array[j]));
			}
		}
	}

	private void calcNoBonus()
	{
		Hp = CardFormulaManager.Calc_Hp(EliteStaticInfo, Level, 0, 0);
		Armor = CardFormulaManager.Calc_Armor(EliteStaticInfo, Level, 0, 0);
		WeaponForce = CardFormulaManager.Calc_MainWeaponForce(EliteStaticInfo, Level, 0, 0);
		SecondWeaponForce = CardFormulaManager.Calc_SecondWeaponForce(EliteStaticInfo, Level, 0, 0);
		MotorValue = CardFormulaManager.Calc_MotorValue(EliteStaticInfo, Level, 0, 0);
		Defense = CardFormulaManager.Calc_Defense(EliteStaticInfo, Level, 0, 0);
		CausalAmend = CardFormulaManager.Calc_Causal(EliteStaticInfo, Level, 0, 0);
		FireCtrl = CardFormulaManager.Calc_FireCtrl(EliteStaticInfo, Level, 0, 0);
		SecondFireCtrl = CardFormulaManager.Calc_SecondFireCtrl(EliteStaticInfo, Level, 0, 0);
		Destroy = CardFormulaManager.Calc_Destroy(EliteStaticInfo, Level, 0);
		SecondDestroy = CardFormulaManager.Calc_SecondDestroy(EliteStaticInfo, Level, 0);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(CardId);
		FieldOfView = CardFormulaManager.Calc_FieldOfView(int.Parse(readOnlyDictionary.get_Item("field_of_view")), 0f);
		List<int> list = new List<int>();
		string key = Stars + "_" + Elite;
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(key, LogicCache.DicCardExpConfig);
		LogicCache.OrderByDic(listByKey, "level", key, "DicCardExpConfig");
		for (int i = 0; i < listByKey.Count; i++)
		{
			list.Add(int.Parse(listByKey.get_Item(i).get_Item("exp")));
		}
		int maxExp;
		try
		{
			maxExp = ((Level != EliteStaticInfo.LvMax) ? list.get_Item(Level) : list.get_Item(Level - 1));
		}
		catch
		{
			maxExp = EliteStaticInfo.LvMax;
		}
		MaxExp = maxExp;
	}

	private void calcWithBonus()
	{
		CardBonusManager inst = CardBonusManager.Inst;
		if (!inst.IsCardHadBonus(CardId))
		{
			calcNoBonus();
			return;
		}
		Hp = CardFormulaManager.Calc_Hp(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.Hp), inst.GetFitBonusPrecentage(CardId, AttributeType.Hp), inst.GetKitPrecentage(CardId, AttributeType.Hp));
		Armor = CardFormulaManager.Calc_Armor(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.Armor), inst.GetFitBonusPrecentage(CardId, AttributeType.Armor), inst.GetKitPrecentage(CardId, AttributeType.Armor));
		WeaponForce = CardFormulaManager.Calc_MainWeaponForce(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.WeaponForce), inst.GetFitBonusPrecentage(CardId, AttributeType.WeaponForce), inst.GetKitPrecentage(CardId, AttributeType.WeaponForce));
		SecondWeaponForce = CardFormulaManager.Calc_SecondWeaponForce(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.SecondWeaponForce), inst.GetFitBonusPrecentage(CardId, AttributeType.SecondWeaponForce), inst.GetKitPrecentage(CardId, AttributeType.SecondWeaponForce));
		MotorValue = CardFormulaManager.Calc_MotorValue(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.MotorValue), inst.GetFitBonusPrecentage(CardId, AttributeType.MotorValue), inst.GetKitPrecentage(CardId, AttributeType.MotorValue));
		Defense = CardFormulaManager.Calc_Defense(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.Defense), inst.GetFitBonusPrecentage(CardId, AttributeType.Defense), inst.GetKitPrecentage(CardId, AttributeType.Defense));
		CausalAmend = CardFormulaManager.Calc_Causal(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.Causal), inst.GetFitBonusPrecentage(CardId, AttributeType.Causal), inst.GetKitPrecentage(CardId, AttributeType.Causal));
		FireCtrl = CardFormulaManager.Calc_FireCtrl(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.FireCtrl), inst.GetFitBonusPrecentage(CardId, AttributeType.FireCtrl), inst.GetKitPrecentage(CardId, AttributeType.FireCtrl));
		SecondFireCtrl = CardFormulaManager.Calc_SecondFireCtrl(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.SecondFireCtrl), inst.GetFitBonusPrecentage(CardId, AttributeType.SecondFireCtrl), inst.GetKitPrecentage(CardId, AttributeType.SecondFireCtrl));
		Destroy = CardFormulaManager.Calc_Destroy(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.Destroy), inst.GetKitPrecentage(CardId, AttributeType.Destroy));
		SecondDestroy = CardFormulaManager.Calc_SecondDestroy(EliteStaticInfo, Level, inst.GetAttributeBounsInfo(CardId, EliteStaticInfo, AttributeType.SecondDestroy), inst.GetKitPrecentage(CardId, AttributeType.SecondDestroy));
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(CardId);
		FieldOfView = CardFormulaManager.Calc_FieldOfView(int.Parse(readOnlyDictionary.get_Item("field_of_view")), inst.GetKitPrecentage(CardId, AttributeType.FieldOfView));
		List<int> list = new List<int>();
		string key = Stars + "_" + Elite;
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(key, LogicCache.DicCardExpConfig);
		LogicCache.OrderByDic(listByKey, "level", key, "DicCardExpConfig");
		for (int i = 0; i < listByKey.Count; i++)
		{
			list.Add(int.Parse(listByKey.get_Item(i).get_Item("exp")));
		}
		int num = 0;
		num = ((Level != EliteStaticInfo.LvMax) ? list.get_Item(Level) : list.get_Item(Level - 1));
		MaxExp = num;
	}

	public void SetActiveSkillLevel(Dictionary<string, object> newLv)
	{
		SkillActiveLvDic = GetDicIntFromServer(newLv, SkillActiveLvDic);
	}

	public void SetExtraGetCouunt(int count)
	{
		ExtraGetCount = count;
	}

	public static CardBaseModel CheckIntoBattle(MapData mapData, CardBaseModel cardInfo)
	{
		if (mapData.tryCardList.Contains(cardInfo.CardId) && mapData.tryCardMods.ContainsKey(cardInfo.CardId))
		{
			return mapData.tryCardMods.get_Item(cardInfo.CardId);
		}
		if (!cardInfo.IsSelfCard())
		{
			return mapData.fixedCardModes.get_Item(cardInfo.CardId);
		}
		if (mapData.fixedCardModes.ContainsKey(cardInfo.CardId))
		{
			CardBaseModel cardBaseModel = mapData.fixedCardModes.get_Item(cardInfo.CardId);
			if (cardInfo.Elite != cardBaseModel.Elite)
			{
				if (cardInfo.Elite < cardBaseModel.Elite)
				{
					return cardBaseModel;
				}
				return cardInfo;
			}
			if (cardInfo.Level < cardBaseModel.Level)
			{
				return cardBaseModel;
			}
			return cardInfo;
		}
		if (mapData.useBalance && (cardInfo.Elite < mapData.recommendElite || (cardInfo.Elite == mapData.recommendElite && cardInfo.Level < mapData.recommendLevel)))
		{
			return CardManager.Inst.GetCardByCardId(cardInfo.CardId, mapData.recommendElite, mapData.recommendLevel, initNew: true, cardInfo.SkinId, cardInfo);
		}
		return cardInfo;
	}

	public int GetMaxEliteLevel()
	{
		int num = 0;
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(CardId.ToString(), LogicCache.DicEliteUpConfig);
		for (int i = 0; i < listByKey.Count; i++)
		{
			int num2 = int.Parse(listByKey.get_Item(i).get_Item("elite"));
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}
}
