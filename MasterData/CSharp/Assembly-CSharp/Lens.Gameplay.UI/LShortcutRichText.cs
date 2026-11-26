using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[ExecuteAlways]
[RequireComponent(typeof(LTextMeshProUGUI))]
public class LShortcutRichText : UIBehaviour, IUnbindable
{
	[SerializeField]
	public GameObject keyPrefab;

	[SerializeField]
	public float referenceFontSize = 20f;

	[Tooltip("按键垂直位置微调（prefab 原始像素，随字号等比缩放）")]
	public float keyOffsetY;

	[Tooltip("按键视觉内容相对 prefab rect 的左侧内缩量（prefab 原始像素，随字号等比缩放）")]
	public float keyInsetLeft;

	[Tooltip("按键视觉内容相对 prefab rect 的右侧内缩量（prefab 原始像素，随字号等比缩放）")]
	public float keyInsetRight;

	[Tooltip("长按默认判定时长（秒）。1/3 = 长按圈 clip 1 秒 ÷ controller 默认 3 倍速")]
	public float defaultHoldDuration = 1f / 3f;

	[SerializeField]
	[TextArea(2, 5)]
	private string m_rawText;

	private static readonly HashSet<string> s_hiddenBindingPaths = new HashSet<string> { "<Touchscreen>/touch0/delta" };

	private TMP_Text m_text;

	private readonly ShortcutRichTextParser m_parser = new ShortcutRichTextParser();

	private readonly List<GameObject> m_cells = new List<GameObject>();

	private readonly List<IShortcutKeyView> m_keyModules = new List<IShortcutKeyView>();

	private Func<GameObject, int, IShortcutKeyView> m_spawnKeyView;

	private Action<int> m_despawnKeyView;

	private readonly List<InputAction> m_slotActions = new List<InputAction>();

	private float m_lastWidth;

	private float m_keyScale = 1f;

	private bool m_dirty;

	private readonly List<InputAction> m_listeningActions = new List<InputAction>();

	private bool m_completed;

	private InputAction m_holdingAction;

	private float m_holdStartTime;

	private float m_holdTargetDuration;

	public Func<GameObject, SingleShortcutParams, IShortcutKeyView> onKeySpawned;

	public Action onCompleted;

	public Func<GameObject, int, bool> onKeyDespawned;

	private float effectiveInsetLeft => Mathf.Max(0f, keyInsetLeft);

	private float effectiveInsetRight => Mathf.Max(0f, keyInsetRight);

	public TMP_Text text
	{
		get
		{
			if (m_text == null)
			{
				m_text = GetComponent<TMP_Text>();
			}
			return m_text;
		}
	}

	public string rawText
	{
		get
		{
			return m_rawText;
		}
		set
		{
			SetText(value);
		}
	}

	public IReadOnlyList<GameObject> keyCells => m_cells;

	public void SetKeyModuleTable<T>(TableComponent<T> table) where T : UIEntity, IShortcutKeyView
	{
		ClearCells();
		if (table == null)
		{
			m_spawnKeyView = null;
			m_despawnKeyView = null;
		}
		else
		{
			m_spawnKeyView = (GameObject go, int index) => table.Spawn(go, index);
			m_despawnKeyView = table.Despawn;
		}
		MarkDirty();
	}

	public void SetText(string raw)
	{
		m_rawText = raw;
		m_completed = false;
		MarkDirty();
	}

	public void Refresh()
	{
		MarkDirty();
	}

	public void ArmCompletion()
	{
		m_completed = false;
		if (isActiveAndEnabled)
		{
			BindInput();
		}
	}

	private void MarkDirty()
	{
		m_dirty = true;
		if (isActiveAndEnabled)
		{
			Rebuild();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_dirty = true;
	}

	protected override void OnDisable()
	{
		UnbindInput();
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		UnbindInput();
		ClearCells();
		base.OnDestroy();
	}

	public void ClearBindings()
	{
		UnbindInput();
		ClearCells();
		m_parser.Clear();
		m_rawText = null;
		m_dirty = false;
		m_lastWidth = 0f;
		m_completed = false;
		onCompleted = null;
		if (text != null)
		{
			text.text = string.Empty;
		}
	}

	private void BindInput()
	{
		UnbindInput();
		if (!Application.isPlaying)
		{
			return;
		}
		IReadOnlyList<ShortcutRichTextParser.KeySlot> slots = m_parser.slots;
		for (int i = 0; i < slots.Count; i++)
		{
			string text = slots.get_Item(i).param?.keyCode;
			InputAction inputAction = (string.IsNullOrEmpty(text) ? null : InputManager.GetAction(text));
			m_slotActions.Add(inputAction);
			if (inputAction != null && !m_listeningActions.Contains(inputAction))
			{
				m_listeningActions.Add(inputAction);
				inputAction.started += OnKeyStateChanged;
				inputAction.canceled += OnKeyStateChanged;
			}
		}
		if (m_completed)
		{
			return;
		}
		for (int j = 0; j < m_listeningActions.Count; j++)
		{
			InputAction inputAction2 = m_listeningActions.get_Item(j);
			if (inputAction2 != null && HasNonHoldSlot(inputAction2))
			{
				inputAction2.performed += OnKeyPerformed;
			}
		}
	}

	private bool HasNonHoldSlot(InputAction action)
	{
		IReadOnlyList<ShortcutRichTextParser.KeySlot> slots = m_parser.slots;
		for (int i = 0; i < m_slotActions.Count && i < slots.Count; i++)
		{
			if (m_slotActions.get_Item(i) == action)
			{
				SingleShortcutParams param = slots.get_Item(i).param;
				if (param == null || param.guideViewType != EShortcutGuideType.keyLong)
				{
					return true;
				}
			}
		}
		return false;
	}

	private float ResolveHoldDuration(ShortcutRichTextParser.KeySlot slot)
	{
		if (slot.holdDuration > 0f)
		{
			return slot.holdDuration;
		}
		return Mathf.Max(0f, defaultHoldDuration);
	}

	private void UnbindInput()
	{
		for (int i = 0; i < m_listeningActions.Count; i++)
		{
			InputAction inputAction = m_listeningActions.get_Item(i);
			if (inputAction != null)
			{
				inputAction.started -= OnKeyStateChanged;
				inputAction.canceled -= OnKeyStateChanged;
				inputAction.performed -= OnKeyPerformed;
			}
		}
		m_listeningActions.Clear();
		m_slotActions.Clear();
		m_holdingAction = null;
	}

	private void OnKeyPerformed(InputAction.CallbackContext context)
	{
		CompleteOnce();
	}

	private void CompleteOnce()
	{
		if (m_completed || onCompleted == null)
		{
			return;
		}
		m_completed = true;
		m_holdingAction = null;
		for (int i = 0; i < m_listeningActions.Count; i++)
		{
			if (m_listeningActions.get_Item(i) != null)
			{
				m_listeningActions.get_Item(i).performed -= OnKeyPerformed;
			}
		}
		onCompleted();
	}

	private void OnKeyStateChanged(InputAction.CallbackContext context)
	{
		bool flag;
		if (context.started)
		{
			flag = true;
		}
		else
		{
			if (!context.canceled)
			{
				return;
			}
			flag = false;
		}
		IReadOnlyList<ShortcutRichTextParser.KeySlot> slots = m_parser.slots;
		for (int i = 0; i < m_slotActions.Count && i < slots.Count; i++)
		{
			if (m_slotActions.get_Item(i) == context.action)
			{
				SingleShortcutParams param = slots.get_Item(i).param;
				if ((param == null || param.guideViewType != EShortcutGuideType.keyLong || !InputManager.IsEnableGamePad) && i < m_keyModules.Count)
				{
					m_keyModules.get_Item(i)?.OnPlayAnimation(flag);
				}
			}
		}
		TrackHold(context.action, flag);
	}

	private void TrackHold(InputAction action, bool pressed)
	{
		if (!pressed)
		{
			if (m_holdingAction == action)
			{
				m_holdingAction = null;
			}
		}
		else
		{
			if (m_completed || m_holdingAction != null)
			{
				return;
			}
			IReadOnlyList<ShortcutRichTextParser.KeySlot> slots = m_parser.slots;
			for (int i = 0; i < m_slotActions.Count && i < slots.Count; i++)
			{
				if (m_slotActions.get_Item(i) == action)
				{
					SingleShortcutParams param = slots.get_Item(i).param;
					if (param != null && param.guideViewType == EShortcutGuideType.keyLong)
					{
						m_holdingAction = action;
						m_holdStartTime = Time.unscaledTime;
						m_holdTargetDuration = ResolveHoldDuration(slots.get_Item(i));
						break;
					}
				}
			}
		}
	}

	private void TickHold()
	{
		if (m_holdingAction != null && !m_completed && !(Time.unscaledTime - m_holdStartTime < m_holdTargetDuration))
		{
			m_holdingAction = null;
			CompleteOnce();
		}
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		if (!string.IsNullOrEmpty(m_rawText))
		{
			RectTransform rectTransform = transform as RectTransform;
			if (!(rectTransform == null) && !Mathf.Approximately(rectTransform.rect.width, m_lastWidth))
			{
				m_dirty = true;
			}
		}
	}

	private void LateUpdate()
	{
		if (m_dirty)
		{
			Rebuild();
		}
		TickHold();
	}

	private void Rebuild()
	{
		if (!isActiveAndEnabled)
		{
			m_dirty = true;
			return;
		}
		m_dirty = false;
		if (text == null)
		{
			return;
		}
		ClearCells();
		if (string.IsNullOrEmpty(m_rawText))
		{
			text.text = string.Empty;
			m_parser.Clear();
			return;
		}
		ShortcutRichTextParser parser = m_parser;
		if (parser.collectHiddenKeys == null)
		{
			parser.collectHiddenKeys = CollectHiddenKeys;
		}
		m_parser.Parse(m_rawText);
		if (m_parser.isEmpty)
		{
			text.text = string.Empty;
			UnbindInput();
			return;
		}
		MeasureKeys();
		text.text = m_parser.Compose();
		text.ForceMeshUpdate();
		PlaceKeys();
		BindInput();
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			m_lastWidth = rectTransform.rect.width;
		}
	}

	private static void CollectHiddenKeys(InputAction action, HashSet<string> hiddenKeys)
	{
		if (action == null)
		{
			return;
		}
		string currentControlScheme = InputManager.CurrentControlScheme;
		ReadOnlyArray<InputBinding> bindings = action.bindings;
		List<string> list = null;
		for (int i = 0; i < bindings.Count; i++)
		{
			InputBinding binding = bindings.get_Item(i);
			if (binding.isComposite || !InputManager.IsBindingMatchCurrentDevice(binding) || !binding.groups.Contains(currentControlScheme))
			{
				continue;
			}
			InputBinding.DisplayStringOptions options = InputBinding.DisplayStringOptions.DontIncludeInteractions;
			string text = (InputManager.IsEnableGamePad ? binding.ToDisplayString(options, Gamepad.current) : action.GetBindingDisplayString(i, options));
			if (text.StartsWith("Mutex ", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring("Mutex ".Length);
			}
			if (s_hiddenBindingPaths.Contains(binding.path))
			{
				hiddenKeys.Add(text);
				continue;
			}
			if (list == null)
			{
				list = new List<string>();
			}
			list.Add(text);
		}
		if (list != null)
		{
			for (int j = 0; j < list.Count; j++)
			{
				hiddenKeys.Remove(list.get_Item(j));
			}
		}
	}

	private void MeasureKeys()
	{
		IReadOnlyList<ShortcutRichTextParser.KeySlot> slots = m_parser.slots;
		m_keyScale = ((referenceFontSize > 0f) ? (text.fontSize / referenceFontSize) : 1f);
		float num = effectiveInsetLeft;
		float num2 = effectiveInsetRight;
		RectTransform rectTransform = transform as RectTransform;
		for (int i = 0; i < slots.Count; i++)
		{
			ShortcutRichTextParser.KeySlot keySlot = slots.get_Item(i);
			if (keyPrefab == null || rectTransform == null)
			{
				keySlot.width = 0f;
				m_cells.Add(null);
				m_keyModules.Add(null);
				continue;
			}
			GameObject gameObject = InstantiateKey(rectTransform);
			if (gameObject == null)
			{
				keySlot.width = 0f;
				m_cells.Add(null);
				m_keyModules.Add(null);
				continue;
			}
			gameObject.SetActive(value: true);
			m_cells.Add(gameObject);
			IShortcutKeyView shortcutKeyView = null;
			if (m_spawnKeyView != null)
			{
				shortcutKeyView = m_spawnKeyView(gameObject, i);
				shortcutKeyView?.Refresh(keySlot.param, isPlay: false);
			}
			IShortcutKeyView shortcutKeyView2 = onKeySpawned?.Invoke(gameObject, keySlot.param);
			if (shortcutKeyView == null)
			{
				shortcutKeyView = shortcutKeyView2;
			}
			m_keyModules.Add(shortcutKeyView);
			if (shortcutKeyView == null)
			{
				SetupKeyForPreview(gameObject, keySlot.param);
			}
			if (shortcutKeyView != null)
			{
				SingleShortcutParams param = keySlot.param;
				if (param != null && param.guideViewType == EShortcutGuideType.keyLong)
				{
					shortcutKeyView.SetHoldDuration(ResolveHoldDuration(keySlot));
				}
			}
			if (!(gameObject.transform is RectTransform rectTransform2))
			{
				keySlot.width = 0f;
				continue;
			}
			rectTransform2.anchorMin = rectTransform.pivot;
			rectTransform2.anchorMax = rectTransform.pivot;
			rectTransform2.pivot = new Vector2(0f, 0.5f);
			rectTransform2.localScale = Vector3.one * m_keyScale;
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform2);
			keySlot.width = Mathf.Max(0f, (rectTransform2.rect.width - num - num2) * m_keyScale);
		}
	}

	private void PlaceKeys()
	{
		TMP_TextInfo textInfo = text.textInfo;
		if (textInfo == null)
		{
			return;
		}
		IReadOnlyList<ShortcutRichTextParser.KeySlot> slots = m_parser.slots;
		for (int i = 0; i < slots.Count && i < m_cells.Count; i++)
		{
			GameObject gameObject = m_cells.get_Item(i);
			if (gameObject == null)
			{
				continue;
			}
			if (!TryGetAnchor(textInfo, slots.get_Item(i), out var pos))
			{
				gameObject.SetActive(value: false);
				continue;
			}
			gameObject.SetActive(value: true);
			if (gameObject.transform is RectTransform rectTransform)
			{
				pos.x -= effectiveInsetLeft * m_keyScale;
				pos.y += keyOffsetY * m_keyScale;
				rectTransform.anchoredPosition = pos;
			}
		}
	}

	private bool TryGetAnchor(TMP_TextInfo info, ShortcutRichTextParser.KeySlot slot, out Vector2 pos)
	{
		pos = Vector2.zero;
		if (slot.charIndex < 0 || slot.charIndex >= info.characterCount)
		{
			return false;
		}
		TMP_CharacterInfo tMP_CharacterInfo = info.characterInfo[slot.charIndex];
		pos = new Vector2(tMP_CharacterInfo.xAdvance - slot.width, tMP_CharacterInfo.baseLine);
		return true;
	}

	private static void SetupKeyForPreview(GameObject go, SingleShortcutParams param)
	{
		string[] array = new string[3] { "CommonKey", "CommonKeyLongPress", "DoubleKey" };
		string text = param.guideViewType switch
		{
			EShortcutGuideType.keyLong => "CommonKeyLongPress", 
			EShortcutGuideType.keyDouble => "DoubleKey", 
			_ => "CommonKey", 
		};
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			Transform transform = go.transform.Find(text2);
			if (transform != null)
			{
				transform.gameObject.SetActive(text2 == text);
			}
		}
		string text3;
		if (text == "CommonKeyLongPress")
		{
			text3 = "CommonKeyLongPress/keyLongText";
		}
		else
		{
			text3 = ((!(text == "DoubleKey")) ? "CommonKey/keyBg/keyText" : "DoubleKey/keyText");
		}
		string n = text3;
		Transform transform2 = go.transform.Find(n);
		if (transform2 != null && transform2.TryGetComponent<TMP_Text>(out var component))
		{
			component.text = param.keyDesc;
		}
	}

	private GameObject InstantiateKey(RectTransform parent)
	{
		return UnityEngine.Object.Instantiate(keyPrefab, parent);
	}

	private void ClearCells()
	{
		for (int i = 0; i < m_cells.Count; i++)
		{
			GameObject gameObject = m_cells.get_Item(i);
			if (!(gameObject == null))
			{
				m_despawnKeyView?.Invoke(i);
				if (onKeyDespawned == null || !onKeyDespawned(gameObject, i))
				{
					DestroyKey(gameObject);
				}
			}
		}
		m_cells.Clear();
		m_keyModules.Clear();
	}

	private static void DestroyKey(GameObject go)
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(go);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(go);
		}
	}
}
