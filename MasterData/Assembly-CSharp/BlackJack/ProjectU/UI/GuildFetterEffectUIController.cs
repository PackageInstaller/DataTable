using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildFetterEffectUIController : UIControllerBase
{
	public class FetterEffectItemUIController : UIControllerBase
	{
		private ConfigDataGuildFetterInfo m_guildFetterInfo;

		[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_button;

		[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_icon;

		[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_selectImage;

		public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

		private event Action<FetterEffectItemUIController, int> EventOnClick;

		public void UpdateView(ConfigDataGuildFetterInfo _1)
		{
			m_guildFetterInfo = _1;
			m_icon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(m_guildFetterInfo.FetterIcon);
			m_selectImage.SetActiveSafely(_1: false);
		}

		public void SetSelectState(bool _1)
		{
			m_selectImage.SetActiveSafely(_1);
		}

		public void Init()
		{
			ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
			ScrollItemCtrl.Init(this);
			m_button.OnClick.RemoveListener(OnClick);
			m_button.OnClick.AddListener(OnClick);
		}

		public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
		{
			ScrollItemCtrl.EventOnUIItemNeedFill = _1;
		}

		public void RegisterClickEvent(Action<FetterEffectItemUIController, int> _1)
		{
			EventOnClick = _1;
		}

		private void OnClick()
		{
			if (EventOnClick != null)
			{
				EventOnClick(this, m_guildFetterInfo.ID);
			}
		}
	}

	public class FetterEffectDescItemUIController : UIControllerBase
	{
		[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_title;

		[AutoBind("./LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_level;

		[AutoBind("./ScrollRect/ViewPort/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_desc;

		public void UpdateView(ConfigDataGuildBattleFetterInfo _1)
		{
			gameObject.SetActiveSafely(_1: true);
			m_title.text = _1.Title;
			m_level.text = _1.UnlockActorCount.ToString();
			m_desc.text = _1.Description;
		}

		public void Hide()
		{
			gameObject.SetActiveSafely(_1: false);
		}
	}

	private int m_currentSelectFetterId;

	private bool m_selectFirstFlag;

	private readonly List<int> m_guildFetterList = new List<int>();

	private readonly Dictionary<int, List<ConfigDataGuildBattleFetterInfo>> m_guildFetterInfoDic = new Dictionary<int, List<ConfigDataGuildBattleFetterInfo>>();

	private readonly List<FetterEffectItemUIController> m_itemCtrlList = new List<FetterEffectItemUIController>();

	private readonly List<FetterEffectDescItemUIController> m_fetterDescCtrlList = new List<FetterEffectDescItemUIController>();

	[AutoBind("./FetterName/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./FetterDesc/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_content;

	[AutoBind("./FetterDesc/Viewport/Content/SkillDescItem", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_skillDescItem;

	[AutoBind("./FetterGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_fetterVerticalScrollRect;

	[AutoBind("./FetterGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_fetterEasyObjectPool;

	[AutoBind("./FetterGroup/ItemScrollView/Viewport/FetterItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_fetterItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_fetterItem);
		GameObjectUtility.AddControllerToGameObject<FetterEffectItemUIController>(m_fetterItem);
		m_fetterItem.SetActiveSafely(_1: false);
		m_fetterEasyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_fetterEasyObjectPool.CreatePools();
	}

	public override void Clear()
	{
		base.Clear();
		ClearData();
		m_itemCtrlList.ForEach((FetterEffectItemUIController fetterEffectItemUIController) =>
		{
			fetterEffectItemUIController.Clear();
		});
		m_itemCtrlList.Clear();
		m_fetterDescCtrlList.ForEach((FetterEffectDescItemUIController fetterEffectDescItemUIController) =>
		{
			fetterEffectDescItemUIController.Clear();
		});
		m_fetterDescCtrlList.Clear();
	}

	private void ClearData()
	{
		m_guildFetterList.Clear();
		foreach (KeyValuePair<int, List<ConfigDataGuildBattleFetterInfo>> item in m_guildFetterInfoDic)
		{
			item.Value.Clear();
		}
		m_guildFetterInfoDic.Clear();
	}

	public void Initialize()
	{
		ClearData();
		foreach (KeyValuePair<int, ConfigDataGuildBattleFetterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGuildBattleFetterInfo())
		{
			int fetterAttrType = (int)item.Value.FetterAttrType;
			if (!m_guildFetterList.Contains(fetterAttrType))
			{
				m_guildFetterList.Add(fetterAttrType);
			}
			if (!m_guildFetterInfoDic.ContainsKey(fetterAttrType))
			{
				m_guildFetterInfoDic.set_Item(fetterAttrType, new List<ConfigDataGuildBattleFetterInfo>());
			}
			m_guildFetterInfoDic.get_Item(fetterAttrType).Add(item.Value);
		}
		m_selectFirstFlag = true;
		m_fetterVerticalScrollRect.totalCount = m_guildFetterList.Count;
		m_fetterVerticalScrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		FetterEffectItemUIController component = _1.gameObject.GetComponent<FetterEffectItemUIController>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnItemNeedFill);
		component.RegisterClickEvent(OnFetterItemClick);
		m_itemCtrlList.Add(component);
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		FetterEffectItemUIController fetterEffectItemUIController = _1 as FetterEffectItemUIController;
		if (!(fetterEffectItemUIController == null))
		{
			int itemIndex = fetterEffectItemUIController.ScrollItemCtrl.ItemIndex;
			if (m_selectFirstFlag && itemIndex == 0)
			{
				m_selectFirstFlag = false;
				UpdateFetterDescInfo(m_guildFetterList.get_Item(itemIndex));
			}
			if (itemIndex >= m_guildFetterList.Count)
			{
				throw new IndexOutOfRangeException("列表下标溢出！");
			}
			ConfigDataGuildFetterInfo configDataGuildFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildFetterInfo(m_guildFetterList.get_Item(itemIndex));
			fetterEffectItemUIController.UpdateView(configDataGuildFetterInfo);
			fetterEffectItemUIController.SetSelectState(m_currentSelectFetterId == m_guildFetterList.get_Item(itemIndex));
		}
	}

	private void OnFetterItemClick(FetterEffectItemUIController _1, int _1)
	{
		m_itemCtrlList.ForEach((FetterEffectItemUIController fetterEffectItemUIController) =>
		{
			fetterEffectItemUIController.SetSelectState(_1: false);
		});
		_1.SetSelectState(_1: true);
		UpdateFetterDescInfo(_1);
	}

	private void UpdateFetterDescInfo(int _1)
	{
		ConfigDataGuildFetterInfo configDataGuildFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildFetterInfo(_1);
		m_nameText.text = ((configDataGuildFetterInfo != null) ? configDataGuildFetterInfo.FetterName : string.Empty);
		m_fetterDescCtrlList.ForEach((FetterEffectDescItemUIController fetterEffectDescItemUIController) =>
		{
			fetterEffectDescItemUIController.Hide();
		});
		if (m_guildFetterInfoDic.ContainsKey(_1))
		{
			for (int num = 0; num < m_guildFetterInfoDic.get_Item(_1).Count; num++)
			{
				if (m_fetterDescCtrlList.Count <= num)
				{
					FetterEffectDescItemUIController item = GameObjectUtility.AddControllerToGameObject<FetterEffectDescItemUIController>(GameObjectInstanteUtil.Instantiate(m_skillDescItem, m_content));
					m_fetterDescCtrlList.Add(item);
				}
				m_fetterDescCtrlList.get_Item(num).UpdateView(m_guildFetterInfoDic.get_Item(_1).get_Item(num));
			}
		}
		m_currentSelectFetterId = _1;
	}
}
