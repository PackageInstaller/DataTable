using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ComposeSoulUIController : UIControllerBase
{
	private ConfigDataRecipeInfo m_recipeCfg;

	public SoulIntensifyUITask Belongtask;

	[AutoBind("./Point/Detail/MixtureButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_composeButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Point/Detail/SlotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_slotState;

	[AutoBind("./Point/Detail/CostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costtxt;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootState;

	[AutoBind("./Point/Detail/SlotGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./Point/Detail/SlotGroup/ItemGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propState;

	[AutoBind("./Point/Detail/SlotGroup/ItemGroup/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemicon;

	[AutoBind("./Point/Detail/SlotGroup/ItemGroup/GrayItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_grayitemicon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_composeButton.onClick.AddListener(OnCompose);
		m_closeButton.onClick.AddListener(OnClose);
	}

	public override void Clear()
	{
		_ = GameManager.Instance.PlayerContext;
		base.Clear();
	}

	public void ShowCompose(int p1, int p2)
	{
		m_recipeCfg = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(p1);
		if (m_recipeCfg != null)
		{
			Image grayitemicon = m_grayitemicon;
			Sprite sprite = (m_itemicon.sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(p2, ItemType.ItemType_Soul)));
			grayitemicon.sprite = sprite;
			switch (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p2)?.SoulType ?? SoulStoneType.SoulStoneType_None)
			{
			case SoulStoneType.SoulStoneType_Desolate:
				m_propState.SetToUIStateExtra("Huang");
				break;
			case SoulStoneType.SoulStoneType_Earth:
				m_propState.SetToUIStateExtra("Di");
				break;
			case SoulStoneType.SoulStoneType_Heaven:
				m_propState.SetToUIStateExtra("Tian");
				break;
			}
			m_rootState.SetToUIStateExtra("Show1");
			switch (m_recipeCfg.NeedItems.Count)
			{
			case 3:
				m_slotState.SetToUIStateExtra("3", p2: true);
				break;
			case 4:
				m_slotState.SetToUIStateExtra("4", p2: true);
				break;
			case 5:
				m_slotState.SetToUIStateExtra("5", p2: true);
				break;
			case 6:
				m_slotState.SetToUIStateExtra("6", p2: true);
				break;
			default:
				m_slotState.SetToUIStateExtra("6", p2: true);
				break;
			}
			UpdateState();
		}
	}

	public void UpdateState()
	{
		if (m_recipeCfg == null || !gameObject.activeSelf)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		for (int i = 0; i < m_recipeCfg.NeedItems.Count; i++)
		{
			Transform transform = m_slotState.transform.Find("Slot" + (i + 1));
			if (!(transform == null))
			{
				ComposeSoulUIControllerSlot composeSoulUIControllerSlot = transform.GetComponent<ComposeSoulUIControllerSlot>();
				if (composeSoulUIControllerSlot == null)
				{
					composeSoulUIControllerSlot = GameObjectUtility.AddControllerToGameObject<ComposeSoulUIControllerSlot>(transform.gameObject);
					composeSoulUIControllerSlot.Belongtask = Belongtask;
				}
				composeSoulUIControllerSlot.ShowItem(m_recipeCfg.NeedItems.get_Item(i).ItemId, m_recipeCfg.NeedItems.get_Item(i).ItemType, m_recipeCfg.NeedItems.get_Item(i).Count);
			}
		}
		m_costtxt.text = m_recipeCfg.NeedCurrencyCount.ToString();
		if (m_recipeCfg.NeedCurrencyCount > projectUPlayerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Gold))
		{
			m_costtxt.color = Color.red;
		}
		else
		{
			m_costtxt.color = Color.white;
		}
		int p = 0;
		bool flag = projectUPlayerContext.GamePlayer.CanComposeItem(m_recipeCfg.ID, 1, out p);
		m_composeButton.interactable = flag;
		if (flag)
		{
			m_itemState.SetToUIStateExtra("Enough");
		}
		else
		{
			m_itemState.SetToUIStateExtra("NotEnough");
		}
	}

	public void Hide()
	{
		m_rootState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
		});
	}

	private void OnClose()
	{
		Hide();
	}

	private void OnCompose()
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int p = 0;
		obj.GamePlayer.CanComposeItem(m_recipeCfg.ID, 1, out p);
		if (p != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
			return;
		}
		ComposeItemNetTask composeItemNetTask = new ComposeItemNetTask(m_recipeCfg.ID, 1);
		composeItemNetTask.EventOnStop += (Task task) =>
		{
			if (task is ComposeItemNetTask { IsNetworkError: false } composeItemNetTask2)
			{
				if (composeItemNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(composeItemNetTask2.Result);
				}
				else
				{
					Belongtask.OnComposeFinish();
				}
				Hide();
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		composeItemNetTask.Start();
	}
}
