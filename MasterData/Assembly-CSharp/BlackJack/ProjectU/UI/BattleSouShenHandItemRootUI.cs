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

	public static BattleSouShenHandItemRootUI Create(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleSouShenHandItemRootUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxShortCardUIPrefab.prefab"), _1));
	}

	public void SetSelect(bool _1, bool _1 = false)
	{
	}

	public void SetData(ControllerId _1, BattleSouShenCard _1, bool _1, bool _1, CardRecord _1 = null)
	{
		m_isHandCard = _1;
		if (_1 || m_cardInstanceInfo == null || m_cardInstanceInfo.CardInstanceId != _1._0024NLA())
		{
			m_cardInstanceInfo = new BattleCardInstanceInfo(_1, _1, _1);
		}
		m_internalUI.m_tipsButton.SetActiveSafely(_1: false);
		RefreshUI();
	}

	public void SetData(ControllerId _1, int _1, bool _1, bool _1, CardRecord _1 = null)
	{
		m_isHandCard = _1;
		if (_1 || m_cardInstanceInfo == null || m_cardInstanceInfo.CardInstanceId != _1)
		{
			BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024YQC(_1, _1);
			if (battleSouShenCard == null)
			{
				Debug.LogError($"cardObj==null cardInstanceId:{_1}");
				return;
			}
			m_cardInstanceInfo = new BattleCardInstanceInfo(_1, battleSouShenCard._0024MLA(), _1, _1);
		}
		m_internalUI.m_tipsButton.SetActiveSafely(_1: false);
		RefreshUI();
	}

	public void SetAsFatigueDamageCard()
	{
		m_internalUI.m_tipsButton.SetActiveSafely(_1: false);
		m_mainUIState.SetToUIStateExtra("Normal", true, false);
		m_internalUI.SetAsFatigueDamageCard();
	}

	public void RefreshUI(bool _1 = false)
	{
		if (_1)
		{
			m_cardInstanceInfo.UpdateViewData();
		}
		m_mainUIState.SetToUIStateExtra(m_cardInstanceInfo.IsFume ? "Fume" : "Normal", true, false);
		m_internalUI.RefreshUI(m_cardInstanceInfo, m_isHandCard);
		Transform transform = m_transform.parent.transform.Find("DeclineFeeEffect");
		if ((bool)transform)
		{
			transform.SetActiveSafely(_1: true);
			transform.localScale = (m_cardInstanceInfo.IsTempReduceCost ? Vector3.one : Vector3.zero);
			transform.transform.SetAsLastSibling();
		}
	}

	public UIProcess ShowPlayCardEffect()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_mainUIState, "SmashDown"));
	}

	public void OnDrag(PointerEventData _1)
	{
		if (CanDrag())
		{
			Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024SNb(EventID.SouShenBattleHandCardOnDrag, this, vector);
		}
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (CanDrag())
		{
			Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024SNb(EventID.SouShenBattleHandCardDragBegin, this, vector);
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (CanDrag())
		{
			Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024SNb(EventID.SouShenBattleHandCardDragEnd, this, vector);
		}
	}

	public void SetRectPosition(Vector2 _1)
	{
		if (m_parentTransform == null)
		{
			m_parentTransform = m_transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		}
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, _1, m_canvasCamera, out var localPoint))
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
