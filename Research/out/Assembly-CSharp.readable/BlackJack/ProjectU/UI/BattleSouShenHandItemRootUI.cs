using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class BattleSouShenHandItemRootUI : UIControllerBase, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public BattleSouShenHandItemInternalUI m_internalUI;

	public BattleCardInstanceInfo m_cardInstanceInfo;

	public RectTransform m_parentTransform;

	public Camera m_canvasCamera;

	public bool m_canDrag;

	public bool m_isHandCard;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_transform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./CardItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardItemDummy;

	public const string m_cardItemResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxShortCardUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_internalUI = BattleSouShenHandItemInternalUI.Create(m_cardItemDummy.transform);
	}

	public static BattleSouShenHandItemRootUI Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleSouShenHandItemRootUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxShortCardUIPrefab.prefab"), p1));
	}

	public void SetSelect(bool p1, bool p2 = false)
	{
	}

	public void SetData(ControllerId p1, BattleSouShenCard p2, bool p3, bool p4, CardRecord p5 = null)
	{
		m_isHandCard = p4;
		if (p3 || m_cardInstanceInfo == null || m_cardInstanceInfo.CardInstanceId != p2._0024imA())
		{
			m_cardInstanceInfo = new BattleCardInstanceInfo(p2, p1, p5);
		}
		m_internalUI.m_tipsButton.SetActiveSafely(p2: false);
		RefreshUI();
	}

	public void SetData(ControllerId p1, int p2, bool p3, bool p4, CardRecord p5 = null)
	{
		m_isHandCard = p4;
		if (p3 || m_cardInstanceInfo == null || m_cardInstanceInfo.CardInstanceId != p2)
		{
			BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024BWC(p1, p2);
			if (battleSouShenCard == null)
			{
				Debug.LogError($"cardObj==null cardInstanceId:{p2}");
				return;
			}
			m_cardInstanceInfo = new BattleCardInstanceInfo(p2, battleSouShenCard._0024hmA(), p1, p5);
		}
		m_internalUI.m_tipsButton.SetActiveSafely(p2: false);
		RefreshUI();
	}

	public void SetAsFatigueDamageCard()
	{
		m_internalUI.m_tipsButton.SetActiveSafely(p2: false);
		m_mainUIState.SetToUIStateExtra("Normal", p2: true, p3: false);
		m_internalUI.SetAsFatigueDamageCard();
	}

	public void RefreshUI(bool p1 = false)
	{
		if (p1)
		{
			m_cardInstanceInfo.UpdateViewData();
		}
		m_mainUIState.SetToUIStateExtra(m_cardInstanceInfo.IsFume ? "Fume" : "Normal", p2: true, p3: false);
		m_internalUI.RefreshUI(m_cardInstanceInfo, m_isHandCard);
		Transform transform = m_transform.parent.transform.Find("DeclineFeeEffect");
		if ((bool)transform)
		{
			transform.SetActiveSafely(p2: true);
			transform.localScale = (m_cardInstanceInfo.IsTempReduceCost ? Vector3.one : Vector3.zero);
			transform.transform.SetAsLastSibling();
		}
	}

	public UIProcess ShowPlayCardEffect()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_mainUIState, "SmashDown"));
	}

	public void OnDrag(PointerEventData p1)
	{
		if (CanDrag())
		{
			Vector2 p2 = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024cOb(EventID.SouShenBattleHandCardOnDrag, this, p2);
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (CanDrag())
		{
			Vector2 p2 = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024cOb(EventID.SouShenBattleHandCardDragBegin, this, p2);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (CanDrag())
		{
			Vector2 p2 = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024cOb(EventID.SouShenBattleHandCardDragEnd, this, p2);
		}
	}

	public void SetRectPosition(Vector2 p1)
	{
		if (m_parentTransform == null)
		{
			m_parentTransform = m_transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		}
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, p1, m_canvasCamera, out var localPoint))
		{
			m_transform.anchoredPosition = localPoint;
		}
	}

	private bool CanDrag()
	{
		if (!BattleStaticVar.IsHostTeamActiveInClient)
		{
			return false;
		}
		if (!BattleLocalManager.Instance.IsReplaying)
		{
			return m_isHandCard;
		}
		return false;
	}
}
