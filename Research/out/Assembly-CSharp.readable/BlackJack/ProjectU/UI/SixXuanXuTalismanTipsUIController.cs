using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanTipsUIController : UIControllerBase
{
	private const float TipsGap = 0f;

	private const float EdgePadding = 16f;

	private const float DeriveItemGap = 16f;

	private SixXuanXuTalismanItemUIController m_itemCtrl;

	private RectTransform m_deriveItemRoot;

	private SixXuanXuTalismanItemUIController m_deriveItemCtrl;

	private ConfigDataSixXuanXuTalismanInfo m_talismanConfig;

	private ConfigDataSixXuanXuTalismanInfo m_deriveTalismanConfig;

	private GameObject m_anchor;

	private SixXuanXuTalismanTipsShowSide m_preferredSide = SixXuanXuTalismanTipsShowSide.Right;

	private bool m_showDeriveItem;

	private readonly Vector3[] m_rectWorldCorners = new Vector3[4];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_blackBGButton;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, true)]
	public RectTransform m_itemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitTalismanItemCtrl();
	}

	public void UpdateView(int p1, bool p2)
	{
		m_talismanConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1);
		m_deriveTalismanConfig = null;
		SetDeriveItemVisible(p1: false);
		if (m_itemCtrl != null)
		{
			m_itemCtrl.SetShowDeriveTalismanEntry(!p2, p2: false);
			m_itemCtrl.UpdateView(m_talismanConfig);
		}
		if (m_talismanConfig != null)
		{
			m_deriveTalismanConfig = GetDeriveTalismanConfig(m_talismanConfig);
		}
	}

	public void UpdatePosition(GameObject p1, SixXuanXuTalismanTipsShowSide p2)
	{
		m_anchor = p1;
		m_preferredSide = p2;
		RectTransform itemRoot = m_itemRoot;
		RectTransform rectTransform = ((p1 != null) ? (p1.transform as RectTransform) : null);
		RectTransform rectTransform2 = ((itemRoot != null) ? (itemRoot.parent as RectTransform) : null);
		if (!(itemRoot == null) && !(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector2 validSize = GetValidSize(itemRoot);
			Bounds anchorBounds = GetAnchorBounds(rectTransform2, rectTransform);
			SixXuanXuTalismanTipsShowSide sixXuanXuTalismanTipsShowSide = p2;
			Vector2 p3 = BuildCandidatePosition(anchorBounds, validSize, sixXuanXuTalismanTipsShowSide);
			if (IsOverflowOnShowSide(rectTransform2.rect, validSize, p3, sixXuanXuTalismanTipsShowSide))
			{
				sixXuanXuTalismanTipsShowSide = GetOppositeSide(p2);
				p3 = BuildCandidatePosition(anchorBounds, validSize, sixXuanXuTalismanTipsShowSide);
			}
			itemRoot.anchoredPosition = ClampInsideParent(rectTransform2.rect, validSize, p3);
			UpdateDeriveItemPosition(rectTransform2.rect, validSize);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	private Vector2 BuildCandidatePosition(Bounds p1, Vector2 p2, SixXuanXuTalismanTipsShowSide p3)
	{
		Vector2 vector = new Vector2(p1.center.x, p1.center.y);
		Vector2 vector2 = new Vector2(p1.size.x, p1.size.y);
		return p3 switch
		{
			SixXuanXuTalismanTipsShowSide.Left => vector + new Vector2((0f - (p2.x + vector2.x)) * 0.5f - 0f, 0f), 
			SixXuanXuTalismanTipsShowSide.Right => vector + new Vector2((p2.x + vector2.x) * 0.5f + 0f, 0f), 
			SixXuanXuTalismanTipsShowSide.Up => vector + new Vector2(0f, (p2.y + vector2.y) * 0.5f + 0f), 
			_ => vector + new Vector2(0f, (0f - (p2.y + vector2.y)) * 0.5f - 0f), 
		};
	}

	private Bounds GetAnchorBounds(RectTransform p1, RectTransform p2)
	{
		Rect rect = p2.rect;
		if (rect.width > 0f && rect.height > 0f)
		{
			return GetRectBoundsInParent(p1, p2);
		}
		Bounds result = RectTransformUtility.CalculateRelativeRectTransformBounds(p1, p2);
		if (result.size.x > 0f && result.size.y > 0f)
		{
			return result;
		}
		Vector2 validSize = GetValidSize(p2);
		return new Bounds(p1.InverseTransformPoint(p2.position), new Vector3(validSize.x, validSize.y, 0f));
	}

	private Bounds GetRectBoundsInParent(RectTransform p1, RectTransform p2)
	{
		p2.GetWorldCorners(m_rectWorldCorners);
		Vector3 vector = p1.InverseTransformPoint(m_rectWorldCorners[0]);
		Vector3 vector2 = vector;
		for (int i = 1; i < m_rectWorldCorners.Length; i++)
		{
			Vector3 rhs = p1.InverseTransformPoint(m_rectWorldCorners[i]);
			vector = Vector3.Min(vector, rhs);
			vector2 = Vector3.Max(vector2, rhs);
		}
		return new Bounds((vector + vector2) * 0.5f, vector2 - vector);
	}

	private bool IsOverflowOnShowSide(Rect p1, Vector2 p2, Vector2 p3, SixXuanXuTalismanTipsShowSide p4)
	{
		return p4 switch
		{
			SixXuanXuTalismanTipsShowSide.Left => p3.x - p2.x * 0.5f < p1.xMin + 16f, 
			SixXuanXuTalismanTipsShowSide.Right => p3.x + p2.x * 0.5f > p1.xMax - 16f, 
			SixXuanXuTalismanTipsShowSide.Up => p3.y + p2.y * 0.5f > p1.yMax - 16f, 
			_ => p3.y - p2.y * 0.5f < p1.yMin + 16f, 
		};
	}

	private Vector2 ClampInsideParent(Rect p1, Vector2 p2, Vector2 p3)
	{
		float num = p2.x * 0.5f;
		float num2 = p2.y * 0.5f;
		float num3 = p1.xMin + num + 16f;
		float num4 = p1.xMax - num - 16f;
		float num5 = p1.yMin + num2 + 16f;
		float num6 = p1.yMax - num2 - 16f;
		p3.x = ((num3 <= num4) ? Mathf.Clamp(p3.x, num3, num4) : p1.center.x);
		p3.y = ((num5 <= num6) ? Mathf.Clamp(p3.y, num5, num6) : p1.center.y);
		return p3;
	}

	private Vector2 GetValidSize(RectTransform p1)
	{
		Rect rect = p1.rect;
		return new Vector2((rect.width > 0f) ? rect.width : 300f, (rect.height > 0f) ? rect.height : 240f);
	}

	private SixXuanXuTalismanTipsShowSide GetOppositeSide(SixXuanXuTalismanTipsShowSide p1)
	{
		return p1 switch
		{
			SixXuanXuTalismanTipsShowSide.Left => SixXuanXuTalismanTipsShowSide.Right, 
			SixXuanXuTalismanTipsShowSide.Right => SixXuanXuTalismanTipsShowSide.Left, 
			SixXuanXuTalismanTipsShowSide.Up => SixXuanXuTalismanTipsShowSide.Down, 
			_ => SixXuanXuTalismanTipsShowSide.Up, 
		};
	}

	private void InitTalismanItemCtrl()
	{
		if (m_itemRoot == null)
		{
			return;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
		if (asset == null)
		{
			Debug.LogWarningFormat("SixXuanXu talisman tips item prefab is null, path:{0}.", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
			return;
		}
		m_itemCtrl = CreateTalismanItemCtrl(asset);
		if (m_itemCtrl != null)
		{
			ConfigTalismanItemRect(m_itemCtrl, Vector2.zero);
			m_itemCtrl.EventOnDeriveTalismanClick += OnDeriveTalismanClick;
		}
		m_deriveItemCtrl = CreateTalismanItemCtrl(asset);
		if (m_deriveItemCtrl != null)
		{
			m_deriveItemRoot = m_deriveItemCtrl.transform as RectTransform;
			ConfigTalismanItemRect(m_deriveItemCtrl, Vector2.zero);
			m_deriveItemCtrl.gameObject.SetActiveSafely(p2: false);
		}
	}

	public override void Clear()
	{
		if (m_itemCtrl != null)
		{
			m_itemCtrl.EventOnDeriveTalismanClick -= OnDeriveTalismanClick;
		}
		base.Clear();
	}

	private SixXuanXuTalismanItemUIController CreateTalismanItemCtrl(GameObject p1)
	{
		return GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanItemUIController>(GameObjectUtility.CreateObject(p1, m_itemRoot.transform));
	}

	private void ConfigTalismanItemRect(SixXuanXuTalismanItemUIController p1, Vector2 p2)
	{
		if (!(p1 == null))
		{
			RectTransform rectTransform = p1.transform as RectTransform;
			if (!(rectTransform == null))
			{
				rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
				rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				rectTransform.anchoredPosition = p2;
			}
		}
	}

	private ConfigDataSixXuanXuTalismanInfo GetDeriveTalismanConfig(ConfigDataSixXuanXuTalismanInfo p1)
	{
		if (p1 == null || p1.DeriveTalisman <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1.DeriveTalisman);
	}

	private void OnDeriveTalismanClick(SixXuanXuTalismanItemUIController p1)
	{
		if (!m_showDeriveItem && m_deriveTalismanConfig != null)
		{
			SetDeriveItemVisible(p1: true);
			if (m_anchor != null)
			{
				UpdatePosition(m_anchor, m_preferredSide);
			}
		}
	}

	private void SetDeriveItemVisible(bool p1)
	{
		m_showDeriveItem = p1 && m_deriveItemCtrl != null && m_deriveTalismanConfig != null;
		if (!(m_deriveItemCtrl == null))
		{
			m_deriveItemCtrl.gameObject.SetActiveSafely(m_showDeriveItem);
			if (m_showDeriveItem)
			{
				m_deriveItemCtrl.SetShowDeriveTalismanEntry(p1: false, p2: false);
				m_deriveItemCtrl.UpdateView(m_deriveTalismanConfig);
			}
		}
	}

	private void UpdateDeriveItemPosition(Rect p1, Vector2 p2)
	{
		if (m_showDeriveItem && !(m_deriveItemRoot == null))
		{
			Vector2 validSize = GetValidSize(m_deriveItemRoot);
			SixXuanXuTalismanTipsShowSide sixXuanXuTalismanTipsShowSide = SixXuanXuTalismanTipsShowSide.Right;
			if (!CanShowDeriveItemAtSide(p1, m_itemRoot.anchoredPosition, p2, validSize, SixXuanXuTalismanTipsShowSide.Right) && CanShowDeriveItemAtSide(p1, m_itemRoot.anchoredPosition, p2, validSize, SixXuanXuTalismanTipsShowSide.Left))
			{
				sixXuanXuTalismanTipsShowSide = SixXuanXuTalismanTipsShowSide.Left;
			}
			ArrangeDeriveItem(sixXuanXuTalismanTipsShowSide, p2, validSize);
			m_itemRoot.anchoredPosition = ClampTalismanItemsInsideParent(p1, m_itemRoot.anchoredPosition, p2, validSize, sixXuanXuTalismanTipsShowSide);
		}
	}

	private bool CanShowDeriveItemAtSide(Rect p1, Vector2 p2, Vector2 p3, Vector2 p4, SixXuanXuTalismanTipsShowSide p5)
	{
		Vector2 vector = p2 + GetDeriveItemAnchoredPosition(p3, p4, p5);
		if (vector.x - p4.x * 0.5f >= p1.xMin + 16f && vector.x + p4.x * 0.5f <= p1.xMax - 16f && vector.y - p4.y * 0.5f >= p1.yMin + 16f)
		{
			return vector.y + p4.y * 0.5f <= p1.yMax - 16f;
		}
		return false;
	}

	private void ArrangeDeriveItem(SixXuanXuTalismanTipsShowSide p1, Vector2 p2, Vector2 p3)
	{
		ConfigTalismanItemRect(m_deriveItemCtrl, GetDeriveItemAnchoredPosition(p2, p3, p1));
	}

	private Vector2 GetDeriveItemAnchoredPosition(Vector2 p1, Vector2 p2, SixXuanXuTalismanTipsShowSide p3)
	{
		float num = ((p3 == SixXuanXuTalismanTipsShowSide.Left) ? (-1f) : 1f);
		return new Vector2(((p1.x + p2.x) * 0.5f + 16f) * num, 0f);
	}

	private Vector2 ClampTalismanItemsInsideParent(Rect p1, Vector2 p2, Vector2 p3, Vector2 p4, SixXuanXuTalismanTipsShowSide p5)
	{
		Vector2 vector = p2 + GetDeriveItemAnchoredPosition(p3, p4, p5);
		float p6 = Mathf.Min(p2.x - p3.x * 0.5f, vector.x - p4.x * 0.5f);
		float p7 = Mathf.Max(p2.x + p3.x * 0.5f, vector.x + p4.x * 0.5f);
		float p8 = Mathf.Min(p2.y - p3.y * 0.5f, vector.y - p4.y * 0.5f);
		float p9 = Mathf.Max(p2.y + p3.y * 0.5f, vector.y + p4.y * 0.5f);
		p2.x += GetClampOffset(p1.xMin + 16f, p1.xMax - 16f, p6, p7, p1.center.x);
		p2.y += GetClampOffset(p1.yMin + 16f, p1.yMax - 16f, p8, p9, p1.center.y);
		return p2;
	}

	private float GetClampOffset(float p1, float p2, float p3, float p4, float p5)
	{
		if (p4 - p3 > p2 - p1)
		{
			return p5 - (p3 + p4) * 0.5f;
		}
		if (p3 < p1)
		{
			return p1 - p3;
		}
		if (p4 > p2)
		{
			return p2 - p4;
		}
		return 0f;
	}
}
