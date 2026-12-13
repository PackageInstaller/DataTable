using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using UnityEngine;

[CreateAssetMenu(menuName = "GMAsset/CreateMarvelData")]
public class GMMarvelData : ScriptableObject
{
	[Serializable]
	public class GMMarvelModule
	{
		[Serializable]
		public struct Item
		{
			public int m_type;

			public int m_id;

			public int m_count;
		}

		[Serializable]
		public struct SoulItem
		{
			public int m_id;

			public int m_count;

			public int m_level;

			[Header("属性key:value,例如1:100|2:200")]
			public string m_properties;
		}

		[Serializable]
		public struct RiftSectionItem
		{
			public int m_id;

			public int m_grade;

			[Header("填1表示完成该关所有成就")]
			public List<int> m_achieveIds;

			[Header("填1表示获得该关所有宝箱")]
			public List<int> m_boxIds;
		}

		[Serializable]
		public struct CharacterEquipInfo
		{
			[Header("设置防具品阶")]
			public int m_section;

			[Header("头盔卷轴")]
			public int m_cuirassScrollId;

			[Header("胸甲卷轴")]
			public int m_helmetScrollId;

			[Header("挂饰卷轴")]
			public int m_hangingScrollId;

			[Header("用器卷轴")]
			public int m_utensilScrollId;
		}

		[Serializable]
		public struct Character
		{
			[Header("英雄id")]
			public int m_charId;

			[Header("英雄星数")]
			public int m_charStar;

			[Header("五内品阶")]
			public InnerPower m_inner;

			[Header("英雄等级")]
			public int m_charLevel;

			[Header("英雄防具")]
			public CharacterEquipInfo m_equipInfo;

			[Header("武器升阶等级")]
			public int m_weaponGrade;

			[Header("设置武器强化等级")]
			public int m_weaponEnhanceLevel;

			[Header("镶嵌魂魄的ids(数量不能大于武器开槽数)")]
			public int[] m_inlaySoulItemIds;

			[Header("镶嵌魂魄的ids(数量不能大于武器开槽数)")]
			public string m_newInlaySoulItemIds;
		}

		[Serializable]
		public struct InnerPower
		{
			public int m_support1Level;

			public int m_support2Level;

			public int m_mainLevel;
		}

		[Serializable]
		public struct Currency
		{
			[Header("货币类型")]
			public CurrencyType m_type;

			[Header("货币数量")]
			public long m_count;
		}

		[Header("index（仅显示用）")]
		public int m_index;

		[Header("货币")]
		public Currency[] m_currency;

		[Header("物品列表")]
		public Item[] m_items;

		[Header("魂魄列表")]
		public SoulItem[] m_soulItems;

		[Header("英雄卡册")]
		public Character[] m_characters;

		[Header("剧情ID列表 多个ID用|分隔")]
		public string m_scenarioIds;

		[Header("玩家等级")]
		public int m_playerLevel;

		[Header("成就ID")]
		public int[] m_achievementIds;

		[Header("完成所有的时轮宫关卡")]
		public bool m_completeAllRiftSection = true;

		[Header("时轮宫关卡")]
		public RiftSectionItem[] m_riftSections;

		[Header("英灵镶嵌的魂魄等级")]
		public int m_charInlaySoulLevel;

		[Header("完成营地对话 0代表完成所有对话")]
		public int m_completeOperationInCamp;

		[Header("秘境")]
		public SecretsComplete[] m_secrets;
	}

	[Serializable]
	public class SecretsComplete
	{
		[Header("秘境类型")]
		public SecretsCopyType m_secretsCopyType;

		[Header("关卡id")]
		public int m_sectionId;
	}

	[Header("一键大号模板列表")]
	public GMMarvelModule[] m_gmMarvelModules;

	private const string MarvelDataPath = "Assets/GameProject/RuntimeAssets/Resources_ABS/GMMarvelData.asset";

	public static GMMarvelData Instance => ResourceManager.Instance.LoadAssetSync<GMMarvelData>("Assets/GameProject/RuntimeAssets/Resources_ABS/GMMarvelData.asset");

	private void OnValidate()
	{
		if (m_gmMarvelModules != null)
		{
			for (int i = 0; i < m_gmMarvelModules.Length; i++)
			{
				m_gmMarvelModules[i].m_index = i;
			}
		}
	}
}
