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

public class GuildBattleFetterUIController : UIControllerBase
{
	internal class FetterItemInfo
	{
		public int m_fetterId;

		public int m_conditionActorCount;

		public List<ConfigDataGuildBattleFetterInfo> m_fetterInfos = new List<ConfigDataGuildBattleFetterInfo>();

		public int ActiveFetterCount { get; private set; }

		public ConfigDataGuildFetterInfo GuildFetterInfo { get; private set; }

		public void UpdateInfo()
		{
			GuildFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildFetterInfo(m_fetterId);
			ActiveFetterCount = 0;
			m_fetterInfos.ForEach((ConfigDataGuildBattleFetterInfo configDataGuildBattleFetterInfo) =>
			{
				if (configDataGuildBattleFetterInfo.UnlockActorCount <= m_conditionActorCount)
				{
					ActiveFetterCount++;
				}
			});
		}

		public void Clear()
		{
			GuildFetterInfo = null;
			m_fetterInfos.Clear();
		}
	}

	internal class FetterItemUIController : UIControllerBase
	{
		private bool m_isSelect;

		private FetterItemInfo m_fetterItemInfo;

		[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_uiState;

		[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_button;

		[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_icon;

		[AutoBind("./LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_levelText;

		[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_item1;

		[AutoBind("./Item1/Text", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_itemText1;

		[AutoBind("./Item2", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_item2;

		[AutoBind("./Item2/Text", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_itemText2;

		[AutoBind("./Item3", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_item3;

		[AutoBind("./Item3/Text", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_itemText3;

		public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

		private event Action<FetterItemUIController, int, int> EventOnClick;

		public void UpdateView(FetterItemInfo _1)
		{
			m_fetterItemInfo = _1;
			m_icon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(m_fetterItemInfo.GuildFetterInfo.FetterIcon);
			m_levelText.text = m_fetterItemInfo.m_conditionActorCount.ToString();
			m_uiState.SetToUIStateExtra(m_isSelect ? "Select" : "Normal");
			UpdateActorConditionInfo(m_itemText1, m_item1, 0);
			UpdateActorConditionInfo(m_itemText2, m_item2, 1);
			UpdateActorConditionInfo(m_itemText3, m_item3, 2);
			SetSelectState(_1: false);
		}

		private void UpdateActorConditionInfo(Text _1, CommonUIStateController _1, int _1)
		{
			if (m_fetterItemInfo.m_fetterInfos.Count <= _1 || m_fetterItemInfo.m_fetterInfos.get_Item(_1) == null)
			{
				_1.SetActiveSafely(_1: false);
				return;
			}
			int unlockActorCount = m_fetterItemInfo.m_fetterInfos.get_Item(_1).UnlockActorCount;
			_1.text = unlockActorCount.ToString();
			_1.SetToUIStateExtra((m_fetterItemInfo.m_conditionActorCount >= unlockActorCount) ? "Light" : "Dark");
		}

		public void SetSelectState(bool _1)
		{
			m_isSelect = _1;
			if (gameObject.activeInHierarchy)
			{
				m_uiState.SetToUIStateExtra(m_isSelect ? "Select" : "Normal");
			}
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

		public void RegisterClickEvent(Action<FetterItemUIController, int, int> _1)
		{
			EventOnClick = _1;
		}

		private void OnClick()
		{
			if (EventOnClick != null)
			{
				EventOnClick(this, m_fetterItemInfo.m_fetterId, m_fetterItemInfo.m_conditionActorCount);
			}
		}
	}

	private readonly List<int> m_guildFetterTypeList = new List<int>();

	private readonly Dictionary<int, FetterItemInfo> m_itemInfos = new Dictionary<int, FetterItemInfo>();

	private readonly List<FetterItemUIController> m_itemCtrlList = new List<FetterItemUIController>();

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_root;

	[AutoBind("./Root/FetterButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_fetterButtonUIState;

	[AutoBind("./Root/FetterButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_fetterButton;

	[AutoBind("./Root/FetterList/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	[AutoBind("./Root/FetterList/AllFettersButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_allFettersButton;

	[AutoBind("./Root/FetterList/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_fetterScrollRect;

	[AutoBind("./Root/FetterList/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_fetterEasyObjectPool;

	[AutoBind("./Root/FetterList/ScrollView/Viewport/FetterItem", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_fetterItem;

	[AutoBind("./Root/FetterList/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_content;

	[AutoBind("./Root/FetterList/CloseArrow", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeArrow;

	[AutoBind("./Root/FetterList/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_tipsText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_fetterItem);
		GameObjectUtility.AddControllerToGameObject<FetterItemUIController>(m_fetterItem);
		m_fetterItem.SetActiveSafely(_1: false);
		m_fetterEasyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_fetterEasyObjectPool.CreatePools();
		SetButtonClickListener("m_fetterButton", delegate
		{
			Show();
		});
		SetButtonClickListener("m_closeArrow", delegate
		{
			Hide();
		});
		SetButtonClickListener("m_allFettersButton", delegate
		{
			GuildFetterGroupUITask.StartUITask();
		});
	}

	public override void Clear()
	{
		base.Clear();
		m_itemCtrlList.Clear();
		m_fetterEasyObjectPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
	}

	public void Show(bool _1 = false)
	{
		m_root.SetToUIStateExtra("ShowContent", _1);
	}

	public void Hide(bool _1 = false)
	{
		m_root.SetToUIStateExtra("ShowButton", _1);
	}

	public void UpdateFetterButtonUIState(bool _1)
	{
		m_fetterButtonUIState.SetToUIStateExtra(_1 ? "EnemyTeam" : "MyTeam");
	}

	public void UpdateTitleText(string _1)
	{
		m_titleText.text = _1;
	}

	public void UpdateView(List<int> _1)
	{
		CollectCurrentFetters(_1);
		m_tipsText.SetActiveSafely(m_guildFetterTypeList.Count == 0);
		m_guildFetterTypeList.Sort((int key, int key2) =>
		{
			if (m_itemInfos.get_Item(key).ActiveFetterCount > m_itemInfos.get_Item(key2).ActiveFetterCount)
			{
				return -1;
			}
			if (m_itemInfos.get_Item(key).ActiveFetterCount < m_itemInfos.get_Item(key2).ActiveFetterCount)
			{
				return 1;
			}
			if (m_itemInfos.get_Item(key).m_conditionActorCount > m_itemInfos.get_Item(key2).m_conditionActorCount)
			{
				return -1;
			}
			return (m_itemInfos.get_Item(key).m_conditionActorCount < m_itemInfos.get_Item(key2).m_conditionActorCount) ? 1 : 0;
		});
		m_fetterScrollRect.totalCount = m_guildFetterTypeList.Count;
		m_fetterScrollRect.RefillCells();
	}

	private void CollectCurrentFetters(List<int> _1)
	{
		foreach (KeyValuePair<int, FetterItemInfo> itemInfo in m_itemInfos)
		{
			itemInfo.Value.Clear();
		}
		m_itemInfos.Clear();
		m_guildFetterTypeList.Clear();
		foreach (int item in _1)
		{
			ConfigDataGuildBattleActorFetterInfo configDataGuildBattleActorFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleActorFetterInfo(item);
			if (configDataGuildBattleActorFetterInfo == null)
			{
				continue;
			}
			foreach (GuildBattleFetterAttrType fetterAttr in configDataGuildBattleActorFetterInfo.FetterAttrList)
			{
				if (!m_guildFetterTypeList.Contains((int)fetterAttr))
				{
					m_guildFetterTypeList.Add((int)fetterAttr);
				}
				if (!m_itemInfos.ContainsKey((int)fetterAttr))
				{
					m_itemInfos.set_Item((int)fetterAttr, new FetterItemInfo
					{
						m_fetterId = (int)fetterAttr
					});
				}
				m_itemInfos.get_Item((int)fetterAttr).m_conditionActorCount++;
			}
		}
		foreach (KeyValuePair<int, ConfigDataGuildBattleFetterInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataGuildBattleFetterInfo())
		{
			int fetterAttrType = (int)item2.Value.FetterAttrType;
			if (m_guildFetterTypeList.Contains(fetterAttrType))
			{
				m_itemInfos.get_Item(fetterAttrType).m_fetterInfos.Add(item2.Value);
			}
		}
		foreach (KeyValuePair<int, FetterItemInfo> itemInfo2 in m_itemInfos)
		{
			itemInfo2.Value.UpdateInfo();
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		FetterItemUIController component = _1.gameObject.GetComponent<FetterItemUIController>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnItemNeedFill);
		component.RegisterClickEvent(OnFetterItemClick);
		m_itemCtrlList.Add(component);
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		FetterItemUIController fetterItemUIController = _1 as FetterItemUIController;
		if (!(fetterItemUIController == null))
		{
			int itemIndex = fetterItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex >= m_guildFetterTypeList.Count)
			{
				throw new IndexOutOfRangeException("列表下标溢出！");
			}
			fetterItemUIController.UpdateView(m_itemInfos.get_Item(m_guildFetterTypeList.get_Item(itemIndex)));
		}
	}

	private void OnFetterItemClick(FetterItemUIController _1, int _1, int _1)
	{
		Debug.LogError(_1);
		m_itemCtrlList.ForEach((FetterItemUIController fetterItemUIController) =>
		{
			fetterItemUIController.SetSelectState(_1: false);
		});
		_1.SetSelectState(_1: true);
		GuildFetterDetailUITask.StartUITask(_1, _1);
	}
}
