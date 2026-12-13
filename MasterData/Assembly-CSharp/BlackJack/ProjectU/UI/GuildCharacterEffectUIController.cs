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

		public void UpdateView(ConfigDataGuildBattleActorFetterInfo _1)
		{
			foreach (CharacterPropertyItemUIController propertyItem in m_propertyItemList)
			{
				propertyItem.SetActiveSafely(_1: false);
			}
			if (_1 == null)
			{
				return;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.ID);
			if (configDataCharacterInfo != null)
			{
				m_rarityImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterInfo.GetSmallHeadRarityPath());
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
				if (configDataCharacterShowInfo != null)
				{
					m_icon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterShowInfo.CircleHead);
				}
			}
			for (int i = 0; i < m_propertyItemList.Count && i < _1.FetterAttrList.Count; i++)
			{
				ConfigDataGuildFetterInfo configDataGuildFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildFetterInfo((int)_1.FetterAttrList.get_Item(i));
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

		public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
		{
			ScrollItemCtrl.EventOnUIItemNeedFill = _1;
		}
	}

	public class CharacterPropertyItemUIController : UIControllerBase
	{
		[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_text;

		[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_image;

		public void UpdateView(string _1, string _1)
		{
			gameObject.SetActiveSafely(_1: true);
			m_text.text = _1;
			m_image.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(_1);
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
		m_characterFetterItem.SetActiveSafely(_1: false);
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

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CharacterEffectItemUIController component = _1.gameObject.GetComponent<CharacterEffectItemUIController>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnItemNeedFill);
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		CharacterEffectItemUIController characterEffectItemUIController = _1 as CharacterEffectItemUIController;
		if (!(characterEffectItemUIController == null))
		{
			int itemIndex = characterEffectItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex >= m_characterFetters.Count)
			{
				throw new IndexOutOfRangeException("列表下标溢出！");
			}
			ConfigDataGuildBattleActorFetterInfo configDataGuildBattleActorFetterInfo = m_characterFetters.get_Item(itemIndex);
			characterEffectItemUIController.UpdateView(configDataGuildBattleActorFetterInfo);
		}
	}
}
