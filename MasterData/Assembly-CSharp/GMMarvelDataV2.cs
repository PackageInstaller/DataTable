using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "GMAsset/CreateMarvelDataV2")]
public class GMMarvelDataV2 : SerializedScriptableObject
{
	[Serializable]
	public class GMMarvelModuleV2
	{
		[Serializable]
		public struct Character
		{
			[Header("英雄id")]
			public int m_charId;
		}

		[Serializable]
		public struct FilterCondition
		{
			[Header("职业")]
			public List<CareerType> m_careerTypes;

			[Header("属相")]
			public List<ActorSign> m_actorSign;

			[Header("英灵ID")]
			public List<int> m_charIds;

			public FilterCondition Copy()
			{
				FilterCondition result = default;
				if (!m_careerTypes.IsNullOrEmpty())
				{
					result.m_careerTypes = new List<CareerType>();
					result.m_careerTypes.AddRange(m_careerTypes);
				}
				if (!m_actorSign.IsNullOrEmpty())
				{
					result.m_actorSign = new List<ActorSign>();
					result.m_actorSign.AddRange(m_actorSign);
				}
				if (!m_charIds.IsNullOrEmpty())
				{
					result.m_charIds = new List<int>();
					result.m_charIds.AddRange(m_charIds);
				}
				return result;
			}
		}

		[Serializable]
		public struct EquipInlaySoulInfo
		{
			public FilterCondition m_filterCondition;

			public string m_equipInfo;

			public string m_newInlaySoulItemIds;

			public EquipInlaySoulInfo Copy()
			{
				return new EquipInlaySoulInfo
				{
					m_filterCondition = m_filterCondition.Copy(),
					m_equipInfo = m_equipInfo,
					m_newInlaySoulItemIds = m_newInlaySoulItemIds
				};
			}
		}

		[Header("货币")]
		public List<GMMarvelData.GMMarvelModule.Currency> m_currency;

		[Header("物品列表")]
		public List<GMMarvelData.GMMarvelModule.Item> m_items;

		[Header("魂魄列表")]
		public List<GMMarvelData.GMMarvelModule.SoulItem> m_soulItems;

		[Header("英雄卡册(列表为空则对所有英灵生效)")]
		public List<Character> m_characters;

		[Header("剧情ID列表 多个ID用|分隔")]
		public string m_scenarioIds;

		[Header("玩家等级")]
		public int m_playerLevel;

		[Header("英灵等级")]
		public int m_charLevel;

		[Header("英雄星数")]
		public int m_charStar;

		[Header("五内品阶")]
		public GMMarvelData.GMMarvelModule.InnerPower m_inner;

		[Header("武器升阶等级")]
		public int m_weaponGrade;

		[Header("设置武器强化等级")]
		public int m_weaponEnhanceLevel;

		[Header("星之晶等级")]
		public int m_starCrystalSlotLevel;

		[Header("列星等级")]
		public int m_stargazingLevel;

		[Header("星魂是否全开(列星中的大星)")]
		public bool m_bigStarOpen;

		[Header("神兵是否全开")]
		public bool m_divineWeaponOpen;

		[Header("内力精进是否升满")]
		public bool m_innerForceMax;

		[Header("内力3C技能是否全开")]
		public bool m_innerForceSkillOpen;

		[Header("援袭绝学是否全部解锁")]
		public bool m_reinforceAllOpen;

		[Header("英灵皮肤是否全部获得")]
		public bool m_charSkinOpen;

		[Header("成就ID")]
		public List<int> m_achievementIds;

		[Header("完成所有的时轮宫关卡")]
		public bool m_completeAllRiftSection = true;

		[Header("时轮宫关卡")]
		public List<GMMarvelData.GMMarvelModule.RiftSectionItem> m_riftSections;

		[Header("英灵镶嵌的魂魄等级")]
		public int m_charInlaySoulLevel;

		[Header("完成营地对话 0代表完成所有对话")]
		public int m_completeOperationInCamp;

		[Header("秘境")]
		public List<GMMarvelData.SecretsComplete> m_secrets;

		[Header("饰品魂石")]
		public List<EquipInlaySoulInfo> m_equipInlaySoulInfo;

		[Header("设置防具品阶")]
		public int m_section;

		public void Copy()
		{
			GMMarvelModuleV2 gMMarvelModuleV = new GMMarvelModuleV2();
			if (!m_currency.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_currency = new List<GMMarvelData.GMMarvelModule.Currency>();
				gMMarvelModuleV.m_currency.AddRange(m_currency);
			}
			if (!m_items.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_items = new List<GMMarvelData.GMMarvelModule.Item>();
				gMMarvelModuleV.m_items.AddRange(m_items);
			}
			if (!m_soulItems.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_soulItems = new List<GMMarvelData.GMMarvelModule.SoulItem>();
				gMMarvelModuleV.m_soulItems.AddRange(m_soulItems);
			}
			if (!m_characters.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_characters = new List<Character>();
				gMMarvelModuleV.m_characters.AddRange(m_characters);
			}
			if (!m_achievementIds.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_achievementIds = new List<int>();
				gMMarvelModuleV.m_achievementIds.AddRange(m_achievementIds);
			}
			if (!m_riftSections.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_riftSections = new List<GMMarvelData.GMMarvelModule.RiftSectionItem>();
				gMMarvelModuleV.m_riftSections.AddRange(m_riftSections);
			}
			if (!m_secrets.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_secrets = new List<GMMarvelData.SecretsComplete>();
				gMMarvelModuleV.m_secrets.AddRange(m_secrets);
			}
			if (!m_equipInlaySoulInfo.IsNullOrEmpty())
			{
				gMMarvelModuleV.m_equipInlaySoulInfo = new List<EquipInlaySoulInfo>();
				foreach (EquipInlaySoulInfo item in m_equipInlaySoulInfo)
				{
					gMMarvelModuleV.m_equipInlaySoulInfo.Add(item.Copy());
				}
			}
			gMMarvelModuleV.m_scenarioIds = m_scenarioIds;
			gMMarvelModuleV.m_playerLevel = m_playerLevel;
			gMMarvelModuleV.m_charLevel = m_charLevel;
			gMMarvelModuleV.m_charStar = m_charStar;
			gMMarvelModuleV.m_inner = m_inner;
			gMMarvelModuleV.m_weaponGrade = m_weaponGrade;
			gMMarvelModuleV.m_weaponEnhanceLevel = m_weaponEnhanceLevel;
			gMMarvelModuleV.m_starCrystalSlotLevel = m_starCrystalSlotLevel;
			gMMarvelModuleV.m_stargazingLevel = m_stargazingLevel;
			gMMarvelModuleV.m_bigStarOpen = m_bigStarOpen;
			gMMarvelModuleV.m_divineWeaponOpen = m_divineWeaponOpen;
			gMMarvelModuleV.m_innerForceMax = m_innerForceMax;
			gMMarvelModuleV.m_innerForceSkillOpen = m_innerForceSkillOpen;
			gMMarvelModuleV.m_reinforceAllOpen = m_reinforceAllOpen;
			gMMarvelModuleV.m_charSkinOpen = m_charSkinOpen;
			gMMarvelModuleV.m_completeAllRiftSection = m_completeAllRiftSection;
			gMMarvelModuleV.m_charInlaySoulLevel = m_charInlaySoulLevel;
			gMMarvelModuleV.m_completeOperationInCamp = m_completeOperationInCamp;
			gMMarvelModuleV.m_section = m_section;
			System.Random random = new System.Random();
			string key = random.Next(int.MaxValue).ToString();
			while (Instance.m_gmMarvelModules.ContainsKey(key))
			{
				key = random.Next(int.MaxValue).ToString();
			}
			Instance.m_gmMarvelModules.Add(key, gMMarvelModuleV);
		}
	}

	[Header("一键大号模板列表")]
	public Dictionary<string, GMMarvelModuleV2> m_gmMarvelModules;

	private const string MarvelDataPath = "Assets/GameProject/RuntimeAssets/Resources_ABS/GMMarvelDataV2.asset";

	public static GMMarvelDataV2 Instance => ResourceManager.Instance.LoadAssetSync<GMMarvelDataV2>("Assets/GameProject/RuntimeAssets/Resources_ABS/GMMarvelDataV2.asset");

	private void OnValidate()
	{
	}
}
