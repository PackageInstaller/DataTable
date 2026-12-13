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

	public void UpdateView(int _1, bool _1)
	{
		m_talismanConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1);
		m_deriveTalismanConfig = null;
		SetDeriveItemVisible(_1: false);
		if (m_itemCtrl != null)
		{
			m_itemCtrl.SetShowDeriveTalismanEntry(!_1, _1: false);
			m_itemCtrl.UpdateView(m_talismanConfig);
		}
		if (m_talismanConfig != null)
		{
			m_deriveTalismanConfig = GetDeriveTalismanConfig(m_talismanConfig);
		}
	}

	public void UpdatePosition(GameObject _1, SixXuanXuTalismanTipsShowSide _1)
	{
		m_anchor = _1;
		m_preferredSide = _1;
		RectTransform itemRoot = m_itemRoot;
		RectTransform rectTransform = ((_1 != null) ? (_1.transform as RectTransform) : null);
		RectTransform rectTransform2 = ((itemRoot != null) ? (itemRoot.parent as RectTransform) : null);
		if (!(itemRoot == null) && !(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector2 validSize = GetValidSize(itemRoot);
			Bounds anchorBounds = GetAnchorBounds(rectTransform2, rectTransform);
			SixXuanXuTalismanTipsShowSide sixXuanXuTalismanTipsShowSide = _1;
			Vector2 vector = BuildCandidatePosition(anchorBounds, validSize, sixXuanXuTalismanTipsShowSide);
			if (IsOverflowOnShowSide(rectTransform2.rect, validSize, vector, sixXuanXuTalismanTipsShowSide))
			{
				sixXuanXuTalismanTipsShowSide = GetOppositeSide(_1);
				vector = BuildCandidatePosition(anchorBounds, validSize, sixXuanXuTalismanTipsShowSide);
			}
			itemRoot.anchoredPosition = ClampInsideParent(rectTransform2.rect, validSize, vector);
			UpdateDeriveItemPosition(rectTransform2.rect, validSize);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Show" : "Close", false, true));
	}

	private Vector2 BuildCandidatePosition(Bounds _1, Vector2 _1, SixXuanXuTalismanTipsShowSide _1)
	{
		Vector2 vector = new Vector2(_1.center.x, _1.center.y);
		Vector2 vector2 = new Vector2(_1.size.x, _1.size.y);
		return _1 switch
		{
			SixXuanXuTalismanTipsShowSide.Left => vector + new Vector2((0f - (_1.x + vector2.x)) * 0.5f - 0f, 0f), 
			SixXuanXuTalismanTipsShowSide.Right => vector + new Vector2((_1.x + vector2.x) * 0.5f + 0f, 0f), 
			SixXuanXuTalismanTipsShowSide.Up => vector + new Vector2(0f, (_1.y + vector2.y) * 0.5f + 0f), 
			_ => vector + new Vector2(0f, (0f - (_1.y + vector2.y)) * 0.5f - 0f), 
		};
	}

	private Bounds GetAnchorBounds(RectTransform _1, RectTransform _1)
	{
		Rect rect = _1.rect;
		if (rect.width > 0f && rect.height > 0f)
		{
			return GetRectBoundsInParent(_1, _1);
		}
		Bounds result = RectTransformUtility.CalculateRelativeRectTransformBounds(_1, _1);
		if (result.size.x > 0f && result.size.y > 0f)
		{
			return result;
		}
		Vector2 validSize = GetValidSize(_1);
		return new Bounds(_1.InverseTransformPoint(_1.position), new Vector3(validSize.x, validSize.y, 0f));
	}

	private Bounds GetRectBoundsInParent(RectTransform _1, RectTransform _1)
	{
		_1.GetWorldCorners(m_rectWorldCorners);
		Vector3 vector = _1.InverseTransformPoint(m_rectWorldCorners[0]);
		Vector3 vector2 = vector;
		for (int i = 1; i < m_rectWorldCorners.Length; i++)
		{
			Vector3 rhs = _1.InverseTransformPoint(m_rectWorldCorners[i]);
			vector = Vector3.Min(vector, rhs);
			vector2 = Vector3.Max(vector2, rhs);
		}
		return new Bounds((vector + vector2) * 0.5f, vector2 - vector);
	}

	private bool IsOverflowOnShowSide(Rect _1, Vector2 _1, Vector2 _1, SixXuanXuTalismanTipsShowSide _1)
	{
		return _1 switch
		{
			SixXuanXuTalismanTipsShowSide.Left => _1.x - _1.x * 0.5f < _1.xMin + 16f, 
			SixXuanXuTalismanTipsShowSide.Right => _1.x + _1.x * 0.5f > _1.xMax - 16f, 
			SixXuanXuTalismanTipsShowSide.Up => _1.y + _1.y * 0.5f > _1.yMax - 16f, 
			_ => _1.y - _1.y * 0.5f < _1.yMin + 16f, 
		};
	}

	private Vector2 ClampInsideParent(Rect _1, Vector2 _1, Vector2 _1)
	{
		float num = _1.x * 0.5f;
		float num2 = _1.y * 0.5f;
		float num3 = _1.xMin + num + 16f;
		float num4 = _1.xMax - num - 16f;
		float num5 = _1.yMin + num2 + 16f;
		float num6 = _1.yMax - num2 - 16f;
		_1.x = ((num3 <= num4) ? Mathf.Clamp(_1.x, num3, num4) : _1.center.x);
		_1.y = ((num5 <= num6) ? Mathf.Clamp(_1.y, num5, num6) : _1.center.y);
		return _1;
	}

	private Vector2 GetValidSize(RectTransform _1)
	{
		Rect rect = _1.rect;
		return new Vector2((rect.width > 0f) ? rect.width : 300f, (rect.height > 0f) ? rect.height : 240f);
	}

	private SixXuanXuTalismanTipsShowSide GetOppositeSide(SixXuanXuTalismanTipsShowSide _1)
	{
		return _1 switch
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
			m_deriveItemCtrl.gameObject.SetActiveSafely(_1: false);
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

	private SixXuanXuTalismanItemUIController CreateTalismanItemCtrl(GameObject _1)
	{
		return GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanItemUIController>(GameObjectUtility.CreateObject(_1, m_itemRoot.transform));
	}

	private void ConfigTalismanItemRect(SixXuanXuTalismanItemUIController _1, Vector2 _1)
	{
		if (!(_1 == null))
		{
			RectTransform rectTransform = _1.transform as RectTransform;
			if (!(rectTransform == null))
			{
				rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
				rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				rectTransform.anchoredPosition = _1;
			}
		}
	}

	private ConfigDataSixXuanXuTalismanInfo GetDeriveTalismanConfig(ConfigDataSixXuanXuTalismanInfo _1)
	{
		if (_1 == null || _1.DeriveTalisman <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1.DeriveTalisman);
	}

	private void OnDeriveTalismanClick(SixXuanXuTalismanItemUIController _1)
	{
		if (!m_showDeriveItem && m_deriveTalismanConfig != null)
		{
			SetDeriveItemVisible(_1: true);
			if (m_anchor != null)
			{
				UpdatePosition(m_anchor, m_preferredSide);
			}
		}
	}

	private void SetDeriveItemVisible(bool _1)
	{
		m_showDeriveItem = _1 && m_deriveItemCtrl != null && m_deriveTalismanConfig != null;
		if (!(m_deriveItemCtrl == null))
		{
			m_deriveItemCtrl.gameObject.SetActiveSafely(m_showDeriveItem);
			if (m_showDeriveItem)
			{
				m_deriveItemCtrl.SetShowDeriveTalismanEntry(false, false);
				m_deriveItemCtrl.UpdateView(m_deriveTalismanConfig);
			}
		}
	}

	private void UpdateDeriveItemPosition(Rect _1, Vector2 _1)
	{
		if (m_showDeriveItem && !(m_deriveItemRoot == null))
		{
			Vector2 validSize = GetValidSize(m_deriveItemRoot);
			SixXuanXuTalismanTipsShowSide sixXuanXuTalismanTipsShowSide = SixXuanXuTalismanTipsShowSide.Right;
			if (!CanShowDeriveItemAtSide(_1, m_itemRoot.anchoredPosition, _1, validSize, SixXuanXuTalismanTipsShowSide.Right) && CanShowDeriveItemAtSide(_1, m_itemRoot.anchoredPosition, _1, validSize, SixXuanXuTalismanTipsShowSide.Left))
			{
				sixXuanXuTalismanTipsShowSide = SixXuanXuTalismanTipsShowSide.Left;
			}
			ArrangeDeriveItem(sixXuanXuTalismanTipsShowSide, _1, validSize);
			m_itemRoot.anchoredPosition = ClampTalismanItemsInsideParent(_1, m_itemRoot.anchoredPosition, _1, validSize, sixXuanXuTalismanTipsShowSide);
		}
	}

	private bool CanShowDeriveItemAtSide(Rect _1, Vector2 _1, Vector2 _1, Vector2 _1, SixXuanXuTalismanTipsShowSide _1)
	{
		Vector2 vector = _1 + GetDeriveItemAnchoredPosition(_1, _1, _1);
		if (vector.x - _1.x * 0.5f >= _1.xMin + 16f && vector.x + _1.x * 0.5f <= _1.xMax - 16f && vector.y - _1.y * 0.5f >= _1.yMin + 16f)
		{
			return vector.y + _1.y * 0.5f <= _1.yMax - 16f;
		}
		return false;
	}

	private void ArrangeDeriveItem(SixXuanXuTalismanTipsShowSide _1, Vector2 _1, Vector2 _1)
	{
		ConfigTalismanItemRect(m_deriveItemCtrl, GetDeriveItemAnchoredPosition(_1, _1, _1));
	}

	private Vector2 GetDeriveItemAnchoredPosition(Vector2 _1, Vector2 _1, SixXuanXuTalismanTipsShowSide _1)
	{
		float num = ((_1 == SixXuanXuTalismanTipsShowSide.Left) ? (-1f) : 1f);
		return new Vector2(((_1.x + _1.x) * 0.5f + 16f) * num, 0f);
	}

	private Vector2 ClampTalismanItemsInsideParent(Rect _1, Vector2 _1, Vector2 _1, Vector2 _1, SixXuanXuTalismanTipsShowSide _1)
	{
		Vector2 vector = _1 + GetDeriveItemAnchoredPosition(_1, _1, _1);
		float num = Mathf.Min(_1.x - _1.x * 0.5f, vector.x - _1.x * 0.5f);
		float num2 = Mathf.Max(_1.x + _1.x * 0.5f, vector.x + _1.x * 0.5f);
		float num3 = Mathf.Min(_1.y - _1.y * 0.5f, vector.y - _1.y * 0.5f);
		float num4 = Mathf.Max(_1.y + _1.y * 0.5f, vector.y + _1.y * 0.5f);
		_1.x += GetClampOffset(_1.xMin + 16f, _1.xMax - 16f, num, num2, _1.center.x);
		_1.y += GetClampOffset(_1.yMin + 16f, _1.yMax - 16f, num3, num4, _1.center.y);
		return _1;
	}

	private float GetClampOffset(float _1, float _1, float _1, float _1, float _1)
	{
		if (_1 - _1 > _1 - _1)
		{
			return _1 - (_1 + _1) * 0.5f;
		}
		if (_1 < _1)
		{
			return _1 - _1;
		}
		if (_1 > _1)
		{
			return _1 - _1;
		}
		return 0f;
	}
}
