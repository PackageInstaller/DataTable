using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildCharacterEffectUIController : UIControllerBase
{
	public class CharacterEffectItemUIController : UIControllerBase
	{
		private List<CharacterPropertyItemUIController> m_propertyItemList = new List<CharacterPropertyItemUIController>();

		[AutoBind("./HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_rarityImage;

		[AutoBind("./HeadGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_icon;

		[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_groupRoot;

		public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

		protected override void OnBindFiledsCompleted()
		{
			base.OnBindFiledsCompleted();
			InitItem();
		}

		private void InitItem()
		{
			m_propertyItemList.Clear();
			foreach (GameObject child in m_groupRoot.GetChildren())
			{
				CharacterPropertyItemUIController item = GameObjectUtility.AddControllerToGameObject<CharacterPropertyItemUIController>(child);
				m_propertyItemList.Add(item);
			}
		}

		public override void Clear()
		{
			base.Clear();
			foreach (CharacterPropertyItemUIController propertyItem in m_propertyItemList)
			{
				propertyItem.Clear();
			}
		}

		public void UpdateView(ConfigDataGuildBattleActorFetterInfo p1)
		{
			foreach (CharacterPropertyItemUIController propertyItem in m_propertyItemList)
			{
				propertyItem.SetActiveSafely(p2: false);
			}
			if (p1 == null)
			{
				return;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.ID);
			if (configDataCharacterInfo != null)
			{
				m_rarityImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterInfo.GetSmallHeadRarityPath());
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
				if (configDataCharacterShowInfo != null)
				{
					m_icon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterShowInfo.CircleHead);
				}
			}
			for (int i = 0; i < m_propertyItemList.Count && i < p1.FetterAttrList.Count; i++)
			{
				ConfigDataGuildFetterInfo configDataGuildFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildFetterInfo((int)p1.FetterAttrList.get_Item(i));
				if (configDataGuildFetterInfo != null)
				{
					m_propertyItemList.get_Item(i).UpdateView(configDataGuildFetterInfo.FetterPropertyName, configDataGuildFetterInfo.FetterPropertyIcon);
				}
			}
		}

		public void Init()
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
			ScrollItemCtrl.Init(this);
			InitItem();
		}

		public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
		{
			ScrollItemCtrl.EventOnUIItemNeedFill = p1;
		}
	}

	public class CharacterPropertyItemUIController : UIControllerBase
	{
		[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_text;

		[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_image;

		public void UpdateView(string p1, string p2)
		{
			gameObject.SetActiveSafely(p2: true);
			m_text.text = p1;
			m_image.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(p2);
		}
	}

	private readonly List<ConfigDataGuildBattleActorFetterInfo> m_characterFetters = new List<ConfigDataGuildBattleActorFetterInfo>();

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_loopVerticalScrollRect;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_easyObjectPool;

	[AutoBind("./ScrollView/Viewport/CharacterFetterItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_characterFetterItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_characterFetterItem);
		GameObjectUtility.AddControllerToGameObject<CharacterEffectItemUIController>(m_characterFetterItem);
		m_characterFetterItem.SetActiveSafely(p2: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	public override void Clear()
	{
		base.Clear();
		m_characterFetters.Clear();
	}

	public void Initialize()
	{
		m_characterFetters.Clear();
		foreach (KeyValuePair<int, ConfigDataGuildBattleActorFetterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGuildBattleActorFetterInfo())
		{
			if (item.Value.IsShow)
			{
				m_characterFetters.Add(item.Value);
			}
		}
		m_loopVerticalScrollRect.totalCount = m_characterFetters.Count;
		m_loopVerticalScrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		CharacterEffectItemUIController component = p2.gameObject.GetComponent<CharacterEffectItemUIController>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnItemNeedFill);
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		CharacterEffectItemUIController characterEffectItemUIController = p1 as CharacterEffectItemUIController;
		if (!(characterEffectItemUIController == null))
		{
			int itemIndex = characterEffectItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex >= m_characterFetters.Count)
			{
				throw new IndexOutOfRangeException("列表下标溢出！");
			}
			ConfigDataGuildBattleActorFetterInfo p2 = m_characterFetters.get_Item(itemIndex);
			characterEffectItemUIController.UpdateView(p2);
		}
	}
}
